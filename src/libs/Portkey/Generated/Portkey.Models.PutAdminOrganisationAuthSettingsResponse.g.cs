
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationAuthSettingsResponseObjectJsonConverter))]
        public global::Portkey.PutAdminOrganisationAuthSettingsResponseObject Object { get; set; }

        /// <summary>
        /// Accepts true/false on write; always returned as 0/1 (null if never set).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_email_enabled")]
        public int? IsEmailEnabled { get; set; }

        /// <summary>
        /// Accepts true/false on write; always returned as 0/1 (null if never set).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_social_enabled")]
        public int? IsSocialEnabled { get; set; }

        /// <summary>
        /// Accepts true/false on write; always returned as 0/1 (null if never set).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_sso_enabled")]
        public int? IsSsoEnabled { get; set; }

        /// <summary>
        /// Accepts true/false on write; always returned as 0/1 (null if never set).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_auto_provision_user")]
        public int? DisableAutoProvisionUser { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oauth_pattern")]
        public string? OauthPattern { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_settings")]
        public object? SessionSettings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsResponse" /> class.
        /// </summary>
        /// <param name="object"></param>
        /// <param name="isEmailEnabled">
        /// Accepts true/false on write; always returned as 0/1 (null if never set).
        /// </param>
        /// <param name="isSocialEnabled">
        /// Accepts true/false on write; always returned as 0/1 (null if never set).
        /// </param>
        /// <param name="isSsoEnabled">
        /// Accepts true/false on write; always returned as 0/1 (null if never set).
        /// </param>
        /// <param name="disableAutoProvisionUser">
        /// Accepts true/false on write; always returned as 0/1 (null if never set).
        /// </param>
        /// <param name="oauthPattern"></param>
        /// <param name="sessionSettings"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsResponse(
            global::Portkey.PutAdminOrganisationAuthSettingsResponseObject @object,
            int? isEmailEnabled,
            int? isSocialEnabled,
            int? isSsoEnabled,
            int? disableAutoProvisionUser,
            string? oauthPattern,
            object? sessionSettings)
        {
            this.Object = @object;
            this.IsEmailEnabled = isEmailEnabled;
            this.IsSocialEnabled = isSocialEnabled;
            this.IsSsoEnabled = isSsoEnabled;
            this.DisableAutoProvisionUser = disableAutoProvisionUser;
            this.OauthPattern = oauthPattern;
            this.SessionSettings = sessionSettings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsResponse" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsResponse()
        {
        }

    }
}