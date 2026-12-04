
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationSecuritySettingsPermissionsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationSecuritySettingsPermissionsResponseObjectJsonConverter))]
        public global::Portkey.GetAdminOrganisationSecuritySettingsPermissionsResponseObject Object { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewApiKeys")]
        public bool? MembersViewApiKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWriteApiKeys")]
        public bool? MembersWriteApiKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewApiKeys")]
        public bool? ManagersViewApiKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteApiKeys")]
        public bool? ManagersWriteApiKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewVirtualKeys")]
        public bool? MembersViewVirtualKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWriteVirtualKeys")]
        public bool? MembersWriteVirtualKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewVirtualKeys")]
        public bool? ManagersViewVirtualKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteVirtualKeys")]
        public bool? ManagersWriteVirtualKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewLogs")]
        public bool? MembersViewLogs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewLogs")]
        public bool? ManagersViewLogs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organisationAdminsViewLogs")]
        public bool? OrganisationAdminsViewLogs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewLogMetadata")]
        public bool? MembersViewLogMetadata { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewLogMetadata")]
        public bool? ManagersViewLogMetadata { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organisationAdminsViewLogMetadata")]
        public bool? OrganisationAdminsViewLogMetadata { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewAnalytics")]
        public bool? MembersViewAnalytics { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewAnalytics")]
        public bool? ManagersViewAnalytics { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteWsUsers")]
        public bool? ManagersWriteWsUsers { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersUpdateWs")]
        public bool? ManagersUpdateWs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewConfigs")]
        public bool? MembersViewConfigs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWriteConfigs")]
        public bool? MembersWriteConfigs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewConfigs")]
        public bool? ManagersViewConfigs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteConfigs")]
        public bool? ManagersWriteConfigs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewGuardrails")]
        public bool? MembersViewGuardrails { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWriteGuardrails")]
        public bool? MembersWriteGuardrails { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewGuardrails")]
        public bool? ManagersViewGuardrails { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteGuardrails")]
        public bool? ManagersWriteGuardrails { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewAllData")]
        public bool? MembersViewAllData { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewAllData")]
        public bool? ManagersViewAllData { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersViewPrompts")]
        public bool? MembersViewPrompts { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("membersWritePrompts")]
        public bool? MembersWritePrompts { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersViewPrompts")]
        public bool? ManagersViewPrompts { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWritePrompts")]
        public bool? ManagersWritePrompts { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteWsIntegrations")]
        public bool? ManagersWriteWsIntegrations { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteWsMcpIntegrations")]
        public bool? ManagersWriteWsMcpIntegrations { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managersWriteMcpServers")]
        public bool? ManagersWriteMcpServers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_overrides")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.GetAdminOrganisationSecuritySettingsPermissionsResponseWorkspaceOverrides WorkspaceOverrides { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationSecuritySettingsPermissionsResponse" /> class.
        /// </summary>
        /// <param name="workspaceOverrides"></param>
        /// <param name="object"></param>
        /// <param name="membersViewApiKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersWriteApiKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersViewApiKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersWriteApiKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersViewVirtualKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersWriteVirtualKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersViewVirtualKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersWriteVirtualKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersViewLogs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersViewLogs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="organisationAdminsViewLogs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersViewLogMetadata">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersViewLogMetadata">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="organisationAdminsViewLogMetadata">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersViewAnalytics">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersViewAnalytics">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersWriteWsUsers">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersUpdateWs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersViewConfigs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersWriteConfigs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersViewConfigs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersWriteConfigs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersViewGuardrails">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersWriteGuardrails">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersViewGuardrails">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersWriteGuardrails">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersViewAllData">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersViewAllData">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersViewPrompts">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="membersWritePrompts">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersViewPrompts">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersWritePrompts">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersWriteWsIntegrations">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersWriteWsMcpIntegrations">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="managersWriteMcpServers">
        /// Null when the setting has never been written for this organisation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationSecuritySettingsPermissionsResponse(
            global::Portkey.GetAdminOrganisationSecuritySettingsPermissionsResponseWorkspaceOverrides workspaceOverrides,
            global::Portkey.GetAdminOrganisationSecuritySettingsPermissionsResponseObject @object,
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
            bool? managersWriteMcpServers)
        {
            this.Object = @object;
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
            this.WorkspaceOverrides = workspaceOverrides ?? throw new global::System.ArgumentNullException(nameof(workspaceOverrides));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationSecuritySettingsPermissionsResponse" /> class.
        /// </summary>
        public GetAdminOrganisationSecuritySettingsPermissionsResponse()
        {
        }

    }
}