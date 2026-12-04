#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEmailDomainsClient
    {
        /// <summary>
        /// Update Email Domain<br/>
        /// Update auto sign-in or subdomain handling for a domain. At least one field is required. Domain ownership is verified with the verify endpoint.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> PutAdminOrganisationAuthSettingsDomainsByIdAsync(
            global::System.Guid id,

            global::Portkey.PutAdminOrganisationAuthSettingsDomainsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Email Domain<br/>
        /// Update auto sign-in or subdomain handling for a domain. At least one field is required. Domain ownership is verified with the verify endpoint.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<string>> PutAdminOrganisationAuthSettingsDomainsByIdAsResponseAsync(
            global::System.Guid id,

            global::Portkey.PutAdminOrganisationAuthSettingsDomainsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Email Domain<br/>
        /// Update auto sign-in or subdomain handling for a domain. At least one field is required. Domain ownership is verified with the verify endpoint.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isAutoSignin">
        /// Automatically sign in users with an email on this domain.
        /// </param>
        /// <param name="allowSubdomains">
        /// Set to `1` to also accept subdomains.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> PutAdminOrganisationAuthSettingsDomainsByIdAsync(
            global::System.Guid id,
            bool? isAutoSignin = default,
            int? allowSubdomains = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}