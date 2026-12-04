
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationAuthSettingsDomainsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationEmailDomainList,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationAuthSettingsDomainsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationAuthSettingsDomainsResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationAuthSettingsDomainsResponseObject.OrganisationEmailDomainList => "organisation_email_domain_list",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationAuthSettingsDomainsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_email_domain_list" => GetAdminOrganisationAuthSettingsDomainsResponseObject.OrganisationEmailDomainList,
                _ => null,
            };
        }
    }
}