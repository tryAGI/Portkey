
#nullable enable

namespace Portkey
{
    /// <summary>
    /// Delegate permission groups to workspaces. Send only the groups you want to change.
    /// </summary>
    public sealed partial class PutAdminOrganisationSecuritySettingsPermissionsRequestWorkspaceOverrides
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_keys")]
        public bool? ApiKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("virtual_keys")]
        public bool? VirtualKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logs")]
        public bool? Logs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analytics")]
        public bool? Analytics { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("users")]
        public bool? Users { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspaces")]
        public bool? Workspaces { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configs")]
        public bool? Configs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guardrails")]
        public bool? Guardrails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_visibility")]
        public bool? DataVisibility { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompts")]
        public bool? Prompts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_integrations")]
        public bool? WorkspaceIntegrations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_mcp_integrations")]
        public bool? WorkspaceMcpIntegrations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_servers")]
        public bool? McpServers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsPermissionsRequestWorkspaceOverrides" /> class.
        /// </summary>
        /// <param name="apiKeys"></param>
        /// <param name="virtualKeys"></param>
        /// <param name="logs"></param>
        /// <param name="analytics"></param>
        /// <param name="users"></param>
        /// <param name="workspaces"></param>
        /// <param name="configs"></param>
        /// <param name="guardrails"></param>
        /// <param name="dataVisibility"></param>
        /// <param name="prompts"></param>
        /// <param name="workspaceIntegrations"></param>
        /// <param name="workspaceMcpIntegrations"></param>
        /// <param name="mcpServers"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationSecuritySettingsPermissionsRequestWorkspaceOverrides(
            bool? apiKeys,
            bool? virtualKeys,
            bool? logs,
            bool? analytics,
            bool? users,
            bool? workspaces,
            bool? configs,
            bool? guardrails,
            bool? dataVisibility,
            bool? prompts,
            bool? workspaceIntegrations,
            bool? workspaceMcpIntegrations,
            bool? mcpServers)
        {
            this.ApiKeys = apiKeys;
            this.VirtualKeys = virtualKeys;
            this.Logs = logs;
            this.Analytics = analytics;
            this.Users = users;
            this.Workspaces = workspaces;
            this.Configs = configs;
            this.Guardrails = guardrails;
            this.DataVisibility = dataVisibility;
            this.Prompts = prompts;
            this.WorkspaceIntegrations = workspaceIntegrations;
            this.WorkspaceMcpIntegrations = workspaceMcpIntegrations;
            this.McpServers = mcpServers;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsPermissionsRequestWorkspaceOverrides" /> class.
        /// </summary>
        public PutAdminOrganisationSecuritySettingsPermissionsRequestWorkspaceOverrides()
        {
        }

    }
}