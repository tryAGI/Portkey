
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationAuthSettingsScimMappingsRole
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        Manager,
        /// <summary>
        ///
        /// </summary>
        Member,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationAuthSettingsScimMappingsRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationAuthSettingsScimMappingsRole value)
        {
            return value switch
            {
                GetAdminOrganisationAuthSettingsScimMappingsRole.Admin => "admin",
                GetAdminOrganisationAuthSettingsScimMappingsRole.Manager => "manager",
                GetAdminOrganisationAuthSettingsScimMappingsRole.Member => "member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationAuthSettingsScimMappingsRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => GetAdminOrganisationAuthSettingsScimMappingsRole.Admin,
                "manager" => GetAdminOrganisationAuthSettingsScimMappingsRole.Manager,
                "member" => GetAdminOrganisationAuthSettingsScimMappingsRole.Member,
                _ => null,
            };
        }
    }
}