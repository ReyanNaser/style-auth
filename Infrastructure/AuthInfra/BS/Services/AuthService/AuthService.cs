using BS.CustomExceptions.Common;
using BS.Services.AuthService.Models.Request;
using BS.Services.AuthService.Models.Response;
using BS.Services.RoleService.Models.Request;
using BS.Services.RoleService.Models.Response;
using BS.Services.UserService.Models;
using DA;
using DM.DomainModels;
using Helpers.Auth;
using Helpers.Auth.Models;
using Helpers.StringsExtension;
using System.Data;
using Helpers.Strings;
using SessionManager;
using Helpers.CustomExceptionThrower;
using Microsoft.EntityFrameworkCore;
using AttendanceServices.Services.AllowanceService.Models;
using BS.CommonModels;
using DA.Common.CommonRoles;
using Helpers.EmailSender;
using BS.ExternalServices.GrpcClients;
using BS.ExternalServices;
using System.Text.RegularExpressions;


namespace BS.Services.AuthService
{
    internal class AuthService : IAuthService
    {
        private readonly Func<UserPayload, AccessAndRefreshTokens> _generateToken;
        readonly IUnitOfWork _uot;
        private readonly RedisSessionManager _sessionManager;
        private IEmailService _emailService;
        public AuthService(IUnitOfWork unit, Func<UserPayload, AccessAndRefreshTokens> generateToken, RedisSessionManager sessionManager, IEmailService service)
        {
            _uot = unit;
            _generateToken = generateToken;
            _sessionManager = sessionManager;
            _emailService = service;
        }



        public async Task<ResponseAuthorizedUser> Login(RequestLogin request, CancellationToken token)
        {
            ResponseAuthorizedUser response = new ResponseAuthorizedUser();

            #region Getting user
            var userData = await _uot.User
                .GetSingleAsync(
                token,
                u => u.Email.ToLower() == request.Email.ToLower(),
                $"{nameof(Credential)}," +
                $"{nameof(UserRole)}," +
                $"{nameof(RefreshToken)}," +
                $"{nameof(UserRole)}.{nameof(Role)}," +
                $"{nameof(UserRole)}.{nameof(Role)}.{nameof(RoleAction)}," +
                $"{nameof(UserRole)}.{nameof(Role)}.{nameof(RoleAction)}.{nameof(Actions)}"
                );
            #endregion

            if (userData.Status)
            {
                var user = userData.Data;
                if (user == null)
                {
                    throw new RecordNotFoundException("User not found.");
                }
                ArgumentThrowCustom.ThrowIfNull<InvalidDataException>(user.Credential, "Invalid sign in type");

                var credential = user.Credential!;
                var roles = user.UserRole;

                var pwd = request.Password;
                var hash = credential.PasswordHash;
                var salt = credential.PasswordSalt;

                if (!PasswordHelper.VerifyPassword(pwd, hash, salt))
                {
                    throw new ArgumentException("Invalid password.");
                }

                /// Redis: check existing tokens
                var existingAccessToken = await _sessionManager.GetTokenAsync($"{user.Id}:accessToken");
                if (!string.IsNullOrEmpty(existingAccessToken))
                {
                    await _sessionManager.RemoveTokenAsync($"{user.Id}:accessToken");
                }
                var accessTokenExpiration = TimeSpan.FromMinutes(540);
                var refreshTokenExpiration = TimeSpan.FromDays(7);

                var tokens = _generateToken(new UserPayload()
                {
                    UserId = user.Id,
                    UserType = user.UserType,
                    Email = user.Email,
                    SessionStartDate = DateTime.UtcNow.ToString(),
                    SessionEndDate = accessTokenExpiration.ToString(),
                    RoleIds = string.Join(KConstantToken.Separator, roles
                        .Select(x => x.ToResponse())
                        .SelectMany(x => x.Actions)
                        .Where(x => x.IsActive)
                        .Select(x => x.ActionName.ToLower()))
                });

                // Generate and persist new refresh token in DB
                var refreshTokenEntity = user.RefreshToken;
                var newRefreshTokenValue = tokens.RefreshToken;
                var newRefreshTokenExpiry = DateTime.UtcNow.Add(refreshTokenExpiration);
                var refreshTokenId = refreshTokenEntity?.Id ?? Guid.NewGuid().ToString();
                bool isNewRefreshToken = refreshTokenEntity == null;
                if (isNewRefreshToken)
                {
                    refreshTokenEntity = new RefreshToken(
                        refreshTokenId,
                        user.Id,
                        DateTime.UtcNow,
                        newRefreshTokenValue,
                        true,
                        newRefreshTokenExpiry,
                        user.Id
                    );
                    _uot.RefereshToken.Add(refreshTokenEntity, user.Id);
                }
                else
                {
                    refreshTokenEntity.Token = newRefreshTokenValue;
                    refreshTokenEntity.ExpiryDate = newRefreshTokenExpiry;
                    refreshTokenEntity.UpdatedBy = user.Id;
                    refreshTokenEntity.UpdatedDate = DateTime.UtcNow;
                    _uot.RefereshToken.Update(refreshTokenEntity, user.Id);
                }
                await _uot.CommitAsync(token);

                /// Redis: store new tokens
                await _sessionManager.StoreTokenAsync($"{user.Id}:accessToken", tokens.AccessToken, accessTokenExpiration);
                await _sessionManager.StoreTokenAsync($"{user.Id}:refreshToken", tokens.RefreshToken, refreshTokenExpiration);

                response.UserId = user.Id;
                response.RoleAndActions = roles.Select(x => x.ToResponse());
                response.Token = tokens.AccessToken;
                response.RefreshToken = tokens.RefreshToken;
                response.UserType = user.UserType;
                response.Name = user.Name;
                response.Email = user.Email;
                response.IsPasswordChangedRequired = user.IsPasswordChangedRequired;

                return response;
            }
            else
            {
                throw new UnknownException(userData.Message);
            }
        }




