
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsScimResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationAuthSettingsScimResponseObjectJsonConverter))]
        public global::Portkey.PutAdminOrganisationAuthSettingsScimResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ScimEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_settings")]
        public global::Portkey.PutAdminOrganisationAuthSettingsScimResponseScimSettings? ScimSettings { get; set; }

        /// <summary>
        /// Stored as 0/1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_only_scim")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.OneOfJsonConverter<int?, bool?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.OneOf<int?, bool?> UseOnlyScim { get; set; }

        /// <summary>
        /// Stored as 0/1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_only_scim_org")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.OneOfJsonConverter<int?, bool?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.OneOf<int?, bool?> UseOnlyScimOrg { get; set; }

        /// <summary>
        /// SCIM bearer token. Returned only once, in the response that enables SCIM; store it securely.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_token")]
        public string? ScimToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsScimResponse" /> class.
        /// </summary>
        /// <param name="scimEnabled"></param>
        /// <param name="useOnlyScim">
        /// Stored as 0/1.
        /// </param>
        /// <param name="useOnlyScimOrg">
        /// Stored as 0/1.
        /// </param>
        /// <param name="object"></param>
        /// <param name="scimSettings"></param>
        /// <param name="scimToken">
        /// SCIM bearer token. Returned only once, in the response that enables SCIM; store it securely.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsScimResponse(
            bool scimEnabled,
            global::Portkey.OneOf<int?, bool?> useOnlyScim,
            global::Portkey.OneOf<int?, bool?> useOnlyScimOrg,
            global::Portkey.PutAdminOrganisationAuthSettingsScimResponseObject @object,
            global::Portkey.PutAdminOrganisationAuthSettingsScimResponseScimSettings? scimSettings,
            string? scimToken)
        {
            this.Object = @object;
            this.ScimEnabled = scimEnabled;
            this.ScimSettings = scimSettings;
            this.UseOnlyScim = useOnlyScim;
            this.UseOnlyScimOrg = useOnlyScimOrg;
            this.ScimToken = scimToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsScimResponse" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsScimResponse()
        {
        }

    }
}