
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationEnforcementsLogExportsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationLogExportEnforcements,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationEnforcementsLogExportsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationEnforcementsLogExportsResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationEnforcementsLogExportsResponseObject.OrganisationLogExportEnforcements => "organisation_log_export_enforcements",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationEnforcementsLogExportsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_log_export_enforcements" => PutAdminOrganisationEnforcementsLogExportsResponseObject.OrganisationLogExportEnforcements,
                _ => null,
            };
        }
    }
}