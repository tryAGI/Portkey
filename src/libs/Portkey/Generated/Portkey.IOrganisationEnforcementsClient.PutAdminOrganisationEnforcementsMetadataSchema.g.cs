#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEnforcementsClient
    {
        /// <summary>
        /// Update Metadata Schema Enforcements<br/>
        /// Update metadata schema enforcement. Only the fields you send are changed, and at least one field is required. Disabling `user_key_metadata` also disables `user_key_metadata_override`, and the override cannot be enabled while enforcement is off. Changes apply to workspaces that have not overridden them.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaResponse> PutAdminOrganisationEnforcementsMetadataSchemaAsync(

            global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Metadata Schema Enforcements<br/>
        /// Update metadata schema enforcement. Only the fields you send are changed, and at least one field is required. Disabling `user_key_metadata` also disables `user_key_metadata_override`, and the override cannot be enabled while enforcement is off. Changes apply to workspaces that have not overridden them.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaResponse>> PutAdminOrganisationEnforcementsMetadataSchemaAsResponseAsync(

            global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Metadata Schema Enforcements<br/>
        /// Update metadata schema enforcement. Only the fields you send are changed, and at least one field is required. Disabling `user_key_metadata` also disables `user_key_metadata_override`, and the override cannot be enabled while enforcement is off. Changes apply to workspaces that have not overridden them.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="userKeyMetadata">
        /// Enforce the user API key metadata schema.
        /// </param>
        /// <param name="userKeyMetadataOverride">
        /// Allow workspaces to override the metadata schema.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaResponse> PutAdminOrganisationEnforcementsMetadataSchemaAsync(
            int? userKeyMetadata = default,
            int? userKeyMetadataOverride = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}