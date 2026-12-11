
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApiKeyObject
    {
        /// <summary>
        /// Example: f47ac10b-58cc-4372-a567-0e02b2c3d479
        /// </summary>
        /// <example>f47ac10b-58cc-4372-a567-0e02b2c3d479</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        /// Example: Xk*******S4
        /// </summary>
        /// <example>Xk*******S4</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public string? Key { get; set; }

        /// <summary>
        /// Example: Development API Key
        /// </summary>
        /// <example>Development API Key</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Example: API key for development environment
        /// </summary>
        /// <example>API key for development environment</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Example: organisation-service
        /// </summary>
        /// <example>organisation-service</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.ApiKeyObjectTypeJsonConverter))]
        public global::Portkey.ApiKeyObjectType? Type { get; set; }

        /// <summary>
        /// Example: a1b2c3d4-e5f6-4a5b-8c7d-9e0f1a2b3c4d
        /// </summary>
        /// <example>a1b2c3d4-e5f6-4a5b-8c7d-9e0f1a2b3c4d</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("organisation_id")]
        public global::System.Guid? OrganisationId { get; set; }

        /// <summary>
        /// Example: ws-myworkspace
        /// </summary>
        /// <example>ws-myworkspace</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        public string? WorkspaceId { get; set; }

        /// <summary>
        /// Example: c3d4e5f6-a7b8-6c7d-0e1f-2a3b4c5d6e7f
        /// </summary>
        /// <example>c3d4e5f6-a7b8-6c7d-0e1f-2a3b4c5d6e7f</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public global::System.Guid? UserId { get; set; }

        /// <summary>
        /// Example: active
        /// </summary>
        /// <example>active</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.ApiKeyObjectStatusJsonConverter))]
        public global::Portkey.ApiKeyObjectStatus? Status { get; set; }

        /// <summary>
        /// Example: 2023-09-15T10:30:00Z
        /// </summary>
        /// <example>2023-09-15T10:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Example: 2023-09-15T10:30:00Z
        /// </summary>
        /// <example>2023-09-15T10:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_updated_at")]
        public global::System.DateTime? LastUpdatedAt { get; set; }

        /// <summary>
        /// Example: ui
        /// </summary>
        /// <example>ui</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("creation_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.ApiKeyObjectCreationModeJsonConverter))]
        public global::Portkey.ApiKeyObjectCreationMode? CreationMode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate_limits")]
        public global::System.Collections.Generic.IList<global::Portkey.ApiKeyObjectRateLimit>? RateLimits { get; set; }

        /// <summary>
        /// Example: {"credit_limit":10,"periodic_reset":"monthly","alert_threshold":8}
        /// </summary>
        /// <example>{"credit_limit":10,"periodic_reset":"monthly","alert_threshold":8}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage_limits")]
        public global::Portkey.UsageLimits? UsageLimits { get; set; }

        /// <summary>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reset_usage")]
        public double? ResetUsage { get; set; }

        /// <summary>
        /// Example: [completions.write]
        /// </summary>
        /// <example>[completions.write]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<string>? Scopes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaults")]
        public global::Portkey.ApiKeyObjectDefaults? Defaults { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alert_emails")]
        public global::System.Collections.Generic.IList<string>? AlertEmails { get; set; }

        /// <summary>
        /// IP addresses or CIDR ranges allowed to use this API key. Null or omitted means no IP restriction.<br/>
        /// Example: [203.0.113.10, 198.51.100.0/24]
        /// </summary>
        /// <example>[203.0.113.10, 198.51.100.0/24]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_ips")]
        public global::System.Collections.Generic.IList<string>? AllowedIps { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Example: api-key
        /// </summary>
        /// <example>api-key</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Portkey.JsonConverters.ApiKeyObjectObjectJsonConverter))]
        public global::Portkey.ApiKeyObjectObject? Object { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyObject" /> class.
        /// </summary>
        /// <param name="id">
        /// Example: f47ac10b-58cc-4372-a567-0e02b2c3d479
        /// </param>
        /// <param name="key">
        /// Example: Xk*******S4
        /// </param>
        /// <param name="name">
        /// Example: Development API Key
        /// </param>
        /// <param name="description">
        /// Example: API key for development environment
        /// </param>
        /// <param name="type">
        /// Example: organisation-service
        /// </param>
        /// <param name="organisationId">
        /// Example: a1b2c3d4-e5f6-4a5b-8c7d-9e0f1a2b3c4d
        /// </param>
        /// <param name="workspaceId">
        /// Example: ws-myworkspace
        /// </param>
        /// <param name="userId">
        /// Example: c3d4e5f6-a7b8-6c7d-0e1f-2a3b4c5d6e7f
        /// </param>
        /// <param name="status">
        /// Example: active
        /// </param>
        /// <param name="createdAt">
        /// Example: 2023-09-15T10:30:00Z
        /// </param>
        /// <param name="lastUpdatedAt">
        /// Example: 2023-09-15T10:30:00Z
        /// </param>
        /// <param name="creationMode">
        /// Example: ui
        /// </param>
        /// <param name="rateLimits"></param>
        /// <param name="usageLimits">
        /// Example: {"credit_limit":10,"periodic_reset":"monthly","alert_threshold":8}
        /// </param>
        /// <param name="resetUsage">
        /// Example: 0
        /// </param>
        /// <param name="scopes">
        /// Example: [completions.write]
        /// </param>
        /// <param name="defaults"></param>
        /// <param name="alertEmails"></param>
        /// <param name="allowedIps">
        /// IP addresses or CIDR ranges allowed to use this API key. Null or omitted means no IP restriction.<br/>
        /// Example: [203.0.113.10, 198.51.100.0/24]
        /// </param>
        /// <param name="expiresAt"></param>
        /// <param name="object">
        /// Example: api-key
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeyObject(
            global::System.Guid? id,
            string? key,
            string? name,
            string? description,
            global::Portkey.ApiKeyObjectType? type,
            global::System.Guid? organisationId,
            string? workspaceId,
            global::System.Guid? userId,
            global::Portkey.ApiKeyObjectStatus? status,
            global::System.DateTime? createdAt,
            global::System.DateTime? lastUpdatedAt,
            global::Portkey.ApiKeyObjectCreationMode? creationMode,
            global::System.Collections.Generic.IList<global::Portkey.ApiKeyObjectRateLimit>? rateLimits,
            global::Portkey.UsageLimits? usageLimits,
            double? resetUsage,
            global::System.Collections.Generic.IList<string>? scopes,
            global::Portkey.ApiKeyObjectDefaults? defaults,
            global::System.Collections.Generic.IList<string>? alertEmails,
            global::System.Collections.Generic.IList<string>? allowedIps,
            global::System.DateTime? expiresAt,
            global::Portkey.ApiKeyObjectObject? @object)
        {
            this.Id = id;
            this.Key = key;
            this.Name = name;
            this.Description = description;
            this.Type = type;
            this.OrganisationId = organisationId;
            this.WorkspaceId = workspaceId;
            this.UserId = userId;
            this.Status = status;
            this.CreatedAt = createdAt;
            this.LastUpdatedAt = lastUpdatedAt;
            this.CreationMode = creationMode;
            this.RateLimits = rateLimits;
            this.UsageLimits = usageLimits;
            this.ResetUsage = resetUsage;
            this.Scopes = scopes;
            this.Defaults = defaults;
            this.AlertEmails = alertEmails;
            this.AllowedIps = allowedIps;
            this.ExpiresAt = expiresAt;
            this.Object = @object;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyObject" /> class.
        /// </summary>
        public ApiKeyObject()
        {
        }

    }
}