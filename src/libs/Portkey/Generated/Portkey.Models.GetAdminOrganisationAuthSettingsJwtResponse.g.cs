
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationAuthSettingsJwtResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationAuthSettingsJwtResponseObjectJsonConverter))]
        public global::Portkey.GetAdminOrganisationAuthSettingsJwtResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwks_url")]
        public string? JwksUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwks")]
        public global::Portkey.GetAdminOrganisationAuthSettingsJwtResponseJwks? Jwks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsJwtResponse" /> class.
        /// </summary>
        /// <param name="object"></param>
        /// <param name="jwksUrl"></param>
        /// <param name="jwks"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationAuthSettingsJwtResponse(
            global::Portkey.GetAdminOrganisationAuthSettingsJwtResponseObject @object,
            string? jwksUrl,
            global::Portkey.GetAdminOrganisationAuthSettingsJwtResponseJwks? jwks)
        {
            this.Object = @object;
            this.JwksUrl = jwksUrl;
            this.Jwks = jwks;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsJwtResponse" /> class.
        /// </summary>
        public GetAdminOrganisationAuthSettingsJwtResponse()
        {
        }

    }
}