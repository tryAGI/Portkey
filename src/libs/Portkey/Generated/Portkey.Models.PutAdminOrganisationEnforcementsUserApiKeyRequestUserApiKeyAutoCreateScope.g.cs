
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope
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
    public static class PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope value)
        {
            return value switch
            {
                PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.AgentsInvoke => "agents.invoke",
                PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.CompletionsWrite => "completions.write",
                PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.LogsWrite => "logs.write",
                PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.McpInvoke => "mcp.invoke",
                PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.PromptsRender => "prompts.render",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope? ToEnum(string value)
        {
            return value switch
            {
                "agents.invoke" => PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.AgentsInvoke,
                "completions.write" => PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.CompletionsWrite,
                "logs.write" => PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.LogsWrite,
                "mcp.invoke" => PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.McpInvoke,
                "prompts.render" => PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope.PromptsRender,
                _ => null,
            };
        }
    }
}