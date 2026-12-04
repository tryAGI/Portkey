
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAdminOrganisationAuthSettingsScimMappingsRequestRole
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
    public static class CreateAdminOrganisationAuthSettingsScimMappingsRequestRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAdminOrganisationAuthSettingsScimMappingsRequestRole value)
        {
            return value switch
            {
                CreateAdminOrganisationAuthSettingsScimMappingsRequestRole.Admin => "admin",
                CreateAdminOrganisationAuthSettingsScimMappingsRequestRole.Manager => "manager",
                CreateAdminOrganisationAuthSettingsScimMappingsRequestRole.Member => "member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAdminOrganisationAuthSettingsScimMappingsRequestRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => CreateAdminOrganisationAuthSettingsScimMappingsRequestRole.Admin,
                "manager" => CreateAdminOrganisationAuthSettingsScimMappingsRequestRole.Manager,
                "member" => CreateAdminOrganisationAuthSettingsScimMappingsRequestRole.Member,
                _ => null,
            };
        }
    }
}