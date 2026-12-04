
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationSecuritySettingsEncryptionResponseType
    {
        /// <summary>
        ///
        /// </summary>
        KmsEnvelope,
        /// <summary>
        ///
        /// </summary>
        OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationSecuritySettingsEncryptionResponseTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationSecuritySettingsEncryptionResponseType value)
        {
            return value switch
            {
                GetAdminOrganisationSecuritySettingsEncryptionResponseType.KmsEnvelope => "kms_envelope",
                GetAdminOrganisationSecuritySettingsEncryptionResponseType.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464 => "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationSecuritySettingsEncryptionResponseType? ToEnum(string value)
        {
            return value switch
            {
                "kms_envelope" => GetAdminOrganisationSecuritySettingsEncryptionResponseType.KmsEnvelope,
                "openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464" => GetAdminOrganisationSecuritySettingsEncryptionResponseType.OpenapiJsonNullSentinelValue2bf936000fe44250987aE5ddb203e464,
                _ => null,
            };
        }
    }
}