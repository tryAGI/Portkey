
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationAuthSettingsScimResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationScimSettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationAuthSettingsScimResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationAuthSettingsScimResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationAuthSettingsScimResponseObject.OrganisationScimSettings => "organisation_scim_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationAuthSettingsScimResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_scim_settings" => GetAdminOrganisationAuthSettingsScimResponseObject.OrganisationScimSettings,
                _ => null,
            };
        }
    }
}