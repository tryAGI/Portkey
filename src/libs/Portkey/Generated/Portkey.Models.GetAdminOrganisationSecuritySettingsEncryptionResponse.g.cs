
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationSecuritySettingsEncryptionResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationSecuritySettingsEncryptionResponseObjectJsonConverter))]
        public global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationSecuritySettingsEncryptionResponseTypeJsonConverter))]
        public global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponseType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationSecuritySettingsEncryptionResponseProviderJsonConverter))]
        public global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponseProvider? Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key_arn")]
        public string? KeyArn { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("multi_region")]
        public bool? MultiRegion { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationSecuritySettingsEncryptionResponse" /> class.
        /// </summary>
        /// <param name="object"></param>
        /// <param name="type"></param>
        /// <param name="provider"></param>
        /// <param name="region"></param>
        /// <param name="keyArn"></param>
        /// <param name="multiRegion"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationSecuritySettingsEncryptionResponse(
            global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponseObject @object,
            global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponseType? type,
            global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponseProvider? provider,
            string? region,
            string? keyArn,
            bool? multiRegion)
        {
            this.Object = @object;
            this.Type = type;
            this.Provider = provider;
            this.Region = region;
            this.KeyArn = keyArn;
            this.MultiRegion = multiRegion;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationSecuritySettingsEncryptionResponse" /> class.
        /// </summary>
        public GetAdminOrganisationSecuritySettingsEncryptionResponse()
        {
        }

    }
}