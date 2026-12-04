
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationEnforcementsDataPlaneResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationEnforcementsDataPlaneResponseObjectJsonConverter))]
        public global::Portkey.GetAdminOrganisationEnforcementsDataPlaneResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_ttl")]
        public int? CacheTtl { get; set; }

        /// <summary>
        /// 0 or 1, never a JSON boolean — these settings are persisted as integers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("debug_log")]
        public int? DebugLog { get; set; }

        /// <summary>
        /// Defaults to 0 (gateway allowed) when never written, so this is never null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_portkey_gateway")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int DisablePortkeyGateway { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationEnforcementsDataPlaneResponse" /> class.
        /// </summary>
        /// <param name="disablePortkeyGateway">
        /// Defaults to 0 (gateway allowed) when never written, so this is never null.
        /// </param>
        /// <param name="object"></param>
        /// <param name="cacheTtl"></param>
        /// <param name="debugLog">
        /// 0 or 1, never a JSON boolean — these settings are persisted as integers.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationEnforcementsDataPlaneResponse(
            int disablePortkeyGateway,
            global::Portkey.GetAdminOrganisationEnforcementsDataPlaneResponseObject @object,
            int? cacheTtl,
            int? debugLog)
        {
            this.Object = @object;
            this.CacheTtl = cacheTtl;
            this.DebugLog = debugLog;
            this.DisablePortkeyGateway = disablePortkeyGateway;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationEnforcementsDataPlaneResponse" /> class.
        /// </summary>
        public GetAdminOrganisationEnforcementsDataPlaneResponse()
        {
        }

    }
}