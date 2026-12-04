
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationSecuritySettingsEncryptionResponseProvider
    {
        /// <summary>
        ///
        /// </summary>
        Aws,
        /// <summary>
        ///
        /// </summary>
        OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationSecuritySettingsEncryptionResponseProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationSecuritySettingsEncryptionResponseProvider value)
        {
            return value switch
            {
                GetAdminOrganisationSecuritySettingsEncryptionResponseProvider.Aws => "aws",
                GetAdminOrganisationSecuritySettingsEncryptionResponseProvider.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464 => "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationSecuritySettingsEncryptionResponseProvider? ToEnum(string value)
        {
            return value switch
            {
                "aws" => GetAdminOrganisationSecuritySettingsEncryptionResponseProvider.Aws,
                "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464" => GetAdminOrganisationSecuritySettingsEncryptionResponseProvider.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
                _ => null,
            };
        }
    }
}