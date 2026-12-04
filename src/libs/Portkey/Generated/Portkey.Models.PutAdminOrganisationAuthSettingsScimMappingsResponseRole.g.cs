
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationAuthSettingsScimMappingsResponseRole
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
    public static class PutAdminOrganisationAuthSettingsScimMappingsResponseRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationAuthSettingsScimMappingsResponseRole value)
        {
            return value switch
            {
                PutAdminOrganisationAuthSettingsScimMappingsResponseRole.Admin => "admin",
                PutAdminOrganisationAuthSettingsScimMappingsResponseRole.Manager => "manager",
                PutAdminOrganisationAuthSettingsScimMappingsResponseRole.Member => "member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationAuthSettingsScimMappingsResponseRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => PutAdminOrganisationAuthSettingsScimMappingsResponseRole.Admin,
                "manager" => PutAdminOrganisationAuthSettingsScimMappingsResponseRole.Manager,
                "member" => PutAdminOrganisationAuthSettingsScimMappingsResponseRole.Member,
                _ => null,
            };
        }
    }
}