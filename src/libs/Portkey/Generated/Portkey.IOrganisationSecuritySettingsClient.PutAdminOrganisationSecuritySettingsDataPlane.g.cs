#nullable enable

namespace Portkey
{
    public partial interface IOrganisationSecuritySettingsClient
    {
        /// <summary>
        /// Update Data Plane Security Settings<br/>
        /// Update security settings enforced on gateway requests. Only the fields you send are changed.<br/>
        /// Requires an organisation API key with the `organisation_security.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponse> PutAdminOrganisationSecuritySettingsDataPlaneAsync(

            global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Data Plane Security Settings<br/>
        /// Update security settings enforced on gateway requests. Only the fields you send are changed.<br/>
        /// Requires an organisation API key with the `organisation_security.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponse>> PutAdminOrganisationSecuritySettingsDataPlaneAsResponseAsync(

            global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Data Plane Security Settings<br/>
        /// Update security settings enforced on gateway requests. Only the fields you send are changed.<br/>
        /// Requires an organisation API key with the `organisation_security.update` scope.
        /// </summary>
        /// <param name="blockInlineConfig">
        /// Reject requests that pass a config inline instead of referencing a saved config.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponse> PutAdminOrganisationSecuritySettingsDataPlaneAsync(
            bool? blockInlineConfig = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}