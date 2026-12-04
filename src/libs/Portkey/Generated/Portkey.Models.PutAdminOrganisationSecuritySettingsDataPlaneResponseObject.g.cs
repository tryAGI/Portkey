
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationSecuritySettingsDataPlaneResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationDataPlaneSecuritySettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationSecuritySettingsDataPlaneResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationSecuritySettingsDataPlaneResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationSecuritySettingsDataPlaneResponseObject.OrganisationDataPlaneSecuritySettings => "organisation_data_plane_security_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationSecuritySettingsDataPlaneResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_data_plane_security_settings" => PutAdminOrganisationSecuritySettingsDataPlaneResponseObject.OrganisationDataPlaneSecuritySettings,
                _ => null,
            };
        }
    }
}