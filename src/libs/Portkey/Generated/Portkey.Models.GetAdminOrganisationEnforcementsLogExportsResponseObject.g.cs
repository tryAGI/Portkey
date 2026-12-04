
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationEnforcementsLogExportsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationLogExportEnforcements,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationEnforcementsLogExportsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationEnforcementsLogExportsResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationEnforcementsLogExportsResponseObject.OrganisationLogExportEnforcements => "organisation_log_export_enforcements",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationEnforcementsLogExportsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_log_export_enforcements" => GetAdminOrganisationEnforcementsLogExportsResponseObject.OrganisationLogExportEnforcements,
                _ => null,
            };
        }
    }
}