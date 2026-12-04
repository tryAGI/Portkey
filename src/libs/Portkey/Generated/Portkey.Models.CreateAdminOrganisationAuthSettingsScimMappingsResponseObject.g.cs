
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAdminOrganisationAuthSettingsScimMappingsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationScimMapping,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateAdminOrganisationAuthSettingsScimMappingsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAdminOrganisationAuthSettingsScimMappingsResponseObject value)
        {
            return value switch
            {
                CreateAdminOrganisationAuthSettingsScimMappingsResponseObject.OrganisationScimMapping => "organisation_scim_mapping",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAdminOrganisationAuthSettingsScimMappingsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_scim_mapping" => CreateAdminOrganisationAuthSettingsScimMappingsResponseObject.OrganisationScimMapping,
                _ => null,
            };
        }
    }
}