#nullable enable

namespace Portkey
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// Get API Keys<br/>
        /// Retrieves an API key. The key value is masked unless `reveal=true` is set.<br/>
        /// `reveal=true` returns the raw key only to signed-in users with `update` permission on that key type. Workspace-user keys can be revealed only by their owner. Requests authenticated with an API key or OAuth token, and callers without permission, get the masked value. Each reveal is recorded in the audit logs with the API key ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="reveal">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.ApiKeyObject> GetKeysByIdAsync(
            global::System.Guid id,
            bool? reveal = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get API Keys<br/>
        /// Retrieves an API key. The key value is masked unless `reveal=true` is set.<br/>
        /// `reveal=true` returns the raw key only to signed-in users with `update` permission on that key type. Workspace-user keys can be revealed only by their owner. Requests authenticated with an API key or OAuth token, and callers without permission, get the masked value. Each reveal is recorded in the audit logs with the API key ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="reveal">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.ApiKeyObject>> GetKeysByIdAsResponseAsync(
            global::System.Guid id,
            bool? reveal = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}