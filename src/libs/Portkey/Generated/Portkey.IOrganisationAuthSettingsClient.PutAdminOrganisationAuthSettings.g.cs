#nullable enable

namespace Portkey
{
    public partial interface IOrganisationAuthSettingsClient
    {
        /// <summary>
        /// Update Organisation Auth Settings<br/>
        /// Update sign-in settings. Only the fields you send are changed, and at least one field is required.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationAuthSettingsResponse> PutAdminOrganisationAuthSettingsAsync(

            global::Portkey.PutAdminOrganisationAuthSettingsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Organisation Auth Settings<br/>
        /// Update sign-in settings. Only the fields you send are changed, and at least one field is required.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationAuthSettingsResponse>> PutAdminOrganisationAuthSettingsAsResponseAsync(

            global::Portkey.PutAdminOrganisationAuthSettingsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Organisation Auth Settings<br/>
        /// Update sign-in settings. Only the fields you send are changed, and at least one field is required.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="isEmailEnabled">
        /// Enable email sign-in.
        /// </param>
        /// <param name="isSocialEnabled">
        /// Enable social sign-in.
        /// </param>
        /// <param name="isSsoEnabled">
        /// Enable SSO sign-in.
        /// </param>
        /// <param name="disableAutoProvisionUser">
        /// Disable automatic user provisioning on first sign-in.
        /// </param>
        /// <param name="oauthPattern">
        /// OAuth group provisioning pattern.
        /// </param>
        /// <param name="sessionSettings">
        /// Session settings object.
        /// </param>
        /// <param name="ssoSettings">
        /// SSO provider configuration. `oidc_settings` is accepted as a deprecated alias for this field; send only one of the two.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationAuthSettingsResponse> PutAdminOrganisationAuthSettingsAsync(
            bool? isEmailEnabled = default,
            bool? isSocialEnabled = default,
            bool? isSsoEnabled = default,
            bool? disableAutoProvisionUser = default,
            string? oauthPattern = default,
            object? sessionSettings = default,
            global::Portkey.PutAdminOrganisationAuthSettingsRequestSsoSettings? ssoSettings = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}