
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsScimResponseScimSettings
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_prefix")]
        public string? WorkspacePrefix { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_separator")]
        public string? RoleSeparator { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group_based_user_provisioning")]
        public bool? GroupBasedUserProvisioning { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_scim_get_audit_logs")]
        public bool? SkipScimGetAuditLogs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsScimResponseScimSettings" /> class.
        /// </summary>
        /// <param name="workspacePrefix"></param>
        /// <param name="roleSeparator"></param>
        /// <param name="groupBasedUserProvisioning"></param>
        /// <param name="skipScimGetAuditLogs"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsScimResponseScimSettings(
            string? workspacePrefix,
            string? roleSeparator,
            bool? groupBasedUserProvisioning,
            bool? skipScimGetAuditLogs)
        {
            this.WorkspacePrefix = workspacePrefix;
            this.RoleSeparator = roleSeparator;
            this.GroupBasedUserProvisioning = groupBasedUserProvisioning;
            this.SkipScimGetAuditLogs = skipScimGetAuditLogs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsScimResponseScimSettings" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsScimResponseScimSettings()
        {
        }

    }
}