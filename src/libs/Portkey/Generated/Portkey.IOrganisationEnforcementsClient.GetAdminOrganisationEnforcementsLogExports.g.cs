#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEnforcementsClient
    {
        /// <summary>
        /// Retrieve Log Export Enforcements<br/>
        /// Retrieve the log fields that are excluded from log exports. An empty array means no fields are denied.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponse> GetAdminOrganisationEnforcementsLogExportsAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Log Export Enforcements<br/>
        /// Retrieve the log fields that are excluded from log exports. An empty array means no fields are denied.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponse>> GetAdminOrganisationEnforcementsLogExportsAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}