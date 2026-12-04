
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationAuthSettingsResponseSsoSettings
    {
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
        /// Masked. The stored secret is never returned; use `client_secret_configured` to check whether one is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_secret_configured")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ClientSecretConfigured { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_endpoint_auth_method")]
        public string? TokenEndpointAuthMethod { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata_xml")]
        public string? MetadataXml { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_updated_at")]
        public global::System.DateTime? LastUpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsResponseSsoSettings" /> class.
        /// </summary>
        /// <param name="clientSecretConfigured"></param>
        /// <param name="issuerUrl"></param>
        /// <param name="clientId"></param>
        /// <param name="clientSecret">
        /// Masked. The stored secret is never returned; use `client_secret_configured` to check whether one is set.
        /// </param>
        /// <param name="type"></param>
        /// <param name="tokenEndpointAuthMethod"></param>
        /// <param name="metadataXml"></param>
        /// <param name="status"></param>
        /// <param name="lastUpdatedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationAuthSettingsResponseSsoSettings(
            bool clientSecretConfigured,
            string? issuerUrl,
            string? clientId,
            string? clientSecret,
            string? type,
            string? tokenEndpointAuthMethod,
            string? metadataXml,
            string? status,
            global::System.DateTime? lastUpdatedAt)
        {
            this.IssuerUrl = issuerUrl;
            this.ClientId = clientId;
            this.ClientSecret = clientSecret;
            this.ClientSecretConfigured = clientSecretConfigured;
            this.Type = type;
            this.TokenEndpointAuthMethod = tokenEndpointAuthMethod;
            this.MetadataXml = metadataXml;
            this.Status = status;
            this.LastUpdatedAt = lastUpdatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsResponseSsoSettings" /> class.
        /// </summary>
        public GetAdminOrganisationAuthSettingsResponseSsoSettings()
        {
        }

    }
}