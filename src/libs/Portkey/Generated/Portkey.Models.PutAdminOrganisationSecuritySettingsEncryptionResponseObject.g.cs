
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationSecuritySettingsEncryptionResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationEncryptionSettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationSecuritySettingsEncryptionResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationSecuritySettingsEncryptionResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationSecuritySettingsEncryptionResponseObject.OrganisationEncryptionSettings => "organisation_encryption_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationSecuritySettingsEncryptionResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_encryption_settings" => PutAdminOrganisationSecuritySettingsEncryptionResponseObject.OrganisationEncryptionSettings,
                _ => null,
            };
        }
    }
}