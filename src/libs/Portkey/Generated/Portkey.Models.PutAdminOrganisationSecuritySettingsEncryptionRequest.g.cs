
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationSecuritySettingsEncryptionRequest
    {
        /// <summary>
        /// Encryption configuration, or `null` to clear.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encryption_settings")]
        public global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionRequestEncryptionSettings? EncryptionSettings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsEncryptionRequest" /> class.
        /// </summary>
        /// <param name="encryptionSettings">
        /// Encryption configuration, or `null` to clear.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationSecuritySettingsEncryptionRequest(
            global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionRequestEncryptionSettings? encryptionSettings)
        {
            this.EncryptionSettings = encryptionSettings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsEncryptionRequest" /> class.
        /// </summary>
        public PutAdminOrganisationSecuritySettingsEncryptionRequest()
        {
        }

    }
}