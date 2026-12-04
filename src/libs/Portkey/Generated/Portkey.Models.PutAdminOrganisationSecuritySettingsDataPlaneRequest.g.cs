
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationSecuritySettingsDataPlaneRequest
    {
        /// <summary>
        /// Reject requests that pass a config inline instead of referencing a saved config.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("blockInlineConfig")]
        public bool? BlockInlineConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsDataPlaneRequest" /> class.
        /// </summary>
        /// <param name="blockInlineConfig">
        /// Reject requests that pass a config inline instead of referencing a saved config.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationSecuritySettingsDataPlaneRequest(
            bool? blockInlineConfig)
        {
            this.BlockInlineConfig = blockInlineConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsDataPlaneRequest" /> class.
        /// </summary>
        public PutAdminOrganisationSecuritySettingsDataPlaneRequest()
        {
        }

    }
}