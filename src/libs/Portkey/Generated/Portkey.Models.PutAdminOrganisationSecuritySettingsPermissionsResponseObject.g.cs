
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationSecuritySettingsPermissionsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationSecurityPermissions,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationSecuritySettingsPermissionsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationSecuritySettingsPermissionsResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationSecuritySettingsPermissionsResponseObject.OrganisationSecurityPermissions => "organisation_security_permissions",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationSecuritySettingsPermissionsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_security_permissions" => PutAdminOrganisationSecuritySettingsPermissionsResponseObject.OrganisationSecurityPermissions,
                _ => null,
            };
        }
    }
}