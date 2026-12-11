
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateApiKeyObject
    {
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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate_limits")]
        public global::System.Collections.Generic.IList<global::Portkey.UpdateApiKeyObjectRateLimit>? RateLimits { get; set; }

        /// <summary>
        /// Example: {"credit_limit":10,"periodic_reset":"monthly","alert_threshold":8}
        /// </summary>
        /// <example>{"credit_limit":10,"periodic_reset":"monthly","alert_threshold":8}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage_limits")]
        public global::Portkey.UsageLimits? UsageLimits { get; set; }

        /// <summary>
        /// Whether to reset current usage. If the current status is exhausted, this will change it back to active.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reset_usage")]
        public bool? ResetUsage { get; set; }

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
        public global::Portkey.UpdateApiKeyObjectDefaults? Defaults { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alert_emails")]
        public global::System.Collections.Generic.IList<string>? AlertEmails { get; set; }

        /// <summary>
        /// IP addresses or CIDR ranges (IPv4/IPv6) allowed to use this API key. Only supported on organisation service API keys. Set to null to remove the restriction.<br/>
        /// Example: [203.0.113.10, 198.51.100.0/24]
        /// </summary>
        /// <example>[203.0.113.10, 198.51.100.0/24]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_ips")]
        public global::System.Collections.Generic.IList<string>? AllowedIps { get; set; }

        /// <summary>
        /// ISO 8601 datetime at which this key expires.<br/>
        /// Example: 2026-12-31T23:59:59Z
        /// </summary>
        /// <example>2026-12-31T23:59:59Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Update or replace the automatic key rotation configuration. Requires either rotation_period or next_rotation_at.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rotation_policy")]
        public global::Portkey.UpdateApiKeyObjectRotationPolicy? RotationPolicy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateApiKeyObject" /> class.
        /// </summary>
        /// <param name="name">
        /// Example: Development API Key
        /// </param>
        /// <param name="description">
        /// Example: API key for development environment
        /// </param>
        /// <param name="rateLimits"></param>
        /// <param name="usageLimits">
        /// Example: {"credit_limit":10,"periodic_reset":"monthly","alert_threshold":8}
        /// </param>
        /// <param name="resetUsage">
        /// Whether to reset current usage. If the current status is exhausted, this will change it back to active.<br/>
        /// Example: true
        /// </param>
        /// <param name="scopes">
        /// Example: [completions.write]
        /// </param>
        /// <param name="defaults"></param>
        /// <param name="alertEmails"></param>
        /// <param name="allowedIps">
        /// IP addresses or CIDR ranges (IPv4/IPv6) allowed to use this API key. Only supported on organisation service API keys. Set to null to remove the restriction.<br/>
        /// Example: [203.0.113.10, 198.51.100.0/24]
        /// </param>
        /// <param name="expiresAt">
        /// ISO 8601 datetime at which this key expires.<br/>
        /// Example: 2026-12-31T23:59:59Z
        /// </param>
        /// <param name="rotationPolicy">
        /// Update or replace the automatic key rotation configuration. Requires either rotation_period or next_rotation_at.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateApiKeyObject(
            string? name,
            string? description,
            global::System.Collections.Generic.IList<global::Portkey.UpdateApiKeyObjectRateLimit>? rateLimits,
            global::Portkey.UsageLimits? usageLimits,
            bool? resetUsage,
            global::System.Collections.Generic.IList<string>? scopes,
            global::Portkey.UpdateApiKeyObjectDefaults? defaults,
            global::System.Collections.Generic.IList<string>? alertEmails,
            global::System.Collections.Generic.IList<string>? allowedIps,
            global::System.DateTime? expiresAt,
            global::Portkey.UpdateApiKeyObjectRotationPolicy? rotationPolicy)
        {
            this.Name = name;
            this.Description = description;
            this.RateLimits = rateLimits;
            this.UsageLimits = usageLimits;
            this.ResetUsage = resetUsage;
            this.Scopes = scopes;
            this.Defaults = defaults;
            this.AlertEmails = alertEmails;
            this.AllowedIps = allowedIps;
            this.ExpiresAt = expiresAt;
            this.RotationPolicy = rotationPolicy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateApiKeyObject" /> class.
        /// </summary>
        public UpdateApiKeyObject()
        {
        }

    }
}