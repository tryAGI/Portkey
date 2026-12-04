#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEnforcementsClient
    {
        /// <summary>
        /// Retrieve User API Key Enforcements<br/>
        /// Retrieve limits applied to workspace user API keys: keys per user, TTLs, rotation period and auto-creation behaviour.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponse> GetAdminOrganisationEnforcementsUserApiKeyAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve User API Key Enforcements<br/>
        /// Retrieve limits applied to workspace user API keys: keys per user, TTLs, rotation period and auto-creation behaviour.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponse>> GetAdminOrganisationEnforcementsUserApiKeyAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}