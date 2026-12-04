#nullable enable

namespace Portkey
{
    public partial interface IOrganisationScimClient
    {
        /// <summary>
        /// Delete SCIM Group Mapping<br/>
        /// Delete a SCIM group mapping. Other mappings for the same SCIM group are not affected.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> DeleteAdminOrganisationAuthSettingsScimMappingsByIdAsync(
            global::System.Guid id,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete SCIM Group Mapping<br/>
        /// Delete a SCIM group mapping. Other mappings for the same SCIM group are not affected.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<string>> DeleteAdminOrganisationAuthSettingsScimMappingsByIdAsResponseAsync(
            global::System.Guid id,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}