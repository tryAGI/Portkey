
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAdminOrganisationEnforcementsLogExportsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.GetAdminOrganisationEnforcementsLogExportsResponseObjectJsonConverter))]
        public global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponseObject Object { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("denied_fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponseDeniedField> DeniedFields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationEnforcementsLogExportsResponse" /> class.
        /// </summary>
        /// <param name="deniedFields"></param>
        /// <param name="object"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAdminOrganisationEnforcementsLogExportsResponse(
            global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponseDeniedField> deniedFields,
            global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponseObject @object)
        {
            this.Object = @object;
            this.DeniedFields = deniedFields ?? throw new global::System.ArgumentNullException(nameof(deniedFields));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAdminOrganisationEnforcementsLogExportsResponse" /> class.
        /// </summary>
        public GetAdminOrganisationEnforcementsLogExportsResponse()
        {
        }

    }
}