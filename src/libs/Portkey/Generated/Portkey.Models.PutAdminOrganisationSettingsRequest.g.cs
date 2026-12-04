
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationSettingsRequest
    {
        /// <summary>
        /// Organisation display name (max 100 characters).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Timezone identifier for the organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone_id")]
        public int? TimezoneId { get; set; }

        /// <summary>
        /// Gateway URL used by the dashboard. Must be a valid URL; send `null` to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dashboard_gateway_url")]
        public string? DashboardGatewayUrl { get; set; }

        /// <summary>
        /// MCP gateway URL used by the dashboard. Must be a valid URL; send `null` to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dashboard_mcp_gateway_url")]
        public string? DashboardMcpGatewayUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSettingsRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Organisation display name (max 100 characters).
        /// </param>
        /// <param name="timezoneId">
        /// Timezone identifier for the organisation.
        /// </param>
        /// <param name="dashboardGatewayUrl">
        /// Gateway URL used by the dashboard. Must be a valid URL; send `null` to clear.
        /// </param>
        /// <param name="dashboardMcpGatewayUrl">
        /// MCP gateway URL used by the dashboard. Must be a valid URL; send `null` to clear.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationSettingsRequest(
            string? name,
            int? timezoneId,
            string? dashboardGatewayUrl,
            string? dashboardMcpGatewayUrl)
        {
            this.Name = name;
            this.TimezoneId = timezoneId;
            this.DashboardGatewayUrl = dashboardGatewayUrl;
            this.DashboardMcpGatewayUrl = dashboardMcpGatewayUrl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSettingsRequest" /> class.
        /// </summary>
        public PutAdminOrganisationSettingsRequest()
        {
        }

    }
}