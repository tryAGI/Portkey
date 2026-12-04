
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAdminOrganisationAuthSettingsDomainsRequest
    {
        /// <summary>
        /// Domain to add, for example `@example.com`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Domain { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsDomainsRequest" /> class.
        /// </summary>
        /// <param name="domain">
        /// Domain to add, for example `@example.com`.
        /// </param>
        /// <param name="allowSubdomains">
        /// Set to `1` to also accept subdomains.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAdminOrganisationAuthSettingsDomainsRequest(
            string domain,
            int? allowSubdomains)
        {
            this.Domain = domain ?? throw new global::System.ArgumentNullException(nameof(domain));
            this.AllowSubdomains = allowSubdomains;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsDomainsRequest" /> class.
        /// </summary>
        public CreateAdminOrganisationAuthSettingsDomainsRequest()
        {
        }

    }
}