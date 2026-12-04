
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationEnforcementsUserApiKeyResponseObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganisationUserApiKeyEnforcements,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationEnforcementsUserApiKeyResponseObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationEnforcementsUserApiKeyResponseObject value)
        {
            return value switch
            {
                GetAdminOrganisationEnforcementsUserApiKeyResponseObject.OrganisationUserApiKeyEnforcements => "organisation_user_api_key_enforcements",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationEnforcementsUserApiKeyResponseObject? ToEnum(string value)
        {
            return value switch
            {
                "organisation_user_api_key_enforcements" => GetAdminOrganisationEnforcementsUserApiKeyResponseObject.OrganisationUserApiKeyEnforcements,
                _ => null,
            };
        }
    }
}