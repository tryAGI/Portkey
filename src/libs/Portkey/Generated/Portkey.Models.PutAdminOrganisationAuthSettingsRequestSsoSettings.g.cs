
#nullable enable

namespace Portkey
{
    /// <summary>
    /// SSO provider configuration. `oidc_settings` is accepted as a deprecated alias for this field; send only one of the two.
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsRequestSsoSettings
    {
        /// <summary>
        /// SSO protocol.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationAuthSettingsRequestSsoSettingsTypeJsonConverter))]
        public global::Portkey.PutAdminOrganisationAuthSettingsRequestSsoSettingsType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer_url")]
        public string? IssuerUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_id")]
        public string? ClientId { get; set; }

        /// <summary>
        /// OIDC client secret. Write-only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_endpoint_auth_method")]
        public string? TokenEndpointAuthMethod { get; set; }

        /// <summary>
        /// SAML metadata document.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata_xml")]
        public string? MetadataXml { get; set; }

        /// <summary>
        /// Client key set used for `private_key_jwt` authentication.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwks")]
        public object? Jwks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsRequestSsoSettings" /> class.
        /// </summary>
        /// <param name="type">
        /// SSO protocol.
        /// </param>
        /// <param name="issuerUrl"></param>
        /// <param name="clientId"></param>
        /// <param name="clientSecret">
        /// OIDC client secret. Write-only.
        /// </param>
        /// <param name="tokenEndpointAuthMethod"></param>
        /// <param name="metadataXml">
        /// SAML metadata document.
        /// </param>
        /// <param name="jwks">
        /// Client key set used for `private_key_jwt` authentication.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsRequestSsoSettings(
            global::Portkey.PutAdminOrganisationAuthSettingsRequestSsoSettingsType? type,
            string? issuerUrl,
            string? clientId,
            string? clientSecret,
            string? tokenEndpointAuthMethod,
            string? metadataXml,
            object? jwks)
        {
            this.Type = type;
            this.IssuerUrl = issuerUrl;
            this.ClientId = clientId;
            this.ClientSecret = clientSecret;
            this.TokenEndpointAuthMethod = tokenEndpointAuthMethod;
            this.MetadataXml = metadataXml;
            this.Jwks = jwks;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsRequestSsoSettings" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsRequestSsoSettings()
        {
        }

    }
}