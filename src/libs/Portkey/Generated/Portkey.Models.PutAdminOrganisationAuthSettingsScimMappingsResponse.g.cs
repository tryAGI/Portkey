
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsScimMappingsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationAuthSettingsScimMappingsResponseObjectJsonConverter))]
        public global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group")]
        public string? ScimGroup { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationAuthSettingsScimMappingsResponseRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponseRole Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ScimGroupId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsScimMappingsResponse" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="workspaceId"></param>
        /// <param name="role"></param>
        /// <param name="scimGroupId"></param>
        /// <param name="object"></param>
        /// <param name="scimGroup"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsScimMappingsResponse(
            string id,
            string workspaceId,
            global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponseRole role,
            string scimGroupId,
            global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponseObject @object,
            string? scimGroup)
        {
            this.Object = @object;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.ScimGroup = scimGroup;
            this.Role = role;
            this.ScimGroupId = scimGroupId ?? throw new global::System.ArgumentNullException(nameof(scimGroupId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsScimMappingsResponse" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsScimMappingsResponse()
        {
        }

    }
}