
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsRequest
    {
        /// <summary>
        /// Enable email sign-in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_email_enabled")]
        public bool? IsEmailEnabled { get; set; }

        /// <summary>
        /// Enable social sign-in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_social_enabled")]
        public bool? IsSocialEnabled { get; set; }

        /// <summary>
        /// Enable SSO sign-in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_sso_enabled")]
        public bool? IsSsoEnabled { get; set; }

        /// <summary>
        /// Disable automatic user provisioning on first sign-in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_auto_provision_user")]
        public bool? DisableAutoProvisionUser { get; set; }

        /// <summary>
        /// OAuth group provisioning pattern.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oauth_pattern")]
        public string? OauthPattern { get; set; }

        /// <summary>
        /// Session settings object.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_settings")]
        public object? SessionSettings { get; set; }

        /// <summary>
        /// SSO provider configuration. `oidc_settings` is accepted as a deprecated alias for this field; send only one of the two.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso_settings")]
        public global::Portkey.PutAdminOrganisationAuthSettingsRequestSsoSettings? SsoSettings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsRequest" /> class.
        /// </summary>
        /// <param name="isEmailEnabled">
        /// Enable email sign-in.
        /// </param>
        /// <param name="isSocialEnabled">
        /// Enable social sign-in.
        /// </param>
        /// <param name="isSsoEnabled">
        /// Enable SSO sign-in.
        /// </param>
        /// <param name="disableAutoProvisionUser">
        /// Disable automatic user provisioning on first sign-in.
        /// </param>
        /// <param name="oauthPattern">
        /// OAuth group provisioning pattern.
        /// </param>
        /// <param name="sessionSettings">
        /// Session settings object.
        /// </param>
        /// <param name="ssoSettings">
        /// SSO provider configuration. `oidc_settings` is accepted as a deprecated alias for this field; send only one of the two.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsRequest(
            bool? isEmailEnabled,
            bool? isSocialEnabled,
            bool? isSsoEnabled,
            bool? disableAutoProvisionUser,
            string? oauthPattern,
            object? sessionSettings,
            global::Portkey.PutAdminOrganisationAuthSettingsRequestSsoSettings? ssoSettings)
        {
            this.IsEmailEnabled = isEmailEnabled;
            this.IsSocialEnabled = isSocialEnabled;
            this.IsSsoEnabled = isSsoEnabled;
            this.DisableAutoProvisionUser = disableAutoProvisionUser;
            this.OauthPattern = oauthPattern;
            this.SessionSettings = sessionSettings;
            this.SsoSettings = ssoSettings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsRequest" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsRequest()
        {
        }

    }
}