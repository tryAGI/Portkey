#nullable enable

namespace Portkey
{
    public partial interface IOrganisationSecuritySettingsClient
    {
        /// <summary>
        /// Update Encryption Settings<br/>
        /// Set or clear the KMS envelope-encryption configuration. The configuration is replaced as a whole: `region` and `key_arn` must both be provided. Send `encryption_settings: null` to clear it.<br/>
        /// Available on Enterprise plans.<br/>
        /// Requires an organisation API key with the `organisation_security.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponse> PutAdminOrganisationSecuritySettingsEncryptionAsync(

            global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Encryption Settings<br/>
        /// Set or clear the KMS envelope-encryption configuration. The configuration is replaced as a whole: `region` and `key_arn` must both be provided. Send `encryption_settings: null` to clear it.<br/>
        /// Available on Enterprise plans.<br/>
        /// Requires an organisation API key with the `organisation_security.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponse>> PutAdminOrganisationSecuritySettingsEncryptionAsResponseAsync(

            global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Encryption Settings<br/>
        /// Set or clear the KMS envelope-encryption configuration. The configuration is replaced as a whole: `region` and `key_arn` must both be provided. Send `encryption_settings: null` to clear it.<br/>
        /// Available on Enterprise plans.<br/>
        /// Requires an organisation API key with the `organisation_security.update` scope.
        /// </summary>
        /// <param name="encryptionSettings">
        /// Encryption configuration, or `null` to clear.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponse> PutAdminOrganisationSecuritySettingsEncryptionAsync(
            global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionRequestEncryptionSettings? encryptionSettings = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}