
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationSecuritySettingsDataPlaneResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationDataPlaneSecuritySettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationSecuritySettingsDataPlaneResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationSecuritySettingsDataPlaneResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationSecuritySettingsDataPlaneResponseObject.OrganisationDataPlaneSecuritySettings => "organisation_data_plane_security_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationSecuritySettingsDataPlaneResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_data_plane_security_settings" => GetAdminOrganisationSecuritySettingsDataPlaneResponseObject.OrganisationDataPlaneSecuritySettings,
                _ => null,
            };
        }
    }
}