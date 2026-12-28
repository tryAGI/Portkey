#nullable enable

namespace Portkey
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// Reveal API Key<br/>
        /// Returns an API key with its raw, unmasked `key` value. `GET /api-keys/{id}` always returns a masked value.<br/>
        /// Only signed-in users with `update` permission on that key type can reveal a key. Workspace-user keys can be revealed only by their owner. Requests authenticated with an API key or OAuth token are rejected with `403`.<br/>
        /// Each reveal is recorded in the audit logs with the API key ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.ApiKeyObject> CreateKeysByIdRevealAsync(
            global::System.Guid id,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Reveal API Key<br/>
        /// Returns an API key with its raw, unmasked `key` value. `GET /api-keys/{id}` always returns a masked value.<br/>
        /// Only signed-in users with `update` permission on that key type can reveal a key. Workspace-user keys can be revealed only by their owner. Requests authenticated with an API key or OAuth token are rejected with `403`.<br/>
        /// Each reveal is recorded in the audit logs with the API key ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.ApiKeyObject>> CreateKeysByIdRevealAsResponseAsync(
            global::System.Guid id,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}