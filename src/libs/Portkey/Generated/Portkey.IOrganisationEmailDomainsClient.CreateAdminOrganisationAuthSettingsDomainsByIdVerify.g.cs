#nullable enable

namespace Portkey
{
    public partial interface IOrganisationEmailDomainsClient
    {
        /// <summary>
        /// Verify Email Domain<br/>
        /// Verify ownership of a domain using a one-time code. Verification takes two calls:<br/>
        /// 1. Send `email` (an address on the domain) to receive a verification code. Resend requests are rate limited.<br/>
        /// 2. Send the received `verification_code` to complete verification. Codes expire after a limited time.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CreateAdminOrganisationAuthSettingsDomainsByIdVerifyAsync(
            global::System.Guid id,

            global::Portkey.CreateAdminOrganisationAuthSettingsDomainsVerifyRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Verify Email Domain<br/>
        /// Verify ownership of a domain using a one-time code. Verification takes two calls:<br/>
        /// 1. Send `email` (an address on the domain) to receive a verification code. Resend requests are rate limited.<br/>
        /// 2. Send the received `verification_code` to complete verification. Codes expire after a limited time.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<string>> CreateAdminOrganisationAuthSettingsDomainsByIdVerifyAsResponseAsync(
            global::System.Guid id,

            global::Portkey.CreateAdminOrganisationAuthSettingsDomainsVerifyRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Verify Email Domain<br/>
        /// Verify ownership of a domain using a one-time code. Verification takes two calls:<br/>
        /// 1. Send `email` (an address on the domain) to receive a verification code. Resend requests are rate limited.<br/>
        /// 2. Send the received `verification_code` to complete verification. Codes expire after a limited time.<br/>
        /// Requires an organisation API key with the `organisation_auth.update` scope.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="email">
        /// Address on the domain that should receive the code.
        /// </param>
        /// <param name="verificationCode">
        /// Code received by email.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> CreateAdminOrganisationAuthSettingsDomainsByIdVerifyAsync(
            global::System.Guid id,
            string? email = default,
            string? verificationCode = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}