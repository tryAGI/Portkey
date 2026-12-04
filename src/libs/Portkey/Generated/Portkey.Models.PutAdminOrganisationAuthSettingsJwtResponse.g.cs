
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsJwtResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationAuthSettingsJwtResponseObjectJsonConverter))]
        public global::Portkey.PutAdminOrganisationAuthSettingsJwtResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwks_url")]
        public string? JwksUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwks")]
        public global::Portkey.PutAdminOrganisationAuthSettingsJwtResponseJwks? Jwks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsJwtResponse" /> class.
        /// </summary>
        /// <param name="object"></param>
        /// <param name="jwksUrl"></param>
        /// <param name="jwks"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsJwtResponse(
            global::Portkey.PutAdminOrganisationAuthSettingsJwtResponseObject @object,
            string? jwksUrl,
            global::Portkey.PutAdminOrganisationAuthSettingsJwtResponseJwks? jwks)
        {
            this.Object = @object;
            this.JwksUrl = jwksUrl;
            this.Jwks = jwks;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsJwtResponse" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsJwtResponse()
        {
        }

    }
}