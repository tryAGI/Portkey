
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationEnforcementsUserApiKeyRequest
    {
        /// <summary>
        /// Maximum keys per user. `-1` for unlimited, otherwise a positive integer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_count")]
        public int? UserApiKeyCount { get; set; }

        /// <summary>
        /// Default key TTL in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_ttl")]
        public int? UserApiKeyTtl { get; set; }

        /// <summary>
        /// Maximum key TTL in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_max_ttl")]
        public int? UserApiKeyMaxTtl { get; set; }

        /// <summary>
        /// Rotation period in days (1-365). Also accepts `weekly` (7) or `monthly` (30). Send `null` or an empty string to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_rotation_period")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.OneOfJsonConverter<int?, string>))]
        public global::Portkey.OneOf<int?, string>? UserApiKeyRotationPeriod { get; set; }

        /// <summary>
        /// Automatically create a user API key for new users.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_auto_create")]
        public bool? UserApiKeyAutoCreate { get; set; }

        /// <summary>
        /// Scopes granted to auto-created keys. Must be a non-empty array.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_auto_create_scopes")]
        public global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope>? UserApiKeyAutoCreateScopes { get; set; }

        /// <summary>
        /// Default auto-creation setting for new workspaces.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_workspace_user_api_key_auto_create")]
        public bool? DefaultWorkspaceUserApiKeyAutoCreate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsUserApiKeyRequest" /> class.
        /// </summary>
        /// <param name="userApiKeyCount">
        /// Maximum keys per user. `-1` for unlimited, otherwise a positive integer.
        /// </param>
        /// <param name="userApiKeyTtl">
        /// Default key TTL in seconds.
        /// </param>
        /// <param name="userApiKeyMaxTtl">
        /// Maximum key TTL in seconds.
        /// </param>
        /// <param name="userApiKeyRotationPeriod">
        /// Rotation period in days (1-365). Also accepts `weekly` (7) or `monthly` (30). Send `null` or an empty string to clear.
        /// </param>
        /// <param name="userApiKeyAutoCreate">
        /// Automatically create a user API key for new users.
        /// </param>
        /// <param name="userApiKeyAutoCreateScopes">
        /// Scopes granted to auto-created keys. Must be a non-empty array.
        /// </param>
        /// <param name="defaultWorkspaceUserApiKeyAutoCreate">
        /// Default auto-creation setting for new workspaces.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationEnforcementsUserApiKeyRequest(
            int? userApiKeyCount,
            int? userApiKeyTtl,
            int? userApiKeyMaxTtl,
            global::Portkey.OneOf<int?, string>? userApiKeyRotationPeriod,
            bool? userApiKeyAutoCreate,
            global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope>? userApiKeyAutoCreateScopes,
            bool? defaultWorkspaceUserApiKeyAutoCreate)
        {
            this.UserApiKeyCount = userApiKeyCount;
            this.UserApiKeyTtl = userApiKeyTtl;
            this.UserApiKeyMaxTtl = userApiKeyMaxTtl;
            this.UserApiKeyRotationPeriod = userApiKeyRotationPeriod;
            this.UserApiKeyAutoCreate = userApiKeyAutoCreate;
            this.UserApiKeyAutoCreateScopes = userApiKeyAutoCreateScopes;
            this.DefaultWorkspaceUserApiKeyAutoCreate = defaultWorkspaceUserApiKeyAutoCreate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsUserApiKeyRequest" /> class.
        /// </summary>
        public PutAdminOrganisationEnforcementsUserApiKeyRequest()
        {
        }

    }
}