        public async Task<bool> SignUp(RequestSignUp request, string deviceId, CancellationToken token)
        {
            ResponseAuthorizedUser response = new ResponseAuthorizedUser();

            string userId = Guid.NewGuid().ToString();

            DateTime now = DateTime.UtcNow;

            var existingUserResult = await _uot.User.GetSingleAsync(token, u => u.IsActive && u.Email == request.Email);
            ArgumentFalseException.ThrowIfFalse(existingUserResult.Status, existingUserResult.Message);

            var user = existingUserResult.Data;

            if (user != null)
            {
                throw new InvalidDataException("Email already registered");
            }
            string code = StringTransformer.GenerateRandomOTP();
            user = GetUserObject(request, deviceId, userId, now, code);
            var result = _uot.User.Add(user, userId);
            ArgumentFalseException.ThrowIfFalse(result.Result, result.Message);
            await _uot.CommitAsync(token);


            try
            {
                string emailBody = BS.Services.AuthService.EmailTemplates.EmailTemplates.GetOtpEmailBody(code, user.Name);
                await _emailService.SendEmailAsync(user.Email, "OTP Verification", emailBody);
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }

            return true;
        }

        private User GetUserObject(RequestSignUp request, string deviceId, string userId, DateTime now, string otpCode)
        {
            User? user = new User(userId, userId, now, request.Name, request.Email, KDefinedRoles.Visitor);
            user.UserRole = new List<UserRole>()
            {
                new UserRole()
                {
                    CreatedBy=userId,
                    CreatedDate=now,
                    IsActive=true,
                    IsArchived=false,
                    Id=Guid.NewGuid().ToString(),
                    RoleId=KDefinedRoles.VisitorId,
                    UpdatedBy=userId,
                    UpdatedDate=now,
                    UserId=userId,

                }
            };
            var otp = new OTPVerification()
            {
                NewTokenGenerateTime = now,
                CreatedBy = userId,
                CreatedDate = now,
                DeviceId = deviceId,
                Id = Guid.NewGuid().ToString(),
                IsActive = true,
                IsArchived = false,
                IsOTPVerified = false,
                RetryCount = ConstantOTP.RetryCountLimit,
                UpdatedDate = now,
                OTPCode = otpCode,
                UpdatedBy = userId,
                UserId = userId,
                ExpiredTime = DateTime.UtcNow.AddMinutes(ConstantOTP.ExpiredTime),

            };
            otp.UpdateNewOTP(otpCode, deviceId, userId, ConstantOTP.RetryCountLimit, ConstantOTP.ExpiredTime);
            user.OTPVerification = otp;
            user.RefreshToken = new RefreshToken(
                    Guid.NewGuid().ToString(),
                    userId,
                    now,
                    Guid.NewGuid().ToString(),
                    true,
                    DateTime.UtcNow.AddYears(1),
                    userId
                    );
            return user;
        }

