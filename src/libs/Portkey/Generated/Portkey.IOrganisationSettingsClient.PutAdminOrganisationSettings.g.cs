#nullable enable

namespace Portkey
{
    public partial interface IOrganisationSettingsClient
    {
        /// <summary>
        /// Update Organisation Settings<br/>
        /// Update one or more organisation settings. Only the fields you send are changed, and at least one field is required.<br/>
        /// Requires an organisation API key with the `organisation_settings.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationSettingsResponse> PutAdminOrganisationSettingsAsync(

            global::Portkey.PutAdminOrganisationSettingsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Organisation Settings<br/>
        /// Update one or more organisation settings. Only the fields you send are changed, and at least one field is required.<br/>
        /// Requires an organisation API key with the `organisation_settings.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationSettingsResponse>> PutAdminOrganisationSettingsAsResponseAsync(

            global::Portkey.PutAdminOrganisationSettingsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Organisation Settings<br/>
        /// Update one or more organisation settings. Only the fields you send are changed, and at least one field is required.<br/>
        /// Requires an organisation API key with the `organisation_settings.update` scope.
        /// </summary>
        /// <param name="name">
        /// Organisation display name (max 100 characters).
        /// </param>
        /// <param name="timezoneId">
        /// Timezone identifier for the organisation.
        /// </param>
        /// <param name="dashboardGatewayUrl">
        /// Gateway URL used by the dashboard. Must be a valid URL; send `null` to clear.
        /// </param>
        /// <param name="dashboardMcpGatewayUrl">
        /// MCP gateway URL used by the dashboard. Must be a valid URL; send `null` to clear.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationSettingsResponse> PutAdminOrganisationSettingsAsync(
            string? name = default,
            int? timezoneId = default,
            string? dashboardGatewayUrl = default,
            string? dashboardMcpGatewayUrl = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}