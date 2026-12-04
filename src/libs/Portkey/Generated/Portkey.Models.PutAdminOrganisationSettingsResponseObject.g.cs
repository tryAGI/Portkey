
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationSettingsResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationSettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationSettingsResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationSettingsResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationSettingsResponseObject.OrganisationSettings => "organisation_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationSettingsResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_settings" => PutAdminOrganisationSettingsResponseObject.OrganisationSettings,
                _ => null,
            };
        }
    }
}