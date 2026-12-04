#nullable enable

namespace Portkey
{
    public partial interface IOrganisationAuthSettingsClient
    {
        /// <summary>
        /// Update JWT Settings<br/>
        /// Configure how JWT bearer tokens are verified, using either a remote JWKS URL or an inline public JWKS. At least one of `jwks_url` or `jwks` is required.<br/>
        /// Available on plans that include JWT authentication.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationAuthSettingsJwtResponse> PutAdminOrganisationAuthSettingsJwtAsync(

            global::Portkey.PutAdminOrganisationAuthSettingsJwtRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update JWT Settings<br/>
        /// Configure how JWT bearer tokens are verified, using either a remote JWKS URL or an inline public JWKS. At least one of `jwks_url` or `jwks` is required.<br/>
        /// Available on plans that include JWT authentication.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationAuthSettingsJwtResponse>> PutAdminOrganisationAuthSettingsJwtAsResponseAsync(

            global::Portkey.PutAdminOrganisationAuthSettingsJwtRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update JWT Settings<br/>
        /// Configure how JWT bearer tokens are verified, using either a remote JWKS URL or an inline public JWKS. At least one of `jwks_url` or `jwks` is required.<br/>
        /// Available on plans that include JWT authentication.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="jwksUrl">
        /// HTTPS URL of a remote JWKS endpoint.
        /// </param>
        /// <param name="jwks">
        /// Inline JWKS document. Must contain only public keys, including at least one RS256 key. Send `null` to clear.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationAuthSettingsJwtResponse> PutAdminOrganisationAuthSettingsJwtAsync(
            string? jwksUrl = default,
            object? jwks = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}