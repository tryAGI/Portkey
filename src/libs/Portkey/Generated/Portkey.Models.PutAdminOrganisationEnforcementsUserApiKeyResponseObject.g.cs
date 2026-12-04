
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationEnforcementsUserApiKeyResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationUserApiKeyEnforcements,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutAdminOrganisationEnforcementsUserApiKeyResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationEnforcementsUserApiKeyResponseObject value)
        {
            return value switch
            {
                PutAdminOrganisationEnforcementsUserApiKeyResponseObject.OrganisationUserApiKeyEnforcements => "organisation_user_api_key_enforcements",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationEnforcementsUserApiKeyResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_user_api_key_enforcements" => PutAdminOrganisationEnforcementsUserApiKeyResponseObject.OrganisationUserApiKeyEnforcements,
                _ => null,
            };
        }
    }
}