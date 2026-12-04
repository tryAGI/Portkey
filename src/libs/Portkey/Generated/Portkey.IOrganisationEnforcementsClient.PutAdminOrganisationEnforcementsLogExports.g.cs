#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEnforcementsClient
    {
        /// <summary>
        /// Update Log Export Enforcements<br/>
        /// Replace the list of log fields excluded from exports. The list is replaced as a whole rather than merged, so send the complete list; send `[]` or `null` to deny nothing. Duplicates are ignored. Changes apply to workspaces that have not overridden their export settings.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponse> PutAdminOrganisationEnforcementsLogExportsAsync(

            global::Portkey.PutAdminOrganisationEnforcementsLogExportsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Log Export Enforcements<br/>
        /// Replace the list of log fields excluded from exports. The list is replaced as a whole rather than merged, so send the complete list; send `[]` or `null` to deny nothing. Duplicates are ignored. Changes apply to workspaces that have not overridden their export settings.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponse>> PutAdminOrganisationEnforcementsLogExportsAsResponseAsync(

            global::Portkey.PutAdminOrganisationEnforcementsLogExportsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Log Export Enforcements<br/>
        /// Replace the list of log fields excluded from exports. The list is replaced as a whole rather than merged, so send the complete list; send `[]` or `null` to deny nothing. Duplicates are ignored. Changes apply to workspaces that have not overridden their export settings.<br/>
        /// Requires an organisation API key with the `organisation_enforcements.update` scope.
        /// </summary>
        /// <param name="deniedFields">
        /// Log fields that may not be exported.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponse> PutAdminOrganisationEnforcementsLogExportsAsync(
            global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsLogExportsRequestDeniedField>? deniedFields = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}