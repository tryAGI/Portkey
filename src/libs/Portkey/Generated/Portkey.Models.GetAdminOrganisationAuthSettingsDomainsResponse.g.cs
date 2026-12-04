
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationAuthSettingsDomainsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationAuthSettingsDomainsResponseObjectJsonConverter))]
        public global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domains")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponseDomain> Domains { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsDomainsResponse" /> class.
        /// </summary>
        /// <param name="domains"></param>
        /// <param name="object"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationAuthSettingsDomainsResponse(
            global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponseDomain> domains,
            global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponseObject @object)
        {
            this.Object = @object;
            this.Domains = domains ?? throw new global::System.ArgumentNullException(nameof(domains));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsDomainsResponse" /> class.
        /// </summary>
        public GetAdminOrganisationAuthSettingsDomainsResponse()
        {
        }

    }
}