
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationAuthSettingsScimMappingsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationScimMappingList,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationAuthSettingsScimMappingsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationAuthSettingsScimMappingsResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationAuthSettingsScimMappingsResponseObject.OrganisationScimMappingList => "organisation_scim_mapping_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationAuthSettingsScimMappingsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_scim_mapping_list" => GetAdminOrganisationAuthSettingsScimMappingsResponseObject.OrganisationScimMappingList,
                _ => null,
            };
        }
    }
}