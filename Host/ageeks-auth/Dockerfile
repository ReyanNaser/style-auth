#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 7087
EXPOSE 7088
EXPOSE 7089


FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Host/ageeks-auth/auth.csproj", "Host/ageeks-auth/"]
COPY ["Infrastructure/AuthInfra/BS/BS.csproj", "Infrastructure/AuthInfra/BS/"]
COPY ["Utility/EmailSender/EmailSender.csproj", "Utility/EmailSender/"]
COPY ["Utility/EndpointExposerGRPC/EndpointGRPC.csproj", "Utility/EndpointExposerGRPC/"]
COPY ["Utility/Helpers/Helpers.csproj", "Utility/Helpers/"]
COPY ["Utility/NATSNotificationSystem/NATSNotificationSystem.csproj", "Utility/NATSNotificationSystem/"]
COPY ["Utility/SessionManager/SessionManager.csproj", "Utility/SessionManager/"]
COPY ["Utility/UserActivity/UserActivity.csproj", "Utility/UserActivity/"]
COPY ["Infrastructure/AuthInfra/DA/DA.csproj", "Infrastructure/AuthInfra/DA/"]
COPY ["Infrastructure/AuthInfra/DM/DM.csproj", "Infrastructure/AuthInfra/DM/"]
COPY ["Utility/GenericRepository/GenericRepository.csproj", "Utility/GenericRepository/"]
COPY ["Utility/CustomHTTP/CustomHTTP.csproj", "Utility/CustomHTTP/"]
COPY ["Utility/Logger/Logger.csproj", "Utility/Logger/"]
RUN dotnet restore "./Host/ageeks-auth/./auth.csproj"
COPY . .
WORKDIR "/src/Host/ageeks-auth"
RUN dotnet build "./auth.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./auth.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "auth.dll"]