
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationEnforcementsMetadataSchemaResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationMetadataSchemaEnforcements,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationEnforcementsMetadataSchemaResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationEnforcementsMetadataSchemaResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationEnforcementsMetadataSchemaResponseObject.OrganisationMetadataSchemaEnforcements => "organisation_metadata_schema_enforcements",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationEnforcementsMetadataSchemaResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_metadata_schema_enforcements" => GetAdminOrganisationEnforcementsMetadataSchemaResponseObject.OrganisationMetadataSchemaEnforcements,
                _ => null,
            };
        }
    }
}