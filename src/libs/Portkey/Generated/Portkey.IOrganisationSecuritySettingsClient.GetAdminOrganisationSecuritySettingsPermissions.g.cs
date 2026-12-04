#nullable enable

namespace Portkey
{
    public partial interface IOrganisationSecuritySettingsClient
    {
        /// <summary>
        /// Retrieve Security Permissions<br/>
        /// Retrieve role-based permission flags for workspace members, managers and organisation admins, plus the `workspace_overrides` that control which permission groups workspaces may manage themselves. Settings that have never been written are returned as `null`.<br/>
        /// Requires an organisation API key with the `organisation_security.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationSecuritySettingsPermissionsResponse> GetAdminOrganisationSecuritySettingsPermissionsAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Security Permissions<br/>
        /// Retrieve role-based permission flags for workspace members, managers and organisation admins, plus the `workspace_overrides` that control which permission groups workspaces may manage themselves. Settings that have never been written are returned as `null`.<br/>
        /// Requires an organisation API key with the `organisation_security.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationSecuritySettingsPermissionsResponse>> GetAdminOrganisationSecuritySettingsPermissionsAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}