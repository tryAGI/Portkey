
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationAuthSettingsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationAuthSettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationAuthSettingsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationAuthSettingsResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationAuthSettingsResponseObject.OrganisationAuthSettings => "organisation_auth_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationAuthSettingsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_auth_settings" => PutAdminOrganisationAuthSettingsResponseObject.OrganisationAuthSettings,
                _ => null,
            };
        }
    }
}