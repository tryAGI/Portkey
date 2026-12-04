
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope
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
    public static class PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope value)
        {
            return value switch
            {
                PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.AgentsInvoke => "agents.invoke",
                PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.CompletionsWrite => "completions.write",
                PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.LogsWrite => "logs.write",
                PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.McpInvoke => "mcp.invoke",
                PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.PromptsRender => "prompts.render",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope? ToEnum(string value)
        {
            return value switch
            {
                "agents.invoke" => PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.AgentsInvoke,
                "completions.write" => PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.CompletionsWrite,
                "logs.write" => PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.LogsWrite,
                "mcp.invoke" => PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.McpInvoke,
                "prompts.render" => PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope.PromptsRender,
                _ => null,
            };
        }
    }
}