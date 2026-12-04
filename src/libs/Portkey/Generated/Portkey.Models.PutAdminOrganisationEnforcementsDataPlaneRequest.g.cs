
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationEnforcementsDataPlaneRequest
    {
        /// <summary>
        /// Response cache TTL in seconds (minimum 60).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_ttl")]
        public int? CacheTtl { get; set; }

        /// <summary>
        /// Enable (`1`) or disable (`0`) debug logging.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("debug_log")]
        public int? DebugLog { get; set; }

        /// <summary>
        /// Set to `1` to block gateway access for the organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_portkey_gateway")]
        public int? DisablePortkeyGateway { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsDataPlaneRequest" /> class.
        /// </summary>
        /// <param name="cacheTtl">
        /// Response cache TTL in seconds (minimum 60).
        /// </param>
        /// <param name="debugLog">
        /// Enable (`1`) or disable (`0`) debug logging.
        /// </param>
        /// <param name="disablePortkeyGateway">
        /// Set to `1` to block gateway access for the organisation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationEnforcementsDataPlaneRequest(
            int? cacheTtl,
            int? debugLog,
            int? disablePortkeyGateway)
        {
            this.CacheTtl = cacheTtl;
            this.DebugLog = debugLog;
            this.DisablePortkeyGateway = disablePortkeyGateway;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsDataPlaneRequest" /> class.
        /// </summary>
        public PutAdminOrganisationEnforcementsDataPlaneRequest()
        {
        }

    }
}