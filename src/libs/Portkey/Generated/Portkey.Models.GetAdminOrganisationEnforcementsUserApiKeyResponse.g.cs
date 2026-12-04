
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationEnforcementsUserApiKeyResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationEnforcementsUserApiKeyResponseObjectJsonConverter))]
        public global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_count")]
        public int? UserApiKeyCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_ttl")]
        public int? UserApiKeyTtl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_max_ttl")]
        public int? UserApiKeyMaxTtl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_rotation_period")]
        public int? UserApiKeyRotationPeriod { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_auto_create")]
        public bool? UserApiKeyAutoCreate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key_auto_create_scopes")]
        public global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope>? UserApiKeyAutoCreateScopes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_workspace_user_api_key_auto_create")]
        public bool? DefaultWorkspaceUserApiKeyAutoCreate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationEnforcementsUserApiKeyResponse" /> class.
        /// </summary>
        /// <param name="object"></param>
        /// <param name="userApiKeyCount"></param>
        /// <param name="userApiKeyTtl"></param>
        /// <param name="userApiKeyMaxTtl"></param>
        /// <param name="userApiKeyRotationPeriod"></param>
        /// <param name="userApiKeyAutoCreate"></param>
        /// <param name="userApiKeyAutoCreateScopes"></param>
        /// <param name="defaultWorkspaceUserApiKeyAutoCreate"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationEnforcementsUserApiKeyResponse(
            global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponseObject @object,
            int? userApiKeyCount,
            int? userApiKeyTtl,
            int? userApiKeyMaxTtl,
            int? userApiKeyRotationPeriod,
            bool? userApiKeyAutoCreate,
            global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope>? userApiKeyAutoCreateScopes,
            bool? defaultWorkspaceUserApiKeyAutoCreate)
        {
            this.Object = @object;
            this.UserApiKeyCount = userApiKeyCount;
            this.UserApiKeyTtl = userApiKeyTtl;
            this.UserApiKeyMaxTtl = userApiKeyMaxTtl;
            this.UserApiKeyRotationPeriod = userApiKeyRotationPeriod;
            this.UserApiKeyAutoCreate = userApiKeyAutoCreate;
            this.UserApiKeyAutoCreateScopes = userApiKeyAutoCreateScopes;
            this.DefaultWorkspaceUserApiKeyAutoCreate = defaultWorkspaceUserApiKeyAutoCreate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationEnforcementsUserApiKeyResponse" /> class.
        /// </summary>
        public GetAdminOrganisationEnforcementsUserApiKeyResponse()
        {
        }

    }
}