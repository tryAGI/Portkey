#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEnforcementsClient
    {
        /// <summary>
        /// Update Data Plane Enforcements<br/>
        /// Update organisation-wide data plane enforcements. Only the fields you send are changed, and at least one field is required. `debug_log` is applied to workspaces that have not overridden it.<br/>
        /// Setting `cache_ttl` is available on Enterprise plans and cannot exceed the maximum TTL allowed by your plan; larger values are rejected.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationEnforcementsDataPlaneResponse> PutAdminOrganisationEnforcementsDataPlaneAsync(

            global::Portkey.PutAdminOrganisationEnforcementsDataPlaneRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Data Plane Enforcements<br/>
        /// Update organisation-wide data plane enforcements. Only the fields you send are changed, and at least one field is required. `debug_log` is applied to workspaces that have not overridden it.<br/>
        /// Setting `cache_ttl` is available on Enterprise plans and cannot exceed the maximum TTL allowed by your plan; larger values are rejected.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationEnforcementsDataPlaneResponse>> PutAdminOrganisationEnforcementsDataPlaneAsResponseAsync(

            global::Portkey.PutAdminOrganisationEnforcementsDataPlaneRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Data Plane Enforcements<br/>
        /// Update organisation-wide data plane enforcements. Only the fields you send are changed, and at least one field is required. `debug_log` is applied to workspaces that have not overridden it.<br/>
        /// Setting `cache_ttl` is available on Enterprise plans and cannot exceed the maximum TTL allowed by your plan; larger values are rejected.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="cacheTtl">
        /// Response cache TTL in seconds (minimum 60).
        /// </param>
        /// <param name="debugLog">
        /// Enable (`1`) or disable (`0`) debug logging.
        /// </param>
        /// <param name="disablePortkeyGateway">
        /// Set to `1` to block gateway access for the organisation.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationEnforcementsDataPlaneResponse> PutAdminOrganisationEnforcementsDataPlaneAsync(
            int? cacheTtl = default,
            int? debugLog = default,
            int? disablePortkeyGateway = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}