
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope
    {
        /// <summary>
        ///
        /// </summary>
        AgentsInvoke,
        /// <summary>
        ///
        /// </summary>
        CompletionsWrite,
        /// <summary>
        ///
        /// </summary>
        LogsWrite,
        /// <summary>
        ///
        /// </summary>
        McpInvoke,
        /// <summary>
        ///
        /// </summary>
        PromptsRender,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope value)
        {
            return value switch
            {
                GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.AgentsInvoke => "agents.invoke",
                GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.CompletionsWrite => "completions.write",
                GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.LogsWrite => "logs.write",
                GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.McpInvoke => "mcp.invoke",
                GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.PromptsRender => "prompts.render",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope? ToEnum(string value)
        {
            return value switch
            {
                "agents.invoke" => GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.AgentsInvoke,
                "completions.write" => GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.CompletionsWrite,
                "logs.write" => GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.LogsWrite,
                "mcp.invoke" => GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.McpInvoke,
                "prompts.render" => GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.PromptsRender,
                _ => null,
            };
        }
    }
}