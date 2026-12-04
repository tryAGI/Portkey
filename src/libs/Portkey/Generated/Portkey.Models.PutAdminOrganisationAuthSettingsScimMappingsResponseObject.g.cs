
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationAuthSettingsScimMappingsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationScimMapping,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationAuthSettingsScimMappingsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationAuthSettingsScimMappingsResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationAuthSettingsScimMappingsResponseObject.OrganisationScimMapping => "organisation_scim_mapping",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationAuthSettingsScimMappingsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_scim_mapping" => PutAdminOrganisationAuthSettingsScimMappingsResponseObject.OrganisationScimMapping,
                _ => null,
            };
        }
    }
}