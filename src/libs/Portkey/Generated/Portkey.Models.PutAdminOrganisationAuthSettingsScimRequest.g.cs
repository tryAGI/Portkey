
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationAuthSettingsScimRequest
    {
        /// <summary>
        /// Enable or disable SCIM.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_enabled")]
        public bool? ScimEnabled { get; set; }

        /// <summary>
        /// Workspace prefix and role separator used to map SCIM groups onto workspaces.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_settings")]
        public object? ScimSettings { get; set; }

        /// <summary>
        /// Restrict sign-in to SCIM-provisioned users. SCIM must be enabled, either already or in the same request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_only_scim")]
        public bool? UseOnlyScim { get; set; }

        /// <summary>
        /// Organisation-level SCIM-only sign-in restriction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_only_scim_org")]
        public bool? UseOnlyScimOrg { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsScimRequest" /> class.
        /// </summary>
        /// <param name="scimEnabled">
        /// Enable or disable SCIM.
        /// </param>
        /// <param name="scimSettings">
        /// Workspace prefix and role separator used to map SCIM groups onto workspaces.
        /// </param>
        /// <param name="useOnlyScim">
        /// Restrict sign-in to SCIM-provisioned users. SCIM must be enabled, either already or in the same request.
        /// </param>
        /// <param name="useOnlyScimOrg">
        /// Organisation-level SCIM-only sign-in restriction.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationAuthSettingsScimRequest(
            bool? scimEnabled,
            object? scimSettings,
            bool? useOnlyScim,
            bool? useOnlyScimOrg)
        {
            this.ScimEnabled = scimEnabled;
            this.ScimSettings = scimSettings;
            this.UseOnlyScim = useOnlyScim;
            this.UseOnlyScimOrg = useOnlyScimOrg;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationAuthSettingsScimRequest" /> class.
        /// </summary>
        public PutAdminOrganisationAuthSettingsScimRequest()
        {
        }

    }
}