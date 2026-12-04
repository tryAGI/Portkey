
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutAdminOrganisationEnforcementsLogExportsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.PutAdminOrganisationEnforcementsLogExportsResponseObjectJsonConverter))]
        public global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("denied_fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponseDeniedField> DeniedFields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsLogExportsResponse" /> class.
        /// </summary>
        /// <param name="deniedFields"></param>
        /// <param name="object"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutAdminOrganisationEnforcementsLogExportsResponse(
            global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponseDeniedField> deniedFields,
            global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponseObject @object)
        {
            this.Object = @object;
            this.DeniedFields = deniedFields ?? throw new global::System.ArgumentNullException(nameof(deniedFields));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutAdminOrganisationEnforcementsLogExportsResponse" /> class.
        /// </summary>
        public PutAdminOrganisationEnforcementsLogExportsResponse()
        {
        }

    }
}