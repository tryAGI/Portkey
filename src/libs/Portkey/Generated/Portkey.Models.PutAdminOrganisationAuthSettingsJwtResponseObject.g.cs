
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationAuthSettingsJwtResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationJwtSettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationAuthSettingsJwtResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationAuthSettingsJwtResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationAuthSettingsJwtResponseObject.OrganisationJwtSettings => "organisation_jwt_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationAuthSettingsJwtResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_jwt_settings" => PutAdminOrganisationAuthSettingsJwtResponseObject.OrganisationJwtSettings,
                _ => null,
            };
        }
    }
}