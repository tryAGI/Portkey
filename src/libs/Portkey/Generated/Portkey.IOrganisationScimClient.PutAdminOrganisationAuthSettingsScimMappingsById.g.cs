#nullable enable

namespace Portkey
{
    public partial interface IOrganisationScimClient
    {
        /// <summary>
        /// Update SCIM Group Mapping<br/>
        /// Change the role granted by an existing SCIM group mapping.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponse> PutAdminOrganisationAuthSettingsScimMappingsByIdAsync(
            global::System.Guid id,

            global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update SCIM Group Mapping<br/>
        /// Change the role granted by an existing SCIM group mapping.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponse>> PutAdminOrganisationAuthSettingsScimMappingsByIdAsResponseAsync(
            global::System.Guid id,

            global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update SCIM Group Mapping<br/>
        /// Change the role granted by an existing SCIM group mapping.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="role"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponse> PutAdminOrganisationAuthSettingsScimMappingsByIdAsync(
            global::System.Guid id,
            global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsRequestRole role,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}