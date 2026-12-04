
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationSettingsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationSettingsResponseObjectJsonConverter))]
        public global::Portkey.GetAdminOrganisationSettingsResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone_id")]
        public int? TimezoneId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dashboard_gateway_url")]
        public string? DashboardGatewayUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dashboard_mcp_gateway_url")]
        public string? DashboardMcpGatewayUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationSettingsResponse" /> class.
        /// </summary>
        /// <param name="object"></param>
        /// <param name="name"></param>
        /// <param name="timezoneId"></param>
        /// <param name="dashboardGatewayUrl"></param>
        /// <param name="dashboardMcpGatewayUrl"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationSettingsResponse(
            global::Portkey.GetAdminOrganisationSettingsResponseObject @object,
            string? name,
            int? timezoneId,
            string? dashboardGatewayUrl,
            string? dashboardMcpGatewayUrl)
        {
            this.Object = @object;
            this.Name = name;
            this.TimezoneId = timezoneId;
            this.DashboardGatewayUrl = dashboardGatewayUrl;
            this.DashboardMcpGatewayUrl = dashboardMcpGatewayUrl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationSettingsResponse" /> class.
        /// </summary>
        public GetAdminOrganisationSettingsResponse()
        {
        }

    }
}