
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAdminOrganisationAuthSettingsScimMappingsResponseRole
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
    public static class CreateAdminOrganisationAuthSettingsScimMappingsResponseRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAdminOrganisationAuthSettingsScimMappingsResponseRole value)
        {
            return value switch
            {
                CreateAdminOrganisationAuthSettingsScimMappingsResponseRole.Admin => "admin",
                CreateAdminOrganisationAuthSettingsScimMappingsResponseRole.Manager => "manager",
                CreateAdminOrganisationAuthSettingsScimMappingsResponseRole.Member => "member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAdminOrganisationAuthSettingsScimMappingsResponseRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => CreateAdminOrganisationAuthSettingsScimMappingsResponseRole.Admin,
                "manager" => CreateAdminOrganisationAuthSettingsScimMappingsResponseRole.Manager,
                "member" => CreateAdminOrganisationAuthSettingsScimMappingsResponseRole.Member,
                _ => null,
            };
        }
    }
}