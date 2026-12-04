
#nullable enable

namespace Portkey
{
    /// <summary>
    /// SSO protocol.
    /// </summary>
    public enum PutAdminOrganisationAuthSettingsRequestSsoSettingsType
    {
        /// <summary>
        ///
        /// </summary>
        Oidc,
        /// <summary>
        ///
        /// </summary>
        Saml,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationAuthSettingsRequestSsoSettingsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationAuthSettingsRequestSsoSettingsType value)
        {
            return value switch
            {
                PutAdminOrganisationAuthSettingsRequestSsoSettingsType.Oidc => "oidc",
                PutAdminOrganisationAuthSettingsRequestSsoSettingsType.Saml => "saml",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationAuthSettingsRequestSsoSettingsType? ToEnum(string value)
        {
            return value switch
            {
                "oidc" => PutAdminOrganisationAuthSettingsRequestSsoSettingsType.Oidc,
                "saml" => PutAdminOrganisationAuthSettingsRequestSsoSettingsType.Saml,
                _ => null,
            };
        }
    }
}