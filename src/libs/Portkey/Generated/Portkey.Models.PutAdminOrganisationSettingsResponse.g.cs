
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationSettingsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationSettingsResponseObjectJsonConverter))]
        public global::Portkey.PutAdminOrganisationSettingsResponseObject Object { get; set; }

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
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSettingsResponse" /> class.
        /// </summary>
        /// <param name="object"></param>
        /// <param name="name"></param>
        /// <param name="timezoneId"></param>
        /// <param name="dashboardGatewayUrl"></param>
        /// <param name="dashboardMcpGatewayUrl"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationSettingsResponse(
            global::Portkey.PutAdminOrganisationSettingsResponseObject @object,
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
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSettingsResponse" /> class.
        /// </summary>
        public PutAdminOrganisationSettingsResponse()
        {
        }

    }
}