        public async Task<ResponseForgetPassword> ForgetPassword(RequestForgetPassword request, CancellationToken token)
        {
            var userResult = await _uot.User.GetAsync(token, u => u.Email == request.Email);
            var user = userResult.Data.FirstOrDefault();

            if (user == null)
            {
                throw new RecordNotFoundException("User not found with the provided email.");
            }

            string resetToken = Helpers.StringsExtension.Nano.Generate();

            var credentialResult = await _uot.Creadential.GetAsync(token, c => c.UserId == user.Id);
            var credential = credentialResult.Data.FirstOrDefault();
            var pwd = PasswordHelper.HashPassword(resetToken); // currently storing it in PasswordHash since it would be reset already
            credential.PasswordHash = pwd.hash;
            credential.PasswordSalt = pwd.salt;
            var updateResult = _uot.Creadential.Update(credential, credential.Id);

            // Set password change required flag
            user.IsPasswordChangedRequired = true;
            var userUpdateResult = _uot.User.Update(user, user.Id);

            if (updateResult.Result && userUpdateResult.Result)
            {
                await _uot.CommitAsync(token);

                try
                {
                    var email = EmailTemplates.EmailTemplates.GetForgetPasswordEmailBody(resetToken, user.Name);
                    await _emailService.SendEmailAsync(user.Email, "Password Reset", email);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }

                ResponseForgetPassword response = new ResponseForgetPassword()
                {
                    Message = "Password reset token has been sent to email: " + user.Email
                };
                return response;
            }
            else
            {
                throw new InvalidOperationException("Failed to send Reset Token due to: " + (updateResult.Result ? userUpdateResult.Message : updateResult.Message));
            }
        }

        public async Task<ResponseChangePassword> ChangePassword(RequestChangePassword request, string email, CancellationToken token)
        {
            var userResult = await _uot.User.GetAsync(token, u => u.Email == email);
            var user = userResult.Data.FirstOrDefault();

            if (user == null)
            {
                throw new RecordNotFoundException("User not found with the provided email.");
            }

            var credentialResult = await _uot.Creadential.GetAsync(token, c => c.UserId == user.Id);
            var credential = credentialResult.Data.FirstOrDefault();

            if (credential == null)
            {
                throw new UnauthorizedAccessException("User credentials not found.");
            }

            if (!PasswordHelper.VerifyPassword(request.CurrentPassword, credential.PasswordHash, credential.PasswordSalt))
            {
                throw new UnauthorizedAccessException("Invalid current password.");
            }

            var newHashAndSalt = PasswordHelper.HashPassword(request.NewPassword);
            string newHash = newHashAndSalt.hash;
            string newSalt = newHashAndSalt.salt;

            credential.PasswordHash = newHash;
            credential.PasswordSalt = newSalt;

            var updateResult = _uot.Creadential.Update(credential, credential.Id);
            user.IsPasswordChangedRequired = false;
            if (updateResult.Result)
            {
                await _uot.CommitAsync(token);
            }
            else
            {
                throw new InvalidOperationException("Failed to change password due to: " + updateResult.Message);
            }

            ResponseChangePassword response = new ResponseChangePassword()
            {
                Message = "Your password has been successfully changed."
            };

            return response;
        }


