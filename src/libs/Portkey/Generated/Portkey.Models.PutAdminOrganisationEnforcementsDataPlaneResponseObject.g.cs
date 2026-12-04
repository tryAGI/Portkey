
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationEnforcementsDataPlaneResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationDataPlaneEnforcements,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationEnforcementsDataPlaneResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationEnforcementsDataPlaneResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationEnforcementsDataPlaneResponseObject.OrganisationDataPlaneEnforcements => "organisation_data_plane_enforcements",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationEnforcementsDataPlaneResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_data_plane_enforcements" => PutAdminOrganisationEnforcementsDataPlaneResponseObject.OrganisationDataPlaneEnforcements,
                _ => null,
            };
        }
    }
}