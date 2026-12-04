
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationEnforcementsMetadataSchemaRequest
    {
        /// <summary>
        /// Enforce the user API key metadata schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_key_metadata")]
        public int? UserKeyMetadata { get; set; }

        /// <summary>
        /// Allow workspaces to override the metadata schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_key_metadata_override")]
        public int? UserKeyMetadataOverride { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsMetadataSchemaRequest" /> class.
        /// </summary>
        /// <param name="userKeyMetadata">
        /// Enforce the user API key metadata schema.
        /// </param>
        /// <param name="userKeyMetadataOverride">
        /// Allow workspaces to override the metadata schema.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationEnforcementsMetadataSchemaRequest(
            int? userKeyMetadata,
            int? userKeyMetadataOverride)
        {
            this.UserKeyMetadata = userKeyMetadata;
            this.UserKeyMetadataOverride = userKeyMetadataOverride;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsMetadataSchemaRequest" /> class.
        /// </summary>
        public PutAdminOrganisationEnforcementsMetadataSchemaRequest()
        {
        }

    }
}