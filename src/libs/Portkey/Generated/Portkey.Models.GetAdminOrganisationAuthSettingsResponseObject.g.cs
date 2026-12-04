
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationAuthSettingsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationAuthSettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationAuthSettingsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationAuthSettingsResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationAuthSettingsResponseObject.OrganisationAuthSettings => "organisation_auth_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationAuthSettingsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_auth_settings" => GetAdminOrganisationAuthSettingsResponseObject.OrganisationAuthSettings,
                _ => null,
            };
        }
    }
}