
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole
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
    public static class GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole value)
        {
            return value switch
            {
                GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole.Admin => "admin",
                GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole.Manager => "manager",
                GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole.Member => "member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole.Admin,
                "manager" => GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole.Manager,
                "member" => GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole.Member,
                _ => null,
            };
        }
    }
}