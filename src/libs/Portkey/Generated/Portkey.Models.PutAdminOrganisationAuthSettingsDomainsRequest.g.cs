
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsDomainsRequest
    {
        /// <summary>
        /// Automatically sign in users with an email on this domain.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_auto_signin")]
        public bool? IsAutoSignin { get; set; }

        /// <summary>
        /// Set to `1` to also accept subdomains.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_subdomains")]
        public int? AllowSubdomains { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsDomainsRequest" /> class.
        /// </summary>
        /// <param name="isAutoSignin">
        /// Automatically sign in users with an email on this domain.
        /// </param>
        /// <param name="allowSubdomains">
        /// Set to `1` to also accept subdomains.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsDomainsRequest(
            bool? isAutoSignin,
            int? allowSubdomains)
        {
            this.IsAutoSignin = isAutoSignin;
            this.AllowSubdomains = allowSubdomains;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsDomainsRequest" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsDomainsRequest()
        {
        }

    }
}