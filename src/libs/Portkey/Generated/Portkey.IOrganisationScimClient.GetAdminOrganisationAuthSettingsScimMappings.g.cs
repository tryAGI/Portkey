#nullable enable

namespace Portkey
{
    public partial interface IOrganisationScimClient
    {
        /// <summary>
        /// List SCIM Group Mappings<br/>
        /// List SCIM group to workspace role mappings. The response is paginated.<br/>
        /// Requires an organisation API key with the `organisation_auth.read` scope.
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="workspaceId"></param>
        /// <param name="scimGroupId"></param>
        /// <param name="role"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponse> GetAdminOrganisationAuthSettingsScimMappingsAsync(
            int? page = default,
            int? pageSize = default,
            string? workspaceId = default,
            global::System.Guid? scimGroupId = default,
            global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsRole? role = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List SCIM Group Mappings<br/>
        /// List SCIM group to workspace role mappings. The response is paginated.<br/>
        /// Requires an organisation API key with the `organisation_auth.read` scope.
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="workspaceId"></param>
        /// <param name="scimGroupId"></param>
        /// <param name="role"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponse>> GetAdminOrganisationAuthSettingsScimMappingsAsResponseAsync(
            int? page = default,
            int? pageSize = default,
            string? workspaceId = default,
            global::System.Guid? scimGroupId = default,
            global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsRole? role = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}