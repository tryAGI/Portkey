
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAdminOrganisationAuthSettingsScimMappingsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.CreateAdminOrganisationAuthSettingsScimMappingsResponseObjectJsonConverter))]
        public global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponseObject Object { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.CreateAdminOrganisationAuthSettingsScimMappingsResponseRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponseRole Role { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsScimMappingsResponse" /> class.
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
        public CreateAdminOrganisationAuthSettingsScimMappingsResponse(
            string id,
            string workspaceId,
            global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponseRole role,
            string scimGroupId,
            global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponseObject @object,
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
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsScimMappingsResponse" /> class.
        /// </summary>
        public CreateAdminOrganisationAuthSettingsScimMappingsResponse()
        {
        }

    }
}