
#nullable enable

namespace Portkey
{
    /// <summary>
    /// Any subset of the permission flags below, plus optionally `workspace_overrides`. Send `true` or `false` for each flag you want to change.
    /// </summary>
    public sealed partial class PutAdminOrganisationSecuritySettingsPermissionsRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewApiKeys")]
        public bool? MembersViewApiKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWriteApiKeys")]
        public bool? MembersWriteApiKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewApiKeys")]
        public bool? ManagersViewApiKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteApiKeys")]
        public bool? ManagersWriteApiKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewVirtualKeys")]
        public bool? MembersViewVirtualKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWriteVirtualKeys")]
        public bool? MembersWriteVirtualKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewVirtualKeys")]
        public bool? ManagersViewVirtualKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteVirtualKeys")]
        public bool? ManagersWriteVirtualKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewLogs")]
        public bool? MembersViewLogs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewLogs")]
        public bool? ManagersViewLogs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organisationAdminsViewLogs")]
        public bool? OrganisationAdminsViewLogs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewLogMetadata")]
        public bool? MembersViewLogMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewLogMetadata")]
        public bool? ManagersViewLogMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organisationAdminsViewLogMetadata")]
        public bool? OrganisationAdminsViewLogMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewAnalytics")]
        public bool? MembersViewAnalytics { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewAnalytics")]
        public bool? ManagersViewAnalytics { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteWsUsers")]
        public bool? ManagersWriteWsUsers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersUpdateWs")]
        public bool? ManagersUpdateWs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewConfigs")]
        public bool? MembersViewConfigs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWriteConfigs")]
        public bool? MembersWriteConfigs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewConfigs")]
        public bool? ManagersViewConfigs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteConfigs")]
        public bool? ManagersWriteConfigs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewGuardrails")]
        public bool? MembersViewGuardrails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWriteGuardrails")]
        public bool? MembersWriteGuardrails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewGuardrails")]
        public bool? ManagersViewGuardrails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteGuardrails")]
        public bool? ManagersWriteGuardrails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewAllData")]
        public bool? MembersViewAllData { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewAllData")]
        public bool? ManagersViewAllData { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewPrompts")]
        public bool? MembersViewPrompts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWritePrompts")]
        public bool? MembersWritePrompts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewPrompts")]
        public bool? ManagersViewPrompts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWritePrompts")]
        public bool? ManagersWritePrompts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteWsIntegrations")]
        public bool? ManagersWriteWsIntegrations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteWsMcpIntegrations")]
        public bool? ManagersWriteWsMcpIntegrations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteMcpServers")]
        public bool? ManagersWriteMcpServers { get; set; }

        /// <summary>
        /// Delegate permission groups to workspaces. Send only the groups you want to change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_overrides")]
        public global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsRequestWorkspaceOverrides? WorkspaceOverrides { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsPermissionsRequest" /> class.
        /// </summary>
        /// <param name="membersViewApiKeys"></param>
        /// <param name="membersWriteApiKeys"></param>
        /// <param name="managersViewApiKeys"></param>
        /// <param name="managersWriteApiKeys"></param>
        /// <param name="membersViewVirtualKeys"></param>
        /// <param name="membersWriteVirtualKeys"></param>
        /// <param name="managersViewVirtualKeys"></param>
        /// <param name="managersWriteVirtualKeys"></param>
        /// <param name="membersViewLogs"></param>
        /// <param name="managersViewLogs"></param>
        /// <param name="organisationAdminsViewLogs"></param>
        /// <param name="membersViewLogMetadata"></param>
        /// <param name="managersViewLogMetadata"></param>
        /// <param name="organisationAdminsViewLogMetadata"></param>
        /// <param name="membersViewAnalytics"></param>
        /// <param name="managersViewAnalytics"></param>
        /// <param name="managersWriteWsUsers"></param>
        /// <param name="managersUpdateWs"></param>
        /// <param name="membersViewConfigs"></param>
        /// <param name="membersWriteConfigs"></param>
        /// <param name="managersViewConfigs"></param>
        /// <param name="managersWriteConfigs"></param>
        /// <param name="membersViewGuardrails"></param>
        /// <param name="membersWriteGuardrails"></param>
        /// <param name="managersViewGuardrails"></param>
        /// <param name="managersWriteGuardrails"></param>
        /// <param name="membersViewAllData"></param>
        /// <param name="managersViewAllData"></param>
        /// <param name="membersViewPrompts"></param>
        /// <param name="membersWritePrompts"></param>
        /// <param name="managersViewPrompts"></param>
        /// <param name="managersWritePrompts"></param>
        /// <param name="managersWriteWsIntegrations"></param>
        /// <param name="managersWriteWsMcpIntegrations"></param>
        /// <param name="managersWriteMcpServers"></param>
        /// <param name="workspaceOverrides">
        /// Delegate permission groups to workspaces. Send only the groups you want to change.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationSecuritySettingsPermissionsRequest(
            bool? membersViewApiKeys,
            bool? membersWriteApiKeys,
            bool? managersViewApiKeys,
            bool? managersWriteApiKeys,
            bool? membersViewVirtualKeys,
            bool? membersWriteVirtualKeys,
            bool? managersViewVirtualKeys,
            bool? managersWriteVirtualKeys,
            bool? membersViewLogs,
            bool? managersViewLogs,
            bool? organisationAdminsViewLogs,
            bool? membersViewLogMetadata,
            bool? managersViewLogMetadata,
            bool? organisationAdminsViewLogMetadata,
            bool? membersViewAnalytics,
            bool? managersViewAnalytics,
            bool? managersWriteWsUsers,
            bool? managersUpdateWs,
            bool? membersViewConfigs,
            bool? membersWriteConfigs,
            bool? managersViewConfigs,
            bool? managersWriteConfigs,
            bool? membersViewGuardrails,
            bool? membersWriteGuardrails,
            bool? managersViewGuardrails,
            bool? managersWriteGuardrails,
            bool? membersViewAllData,
            bool? managersViewAllData,
            bool? membersViewPrompts,
            bool? membersWritePrompts,
            bool? managersViewPrompts,
            bool? managersWritePrompts,
            bool? managersWriteWsIntegrations,
            bool? managersWriteWsMcpIntegrations,
            bool? managersWriteMcpServers,
            global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsRequestWorkspaceOverrides? workspaceOverrides)
        {
            this.MembersViewApiKeys = membersViewApiKeys;
            this.MembersWriteApiKeys = membersWriteApiKeys;
            this.ManagersViewApiKeys = managersViewApiKeys;
            this.ManagersWriteApiKeys = managersWriteApiKeys;
            this.MembersViewVirtualKeys = membersViewVirtualKeys;
            this.MembersWriteVirtualKeys = membersWriteVirtualKeys;
            this.ManagersViewVirtualKeys = managersViewVirtualKeys;
            this.ManagersWriteVirtualKeys = managersWriteVirtualKeys;
            this.MembersViewLogs = membersViewLogs;
            this.ManagersViewLogs = managersViewLogs;
            this.OrganisationAdminsViewLogs = organisationAdminsViewLogs;
            this.MembersViewLogMetadata = membersViewLogMetadata;
            this.ManagersViewLogMetadata = managersViewLogMetadata;
            this.OrganisationAdminsViewLogMetadata = organisationAdminsViewLogMetadata;
            this.MembersViewAnalytics = membersViewAnalytics;
            this.ManagersViewAnalytics = managersViewAnalytics;
            this.ManagersWriteWsUsers = managersWriteWsUsers;
            this.ManagersUpdateWs = managersUpdateWs;
            this.MembersViewConfigs = membersViewConfigs;
            this.MembersWriteConfigs = membersWriteConfigs;
            this.ManagersViewConfigs = managersViewConfigs;
            this.ManagersWriteConfigs = managersWriteConfigs;
            this.MembersViewGuardrails = membersViewGuardrails;
            this.MembersWriteGuardrails = membersWriteGuardrails;
            this.ManagersViewGuardrails = managersViewGuardrails;
            this.ManagersWriteGuardrails = managersWriteGuardrails;
            this.MembersViewAllData = membersViewAllData;
            this.ManagersViewAllData = managersViewAllData;
            this.MembersViewPrompts = membersViewPrompts;
            this.MembersWritePrompts = membersWritePrompts;
            this.ManagersViewPrompts = managersViewPrompts;
            this.ManagersWritePrompts = managersWritePrompts;
            this.ManagersWriteWsIntegrations = managersWriteWsIntegrations;
            this.ManagersWriteWsMcpIntegrations = managersWriteWsMcpIntegrations;
            this.ManagersWriteMcpServers = managersWriteMcpServers;
            this.WorkspaceOverrides = workspaceOverrides;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsPermissionsRequest" /> class.
        /// </summary>
        public PutAdminOrganisationSecuritySettingsPermissionsRequest()
        {
        }

    }
}