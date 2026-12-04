
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationAuthSettingsScimResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationScimSettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationAuthSettingsScimResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationAuthSettingsScimResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationAuthSettingsScimResponseObject.OrganisationScimSettings => "organisation_scim_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationAuthSettingsScimResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_scim_settings" => PutAdminOrganisationAuthSettingsScimResponseObject.OrganisationScimSettings,
                _ => null,
            };
        }
    }
}