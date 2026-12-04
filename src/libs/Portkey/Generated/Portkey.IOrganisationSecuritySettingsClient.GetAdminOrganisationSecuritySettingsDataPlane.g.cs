#nullable enable

namespace Portkey
{
    public partial interface IOrganisationSecuritySettingsClient
    {
        /// <summary>
        /// Retrieve Data Plane Security Settings<br/>
        /// Retrieve security settings enforced on gateway requests.<br/>
        /// Requires an organisation API key with the `organisation_security.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationSecuritySettingsDataPlaneResponse> GetAdminOrganisationSecuritySettingsDataPlaneAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Data Plane Security Settings<br/>
        /// Retrieve security settings enforced on gateway requests.<br/>
        /// Requires an organisation API key with the `organisation_security.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationSecuritySettingsDataPlaneResponse>> GetAdminOrganisationSecuritySettingsDataPlaneAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}