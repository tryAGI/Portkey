#nullable enable

namespace Portkey
{
    public partial interface IOrganisationAuthSettingsClient
    {
        /// <summary>
        /// Retrieve Organisation Auth Settings<br/>
        /// Retrieve sign-in settings for the organisation: email and social sign-in, SSO, OAuth group pattern and session settings. The SCIM token is never returned and the SSO client secret is masked.<br/>
        /// Requires an organisation API key with the `organisation_auth.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationAuthSettingsResponse> GetAdminOrganisationAuthSettingsAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Organisation Auth Settings<br/>
        /// Retrieve sign-in settings for the organisation: email and social sign-in, SSO, OAuth group pattern and session settings. The SCIM token is never returned and the SSO client secret is masked.<br/>
        /// Requires an organisation API key with the `organisation_auth.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationAuthSettingsResponse>> GetAdminOrganisationAuthSettingsAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}