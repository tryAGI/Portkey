
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationAuthSettingsDomainsResponseDomain
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_domain")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EmailDomain { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_auto_signin")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.OneOfJsonConverter<int?, bool?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.OneOf<int?, bool?> IsAutoSignin { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_verified")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.OneOfJsonConverter<int?, bool?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.OneOf<int?, bool?> IsVerified { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_default")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.OneOfJsonConverter<int?, bool?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.OneOf<int?, bool?> IsDefault { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_subdomains")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.OneOfJsonConverter<int?, bool?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Portkey.OneOf<int?, bool?> AllowSubdomains { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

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
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsDomainsResponseDomain" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="emailDomain"></param>
        /// <param name="isAutoSignin"></param>
        /// <param name="isVerified"></param>
        /// <param name="isDefault"></param>
        /// <param name="allowSubdomains"></param>
        /// <param name="createdBy"></param>
        /// <param name="lastUpdatedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationAuthSettingsDomainsResponseDomain(
            string id,
            string emailDomain,
            global::Portkey.OneOf<int?, bool?> isAutoSignin,
            global::Portkey.OneOf<int?, bool?> isVerified,
            global::Portkey.OneOf<int?, bool?> isDefault,
            global::Portkey.OneOf<int?, bool?> allowSubdomains,
            string? createdBy,
            global::System.DateTime? lastUpdatedAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.EmailDomain = emailDomain ?? throw new global::System.ArgumentNullException(nameof(emailDomain));
            this.IsAutoSignin = isAutoSignin;
            this.IsVerified = isVerified;
            this.IsDefault = isDefault;
            this.AllowSubdomains = allowSubdomains;
            this.CreatedBy = createdBy;
            this.LastUpdatedAt = lastUpdatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsDomainsResponseDomain" /> class.
        /// </summary>
        public GetAdminOrganisationAuthSettingsDomainsResponseDomain()
        {
        }

    }
}