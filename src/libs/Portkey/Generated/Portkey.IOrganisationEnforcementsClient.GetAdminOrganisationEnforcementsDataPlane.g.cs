#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEnforcementsClient
    {
        /// <summary>
        /// Retrieve Data Plane Enforcements<br/>
        /// Retrieve the organisation-wide response cache TTL, debug logging flag and gateway lockout setting.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationEnforcementsDataPlaneResponse> GetAdminOrganisationEnforcementsDataPlaneAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Data Plane Enforcements<br/>
        /// Retrieve the organisation-wide response cache TTL, debug logging flag and gateway lockout setting.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationEnforcementsDataPlaneResponse>> GetAdminOrganisationEnforcementsDataPlaneAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}