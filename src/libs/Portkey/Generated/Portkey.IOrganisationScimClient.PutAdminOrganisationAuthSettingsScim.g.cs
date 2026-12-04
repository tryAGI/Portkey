#nullable enable

namespace Portkey
{
    public partial interface IOrganisationScimClient
    {
        /// <summary>
        /// Update SCIM Settings<br/>
        /// Enable or disable SCIM, configure how SCIM groups map onto workspaces, and restrict sign-in to SCIM-provisioned users. At least one field is required.<br/>
        /// Enabling SCIM generates a token that is returned **once** in this response. Disabling SCIM revokes the token and clears the SCIM-only restrictions.<br/>
        /// Available on plans that include SCIM.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationAuthSettingsScimResponse> PutAdminOrganisationAuthSettingsScimAsync(

            global::Portkey.PutAdminOrganisationAuthSettingsScimRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update SCIM Settings<br/>
        /// Enable or disable SCIM, configure how SCIM groups map onto workspaces, and restrict sign-in to SCIM-provisioned users. At least one field is required.<br/>
        /// Enabling SCIM generates a token that is returned **once** in this response. Disabling SCIM revokes the token and clears the SCIM-only restrictions.<br/>
        /// Available on plans that include SCIM.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationAuthSettingsScimResponse>> PutAdminOrganisationAuthSettingsScimAsResponseAsync(

            global::Portkey.PutAdminOrganisationAuthSettingsScimRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update SCIM Settings<br/>
        /// Enable or disable SCIM, configure how SCIM groups map onto workspaces, and restrict sign-in to SCIM-provisioned users. At least one field is required.<br/>
        /// Enabling SCIM generates a token that is returned **once** in this response. Disabling SCIM revokes the token and clears the SCIM-only restrictions.<br/>
        /// Available on plans that include SCIM.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="scimEnabled">
        /// Enable or disable SCIM.
        /// </param>
        /// <param name="scimSettings">
        /// Workspace prefix and role separator used to map SCIM groups onto workspaces.
        /// </param>
        /// <param name="useOnlyScim">
        /// Restrict sign-in to SCIM-provisioned users. SCIM must be enabled, either already or in the same request.
        /// </param>
        /// <param name="useOnlyScimOrg">
        /// Organisation-level SCIM-only sign-in restriction.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationAuthSettingsScimResponse> PutAdminOrganisationAuthSettingsScimAsync(
            bool? scimEnabled = default,
            object? scimSettings = default,
            bool? useOnlyScim = default,
            bool? useOnlyScimOrg = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}