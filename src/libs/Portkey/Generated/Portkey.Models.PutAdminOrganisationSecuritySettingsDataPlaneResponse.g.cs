
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationSecuritySettingsDataPlaneResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationSecuritySettingsDataPlaneResponseObjectJsonConverter))]
        public global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObject Object { get; set; }

        /// <summary>
        /// Null when the setting has never been written for this organisation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("blockInlineConfig")]
        public bool? BlockInlineConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsDataPlaneResponse" /> class.
        /// </summary>
        /// <param name="object"></param>
        /// <param name="blockInlineConfig">
        /// Null when the setting has never been written for this organisation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationSecuritySettingsDataPlaneResponse(
            global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObject @object,
            bool? blockInlineConfig)
        {
            this.Object = @object;
            this.BlockInlineConfig = blockInlineConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsDataPlaneResponse" /> class.
        /// </summary>
        public PutAdminOrganisationSecuritySettingsDataPlaneResponse()
        {
        }

    }
}