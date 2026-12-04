
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationSecuritySettingsPermissionsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationSecurityPermissions,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationSecuritySettingsPermissionsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationSecuritySettingsPermissionsResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationSecuritySettingsPermissionsResponseObject.OrganisationSecurityPermissions => "organisation_security_permissions",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationSecuritySettingsPermissionsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_security_permissions" => GetAdminOrganisationSecuritySettingsPermissionsResponseObject.OrganisationSecurityPermissions,
                _ => null,
            };
        }
    }
}