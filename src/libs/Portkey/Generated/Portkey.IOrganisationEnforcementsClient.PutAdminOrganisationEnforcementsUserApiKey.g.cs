#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEnforcementsClient
    {
        /// <summary>
        /// Update User API Key Enforcements<br/>
        /// Update limits applied to user API keys. Only the fields you send are changed, and at least one field is required. Lowering `user_api_key_count` is rejected if any user already holds more keys than the new limit. Changes apply to workspaces that have not overridden them, except `default_workspace_user_api_key_auto_create`.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponse> PutAdminOrganisationEnforcementsUserApiKeyAsync(

            global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update User API Key Enforcements<br/>
        /// Update limits applied to user API keys. Only the fields you send are changed, and at least one field is required. Lowering `user_api_key_count` is rejected if any user already holds more keys than the new limit. Changes apply to workspaces that have not overridden them, except `default_workspace_user_api_key_auto_create`.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponse>> PutAdminOrganisationEnforcementsUserApiKeyAsResponseAsync(

            global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update User API Key Enforcements<br/>
        /// Update limits applied to user API keys. Only the fields you send are changed, and at least one field is required. Lowering `user_api_key_count` is rejected if any user already holds more keys than the new limit. Changes apply to workspaces that have not overridden them, except `default_workspace_user_api_key_auto_create`.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponse> PutAdminOrganisationEnforcementsUserApiKeyAsync(
            int? userApiKeyCount = default,
            int? userApiKeyTtl = default,
            int? userApiKeyMaxTtl = default,
            global::Portkey.OneOf<int?, string>? userApiKeyRotationPeriod = default,
            bool? userApiKeyAutoCreate = default,
            global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope>? userApiKeyAutoCreateScopes = default,
            bool? defaultWorkspaceUserApiKeyAutoCreate = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}