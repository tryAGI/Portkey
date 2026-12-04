
#nullable enable

namespace Portkey
{
    /// <summary>
    /// The Portkey REST API. Please see https://portkey.ai/docs/api-reference for more details.<br/>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public partial interface IPortkeyClient : global::System.IDisposable
    {
        /// <summary>
        /// The HttpClient instance.
        /// </summary>
        public global::System.Net.Http.HttpClient HttpClient { get; }

        /// <summary>
        /// The base URL for the API.
        /// </summary>
        public System.Uri? BaseUri { get; }


        /// <summary>
        /// The server options available for this client.
        /// </summary>
        public global::System.Collections.Generic.IReadOnlyList<global::Portkey.AutoSDKServer> AvailableServers { get; }

        /// <summary>
        /// The currently selected server for this client, if any.
        /// </summary>
        public global::Portkey.AutoSDKServer? SelectedServer { get; set; }

        /// <summary>
        /// Selects one of the generated server options by id.
        /// </summary>
        public bool TrySelectServer(string serverId);

        /// <summary>
        /// Clears the currently selected server.
        /// </summary>
        public void ClearSelectedServer();

        /// <summary>
        /// The authorizations to use for the requests.
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.EndPointAuthorization> Authorizations { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the response content should be read as a string.
        /// True by default in debug builds, false otherwise.
        /// When false, successful responses are deserialized directly from the response stream for better performance.
        /// Error responses are always read as strings regardless of this setting,
        /// ensuring <see cref="ApiException.ResponseBody"/> is populated.
        /// </summary>
        public bool ReadResponseAsString { get; set; }
        /// <summary>
        /// Client-wide request defaults such as headers, query parameters, retries, and timeout.
        /// </summary>
        public global::Portkey.AutoSDKClientOptions Options { get; }


        /// <summary>
        ///
        /// </summary>
        global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext { get; set; }


        /// <summary>
        /// Manage access policies that allow or deny users, groups, and agents access to MCP servers and providers.
        /// </summary>
        public AccessPoliciesClient AccessPolicies { get; }

        /// <summary>
        /// Get data points for graphical representation.
        /// </summary>
        public AnalyticsGraphsClient AnalyticsGraphs { get; }

        /// <summary>
        /// Get grouped metrics for the selected time bucket.
        /// </summary>
        public AnalyticsGroupsClient AnalyticsGroups { get; }

        /// <summary>
        /// Get overall summary for the selected time bucket.
        /// </summary>
        public AnalyticsSummaryClient AnalyticsSummary { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete your Portkey API keys.
        /// </summary>
        public ApiKeysClient ApiKeys { get; }

        /// <summary>
        /// Build Assistants that can call models and use tools.
        /// </summary>
        public AssistantsClient Assistants { get; }

        /// <summary>
        /// Turn audio into text or text into audio.
        /// </summary>
        public AudioClient Audio { get; }

        /// <summary>
        /// Get audit logs for your Portkey account.
        /// </summary>
        public AuditLogsClient AuditLogs { get; }

        /// <summary>
        /// Create large batches of API requests to run asynchronously.
        /// </summary>
        public BatchClient Batch { get; }

        /// <summary>
        /// Given a list of messages comprising a conversation, the model will return a response.
        /// </summary>
        public ChatClient Chat { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete collections of prompts.
        /// </summary>
        public CollectionsClient Collections { get; }

        /// <summary>
        /// Given a prompt, the model will return one or more predicted completions, and can also return the probabilities of alternative tokens at each position.
        /// </summary>
        public CompletionsClient Completions { get; }

        /// <summary>
        /// Create, List, Retrieve, and Update your Portkey Configs.
        /// </summary>
        public ConfigsClient Configs { get; }

        /// <summary>
        /// Register, List, Retrieve, Update, and Delete self-hosted Gateway deployments.
        /// </summary>
        public DeploymentsClient Deployments { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete organisation egress allowlist entries trusted as custom hosts.
        /// </summary>
        public EgressAllowlistClient EgressAllowlist { get; }

        /// <summary>
        /// Get a vector representation of a given input that can be easily consumed by machine learning models and algorithms.
        /// </summary>
        public EmbeddingsClient Embeddings { get; }

        /// <summary>
        /// Send and Update any feedback.
        /// </summary>
        public FeedbackClient Feedback { get; }

        /// <summary>
        /// Files are used to upload documents that can be used with features like Assistants and Fine-tuning.
        /// </summary>
        public FilesClient Files { get; }

        /// <summary>
        /// Manage fine-tuning jobs to tailor a model to your specific training data.
        /// </summary>
        public FineTuningClient FineTuning { get; }

        /// <summary>
        ///
        /// </summary>
        public FinetuneClient Finetune { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete Guardrails for LLM requests and MCP tool calls. Includes endpoints to map guardrails to MCP servers.
        /// </summary>
        public GuardrailsClient Guardrails { get; }

        /// <summary>
        /// Given a prompt and/or an input image, the model will generate a new image.
        /// </summary>
        public ImagesClient Images { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete your Portkey Integrations.
        /// </summary>
        public IntegrationsClient Integrations { get; }

        /// <summary>
        /// Manage model access for your Portkey Integrations.
        /// </summary>
        public IntegrationsModelsClient IntegrationsModels { get; }

        /// <summary>
        /// Manage workspace access for your Portkey Integrations.
        /// </summary>
        public IntegrationsWorkspacesClient IntegrationsWorkspaces { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete labels.
        /// </summary>
        public LabelsClient Labels { get; }

        /// <summary>
        /// Custom Logger to add external logs to Portkey.
        /// </summary>
        public LogsClient Logs { get; }

        /// <summary>
        /// Exports logs service.
        /// </summary>
        public LogsExportClient LogsExport { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete MCP Integrations.
        /// </summary>
        public McpIntegrationsClient McpIntegrations { get; }

        /// <summary>
        /// List and manage capabilities for MCP Integrations.
        /// </summary>
        public McpIntegrationsCapabilitiesClient McpIntegrationsCapabilities { get; }

        /// <summary>
        /// Get MCP Integration metadata and sync info.
        /// </summary>
        public McpIntegrationsMetadataClient McpIntegrationsMetadata { get; }

        /// <summary>
        /// Manage workspace access for MCP Integrations.
        /// </summary>
        public McpIntegrationsWorkspacesClient McpIntegrationsWorkspaces { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete MCP Servers (workspace instances of MCP Integrations).
        /// </summary>
        public McpServersClient McpServers { get; }

        /// <summary>
        /// List and manage capabilities for MCP Servers.
        /// </summary>
        public McpServersCapabilitiesClient McpServersCapabilities { get; }

        /// <summary>
        /// List and manage user connections for MCP Servers.
        /// </summary>
        public McpServersConnectionsClient McpServersConnections { get; }

        /// <summary>
        /// List and manage user access for MCP Servers.
        /// </summary>
        public McpServersUserAccessClient McpServersUserAccess { get; }

        /// <summary>
        /// Anthropic-native Messages API. Send a structured list of input messages and receive a response. Supported on Anthropic, AWS Bedrock, Google Vertex AI, and Azure AI Foundry (Anthropic models).
        /// </summary>
        public MessagesClient Messages { get; }

        /// <summary>
        /// Model pricing configurations for 2300+ LLMs across 40+ providers.
        /// </summary>
        public ModelPricingClient ModelPricing { get; }

        /// <summary>
        /// List and describe the various models available in the API.
        /// </summary>
        public ModelsClient Models { get; }

        /// <summary>
        /// Given a input text, outputs if the model classifies it as potentially harmful.
        /// </summary>
        public ModerationsClient Moderations { get; }

        /// <summary>
        /// Extract text and structured content from documents (PDFs and images) using OCR models. Supported providers include Mistral AI and Azure AI Foundry.
        /// </summary>
        public OcrClient Ocr { get; }

        /// <summary>
        /// Manage organisation sign-in and JWT settings.
        /// </summary>
        public OrganisationAuthSettingsClient OrganisationAuthSettings { get; }

        /// <summary>
        /// Manage and verify organisation email domains.
        /// </summary>
        public OrganisationEmailDomainsClient OrganisationEmailDomains { get; }

        /// <summary>
        /// Manage organisation-wide enforcements.
        /// </summary>
        public OrganisationEnforcementsClient OrganisationEnforcements { get; }

        /// <summary>
        /// Manage organisation SCIM settings and SCIM group mappings.
        /// </summary>
        public OrganisationScimClient OrganisationScim { get; }

        /// <summary>
        /// Manage organisation permissions, data plane security and encryption settings.
        /// </summary>
        public OrganisationSecuritySettingsClient OrganisationSecuritySettings { get; }

        /// <summary>
        /// Retrieve and update organisation settings.
        /// </summary>
        public OrganisationSettingsClient OrganisationSettings { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete prompt partials.
        /// </summary>
        public PromptPartialsClient PromptPartials { get; }

        /// <summary>
        /// Given a prompt template ID and variables, will run the saved prompt template and return a response.
        /// </summary>
        public PromptsClient Prompts { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete your Portkey Providers.
        /// </summary>
        public ProvidersClient Providers { get; }

        /// <summary>
        /// Manage rate limits policies to control request or token rates.
        /// </summary>
        public RateLimitsPoliciesClient RateLimitsPolicies { get; }

        /// <summary>
        /// WebSocket proxy for provider Realtime APIs.
        /// </summary>
        public RealtimeClient Realtime { get; }

        /// <summary>
        /// Rerank a list of documents based on their relevance to a query. Supported providers include Cohere, Voyage, Jina, Pinecone, Bedrock, and Azure AI.
        /// </summary>
        public RerankClient Rerank { get; }

        /// <summary>
        ///
        /// </summary>
        public ResponsesClient Responses { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete secret references to external secret managers.
        /// </summary>
        public SecretReferencesClient SecretReferences { get; }

        /// <summary>
        /// Manage usage limits policies to control total usage over time.
        /// </summary>
        public UsageLimitsPoliciesClient UsageLimitsPolicies { get; }

        /// <summary>
        /// Create and manage user invites.
        /// </summary>
        public UserInvitesClient UserInvites { get; }

        /// <summary>
        /// Create and manage users.
        /// </summary>
        public UsersClient Users { get; }

        /// <summary>
        ///
        /// </summary>
        public VectorStoresClient VectorStores { get; }

        /// <summary>
        /// Create, List, Retrieve, Update, and Delete your Portkey Virtual keys.
        /// </summary>
        public VirtualKeysClient VirtualKeys { get; }

        /// <summary>
        /// Create and manage workspaces.
        /// </summary>
        public WorkspacesClient Workspaces { get; }

        /// <summary>
        /// Create and manage workspace members.
        /// </summary>
        public WorkspacesMembersClient WorkspacesMembers { get; }

    }
}