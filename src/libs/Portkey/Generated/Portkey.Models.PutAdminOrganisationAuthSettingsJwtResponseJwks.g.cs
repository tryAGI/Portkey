
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsJwtResponseJwks
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keys")]
        public global::System.Collections.Generic.IList<object>? Keys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsJwtResponseJwks" /> class.
        /// </summary>
        /// <param name="keys"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsJwtResponseJwks(
            global::System.Collections.Generic.IList<object>? keys)
        {
            this.Keys = keys;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsJwtResponseJwks" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsJwtResponseJwks()
        {
        }

    }
}