
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsJwtRequest
    {
        /// <summary>
        /// HTTPS URL of a remote JWKS endpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwks_url")]
        public string? JwksUrl { get; set; }

        /// <summary>
        /// Inline JWKS document. Must contain only public keys, including at least one RS256 key. Send `null` to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwks")]
        public object? Jwks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsJwtRequest" /> class.
        /// </summary>
        /// <param name="jwksUrl">
        /// HTTPS URL of a remote JWKS endpoint.
        /// </param>
        /// <param name="jwks">
        /// Inline JWKS document. Must contain only public keys, including at least one RS256 key. Send `null` to clear.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsJwtRequest(
            string? jwksUrl,
            object? jwks)
        {
            this.JwksUrl = jwksUrl;
            this.Jwks = jwks;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsJwtRequest" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsJwtRequest()
        {
        }

    }
}