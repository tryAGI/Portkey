
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationAuthSettingsScimMappingsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationAuthSettingsScimMappingsResponseObjectJsonConverter))]
        public global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mappings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponseMapping> Mappings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TotalCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Page { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page_size")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int PageSize { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsScimMappingsResponse" /> class.
        /// </summary>
        /// <param name="mappings"></param>
        /// <param name="totalCount"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <param name="object"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationAuthSettingsScimMappingsResponse(
            global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponseMapping> mappings,
            int totalCount,
            int page,
            int pageSize,
            global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponseObject @object)
        {
            this.Object = @object;
            this.Mappings = mappings ?? throw new global::System.ArgumentNullException(nameof(mappings));
            this.TotalCount = totalCount;
            this.Page = page;
            this.PageSize = pageSize;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationAuthSettingsScimMappingsResponse" /> class.
        /// </summary>
        public GetAdminOrganisationAuthSettingsScimMappingsResponse()
        {
        }

    }
}