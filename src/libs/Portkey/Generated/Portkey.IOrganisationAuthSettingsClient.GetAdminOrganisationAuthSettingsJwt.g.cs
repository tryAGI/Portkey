#nullable enable

namespace Portkey
{
    public partial interface IOrganisationAuthSettingsClient
    {
        /// <summary>
        /// Retrieve JWT Settings<br/>
        /// Retrieve the JWKS URL and inline JWKS used to verify JWT bearer tokens.<br/>
        /// Requires an organisation API key with the `organisation_auth.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.GetAdminOrganisationAuthSettingsJwtResponse> GetAdminOrganisationAuthSettingsJwtAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve JWT Settings<br/>
        /// Retrieve the JWKS URL and inline JWKS used to verify JWT bearer tokens.<br/>
        /// Requires an organisation API key with the `organisation_auth.read` scope.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.GetAdminOrganisationAuthSettingsJwtResponse>> GetAdminOrganisationAuthSettingsJwtAsResponseAsync(
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}