#nullable enable

namespace Portkey
{
    public partial interface IOrganisationSecuritySettingsClient
    {
        /// <summary>
        /// Update Security Permissions<br/>
        /// Update role-based permission flags. Only the flags you send are changed. Changes also apply to existing workspaces, except for permission groups that are delegated to workspaces through `workspace_overrides`.<br/>
        /// Set `workspace_overrides.&lt;group&gt;` to `true` to let workspaces manage that group, or `false` to keep the organisation authoritative. Groups you omit are unchanged.<br/>
        /// Requires an organisation API key with the `organisation_security.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsResponse> PutAdminOrganisationSecuritySettingsPermissionsAsync(

            global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Security Permissions<br/>
        /// Update role-based permission flags. Only the flags you send are changed. Changes also apply to existing workspaces, except for permission groups that are delegated to workspaces through `workspace_overrides`.<br/>
        /// Set `workspace_overrides.&lt;group&gt;` to `true` to let workspaces manage that group, or `false` to keep the organisation authoritative. Groups you omit are unchanged.<br/>
        /// Requires an organisation API key with the `organisation_security.update` scope.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Portkey.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.AutoSDKHttpResponse<global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsResponse>> PutAdminOrganisationSecuritySettingsPermissionsAsResponseAsync(

            global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsRequest request,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Security Permissions<br/>
        /// Update role-based permission flags. Only the flags you send are changed. Changes also apply to existing workspaces, except for permission groups that are delegated to workspaces through `workspace_overrides`.<br/>
        /// Set `workspace_overrides.&lt;group&gt;` to `true` to let workspaces manage that group, or `false` to keep the organisation authoritative. Groups you omit are unchanged.<br/>
        /// Requires an organisation API key with the `organisation_security.update` scope.
        /// </summary>
        /// <param name="membersViewApiKeys"></param>
        /// <param name="membersWriteApiKeys"></param>
        /// <param name="managersViewApiKeys"></param>
        /// <param name="managersWriteApiKeys"></param>
        /// <param name="membersViewVirtualKeys"></param>
        /// <param name="membersWriteVirtualKeys"></param>
        /// <param name="managersViewVirtualKeys"></param>
        /// <param name="managersWriteVirtualKeys"></param>
        /// <param name="membersViewLogs"></param>
        /// <param name="managersViewLogs"></param>
        /// <param name="organisationAdminsViewLogs"></param>
        /// <param name="membersViewLogMetadata"></param>
        /// <param name="managersViewLogMetadata"></param>
        /// <param name="organisationAdminsViewLogMetadata"></param>
        /// <param name="membersViewAnalytics"></param>
        /// <param name="managersViewAnalytics"></param>
        /// <param name="managersWriteWsUsers"></param>
        /// <param name="managersUpdateWs"></param>
        /// <param name="membersViewConfigs"></param>
        /// <param name="membersWriteConfigs"></param>
        /// <param name="managersViewConfigs"></param>
        /// <param name="managersWriteConfigs"></param>
        /// <param name="membersViewGuardrails"></param>
        /// <param name="membersWriteGuardrails"></param>
        /// <param name="managersViewGuardrails"></param>
        /// <param name="managersWriteGuardrails"></param>
        /// <param name="membersViewAllData"></param>
        /// <param name="managersViewAllData"></param>
        /// <param name="membersViewPrompts"></param>
        /// <param name="membersWritePrompts"></param>
        /// <param name="managersViewPrompts"></param>
        /// <param name="managersWritePrompts"></param>
        /// <param name="managersWriteWsIntegrations"></param>
        /// <param name="managersWriteWsMcpIntegrations"></param>
        /// <param name="managersWriteMcpServers"></param>
        /// <param name="workspaceOverrides">
        /// Delegate permission groups to workspaces. Send only the groups you want to change.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsResponse> PutAdminOrganisationSecuritySettingsPermissionsAsync(
            bool? membersViewApiKeys = default,
            bool? membersWriteApiKeys = default,
            bool? managersViewApiKeys = default,
            bool? managersWriteApiKeys = default,
            bool? membersViewVirtualKeys = default,
            bool? membersWriteVirtualKeys = default,
            bool? managersViewVirtualKeys = default,
            bool? managersWriteVirtualKeys = default,
            bool? membersViewLogs = default,
            bool? managersViewLogs = default,
            bool? organisationAdminsViewLogs = default,
            bool? membersViewLogMetadata = default,
            bool? managersViewLogMetadata = default,
            bool? organisationAdminsViewLogMetadata = default,
            bool? membersViewAnalytics = default,
            bool? managersViewAnalytics = default,
            bool? managersWriteWsUsers = default,
            bool? managersUpdateWs = default,
            bool? membersViewConfigs = default,
            bool? membersWriteConfigs = default,
            bool? managersViewConfigs = default,
            bool? managersWriteConfigs = default,
            bool? membersViewGuardrails = default,
            bool? membersWriteGuardrails = default,
            bool? managersViewGuardrails = default,
            bool? managersWriteGuardrails = default,
            bool? membersViewAllData = default,
            bool? managersViewAllData = default,
            bool? membersViewPrompts = default,
            bool? membersWritePrompts = default,
            bool? managersViewPrompts = default,
            bool? managersWritePrompts = default,
            bool? managersWriteWsIntegrations = default,
            bool? managersWriteWsMcpIntegrations = default,
            bool? managersWriteMcpServers = default,
            global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsRequestWorkspaceOverrides? workspaceOverrides = default,
            global::Portkey.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}