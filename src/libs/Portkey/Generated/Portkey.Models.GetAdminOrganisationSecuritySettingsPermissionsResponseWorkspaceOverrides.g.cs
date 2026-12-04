
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationSecuritySettingsPermissionsResponseWorkspaceOverrides
    {
        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_keys")]
        public bool? ApiKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("virtual_keys")]
        public bool? VirtualKeys { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logs")]
        public bool? Logs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analytics")]
        public bool? Analytics { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("users")]
        public bool? Users { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspaces")]
        public bool? Workspaces { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configs")]
        public bool? Configs { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guardrails")]
        public bool? Guardrails { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_visibility")]
        public bool? DataVisibility { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompts")]
        public bool? Prompts { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_integrations")]
        public bool? WorkspaceIntegrations { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_mcp_integrations")]
        public bool? WorkspaceMcpIntegrations { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mcp_servers")]
        public bool? McpServers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationSecuritySettingsPermissionsResponseWorkspaceOverrides" /> class.
        /// </summary>
        /// <param name="apiKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="virtualKeys">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="logs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="analytics">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="users">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="workspaces">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="configs">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="guardrails">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="dataVisibility">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="prompts">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="workspaceIntegrations">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="workspaceMcpIntegrations">
        /// Null when the setting has never been written for this organisation.
        /// </param>
        /// <param name="mcpServers">
        /// Null when the setting has never been written for this organisation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationSecuritySettingsPermissionsResponseWorkspaceOverrides(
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
        /// Initializes a new instance of the <see cref="GetAdminOrganisationSecuritySettingsPermissionsResponseWorkspaceOverrides" /> class.
        /// </summary>
        public GetAdminOrganisationSecuritySettingsPermissionsResponseWorkspaceOverrides()
        {
        }

    }
}