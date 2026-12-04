
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationEnforcementsLogExportsRequest
    {
        /// <summary>
        /// Log fields that may not be exported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("denied_fields")]
        public global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsLogExportsRequestDeniedField>? DeniedFields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsLogExportsRequest" /> class.
        /// </summary>
        /// <param name="deniedFields">
        /// Log fields that may not be exported.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationEnforcementsLogExportsRequest(
            global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsLogExportsRequestDeniedField>? deniedFields)
        {
            this.DeniedFields = deniedFields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsLogExportsRequest" /> class.
        /// </summary>
        public PutAdminOrganisationEnforcementsLogExportsRequest()
        {
        }

    }
}