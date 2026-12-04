#nullable enable

namespace Portkey
{
    public partial interface IOrganisationScimClient
    {
        /// <summary>
        /// Create SCIM Group Mapping<br/>
        /// Map a SCIM group onto a workspace with a role. Provide either `scim_group_id` or `scim_group_name`; a group name that does not exist yet is created. Posting the same mapping again returns the existing mapping.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponse> CreateAdminOrganisationAuthSettingsScimMappingsAsync(

            global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create SCIM Group Mapping<br/>
        /// Map a SCIM group onto a workspace with a role. Provide either `scim_group_id` or `scim_group_name`; a group name that does not exist yet is created. Posting the same mapping again returns the existing mapping.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponse>> CreateAdminOrganisationAuthSettingsScimMappingsAsResponseAsync(

            global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create SCIM Group Mapping<br/>
        /// Map a SCIM group onto a workspace with a role. Provide either `scim_group_id` or `scim_group_name`; a group name that does not exist yet is created. Posting the same mapping again returns the existing mapping.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="workspaceId"></param>
        /// <param name="role"></param>
        /// <param name="scimGroupId"></param>
        /// <param name="scimGroupName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponse> CreateAdminOrganisationAuthSettingsScimMappingsAsync(
            string workspaceId,
            global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsRequestRole role,
            global::System.Guid? scimGroupId = default,
            string? scimGroupName = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}