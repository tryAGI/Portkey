#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEnforcementsClient
    {
        /// <summary>
        /// Retrieve Metadata Schema Enforcements<br/>
        /// Retrieve whether the user API key metadata schema is enforced, and whether workspaces may override it.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationEnforcementsMetadataSchemaResponse> GetAdminOrganisationEnforcementsMetadataSchemaAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve Metadata Schema Enforcements<br/>
        /// Retrieve whether the user API key metadata schema is enforced, and whether workspaces may override it.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationEnforcementsMetadataSchemaResponse>> GetAdminOrganisationEnforcementsMetadataSchemaAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}