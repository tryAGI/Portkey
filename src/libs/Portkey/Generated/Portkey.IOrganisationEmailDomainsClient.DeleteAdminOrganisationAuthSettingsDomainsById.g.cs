#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEmailDomainsClient
    {
        /// <summary>
        /// Delete Email Domain<br/>
        /// Delete an email domain. The organisation's default domain cannot be deleted.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> DeleteAdminOrganisationAuthSettingsDomainsByIdAsync(
            global::System.Guid id,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Email Domain<br/>
        /// Delete an email domain. The organisation's default domain cannot be deleted.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<string>> DeleteAdminOrganisationAuthSettingsDomainsByIdAsResponseAsync(
            global::System.Guid id,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}