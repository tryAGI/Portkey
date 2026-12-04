
#nullable enable

namespace Portkey
{
    /// <summary>
    /// Send either `email` or `verification_code`.
    /// </summary>
    public sealed partial class CreateAdminOrganisationAuthSettingsDomainsVerifyRequest
    {
        /// <summary>
        /// Address on the domain that should receive the code.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// Code received by email.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verification_code")]
        public string? VerificationCode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsDomainsVerifyRequest" /> class.
        /// </summary>
        /// <param name="email">
        /// Address on the domain that should receive the code.
        /// </param>
        /// <param name="verificationCode">
        /// Code received by email.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAdminOrganisationAuthSettingsDomainsVerifyRequest(
            string? email,
            string? verificationCode)
        {
            this.Email = email;
            this.VerificationCode = verificationCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAdminOrganisationAuthSettingsDomainsVerifyRequest" /> class.
        /// </summary>
        public CreateAdminOrganisationAuthSettingsDomainsVerifyRequest()
        {
        }

    }
}