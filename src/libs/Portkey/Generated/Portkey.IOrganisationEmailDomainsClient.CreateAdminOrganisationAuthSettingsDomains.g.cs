#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEmailDomainsClient
    {
        /// <summary>
        /// Add Email Domain<br/>
        /// Add an email domain to the organisation. Public mail provider domains are not accepted. The first domain added becomes the default domain.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.CreateAdminOrganisationAuthSettingsDomainsResponse> CreateAdminOrganisationAuthSettingsDomainsAsync(

            global::Portkey.CreateAdminOrganisationAuthSettingsDomainsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Email Domain<br/>
        /// Add an email domain to the organisation. Public mail provider domains are not accepted. The first domain added becomes the default domain.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.CreateAdminOrganisationAuthSettingsDomainsResponse>> CreateAdminOrganisationAuthSettingsDomainsAsResponseAsync(

            global::Portkey.CreateAdminOrganisationAuthSettingsDomainsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Email Domain<br/>
        /// Add an email domain to the organisation. Public mail provider domains are not accepted. The first domain added becomes the default domain.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="domain">
        /// Domain to add, for example `@example.com`.
        /// </param>
        /// <param name="allowSubdomains">
        /// Set to `1` to also accept subdomains.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.CreateAdminOrganisationAuthSettingsDomainsResponse> CreateAdminOrganisationAuthSettingsDomainsAsync(
            string domain,
            int? allowSubdomains = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}