        public async Task<AccessAndRefreshTokens> UpdateAndGetRefreshToken(AccessAndRefreshTokens request, string claimUserId, string userId, string actions, CancellationToken token)
        {
            var userData = await _uot.User.GetSingleAsync(token, x => x.Id == userId, $"{nameof(RefreshToken)}");

            if (userData.Status)
            {
                if (userData.Data == null)
                {
                    throw new UnauthorizedAccessException("invalid refresh token");
                }
                var user = userData.Data;
                var refreshToken = user.RefreshToken!;
                var isNewRow = false;
                if (refreshToken == null)
                {
                    refreshToken = new RefreshToken(Guid.NewGuid().ToString(),
                        userId, DateTime.UtcNow, request.RefreshToken, true, DateTime.UtcNow.AddYears(1), userId);
                    isNewRow = true;

                }
                if (!refreshToken.IsTokenMatch(request.RefreshToken))
                {
                    throw new UnauthorizedAccessException("invalid refresh token");
                }

                // Check if refresh token is expired
                if (refreshToken.IsExpired())
                {
                    throw new UnauthorizedAccessException("refresh token has expired");
                }

                // Check if refresh token is revokable before proceeding
                if (!refreshToken.RevokeAble)
                {
                    throw new UnauthorizedAccessException("token is non revokable");
                }

                var tokens = _generateToken(new UserPayload()
                {
                    SessionEndDate = DateTime.UtcNow.ToString(),
                    SessionStartDate = DateTime.UtcNow.ToString(),
                    UserId = user.Id,
                    UserType = user.UserType,
                    RoleIds = actions,
                    Email = user.Email
                });
                request.RefreshToken = tokens.RefreshToken;
                request.AccessToken = tokens.AccessToken;

                if (!refreshToken.UpdateRefreshToken(DateTime.UtcNow.AddMinutes(KTokenValidity.RefreshTokenInMin), request.RefreshToken, userId))
                {
                    throw new UnauthorizedAccessException("token is non revokable");

                }
                if (isNewRow)
                {
                    _uot.RefereshToken.Add(refreshToken, userId);
                }
                else
                {
                    _uot.RefereshToken.Update(refreshToken, userId);
                }
                _uot.Commit();

                return request;

            }
            throw new UnknownException(userData.Message);


        }

