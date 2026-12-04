
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAdminOrganisationAuthSettingsScimMappingsRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.CreateAdminOrganisationAuthSettingsScimMappingsRequestRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsRequestRole Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_id")]
        public global::System.Guid? ScimGroupId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_name")]
        public string? ScimGroupName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsScimMappingsRequest" /> class.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="role"></param>
        /// <param name="scimGroupId"></param>
        /// <param name="scimGroupName"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAdminOrganisationAuthSettingsScimMappingsRequest(
            string workspaceId,
            global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsRequestRole role,
            global::System.Guid? scimGroupId,
            string? scimGroupName)
        {
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.Role = role;
            this.ScimGroupId = scimGroupId;
            this.ScimGroupName = scimGroupName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsScimMappingsRequest" /> class.
        /// </summary>
        public CreateAdminOrganisationAuthSettingsScimMappingsRequest()
        {
        }

    }
}