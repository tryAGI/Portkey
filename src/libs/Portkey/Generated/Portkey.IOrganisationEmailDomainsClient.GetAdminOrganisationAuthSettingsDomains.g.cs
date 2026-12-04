#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEmailDomainsClient
    {
        /// <summary>
        /// List Email Domains<br/>
        /// List the organisation's email domains.<br/>
        /// Requires an organisation API key with the `organisation_auth.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponse> GetAdminOrganisationAuthSettingsDomainsAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Email Domains<br/>
        /// List the organisation's email domains.<br/>
        /// Requires an organisation API key with the `organisation_auth.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponse>> GetAdminOrganisationAuthSettingsDomainsAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}