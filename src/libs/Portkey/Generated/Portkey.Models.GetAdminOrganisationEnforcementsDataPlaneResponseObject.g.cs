
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationEnforcementsDataPlaneResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationDataPlaneEnforcements,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationEnforcementsDataPlaneResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationEnforcementsDataPlaneResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationEnforcementsDataPlaneResponseObject.OrganisationDataPlaneEnforcements => "organisation_data_plane_enforcements",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationEnforcementsDataPlaneResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_data_plane_enforcements" => GetAdminOrganisationEnforcementsDataPlaneResponseObject.OrganisationDataPlaneEnforcements,
                _ => null,
            };
        }
    }
}