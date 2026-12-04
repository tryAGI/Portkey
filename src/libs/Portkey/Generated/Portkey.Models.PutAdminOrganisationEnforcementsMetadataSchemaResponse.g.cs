
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationEnforcementsMetadataSchemaResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationEnforcementsMetadataSchemaResponseObjectJsonConverter))]
        public global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaResponseObject Object { get; set; }

        /// <summary>
        /// 0 or 1, never a JSON boolean — these settings are persisted as integers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_key_metadata")]
        public int? UserKeyMetadata { get; set; }

        /// <summary>
        /// 0 or 1, never a JSON boolean — these settings are persisted as integers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_key_metadata_override")]
        public int? UserKeyMetadataOverride { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsMetadataSchemaResponse" /> class.
        /// </summary>
        /// <param name="object"></param>
        /// <param name="userKeyMetadata">
        /// 0 or 1, never a JSON boolean — these settings are persisted as integers.
        /// </param>
        /// <param name="userKeyMetadataOverride">
        /// 0 or 1, never a JSON boolean — these settings are persisted as integers.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationEnforcementsMetadataSchemaResponse(
            global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaResponseObject @object,
            int? userKeyMetadata,
            int? userKeyMetadataOverride)
        {
            this.Object = @object;
            this.UserKeyMetadata = userKeyMetadata;
            this.UserKeyMetadataOverride = userKeyMetadataOverride;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsMetadataSchemaResponse" /> class.
        /// </summary>
        public PutAdminOrganisationEnforcementsMetadataSchemaResponse()
        {
        }

    }
}