
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationAuthSettingsScimMappingsRequestRole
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
    public static class PutAdminOrganisationAuthSettingsScimMappingsRequestRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationAuthSettingsScimMappingsRequestRole value)
        {
            return value switch
            {
                PutAdminOrganisationAuthSettingsScimMappingsRequestRole.Admin => "admin",
                PutAdminOrganisationAuthSettingsScimMappingsRequestRole.Manager => "manager",
                PutAdminOrganisationAuthSettingsScimMappingsRequestRole.Member => "member",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationAuthSettingsScimMappingsRequestRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => PutAdminOrganisationAuthSettingsScimMappingsRequestRole.Admin,
                "manager" => PutAdminOrganisationAuthSettingsScimMappingsRequestRole.Manager,
                "member" => PutAdminOrganisationAuthSettingsScimMappingsRequestRole.Member,
                _ => null,
            };
        }
    }
}