        public async Task<bool> GenerateOTP(RequestGenerateOTP request, string deviceId, CancellationToken token)
        {
            var user = await _uot.User.GetSingleAsync(token, x => x.IsActive && x.Email.ToLower() == request.Email.ToLower(), includeProperties: $"{nameof(OTPVerification)}");
            ArgumentFalseException.ThrowIfFalse(user.Status, user.Message);
            ArgumentThrowCustom.ThrowIfNull<RecordNotFoundException>(user.Data, $"User not found");
            var otp = user.Data.OTPVerification;

            string code = StringTransformer.GenerateRandomOTP();
            DateTime now = DateTime.UtcNow;
            string userId = user.Data.Id;
            bool isNewOtp = false;

            // Generate OTP if not found but user is found
            if (otp == null)
            {
                otp = new OTPVerification()
                {
                    NewTokenGenerateTime = now,
                    CreatedBy = userId,
                    CreatedDate = now,
                    DeviceId = deviceId,
                    Id = Guid.NewGuid().ToString(),
                    IsActive = true,
                    IsArchived = false,
                    IsOTPVerified = false,
                    RetryCount = ConstantOTP.RetryCountLimit,
                    UpdatedDate = now,
                    OTPCode = code,
                    UpdatedBy = userId,
                    UserId = userId,
                    ExpiredTime = now.AddMinutes(ConstantOTP.ExpiredTime),
                };
                // Update OTP to ensure history logs are created
                otp.UpdateNewOTP(code, deviceId, userId, ConstantOTP.RetryCountLimit, ConstantOTP.ExpiredTime);
                isNewOtp = true;
            }
            else
            {
                // Check if OTP generation is allowed (time constraint)
                if (otp.ExpiredTime > DateTime.UtcNow)
                {
                    throw new InvalidDataException($"Please generate otp after {otp.ExpiredTime}");
                }

                // Update existing OTP
                otp.UpdateNewOTP(code, deviceId, userId, ConstantOTP.RetryCountLimit, ConstantOTP.ExpiredTime);
            }

            if (isNewOtp)
            {
                await _uot.Otp.AddAsync(otp, userId, token);
            }
            else
            {
                await _uot.Otp.UpdateAsync(otp, userId, token);
            }

            await _uot.CommitAsync(token);

            var emailBody = EmailTemplates.EmailTemplates.GetOtpEmailBody(code, user.Data.Name);

            try
            {
                await _emailService.SendEmailAsync(user.Data.Email, "OTP Verification", emailBody);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return true;
        }

        public async Task<bool> GenerateOtpForVisitor(RequestGenerateOTP request, string deviceId, OakenServiceClient oakenServiceClient, CancellationToken token)
        {
            // Check if user already exists in Users table
            var existingUserResult = await _uot.User.GetSingleAsync(token, u => u.IsActive && u.Email.ToLower() == request.Email.ToLower(), includeProperties: $"{nameof(OTPVerification)}");
            ArgumentFalseException.ThrowIfFalse(existingUserResult.Status, existingUserResult.Message);

            // If user exists, use the regular GenerateOTP flow
            if (existingUserResult.Data != null)
            {
                return await GenerateOTP(request, deviceId, token);
            }

            // User not found, check if visitor exists via gRPC
            var (Success, Message, Visitor) = await oakenServiceClient.GetVisitorByEmail(
                request.Email, ApiConfigs.OakenServiceConfig.ServiceUrl, token);

            if (!Success || Visitor == null)
            {
                throw new RecordNotFoundException("Visitor is not registered.");
            }

            // Visitor exists, create user with Visitor role
            var visitor = Visitor;
            string userId = visitor.Id.ToString();
            DateTime now = DateTime.UtcNow;
            string code = StringTransformer.GenerateRandomOTP();

            // Create user with Visitor role
            User user = new User(userId, userId, now, visitor.Name, visitor.Email, KDefinedRoles.Visitor);
            user.UserRole = new List<UserRole>()
            {
                new UserRole()
                {
                    CreatedBy = userId,
                    CreatedDate = now,
                    IsActive = true,
                    IsArchived = false,
                    Id = Guid.NewGuid().ToString(),
                    RoleId = KDefinedRoles.VisitorId,
                    UpdatedBy = userId,
                    UpdatedDate = now,
                    UserId = userId,
                }
            };

            // Create OTP verification
            var otp = new OTPVerification()
            {
                NewTokenGenerateTime = now,
                CreatedBy = userId,
                CreatedDate = now,
                DeviceId = deviceId,
                Id = Guid.NewGuid().ToString(),
                IsActive = true,
                IsArchived = false,
                IsOTPVerified = false,
                RetryCount = ConstantOTP.RetryCountLimit,
                UpdatedDate = now,
                OTPCode = code,
                UpdatedBy = userId,
                UserId = userId,
                ExpiredTime = now.AddMinutes(ConstantOTP.ExpiredTime),
            };
            otp.UpdateNewOTP(code, deviceId, userId, ConstantOTP.RetryCountLimit, ConstantOTP.ExpiredTime);
            user.OTPVerification = otp;

            // Create refresh token
            user.RefreshToken = new RefreshToken(
                Guid.NewGuid().ToString(),
                userId,
                now,
                Guid.NewGuid().ToString(),
                true,
                DateTime.UtcNow.AddYears(1),
                userId
            );

            // Add user to database
            var result = _uot.User.Add(user, userId);
            ArgumentFalseException.ThrowIfFalse(result.Result, result.Message);
            await _uot.CommitAsync(token);
            var emailBody = EmailTemplates.EmailTemplates.GetOtpEmailBody(code);
            // Send OTP email
            try
            {
                await _emailService.SendEmailAsync(user.Email, "OTP Verification", emailBody);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return true;
        }

        public async Task<IEnumerable<ResponseOTP>> ListOTPs(CancellationToken token)
        {
            List<ResponseOTP> response = new List<ResponseOTP>();
            var querable = _uot.User.GetQueryable();
            var query = querable.Data;
            ArgumentNullException.ThrowIfNull(query, nameof(query));
            ArgumentFalseException.ThrowIfFalse(querable.Status, nameof(querable.Status));
            var result = await query.Where(x => x.IsActive && x.UserType == KDefinedRoles.AppUser)
                .Include(x => x.OTPVerification)
                .Select(x => new { x.OTPVerification, x.Email }).ToListAsync(token);
            result = result.Where(x => x is not null).ToList();
            foreach (var item in result)
            {
                response.Add(item!.OTPVerification.ToOTPResponse(item.Email));
            }

            return response;
        }

        public async Task<ResponseOTPWithDetail> GetOTPHistoryLogs(string userId, CancellationToken token)
        {

            var querable = _uot.User.GetQueryable();
            var query = querable.Data;
            ArgumentNullException.ThrowIfNull(query, nameof(query));
            ArgumentFalseException.ThrowIfFalse(querable.Status, nameof(querable.Status));
            var result = await query.Where(x => x.IsActive && x.Id == userId && x.UserType == KDefinedRoles.AppUser)
                .Include(x => x.OTPVerification)
                .ThenInclude(x => x.HistoryLogs.OrderByDescending(x => x.UpdatedDate))
                .Select(x => new { x.Email, x.OTPVerification }).SingleOrDefaultAsync();
            ArgumentThrowCustom.ThrowIfNull<RecordNotFoundException>(result, $"invalid id");

            return result!.OTPVerification!.ToOTPResponseWithDetail(result.Email);
        }

        public async Task<ResponseAuthorizedUser> VerifyOTP(RequestVerifyOTP request, string deviceId, CancellationToken token)
        {
            ResponseAuthorizedUser response = new ResponseAuthorizedUser();

            #region Getting user
            var userData = await _uot.User
                .GetSingleAsync(
                token,
                u => u.IsActive && u.Email.ToLower() == request.Email.ToLower(),
                $"{nameof(OTPVerification)}," +
                $"{nameof(UserRole)}," +
                $"{nameof(RefreshToken)}," +
                $"{nameof(UserRole)}.{nameof(Role)}," +
                $"{nameof(UserRole)}.{nameof(Role)}.{nameof(RoleAction)}," +
                $"{nameof(UserRole)}.{nameof(Role)}.{nameof(RoleAction)}.{nameof(Actions)}"
                );
            ArgumentFalseException.ThrowIfFalse(userData.Status, nameof(userData.Status));
            ArgumentThrowCustom.ThrowIfNull<RecordNotFoundException>(userData.Data, $"{request.Email} not found.");
            ArgumentThrowCustom.ThrowIfNull<InvalidDataException>(userData.Data.OTPVerification, "Invalid sign in type");
            #endregion



            var user = userData.Data;
            var roles = user.UserRole;
            var otp = user.OTPVerification;
            string userId = user.Id;


            if (DateTime.UtcNow > otp.ExpiredTime)
            {
                throw new InvalidDataException("Please regenerated OTP, OTP expired");
            }

            if (!otp!.IsRetryCountValid())
            {
                throw new InvalidDataException("Please regenerated OTP, retry limit exceeded");
            }
            if (otp.IsOTPVerified)
            {
                throw new InvalidDataException("Please regenerated OTP, already verified");
            }

            if (!otp!.IsOTPMatch(request.OTP, userId, deviceId))
            {
                otp.DecRetryCount(deviceId, userId);
                _uot.Otp.Update(otp, userId);
                _uot.Commit();
                throw new InvalidOperationException("Invalid OTP");
            }

            var sessionStartTime = DateTime.UtcNow;
            var isDeviceINotChanged = otp.IsDeviceIdMatch(deviceId, user.Id);
            if (!isDeviceINotChanged)
            {
                sessionStartTime = sessionStartTime.AddMinutes(20);
                otp.SetOTPGenerateTime(20, deviceId, userId);
            }






            var accessTokenExpiration = TimeSpan.FromMinutes(540);
            var refreshTokenExpiration = TimeSpan.FromDays(700);

            var tokens = _generateToken(new UserPayload()
            {
                UserId = user.Id,
                UserType = user.UserType,
                Email = user.Email,
                SessionEndDate = accessTokenExpiration.ToString(),
                SessionStartDate = sessionStartTime.ToString(),
                RoleIds = string.Join(KConstantToken.Separator, roles
                    .Select(x => x.ToResponse())
                    .SelectMany(x => x.Actions)
                    .Where(x => x.IsActive)
                    .Select(x => x.ActionName.ToLower()))
            });
            if (userData.Data.RefreshToken == null)
            {
                userData.Data.RefreshToken = new
                    RefreshToken(Guid.NewGuid().ToString(),
                    userId,
                    DateTime.UtcNow,
                    tokens.RefreshToken,
                    true,
                    DateTime.UtcNow,
                    userId



                    );
                _uot.RefereshToken.Add(userData.Data.RefreshToken, userId);
            }


            response.UserId = user.Id;
            response.RoleAndActions = roles.Select(x => x.ToResponse());
            response.Token = tokens.AccessToken;
            response.RefreshToken = user.RefreshToken.Token;
            response.UserType = user.UserType;
            response.Name = user.Name;
            response.Email = user.Email;

            otp.SetVerified(userId, deviceId);
            _uot.Otp.Update(otp, userId);
            _uot.Commit();

            /// Redis: store new tokens
            await _sessionManager.StoreTokenAsync($"{user.Id}:accessToken", tokens.AccessToken, accessTokenExpiration);
            await _sessionManager.StoreTokenAsync($"{user.Id}:refreshToken", tokens.RefreshToken, refreshTokenExpiration);

            return response;


        }

        public async Task<ResponseAuthorizedUser> ContinueAsGuest(RequestContinueAsGuest request, CancellationToken token)
        {
            ResponseAuthorizedUser response = new ResponseAuthorizedUser();

            // Generate unique guest user ID
            string userId = Guid.NewGuid().ToString();
            DateTime now = DateTime.UtcNow;

            // Create guest user with Visitor role
            // Guest users don't have email initially, so we'll use a placeholder
            string guestEmail = $"guest_{userId}@temp.local";
            User user = new User(userId, userId, now, "Guest", guestEmail, KDefinedRoles.Visitor);

            user.UserRole = new List<UserRole>()
            {
                new UserRole()
                {
                    CreatedBy = userId,
                    CreatedDate = now,
                    IsActive = true,
                    IsArchived = false,
                    Id = Guid.NewGuid().ToString(),
                    RoleId = KDefinedRoles.VisitorId,
                    UpdatedBy = userId,
                    UpdatedDate = now,
                    UserId = userId,
                }
            };

            // Create refresh token
            user.RefreshToken = new RefreshToken(
                Guid.NewGuid().ToString(),
                userId,
                now,
                Guid.NewGuid().ToString(),
                true,
                DateTime.UtcNow.AddYears(1),
                userId
            );

            // Add user to database
            var result = _uot.User.Add(user, userId);
            ArgumentFalseException.ThrowIfFalse(result.Result, result.Message);
            await _uot.CommitAsync(token);

            // Get user with roles and actions for token generation
            var userData = await _uot.User
                .GetSingleAsync(
                token,
                u => u.Id == userId,
                $"{nameof(UserRole)}," +
                $"{nameof(RefreshToken)}," +
                $"{nameof(UserRole)}.{nameof(Role)}," +
                $"{nameof(UserRole)}.{nameof(Role)}.{nameof(RoleAction)}," +
                $"{nameof(UserRole)}.{nameof(Role)}.{nameof(RoleAction)}.{nameof(Actions)}"
                );

            if (!userData.Status || userData.Data == null)
            {
                throw new UnknownException("Failed to retrieve guest user after creation.");
            }

            var createdUser = userData.Data;
            var roles = createdUser.UserRole;

            // Generate tokens
            var accessTokenExpiration = TimeSpan.FromMinutes(540);
            var refreshTokenExpiration = TimeSpan.FromDays(7);

            var tokens = _generateToken(new UserPayload()
            {
                UserId = createdUser.Id,
                UserType = createdUser.UserType,
                Email = createdUser.Email,
                SessionStartDate = DateTime.UtcNow.ToString(),
                SessionEndDate = accessTokenExpiration.ToString(),
                RoleIds = string.Join(KConstantToken.Separator, roles
                    .Select(x => x.ToResponse())
                    .SelectMany(x => x.Actions)
                    .Where(x => x.IsActive)
                    .Select(x => x.ActionName.ToLower()))
            });

            // Store tokens in Redis
            await _sessionManager.StoreTokenAsync($"{createdUser.Id}:accessToken", tokens.AccessToken, accessTokenExpiration);
            await _sessionManager.StoreTokenAsync($"{createdUser.Id}:refreshToken", tokens.RefreshToken, refreshTokenExpiration);

            response.UserId = createdUser.Id;
            response.RoleAndActions = roles.Select(x => x.ToResponse());
            response.Token = tokens.AccessToken;
            response.RefreshToken = createdUser.RefreshToken.Token;
            response.UserType = createdUser.UserType;
            response.Name = createdUser.Name;
            response.Email = createdUser.Email;
            response.IsPasswordChangedRequired = false;

            return response;
        }

    }
}