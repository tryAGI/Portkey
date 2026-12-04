#nullable enable

namespace Portkey
{
    public partial interface IOrganisationSettingsClient
    {
        /// <summary>
        /// Retrieve Organisation Settings<br/>
        /// Retrieve the organisation's display name, timezone and dashboard gateway URLs.<br/>
        /// Requires an organisation API key with the `organisation_settings.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationSettingsResponse> GetAdminOrganisationSettingsAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Organisation Settings<br/>
        /// Retrieve the organisation's display name, timezone and dashboard gateway URLs.<br/>
        /// Requires an organisation API key with the `organisation_settings.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationSettingsResponse>> GetAdminOrganisationSettingsAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}