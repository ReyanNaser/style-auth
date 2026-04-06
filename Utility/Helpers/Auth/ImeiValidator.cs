namespace Helpers.Auth
{
    /// <summary>
    /// Validates IMEI numbers against a whitelist of authorized devices.
    /// </summary>
    public static class ImeiValidator
    {
        /// <summary>
        /// Whitelist of valid IMEI numbers.
        /// Each entry can contain multiple IMEIs separated by semicolon.
        /// </summary>
        private static readonly HashSet<string> ValidImeiNumbers = new(StringComparer.OrdinalIgnoreCase)
        {
            "356786520150075", "356786520170030",
            "356786520156658", "356786520166715",
            "356786520157151", "356786520167218",
            "356786520158522", "356786520168588",
            "356786520159785", "356786520169842",
            "356786520155155", "356786520165212",
            "356786520163456", "356786520173513",
            "356786520163845", "356786520173901",
            "356786520163761", "356786520173828",
            "356786520158126", "356786520168182"
        };

        /// <summary>
        /// The header name for IMEI in HTTP requests.
        /// </summary>
        public const string ImeiHeaderName = "X-IMEI";

        /// <summary>
        /// Validates if the provided IMEI is in the whitelist.
        /// </summary>
        /// <param name="imei">The IMEI number to validate.</param>
        /// <returns>True if valid, false otherwise.</returns>
        public static bool IsValidImei(string? imei)
        {
            if (string.IsNullOrWhiteSpace(imei))
                return false;

            return ValidImeiNumbers.Contains(imei.Trim());
        }

        /// <summary>
        /// Validates the IMEI and throws UnauthorizedAccessException if invalid.
        /// </summary>
        /// <param name="imei">The IMEI number to validate.</param>
        /// <exception cref="UnauthorizedAccessException">Thrown when IMEI is missing or invalid.</exception>
        public static void ValidateOrThrow(string? imei)
        {
            if (string.IsNullOrWhiteSpace(imei))
            {
                throw new UnauthorizedAccessException("Device IMEI is required.");
            }

            if (!IsValidImei(imei))
            {
                throw new UnauthorizedAccessException("Device is not authorized.");
            }
        }

        /// <summary>
        /// Checks if IMEI validation should be enforced for the given client.
        /// Only Guard app requires IMEI validation.
        /// </summary>
        /// <param name="clientId">The client ID.</param>
        /// <returns>True if IMEI validation is required for this client.</returns>
        public static bool IsImeiRequiredForClient(string? clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                return false;

            // Only Guard app requires IMEI validation
            return string.Equals(clientId, "guard_app", StringComparison.OrdinalIgnoreCase);
        }
    }
}
