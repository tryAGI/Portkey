
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationEnforcementsMetadataSchemaResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationMetadataSchemaEnforcements,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationEnforcementsMetadataSchemaResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationEnforcementsMetadataSchemaResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationEnforcementsMetadataSchemaResponseObject.OrganisationMetadataSchemaEnforcements => "organisation_metadata_schema_enforcements",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationEnforcementsMetadataSchemaResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_metadata_schema_enforcements" => PutAdminOrganisationEnforcementsMetadataSchemaResponseObject.OrganisationMetadataSchemaEnforcements,
                _ => null,
            };
        }
    }
}