
#nullable enable

namespace Portkey
{
    /// <summary>
    /// Encryption configuration, or `null` to clear.
    /// </summary>
    public sealed partial class PutAdminOrganisationSecuritySettingsEncryptionRequestEncryptionSettings
    {
        /// <summary>
        /// AWS region of the KMS key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// ARN of the KMS key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key_arn")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string KeyArn { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsEncryptionRequestEncryptionSettings" /> class.
        /// </summary>
        /// <param name="region">
        /// AWS region of the KMS key.
        /// </param>
        /// <param name="keyArn">
        /// ARN of the KMS key.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationSecuritySettingsEncryptionRequestEncryptionSettings(
            string region,
            string keyArn)
        {
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.KeyArn = keyArn ?? throw new global::System.ArgumentNullException(nameof(keyArn));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationSecuritySettingsEncryptionRequestEncryptionSettings" /> class.
        /// </summary>
        public PutAdminOrganisationSecuritySettingsEncryptionRequestEncryptionSettings()
        {
        }

    }
}