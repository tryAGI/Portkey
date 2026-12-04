
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAdminOrganisationAuthSettingsDomainsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.CreateAdminOrganisationAuthSettingsDomainsResponseObjectJsonConverter))]
        public global::Portkey.CreateAdminOrganisationAuthSettingsDomainsResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsDomainsResponse" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="object"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAdminOrganisationAuthSettingsDomainsResponse(
            string id,
            global::Portkey.CreateAdminOrganisationAuthSettingsDomainsResponseObject @object)
        {
            this.Object = @object;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsDomainsResponse" /> class.
        /// </summary>
        public CreateAdminOrganisationAuthSettingsDomainsResponse()
        {
        }

    }
}