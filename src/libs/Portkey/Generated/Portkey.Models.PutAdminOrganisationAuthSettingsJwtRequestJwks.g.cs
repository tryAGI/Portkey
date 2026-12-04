
#nullable enable

namespace Portkey
{
    /// <summary>
    /// Inline JWKS document. Must contain only public keys, including at least one RS256 key. Send `null` to clear.
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsJwtRequestJwks
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}