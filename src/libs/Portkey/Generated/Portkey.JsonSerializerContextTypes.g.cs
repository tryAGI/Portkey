
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicTextContent? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicTextContentType? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicImageSource? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicImageSourceType? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicImageSourceMediaType? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicImageContent? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicImageContentType? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicDocumentSource? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicDocumentSourceType? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicDocumentSourceMediaType? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicDocumentContent? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicDocumentContentType? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicDocumentContentCitations? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicToolUseContent? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicToolUseContentType? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicToolResultContent? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicToolResultContentType? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.AnthropicTextContent, global::Portkey.AnthropicImageContent>>>? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.AnthropicTextContent, global::Portkey.AnthropicImageContent>>? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.AnthropicTextContent, global::Portkey.AnthropicImageContent>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicThinkingContent? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicThinkingContentType? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicRedactedThinkingContent? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicRedactedThinkingContentType? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicContentBlock? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicMessage? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicMessageRole? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.IList<global::Portkey.AnthropicContentBlock>>? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AnthropicContentBlock>? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicSystemContent? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AnthropicSystemContentVariant2Item>? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicSystemContentVariant2Item? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicSystemContentVariant2ItemType? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicSystemContentVariant2ItemCacheControl? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicSystemContentVariant2ItemCacheControlType? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicTool? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicToolCacheControl? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicToolCacheControlType? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicThinkingConfig? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicThinkingConfigType? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAnthropicMessageRequest? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AnthropicMessage>? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AnthropicTool>? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAnthropicMessageRequestToolChoice? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAnthropicMessageRequestToolChoiceType? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAnthropicMessageRequestMetadata? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicUsage? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMessageResponse? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMessageResponseType? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMessageResponseRole? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMessageResponseStopReason? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CountMessageTokensRequest? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CountMessageTokensRequestToolChoice? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CountMessageTokensRequestToolChoiceType? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CountMessageTokensResponse? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelPricingConfig? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelPayAsYouGo? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelCalculateConfig? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelPricingConfigCurrency? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelFinetuneConfig? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelTokenPrice? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Portkey.ModelTokenPrice>? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Portkey.ModelTokenPrice>>? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelCalculateOperation? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelCalculateOperationOperation? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.ModelCalculateOperation, global::Portkey.ModelValueReference>>? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.ModelCalculateOperation, global::Portkey.ModelValueReference>? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelValueReference? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Error? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ErrorResponse? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AdminOrganisationError? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AdminOrganisationErrorData? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateInvite? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.WorkspaceInvite>? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceInvite? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InviteRole? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateInviteWorkspaceApiKeyDetails? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceInviteRole? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceInviteType? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SuccessInvite? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListModelsResponse? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListModelsResponseObject? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Model>? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Model? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteModelResponse? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateCompletionRequest? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateCompletionRequestModel?>? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateCompletionRequestModel? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.IList<string>, global::System.Collections.Generic.IList<int>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<int>>>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<int>>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, int>? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.IList<string>>? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionStreamOptions? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateCompletionResponse? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateCompletionResponseChoice>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateCompletionResponseChoice? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateCompletionResponseChoiceFinishReason? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateCompletionResponseChoiceLogprobs? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.Dictionary<string, double>>? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTimeOffset? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateCompletionResponseObject? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CompletionUsage? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestMessageContentPart? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestMessageContentPartText? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestMessageContentPartImage? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestMessageContentPartImageType? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestMessageContentPartImageImageUrl? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestMessageContentPartImageImageUrlDetail? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestMessageContentPartTextType? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageContentPartThinking? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageContentPartThinkingType? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageContentPartRedactedThinking? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageContentPartRedactedThinkingType? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestMessage? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestSystemMessage? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestDeveloperMessage? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestUserMessage? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestAssistantMessage? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestToolMessage? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestFunctionMessage? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestSystemMessageRole? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestDeveloperMessageRole? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.IList<global::Portkey.ChatCompletionRequestMessageContentPart>>? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChatCompletionRequestMessageContentPart>? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestUserMessageRole? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestAssistantMessageRole? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChatCompletionMessageToolCall>? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestAssistantMessageFunctionCall? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileSearchTool? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileSearchToolType? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.ComparisonFilter, global::Portkey.CompoundFilter>? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComparisonFilter? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CompoundFilter? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileSearchToolRankingOptions? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileSearchToolRankingOptionsRanker? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileSearchToolCall? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileSearchToolCallType? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileSearchToolCallStatus? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.FileSearchToolCallResult>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileSearchToolCallResult? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileAttributes? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public float? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuneChatCompletionRequestAssistantMessage? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuneChatCompletionRequestAssistantMessageRole? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuneChatCompletionRequestAssistantMessageFunctionCall? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestToolMessageRole? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRequestFunctionMessageRole? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuneChatCompletionRequestFunctionMessage? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionParameters? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionFunctions? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionFunctionCallOption? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionTool? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionToolType? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionObject? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionToolChoiceOption? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionToolChoiceOptionEnum? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionNamedToolChoice? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionNamedToolChoiceType? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionNamedToolChoiceFunction? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputAudio? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputAudioType? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputContent? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputText? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Refusal? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputItem? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputMessage? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCall? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebSearchToolCall? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolCall? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ReasoningItem? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputItemDiscriminator? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputItemDiscriminatorType? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputMessageType? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputMessageRole? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OutputContent>? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputMessageStatus? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OutputTextType? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Annotation>? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Annotation? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageToolCall? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageToolCallType? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageToolCallFunction? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageToolCallChunk? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageToolCallChunkType? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageToolCallChunkFunction? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionRole? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionMessageContentBlock? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionResponseMessage? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionResponseMessageRole? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionResponseMessageFunctionCall? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChatCompletionMessageContentBlock>? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionStreamResponseDelta? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionStreamResponseDeltaFunctionCall? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChatCompletionMessageToolCallChunk>? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionStreamResponseDeltaRole? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionRequest? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChatCompletionRequestMessage>? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateChatCompletionRequestModel?>? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionRequestModel? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.ResponseFormatText, global::Portkey.ResponseFormatJsonSchema, global::Portkey.ResponseFormatJsonObject>? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFormatText? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFormatJsonSchema? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFormatJsonObject? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionRequestThinking? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionRequestThinkingType? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChatCompletionTool>? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.CreateChatCompletionRequestFunctionCall?, global::Portkey.ChatCompletionFunctionCallOption>? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionRequestFunctionCall? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChatCompletionFunctions>? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionResponse? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateChatCompletionResponseChoice>? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionResponseChoice? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionResponseChoiceFinishReason? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionResponseChoiceLogprobs? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChatCompletionTokenLogprob>? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionTokenLogprob? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionResponseObject? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionFunctionResponse? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateChatCompletionFunctionResponseChoice>? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionFunctionResponseChoice? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionFunctionResponseChoiceFinishReason? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionFunctionResponseObject? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<long>? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChatCompletionTokenLogprobTopLogprob>? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChatCompletionTokenLogprobTopLogprob? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListPaginatedFineTuningJobsResponse? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.FineTuningJob>? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJob? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListPaginatedFineTuningJobsResponseObject? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionStreamResponse? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateChatCompletionStreamResponseChoice>? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionStreamResponseChoice? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionStreamResponseChoiceLogprobs? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionStreamResponseChoiceFinishReason? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionStreamResponseObject? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionStreamResponseUsage? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateChatCompletionImageResponse? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageRequest? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateImageRequestModel?>? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageRequestModel? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageRequestQuality? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageRequestResponseFormat? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageRequestSize? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageRequestStyle? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ImagesResponse? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Image>? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Image? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Includable? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionTool? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolType? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCallType? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCallStatus? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCallOutput? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCallOutputType? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCallOutputStatus? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCallOutputResource? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCallOutputResourceVariant2? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCallResource? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FunctionToolCallResourceVariant2? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputAudio? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputAudioType? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputAudioFormat? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputContent? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputText? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputImage? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputFile? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputFileType? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputImageType? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputImageDetail? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputItem? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.EasyInputMessage? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Item? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ItemReference? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputItemDiscriminator? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputItemDiscriminatorType? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputMessage? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputMessageType? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputMessageRole? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputMessageStatus? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.InputContent>? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputMessageResource? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputMessageResourceVariant2? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InputTextType? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageEditRequest? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateImageEditRequestModel?>? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageEditRequestModel? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageEditRequestSize? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageEditRequestResponseFormat? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageVariationRequest? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateImageVariationRequestModel?>? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageVariationRequestModel? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageVariationRequestResponseFormat? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateImageVariationRequestSize? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateModelResponseProperties? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelResponseProperties? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateModerationRequest? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateModerationRequestModel?>? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateModerationRequestModel? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateModerationResponse? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateModerationResponseResult>? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateModerationResponseResult? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateModerationResponseResultCategories? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateModerationResponseResultCategoryScores? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateResponse? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseProperties? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateResponseVariant3? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.IList<global::Portkey.InputItem>>? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.InputItem>? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Includable>? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListFilesResponse? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OpenAIFile>? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFile? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListFilesResponseObject? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateFileRequest? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateFileRequestPurpose? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteFileResponse? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteFileResponseObject? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BedrockFinetuneJob? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFinetuneJob? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFinetuneJobMethod? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFinetuneJobMethodType? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFinetuneJobMethodSupervised? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFinetuneJobMethodSupervisedHyperparameters? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFinetuneJobMethodDpo? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFinetuneJobMethodDpoHyperparameters? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BedrockParams? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyFinetuneJob? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyOptions? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VertexFinetuneJob? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListFineTuningJobEventsResponse? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.FineTuningJobEvent>? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobEvent? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListFineTuningJobEventsResponseObject? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListFineTuningJobCheckpointsResponse? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.FineTuningJobCheckpoint>? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobCheckpoint? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListFineTuningJobCheckpointsResponseObject? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateEmbeddingRequest? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateEmbeddingRequestModel?>? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateEmbeddingRequestModel? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateEmbeddingRequestEncodingFormat? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateEmbeddingResponse? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Embedding>? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Embedding? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateEmbeddingResponseObject? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateEmbeddingResponseUsage? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RerankDocument? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RerankDocumentObject? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateRerankRequest? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.RerankDocument>? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RerankResult? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RerankResultDocument? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RerankUsage? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateRerankResponse? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateRerankResponseObject? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.RerankResult>? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateOcrRequest? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateOcrRequestDocument? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateOcrRequestDocumentType? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateOcrResponse? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OcrPage>? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OcrPage? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateOcrResponseUsageInfo? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OcrPageImage>? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OcrPageImage? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranscriptionRequest? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateTranscriptionRequestModel?>? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranscriptionRequestModel? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranscriptionRequestResponseFormat? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateTranscriptionRequestTimestampGranularitie>? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranscriptionRequestTimestampGranularitie? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranscriptionResponseJson? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.TranscriptionSegment? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.TranscriptionWord? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranscriptionResponseVerboseJson? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.TranscriptionWord>? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.TranscriptionSegment>? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranslationRequest? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateTranslationRequestModel?>? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranslationRequestModel? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranslationResponseJson? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateTranslationResponseVerboseJson? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSpeechRequest? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateSpeechRequestModel?>? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSpeechRequestModel? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSpeechRequestVoice? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSpeechRequestResponseFormat? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelObject? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Move? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MoveType? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFileObject? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFilePurpose? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIFileStatus? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DoubleClick? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DoubleClickType? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Drag? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DragType? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Coordinate>? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Coordinate? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.EasyInputMessageRole? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.IList<global::Portkey.InputContent>>? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.EasyInputMessageType? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.EmbeddingObject? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobError? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobHyperparameters? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.FineTuningJobHyperparametersNEpochs?, int?>? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobHyperparametersNEpochs? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobObject? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobStatus? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.FineTuningIntegration>? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningIntegration? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningIntegrationType? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningIntegrationWandb? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobEventLevel? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobEventObject? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobCheckpointMetrics? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FineTuningJobCheckpointObject? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FinetuneChatRequestInput? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FinetuneCompletionRequestInput? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Click? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ClickType? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ClickButton? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterFileOutput? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterFileOutputType? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CodeInterpreterFileOutputFile>? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterFileOutputFile? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterTextOutput? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterTextOutputType? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterTool? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterToolType? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterToolCall? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterToolCallType? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterToolCallStatus? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CodeInterpreterToolOutput>? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CodeInterpreterToolOutput? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComparisonFilterType? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, double?, bool?>? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CompleteUploadRequest? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CompletionUsageCompletionTokensDetails? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CompletionUsagePromptTokensDetails? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CompoundFilterType? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.ComparisonFilter, object>>? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.ComparisonFilter, object>? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerAction? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.KeyPress? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Screenshot? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Scroll? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Type? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Wait? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerScreenshotImage? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerScreenshotImageType? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerTool? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolType? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolEnvironment? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolCallType? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ComputerToolCallSafetyCheck>? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolCallSafetyCheck? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolCallStatus? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolCallOutput? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolCallOutputType? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolCallOutputStatus? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolCallOutputResource? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ComputerToolCallOutputResourceVariant2? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Content? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CostsResult? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CostsResultObject? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CostsResultAmount? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Reasoning? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ReasoningEffort? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ReasoningGenerateSummary? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ReasoningItemType? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ReasoningItemSummaryItem>? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ReasoningItemSummaryItem? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ReasoningItemSummaryItemType? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ReasoningItemStatus? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RefusalType? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Response? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseVariant3? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseVariant3Object? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseVariant3Status? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseError? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseVariant3IncompleteDetails? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseVariant3IncompleteDetailsReason? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OutputItem>? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseUsage? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseAudioDeltaEvent? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseAudioDeltaEventType? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseAudioDoneEvent? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseAudioDoneEventType? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseAudioTranscriptDeltaEvent? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseAudioTranscriptDeltaEventType? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseAudioTranscriptDoneEvent? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseAudioTranscriptDoneEventType? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallCodeDeltaEvent? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallCodeDeltaEventType? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallCodeDoneEvent? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallCodeDoneEventType? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallCompletedEvent? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallCompletedEventType? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallInProgressEvent? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallInProgressEventType? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallInterpretingEvent? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCodeInterpreterCallInterpretingEventType? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCompletedEvent? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCompletedEventType? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseContentPartAddedEvent? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseContentPartAddedEventType? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseContentPartDoneEvent? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseContentPartDoneEventType? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCreatedEvent? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseCreatedEventType? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseErrorCode? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseErrorEvent? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseErrorEventType? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFailedEvent? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFailedEventType? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFileSearchCallCompletedEvent? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFileSearchCallCompletedEventType? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFileSearchCallInProgressEvent? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFileSearchCallInProgressEventType? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFileSearchCallSearchingEvent? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFileSearchCallSearchingEventType? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFormatJsonObjectType? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFormatJsonSchemaType? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFormatJsonSchemaJsonSchema? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFormatJsonSchemaSchema? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFormatTextType? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFunctionCallArgumentsDeltaEvent? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFunctionCallArgumentsDeltaEventType? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFunctionCallArgumentsDoneEvent? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseFunctionCallArgumentsDoneEventType? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseInProgressEvent? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseInProgressEventType? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseIncompleteEvent? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseIncompleteEventType? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseItemList? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseItemListObject? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ItemResource>? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ItemResource? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ResponseModalitie>? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseModalitie? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ResponseModalitiesTextOnlyItem>? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseModalitiesTextOnlyItem? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseOutputItemAddedEvent? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseOutputItemAddedEventType? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseOutputItemDoneEvent? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseOutputItemDoneEventType? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponsePropertiesText? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.TextResponseFormatConfiguration? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Tool>? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Tool? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.ToolChoiceOptions?, global::Portkey.ToolChoiceTypes, global::Portkey.ToolChoiceFunction>? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ToolChoiceOptions? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ToolChoiceTypes? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ToolChoiceFunction? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponsePropertiesTruncation? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseRefusalDeltaEvent? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseRefusalDeltaEventType? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseRefusalDoneEvent? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseRefusalDoneEventType? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseStreamEvent? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseTextAnnotationDeltaEvent? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseTextDeltaEvent? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseTextDoneEvent? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseWebSearchCallCompletedEvent? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseWebSearchCallInProgressEvent? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseWebSearchCallSearchingEvent? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseStreamEventDiscriminator? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseStreamEventDiscriminatorType? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseTextAnnotationDeltaEventType? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseTextDeltaEventType? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseTextDoneEventType? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseUsageInputTokensDetails? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseUsageOutputTokensDetails? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseWebSearchCallCompletedEventType? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseWebSearchCallInProgressEventType? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ResponseWebSearchCallSearchingEventType? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunCompletionUsage? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepCompletionUsage? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantsApiResponseFormatOption? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantsApiResponseFormatOptionEnum? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantsApiResponseFormat? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantsApiResponseFormatType? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileCitation? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UrlCitation? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FilePath? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantObject? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantObjectObject? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.AssistantToolsCode, global::Portkey.AssistantToolsFileSearch, global::Portkey.AssistantToolsFunction>>? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.AssistantToolsCode, global::Portkey.AssistantToolsFileSearch, global::Portkey.AssistantToolsFunction>? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantToolsCode? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantToolsFileSearch? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantToolsFunction? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantObjectToolResources? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantObjectToolResourcesCodeInterpreter? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantObjectToolResourcesFileSearch? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequest? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateAssistantRequestModel?>? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestModel? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestToolResources? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestToolResourcesCodeInterpreter? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestToolResourcesFileSearch? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateAssistantRequestToolResourcesFileSearchVectorStore>? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestToolResourcesFileSearchVectorStore? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestToolResourcesFileSearchVectorStoreChunkingStrategyAutoChunkingStrategy? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestToolResourcesFileSearchVectorStoreChunkingStrategyAutoChunkingStrategyType? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestToolResourcesFileSearchVectorStoreChunkingStrategyStaticChunkingStrategy? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestToolResourcesFileSearchVectorStoreChunkingStrategyStaticChunkingStrategyType? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAssistantRequestToolResourcesFileSearchVectorStoreChunkingStrategyStaticChunkingStrategyStatic? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelIdsResponses? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelIdsResponsesEnum? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyAssistantRequest? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyAssistantRequestToolResources? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyAssistantRequestToolResourcesCodeInterpreter? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyAssistantRequestToolResourcesFileSearch? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteAssistantResponse? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteAssistantResponseObject? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ItemDiscriminator? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ItemDiscriminatorType? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ItemReferenceType? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ItemResourceDiscriminator? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ItemResourceDiscriminatorType? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.KeyPressType? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListAssistantsResponse? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AssistantObject>? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantToolsCodeType? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantToolsFileSearchType? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantToolsFileSearchFileSearch? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantToolsFileSearchTypeOnly? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantToolsFileSearchTypeOnlyType? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantToolsFunctionType? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.TruncationObject? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.TruncationObjectType? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantsApiToolChoiceOption? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantsApiToolChoiceOptionEnum? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantsNamedToolChoice? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantsNamedToolChoiceType? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantsNamedToolChoiceFunction? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObject? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObjectObject? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObjectStatus? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObjectRequiredAction? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObjectRequiredActionType? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObjectRequiredActionSubmitToolOutputs? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.RunToolCallObject>? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunToolCallObject? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObjectLastError? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObjectLastErrorCode? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObjectIncompleteDetails? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunObjectIncompleteDetailsReason? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateRunRequest? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateRunRequestModel?>? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateRunRequestModel? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateMessageRequest>? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMessageRequest? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListRunsResponse? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.RunObject>? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyRunRequest? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SubmitToolOutputsRunRequest? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.SubmitToolOutputsRunRequestToolOutput>? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SubmitToolOutputsRunRequestToolOutput? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.TextResponseFormatJsonSchema? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.TextResponseFormatJsonSchemaType? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunToolCallObjectType? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunToolCallObjectFunction? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ScreenshotType? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ScrollType? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadAndRunRequest? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequest? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<string, global::Portkey.CreateThreadAndRunRequestModel?>? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadAndRunRequestModel? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadAndRunRequestToolResources? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadAndRunRequestToolResourcesCodeInterpreter? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadAndRunRequestToolResourcesFileSearch? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ThreadObject? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ThreadObjectObject? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ThreadObjectToolResources? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ThreadObjectToolResourcesCodeInterpreter? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ThreadObjectToolResourcesFileSearch? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequestToolResources? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequestToolResourcesCodeInterpreter? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequestToolResourcesFileSearch? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateThreadRequestToolResourcesFileSearchVectorStore>? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequestToolResourcesFileSearchVectorStore? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequestToolResourcesFileSearchVectorStoreChunkingStrategyAutoChunkingStrategy? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequestToolResourcesFileSearchVectorStoreChunkingStrategyAutoChunkingStrategyType? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequestToolResourcesFileSearchVectorStoreChunkingStrategyStaticChunkingStrategy? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequestToolResourcesFileSearchVectorStoreChunkingStrategyStaticChunkingStrategyType? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateThreadRequestToolResourcesFileSearchVectorStoreChunkingStrategyStaticChunkingStrategyStatic? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyThreadRequest? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyThreadRequestToolResources? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyThreadRequestToolResourcesCodeInterpreter? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyThreadRequestToolResourcesFileSearch? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteThreadResponse? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteThreadResponseObject? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListThreadsResponse? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ThreadObject>? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageObject? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageObjectObject? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageObjectStatus? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageObjectIncompleteDetails? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageObjectIncompleteDetailsReason? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageObjectRole? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.MessageContentImageFileObject, global::Portkey.MessageContentImageUrlObject, global::Portkey.MessageContentTextObject>>? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.MessageContentImageFileObject, global::Portkey.MessageContentImageUrlObject, global::Portkey.MessageContentTextObject>? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentImageFileObject? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentImageUrlObject? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentTextObject? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.MessageObjectAttachment>? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageObjectAttachment? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.AssistantToolsCode, global::Portkey.AssistantToolsFileSearchTypeOnly>>? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.AssistantToolsCode, global::Portkey.AssistantToolsFileSearchTypeOnly>? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaObject? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaObjectObject? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaObjectDelta? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaObjectDeltaRole? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.MessageDeltaContentImageFileObject, global::Portkey.MessageDeltaContentTextObject, global::Portkey.MessageDeltaContentImageUrlObject>>? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.MessageDeltaContentImageFileObject, global::Portkey.MessageDeltaContentTextObject, global::Portkey.MessageDeltaContentImageUrlObject>? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentImageFileObject? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentTextObject? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentImageUrlObject? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMessageRequestRole? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.MessageContentImageFileObject, global::Portkey.MessageContentImageUrlObject, global::Portkey.MessageRequestContentTextObject>>>? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.MessageContentImageFileObject, global::Portkey.MessageContentImageUrlObject, global::Portkey.MessageRequestContentTextObject>>? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.MessageContentImageFileObject, global::Portkey.MessageContentImageUrlObject, global::Portkey.MessageRequestContentTextObject>? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageRequestContentTextObject? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateMessageRequestAttachment>? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMessageRequestAttachment? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModifyMessageRequest? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteMessageResponse? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteMessageResponseObject? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListMessagesResponse? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.MessageObject>? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentImageFileObjectType? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentImageFileObjectImageFile? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentImageFileObjectImageFileDetail? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentImageFileObjectType? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentImageFileObjectImageFile? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentImageFileObjectImageFileDetail? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentImageUrlObjectType? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentImageUrlObjectImageUrl? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentImageUrlObjectImageUrlDetail? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentImageUrlObjectType? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentImageUrlObjectImageUrl? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentImageUrlObjectImageUrlDetail? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentTextObjectType? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentTextObjectText? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.MessageContentTextAnnotationsFileCitationObject, global::Portkey.MessageContentTextAnnotationsFilePathObject>>? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.MessageContentTextAnnotationsFileCitationObject, global::Portkey.MessageContentTextAnnotationsFilePathObject>? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentTextAnnotationsFileCitationObject? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentTextAnnotationsFilePathObject? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageRequestContentTextObjectType? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentTextAnnotationsFileCitationObjectType? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentTextAnnotationsFileCitationObjectFileCitation? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentTextAnnotationsFilePathObjectType? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageContentTextAnnotationsFilePathObjectFilePath? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentTextObjectType? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentTextObjectText? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.MessageDeltaContentTextAnnotationsFileCitationObject, global::Portkey.MessageDeltaContentTextAnnotationsFilePathObject>>? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.MessageDeltaContentTextAnnotationsFileCitationObject, global::Portkey.MessageDeltaContentTextAnnotationsFilePathObject>? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentTextAnnotationsFileCitationObject? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentTextAnnotationsFilePathObject? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentTextAnnotationsFileCitationObjectType? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentTextAnnotationsFileCitationObjectFileCitation? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentTextAnnotationsFilePathObjectType? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageDeltaContentTextAnnotationsFilePathObjectFilePath? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepObject? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepObjectObject? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepObjectType? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepObjectStatus? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.RunStepDetailsMessageCreationObject, global::Portkey.RunStepDetailsToolCallsObject>? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsMessageCreationObject? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsObject? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepObjectLastError? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepObjectLastErrorCode? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaObject? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaObjectObject? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaObjectDelta? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.RunStepDeltaStepDetailsMessageCreationObject, global::Portkey.RunStepDeltaStepDetailsToolCallsObject>? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsMessageCreationObject? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsObject? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListRunStepsResponse? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.RunStepObject>? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsMessageCreationObjectType? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsMessageCreationObjectMessageCreation? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsMessageCreationObjectType? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsMessageCreationObjectMessageCreation? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsObjectType? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsCodeObject? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsFileSearchObject? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsFunctionObject? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsObjectType? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsCodeObject? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsFileSearchObject? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsFunctionObject? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsCodeObjectType? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsCodeObjectCodeInterpreter? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.OneOf<global::Portkey.RunStepDetailsToolCallsCodeOutputLogsObject, global::Portkey.RunStepDetailsToolCallsCodeOutputImageObject>>? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.RunStepDetailsToolCallsCodeOutputLogsObject, global::Portkey.RunStepDetailsToolCallsCodeOutputImageObject>? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsCodeOutputLogsObject? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsCodeOutputImageObject? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsCodeObjectType? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsCodeObjectCodeInterpreter? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.RunStepDeltaStepDetailsToolCallsCodeOutputLogsObject, global::Portkey.RunStepDeltaStepDetailsToolCallsCodeOutputImageObject>? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsCodeOutputLogsObject? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsCodeOutputImageObject? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsCodeOutputLogsObjectType? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsCodeOutputLogsObjectType? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsCodeOutputImageObjectType? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsCodeOutputImageObjectImage? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsCodeOutputImageObjectType? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsCodeOutputImageObjectImage? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsFileSearchObjectType? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsFileSearchObjectType? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsFunctionObjectType? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDetailsToolCallsFunctionObjectFunction? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsFunctionObjectType? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepDeltaStepDetailsToolCallsFunctionObjectFunction? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreExpirationAfter? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreExpirationAfterAnchor? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreObject? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreObjectObject? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreObjectFileCounts? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreObjectStatus? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreSearchRequest? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreSearchRequestRankingOptions? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreSearchRequestRankingOptionsRanker? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreSearchResultContentObject? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreSearchResultContentObjectType? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreSearchResultItem? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.VectorStoreSearchResultContentObject>? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreSearchResultsPage? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreSearchResultsPageObject? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.VectorStoreSearchResultItem>? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VoiceIdsShared? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VoiceIdsSharedEnum? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WaitType? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebSearchContextSize? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebSearchLocation? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebSearchTool? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebSearchToolType? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AllOf<global::Portkey.WebSearchLocation, global::Portkey.WebSearchToolUserLocation>? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebSearchToolUserLocation? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebSearchToolUserLocationType? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebSearchToolCallType? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebSearchToolCallStatus? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVectorStoreRequest? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.AutoChunkingStrategyRequestParam, global::Portkey.StaticChunkingStrategyRequestParam>? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AutoChunkingStrategyRequestParam? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.StaticChunkingStrategyRequestParam? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.TypeType1? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateVectorStoreRequest? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UrlCitationType? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListVectorStoresResponse? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.VectorStoreObject>? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteVectorStoreResponse? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteVectorStoreResponseObject? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileObject? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileObjectObject? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileObjectStatus? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileObjectLastError? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileObjectLastErrorCode? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.StaticChunkingStrategyResponseParam, global::Portkey.OtherChunkingStrategyResponseParam>? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.StaticChunkingStrategyResponseParam? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OtherChunkingStrategyResponseParam? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OtherChunkingStrategyResponseParamType? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.StaticChunkingStrategyResponseParamType? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.StaticChunkingStrategy? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AutoChunkingStrategyRequestParamType? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.StaticChunkingStrategyRequestParamType? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChunkingStrategyRequestParam? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVectorStoreFileRequest? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListVectorStoreFilesResponse? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.VectorStoreFileObject>? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteVectorStoreFileResponse? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteVectorStoreFileResponseObject? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileBatchObject? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileBatchObjectObject? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileBatchObjectStatus? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VectorStoreFileBatchObjectFileCounts? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVectorStoreFileBatchRequest? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AssistantStreamEvent? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ThreadStreamEvent? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEvent? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEvent? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEvent? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ErrorEvent? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DoneEvent? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ThreadStreamEventVariant1? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ThreadStreamEventVariant1Event? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ToolChoiceFunctionType? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ToolChoiceTypesType? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant1? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant1Event? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant2? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant2Event? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant3? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant3Event? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant4? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant4Event? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant5? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant5Event? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant6? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant6Event? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant7? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant7Event? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant8? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant8Event? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant9? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant9Event? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant10? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStreamEventVariant10Event? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant1? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant1Event? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant2? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant2Event? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant3? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant3Event? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant4? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant4Event? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant5? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant5Event? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant6? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant6Event? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant7? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RunStepStreamEventVariant7Event? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant1? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant1Event? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant2? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant2Event? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant3? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant3Event? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant4? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant4Event? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant5? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MessageStreamEventVariant5Event? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ErrorEventEvent? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FileCitationType? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FilePathType? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DoneEventEvent? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DoneEventData? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Batch? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchObject? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchErrors? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.BatchErrorsDataItem>? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchErrorsDataItem? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchStatus? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchRequestCounts? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchRequestInput? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchRequestInputMethod? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchRequestOutput? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchRequestOutputResponse? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BatchRequestOutputError? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListBatchesResponse? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Batch>? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListBatchesResponseObject? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FeedbackRequest? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FeedbackResponse? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.FeedbackUpdateRequest? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimits? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsType? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsUnit? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimits? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsType? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPeriodicReset? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateIntegrationRequest? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIConfiguration? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicConfiguration? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureOpenAIConfiguration? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BedrockConfiguration? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VertexAIConfiguration? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureAIConfiguration? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkersAIConfiguration? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SageMakerConfiguration? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.HuggingFaceConfiguration? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CortexConfiguration? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CustomHostConfiguration? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.SecretMapping>? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretMapping? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PricingAdjustments? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateIntegrationRequest? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.IntegrationDetailResponse? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.IntegrationList? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.IntegrationDetailResponseVariant2? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GlobalWorkspaceAccess? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PricingMultiplier? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PricingMultiplierImage? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.UsageLimits>? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.RateLimits>? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIConfigurationProviderAuthType? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIConfigurationWifIdentitySource? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicConfigurationProviderAuthType? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnthropicConfigurationWifIdentitySource? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureOpenAIConfigurationAzureAuthMode? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AzureDeploymentConfig>? Type1005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureDeploymentConfig? Type1006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BedrockConfigurationAwsAuthType? Type1007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SageMakerConfigurationVariant2? Type1008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VertexAIConfigurationVertexAuthType? Type1009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureAIConfigurationAzureAuthMode? Type1010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretMappingValueFormat? Type1011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSecretReferenceRequest? Type1012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type1013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSecretReferenceRequestManagerType? Type1014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AuthConfig? Type1015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AwsAccessKeyAuthConfig? Type1016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AwsAssumedRoleAuthConfig? Type1017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AwsServiceRoleAuthConfig? Type1018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureEntraAuthConfig? Type1019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureManagedAuthConfig? Type1020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureDefaultAuthConfig? Type1021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.HashicorpTokenAuthConfig? Type1022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.HashicorpAppRoleAuthConfig? Type1023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.HashicorpKubernetesAuthConfig? Type1024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSecretReferenceRequestAuthConfigDiscriminator? Type1025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSecretReferenceRequestAuthConfigDiscriminatorAwsAuthType? Type1026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateSecretReferenceRequest? Type1027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretReferenceListItem? Type1028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretReferenceListItemManagerType? Type1029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretReferenceListItemStatus? Type1030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretReferenceListItemObject? Type1031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretReferenceDetailResponse? Type1032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretReferenceDetailResponseManagerType? Type1033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretReferenceDetailResponseStatus? Type1034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SecretReferenceDetailResponseObject? Type1035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AwsAccessKeyAuthConfigAwsAuthType? Type1036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AwsAssumedRoleAuthConfigAwsAuthType? Type1037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AwsServiceRoleAuthConfigAwsAuthType? Type1038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureEntraAuthConfigAzureAuthMode? Type1039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureManagedAuthConfigAzureAuthMode? Type1040 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureDefaultAuthConfigAzureAuthMode? Type1041 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.HashicorpTokenAuthConfigVaultAuthType? Type1042 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.HashicorpAppRoleAuthConfigVaultAuthType? Type1043 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.HashicorpKubernetesAuthConfigVaultAuthType? Type1044 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.IntegrationListStatus? Type1045 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.IntegrationListObject? Type1046 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.IntegrationModelsResponse? Type1047 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.IntegrationModel>? Type1048 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.IntegrationModel? Type1049 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PricingConfig? Type1050 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PricingConfigType? Type1051 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PayAsYouGoPricing? Type1052 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.TokenPricing? Type1053 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelConfigurations? Type1054 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelConfigurationsCustomHeaders? Type1055 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateModelsRequest? Type1056 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ModelUpdateRequest>? Type1057 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelUpdateRequest? Type1058 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.IntegrationWorkspacesResponse? Type1059 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.IntegrationWorkspace>? Type1060 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.IntegrationWorkspace? Type1061 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateWorkspacesRequest? Type1062 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.WorkspaceUpdateRequest>? Type1063 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceUpdateRequest? Type1064 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Providers? Type1065 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ProvidersStatus? Type1066 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ProvidersObject? Type1067 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VirtualKeys? Type1068 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VirtualKeysStatus? Type1069 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VirtualKeysObject? Type1070 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Invite? Type1071 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InviteStatus? Type1072 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InviteList? Type1073 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.InviteListObject? Type1074 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Invite>? Type1075 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.User? Type1076 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UserObject? Type1077 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UserRole? Type1078 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UserList? Type1079 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UserListObject? Type1080 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.User>? Type1081 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceMember? Type1082 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceMemberObject? Type1083 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceMemberOrgRole? Type1084 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceMemberRole? Type1085 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceMemberStatus? Type1086 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceMemberList? Type1087 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceMemberListObject? Type1088 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.WorkspaceMember>? Type1089 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Workspace? Type1090 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceDefaults? Type1091 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceDefaultsObject? Type1092 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceList? Type1093 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceListObject? Type1094 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Workspace>? Type1095 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceWithUsers? Type1096 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceWithUsersDefaults? Type1097 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WorkspaceWithUsersDefaultsObject? Type1098 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ScimWorkspaceMapping? Type1099 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ScimWorkspaceMappingRole? Type1100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Collection? Type1101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CollectionStatus? Type1102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CollectionDetails? Type1103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CollectionWithDetails? Type1104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CollectionWithDetailsVariant2? Type1105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ChildCollection? Type1106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CollectionWithChildCollections? Type1107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CollectionWithChildCollectionsVariant2? Type1108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ChildCollection>? Type1109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Label? Type1110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateLabelRequest? Type1111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateLabelRequest? Type1112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateLabelResponse? Type1113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListLabelsResponse? Type1114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Label>? Type1115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptSummary? Type1116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptSummaryObject? Type1117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Prompt? Type1118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptPromptVersionStatus? Type1119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type1120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptVersionSummary? Type1121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptVersionSummaryStatus? Type1122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptVersionSummaryObject? Type1123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptPartialSummary? Type1124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptPartialSummaryStatus? Type1125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptPartialSummaryObject? Type1126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptPartial? Type1127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptPartialStatus? Type1128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptPartialVersion? Type1129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptPartialVersionPromptVersionStatus? Type1130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptPartialVersionObject? Type1131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CustomLog? Type1132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CustomLogRequest? Type1133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CustomLogResponse? Type1134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CustomLogMetadata? Type1135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ExportListResponse? Type1136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ExportListResponseObject? Type1137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ExportItem>? Type1138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ExportItem? Type1139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GenerationsFilterSchema? Type1140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.LogExportsRequestedDataItem>? Type1141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ExportItemStatus? Type1142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ExportItemObject? Type1143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateExportResponse? Type1144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateExportResponseObject? Type1145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ExportTaskResponse? Type1146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ExportTaskResponseObject? Type1147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DownloadLogsResponse? Type1148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.LogObject? Type1149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.LogRequest? Type1150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.LogResponse? Type1151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnalyticsMetrics? Type1152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RequestResponseObject? Type1153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.LogRequestMethod? Type1154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.LogExportsRequestedDataItem? Type1155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AuditLogObjectList? Type1156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AuditLogObjectListRecord>? Type1157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AuditLogObjectListRecord? Type1158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AuditLogObjectListRecordMethod? Type1159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AuditLogObjectListRecordUserType? Type1160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AuditLogObjectListObject? Type1161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ApiKeyObject? Type1162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ApiKeyObjectType? Type1163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ApiKeyObjectStatus? Type1164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ApiKeyObjectCreationMode? Type1165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ApiKeyObjectRateLimit>? Type1166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ApiKeyObjectRateLimit? Type1167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ApiKeyObjectDefaults? Type1168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ApiKeyObjectObject? Type1169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ApiKeyObjectList? Type1170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ApiKeyObjectListObject? Type1171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ApiKeyObject>? Type1172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateApiKeyObject? Type1173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateApiKeyObjectRateLimit>? Type1174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateApiKeyObjectRateLimit? Type1175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateApiKeyObjectRateLimitType? Type1176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateApiKeyObjectRateLimitUnit? Type1177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateApiKeyObjectDefaults? Type1178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateApiKeyObjectRotationPolicy? Type1179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateApiKeyObjectRotationPolicyRotationPeriod? Type1180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateApiKeyObject? Type1181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.UpdateApiKeyObjectRateLimit>? Type1182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateApiKeyObjectRateLimit? Type1183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateApiKeyObjectRateLimitType? Type1184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateApiKeyObjectRateLimitUnit? Type1185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateApiKeyObjectDefaults? Type1186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateApiKeyObjectRotationPolicy? Type1187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateApiKeyObjectRotationPolicyRotationPeriod? Type1188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RotateApiKeyRequest? Type1189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RotateApiKeyResponse? Type1190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptRenderResponse? Type1191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.CreateChatCompletionRequest, global::Portkey.CreateCompletionRequest>? Type1192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateGuardrailRequest? Type1193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateGuardrailRequestTarget? Type1194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GuardrailCheck>? Type1195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailCheck? Type1196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailActions? Type1197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateGuardrailRequest? Type1198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailActionsOnSuccess? Type1199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailActionsOnSuccessFeedback? Type1200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailActionsOnFail? Type1201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailActionsOnFailFeedback? Type1202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailCheckId? Type1203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.JWTParameters? Type1204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ModelWhitelistParameters? Type1205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RegexMatchParameters? Type1206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SentenceCountParameters? Type1207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WordCountParameters? Type1208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CharacterCountParameters? Type1209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.JSONSchemaParameters? Type1210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.JSONKeysParameters? Type1211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ContainsParameters? Type1212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ValidUrlsParameters? Type1213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ContainsCodeParameters? Type1214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.WebhookParameters? Type1215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.EndsWithParameters? Type1216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UppercaseParameters? Type1217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RequiredMetadataKeysParameters? Type1218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AllowedRequestTypesParameters? Type1219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.SydeGuardParameters? Type1220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AporiaParameters? Type1221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PillarScanParameters? Type1222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PatronusParameters? Type1223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PatronusCustomParameters? Type1224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyModerationParameters? Type1225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyLanguageParameters? Type1226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyPIIParameters? Type1227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MistralModerationParameters? Type1228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BedrockGuardParameters? Type1229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PromptfooParameters? Type1230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AcuvityScanParameters? Type1231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureContentSafetyParameters? Type1232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzurePIIParameters? Type1233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PANWPrismaParameters? Type1234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BasicParameters? Type1235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateGuardrailResponse? Type1236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateGuardrailResponse? Type1237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListGuardrailsResponse? Type1238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GuardrailSummary>? Type1239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailSummary? Type1240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailSummaryTarget? Type1241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailSummaryStatus? Type1242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailDetails? Type1243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GuardrailDetailsVariant2? Type1244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.McpServerMapping>? Type1245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerMapping? Type1246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.McpServerMappingRunOnItem>? Type1247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerMappingRunOnItem? Type1248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Guid>? Type1249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkSyncMcpServerMappingsRequest? Type1250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Portkey.BulkSyncMcpServerMappingsRequestMcpServers2>? Type1251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkSyncMcpServerMappingsRequestMcpServers2? Type1252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.BulkSyncMcpServerMappingsRequestMcpServersRunOnItem>? Type1253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkSyncMcpServerMappingsRequestMcpServersRunOnItem? Type1254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkSyncMcpServerMappingsResponse? Type1255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpsertMcpServerMappingRequest? Type1256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.UpsertMcpServerMappingRequestRunOnItem>? Type1257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpsertMcpServerMappingRequestRunOnItem? Type1258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpsertMcpServerMappingResponse? Type1259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.JSONKeysParametersOperator? Type1260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ContainsParametersOperator? Type1261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ContainsCodeParametersFormat? Type1262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RequiredMetadataKeysParametersOperator? Type1263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AllowedRequestTypesParametersAllowedType>? Type1264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AllowedRequestTypesParametersAllowedType? Type1265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AllowedRequestTypesParametersBlockedType>? Type1266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AllowedRequestTypesParametersBlockedType? Type1267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PillarScanParametersScanner>? Type1268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PillarScanParametersScanner? Type1269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PortkeyModerationParametersCategorie>? Type1270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyModerationParametersCategorie? Type1271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyLanguageParametersLanguage? Type1272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PortkeyPIIParametersCategorie>? Type1273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyPIIParametersCategorie? Type1274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.MistralModerationParametersCategorie>? Type1275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.MistralModerationParametersCategorie? Type1276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AcuvityScanParametersLanguageValues? Type1277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AcuvityScanParametersPiiCategorie>? Type1278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AcuvityScanParametersPiiCategorie? Type1279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AcuvityScanParametersSecretsCategorie>? Type1280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AcuvityScanParametersSecretsCategorie? Type1281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AzureContentSafetyParametersCategorie>? Type1282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzureContentSafetyParametersCategorie? Type1283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AzurePIIParametersDomain? Type1284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BedrockBatchJob? Type1285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIBatchJob? Type1286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BedrockBatchParams? Type1287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CommonBatchParams? Type1288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIBatchJobCompletionWindow? Type1289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OpenAIBatchJobEndpoint? Type1290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyBatchJob? Type1291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyBatchOptions? Type1292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<global::Portkey.PortkeyBatchJobProviderOptionsBedrockOptions, global::Portkey.PortkeyBatchJobProviderOptionsVertexOptions>? Type1293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyBatchJobProviderOptionsBedrockOptions? Type1294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PortkeyBatchJobProviderOptionsVertexOptions? Type1295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VertexBatchJob? Type1296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.VertexBatchParams? Type1297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.Condition? Type1298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GroupBy? Type1299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateUsageLimitsPolicyRequest? Type1300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Condition>? Type1301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GroupBy>? Type1302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateUsageLimitsPolicyRequestType? Type1303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateUsageLimitsPolicyRequestPeriodicReset? Type1304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateUsageLimitsPolicyRequest? Type1305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateUsageLimitsPolicyRequestPeriodicReset? Type1306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateRateLimitsPolicyRequest? Type1307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateRateLimitsPolicyRequestType? Type1308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateRateLimitsPolicyRequestUnit? Type1309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateRateLimitsPolicyRequestTarget? Type1310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateRateLimitsPolicyRequest? Type1311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateRateLimitsPolicyRequestUnit? Type1312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPolicy? Type1313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPolicyType? Type1314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPolicyPeriodicReset? Type1315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPolicyStatus? Type1316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Portkey.ValueKeyUsage>? Type1317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ValueKeyUsage? Type1318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ValueKeyUsageStatus? Type1319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsPolicy? Type1320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsPolicyType? Type1321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsPolicyUnit? Type1322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsPolicyStatus? Type1323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsPolicyTarget? Type1324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreatePolicyResponse? Type1325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPolicyListResponse? Type1326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.UsageLimitsPolicy>? Type1327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPolicyResponse? Type1328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPolicyResponseVariant2? Type1329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPolicyEntity? Type1330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UsageLimitsPolicyEntityListResponse? Type1331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.UsageLimitsPolicyEntity>? Type1332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsPolicyListResponse? Type1333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.RateLimitsPolicy>? Type1334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsPolicyResponse? Type1335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.RateLimitsPolicyResponseVariant2? Type1336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMcpIntegration? Type1337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMcpIntegrationConfigurations? Type1338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMcpIntegrationAuthType? Type1339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMcpIntegrationTransport? Type1340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCreateResponse? Type1341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegration? Type1342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationAuthType? Type1343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationTransport? Type1344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationType? Type1345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationListItem? Type1346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationListItemType? Type1347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationListItemAuthType? Type1348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationListItemTransport? Type1349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationListResponse? Type1350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.McpIntegrationListItem>? Type1351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateMcpIntegration? Type1352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateMcpIntegrationConfigurations? Type1353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateMcpIntegrationAuthType? Type1354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateMcpIntegrationTransport? Type1355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationWorkspaceItem? Type1356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationWorkspacesListResponse? Type1357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.McpIntegrationWorkspaceItem>? Type1358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationWorkspacesLegacyResponse? Type1359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpIntegrationWorkspaces? Type1360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.BulkUpdateMcpIntegrationWorkspacesWorkspace>? Type1361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpIntegrationWorkspacesWorkspace? Type1362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpIntegrationWorkspacesGlobalWorkspaceAccess? Type1363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilityItem? Type1364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilityItemType? Type1365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilitiesCounts? Type1366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilitiesCountsTools? Type1367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilitiesCountsPrompts? Type1368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilitiesCountsResources? Type1369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilitiesCountsResourceTemplates? Type1370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilitiesListResponse? Type1371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.McpIntegrationCapabilityItem>? Type1372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpIntegrationCapabilities? Type1373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.BulkUpdateMcpIntegrationCapabilitiesCapabilitie>? Type1374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpIntegrationCapabilitiesCapabilitie? Type1375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpIntegrationCapabilitiesCapabilitieType? Type1376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilitiesBulkUpdateResponse? Type1377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationMetadata? Type1378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateMcpServer? Type1379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCreateResponse? Type1380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServer? Type1381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerMcpIntegrationDetails? Type1382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerListItem? Type1383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerListResponse? Type1384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.McpServerListItem>? Type1385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateMcpServer? Type1386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerTestResponse? Type1387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilityItem? Type1388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilityItemType? Type1389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilitiesCounts? Type1390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilitiesCountsTools? Type1391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilitiesCountsPrompts? Type1392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilitiesCountsResources? Type1393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilitiesCountsResourceTemplates? Type1394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilitiesListResponse? Type1395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.McpServerCapabilityItem>? Type1396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpServerCapabilities? Type1397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.BulkUpdateMcpServerCapabilitiesCapabilitie>? Type1398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpServerCapabilitiesCapabilitie? Type1399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpServerCapabilitiesCapabilitieType? Type1400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilitiesBulkUpdateResponse? Type1401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerUserAccessItem? Type1402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerUserAccessItemConnectionStatus? Type1403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerUserAccessListResponse? Type1404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.McpServerUserAccessItem>? Type1405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerUserAccessListResponseDefaultUserAccess? Type1406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpServerUserAccess? Type1407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.BulkUpdateMcpServerUserAccessUserAcces>? Type1408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpServerUserAccessUserAcces? Type1409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.BulkUpdateMcpServerUserAccessDefaultUserAccess? Type1410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerUserAccessBulkUpdateResponse? Type1411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerConnectionItem? Type1412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerConnectionsListResponse? Type1413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.McpServerConnectionItem>? Type1414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerConnectionDeleteResponse? Type1415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentAuthSettings? Type1416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentAuthSettingsInput? Type1417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentCredentials? Type1418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateDeploymentRequest? Type1419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateDeploymentRequestType? Type1420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateDeploymentRequest? Type1421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateDeploymentRequestType? Type1422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateDeploymentRequestStatus? Type1423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AllOf<global::Portkey.DeploymentAuthSettingsInput, global::Portkey.UpdateDeploymentRequestAuthSettings>? Type1424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateDeploymentRequestAuthSettings? Type1425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentCreateResponse? Type1426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentCreateResponseObject? Type1427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentListItem? Type1428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentListItemType? Type1429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentListItemStatus? Type1430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentListItemConnectionStatus? Type1431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentListItemObject? Type1432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentDetailResponse? Type1433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentDetailResponseVariant2? Type1434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AllOf<global::Portkey.DeploymentAuthSettings, global::Portkey.DeploymentDetailResponseVariant2AuthSettings>? Type1435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentDetailResponseVariant2AuthSettings? Type1436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.DeploymentDetailResponseVariant2Workspace>? Type1437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentDetailResponseVariant2Workspace? Type1438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentPingResponse? Type1439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentPingResponseStatus? Type1440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentPingResponseOutbound? Type1441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentPingResponseOutboundStatus? Type1442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentPingResponseInbound? Type1443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentPingResponseInboundStatus? Type1444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeploymentPingResponseObject? Type1445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateEgressAllowlistRequest? Type1446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateEgressAllowlistRequest? Type1447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.EgressAllowlistEntry? Type1448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.EgressAllowlistEntryStatus? Type1449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.EgressAllowlistEntryObject? Type1450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicySubject? Type1451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicySubjectType? Type1452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicySubjectDetails? Type1453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicySubjectDetailsType? Type1454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyTarget? Type1455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyMcpServerTarget? Type1456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyProviderTarget? Type1457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyTargetDiscriminator? Type1458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyTargetDiscriminatorType? Type1459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyMcpServerTargetType? Type1460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.AccessPolicyMcpServerTargetTools?, global::System.Collections.Generic.IList<string>>? Type1461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyMcpServerTargetTools? Type1462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyProviderTargetType? Type1463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.AccessPolicyProviderTargetModels?, global::System.Collections.Generic.IList<string>>? Type1464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyProviderTargetModels? Type1465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAccessPolicyRequest? Type1466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAccessPolicyRequestEffect? Type1467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AccessPolicySubject>? Type1468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AccessPolicyTarget>? Type1469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateAccessPolicyRequest? Type1470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateAccessPolicyRequestEffect? Type1471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicy? Type1472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyEffect? Type1473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AccessPolicySubjectDetails>? Type1474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyStatus? Type1475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyObject? Type1476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyListItem? Type1477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyListItemEffect? Type1478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyListItemStatus? Type1479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AccessPolicyListItemObject? Type1480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateCollectionsRequest? Type1481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutCollectionsRequest? Type1482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreatePromptRequest? Type1483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdatePromptRequest? Type1484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdatePromptVersionRequest? Type1485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdatePromptDefaultRequest? Type1486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreatePromptPartialRequest? Type1487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdatePromptPartialRequest? Type1488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdatePromptPartialDefaultRequest? Type1489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreatePromptCompletionRequest2? Type1490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreatePromptRenderRequest2? Type1491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<global::Portkey.OpenAIFinetuneJob, global::Portkey.BedrockFinetuneJob, global::Portkey.PortkeyFinetuneJob>? Type1492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.AnyOf<global::Portkey.OpenAIBatchJob, global::Portkey.BedrockBatchJob, global::Portkey.VertexBatchJob, global::Portkey.PortkeyBatchJob>? Type1493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateConfigRequest? Type1494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateConfigRequest? Type1495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateConfigRequestConfig? Type1496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateProvidersRequest? Type1497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutProvidersRequest? Type1498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVirtualKeysRequest? Type1499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVirtualKeysRequestProvider? Type1500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateVirtualKeysRequestDeploymentConfigItem>? Type1501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVirtualKeysRequestDeploymentConfigItem? Type1502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutVirtualKeysRequest? Type1503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PutVirtualKeysRequestDeploymentConfigItem>? Type1504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutVirtualKeysRequestDeploymentConfigItem? Type1505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminUsersRequest? Type1506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminUsersRequestRole? Type1507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminWorkspacesUsersRequest? Type1508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CreateAdminWorkspacesUsersRequestUser>? Type1509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminWorkspacesUsersRequestUser? Type1510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminWorkspacesUsersRequestUserRole? Type1511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminWorkspacesUsersRequest? Type1512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminWorkspacesUsersRequestRole? Type1513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminWorkspacesRequest? Type1514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminWorkspacesRequestDefaults? Type1515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminWorkspacesRequest? Type1516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminWorkspacesRequestDefaults? Type1517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateScimWorkspacesRequest? Type1518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateScimWorkspacesRequestRole? Type1519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSettingsRequest? Type1520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsRequest? Type1521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsRequestSsoSettings? Type1522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsRequestSsoSettingsType? Type1523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsJwtRequest? Type1524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsScimRequest? Type1525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsRequest? Type1526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsRequestRole? Type1527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsRequest? Type1528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsRequestRole? Type1529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminOrganisationAuthSettingsDomainsRequest? Type1530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsDomainsRequest? Type1531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminOrganisationAuthSettingsDomainsVerifyRequest? Type1532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsRequest? Type1533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsRequestWorkspaceOverrides? Type1534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneRequest? Type1535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionRequest? Type1536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionRequestEncryptionSettings? Type1537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsDataPlaneRequest? Type1538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaRequest? Type1539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequest? Type1540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<int?, string>? Type1541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope>? Type1542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope? Type1543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsLogExportsRequest? Type1544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsLogExportsRequestDeniedField>? Type1545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsLogExportsRequestDeniedField? Type1546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.CustomLog, global::System.Collections.Generic.IList<global::Portkey.CustomLog>>? Type1547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CustomLog>? Type1548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutLogsExportsRequest? Type1549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateLogsExportsRequest? Type1550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListModelsSort? Type1551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListModelsOrder? Type1552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListAssistantsOrder? Type1553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListInputItemsOrder? Type1554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListMessagesOrder? Type1555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListRunsOrder? Type1556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListRunStepsOrder? Type1557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListVectorStoresOrder? Type1558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListVectorStoreFilesOrder? Type1559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListVectorStoreFilesFilter? Type1560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListFilesInVectorStoreBatchOrder? Type1561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListFilesInVectorStoreBatchFilter? Type1562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetIntegrationsType? Type1563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminUsersInvitesRole? Type1564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminUsersInvitesStatus? Type1565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminUsersRole? Type1566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminWorkspacesUsersRole? Type1567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminWorkspacesStatus? Type1568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetScimWorkspacesRole? Type1569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsRole? Type1570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationsListType? Type1571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpIntegrationCapabilitiesListType? Type1572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.McpServerCapabilitiesListType? Type1573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetLogsPathFormat? Type1574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetLogsType? Type1575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAuditLogsMethod? Type1576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAuditLogsUserType? Type1577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateKeysType? Type1578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateKeysSubType? Type1579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListUsageLimitsPoliciesStatus? Type1580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListUsageLimitsPoliciesType? Type1581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetUsageLimitsPolicyStatus? Type1582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListUsageLimitsPolicyEntitiesStatus? Type1583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListRateLimitsPoliciesStatus? Type1584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListRateLimitsPoliciesType? Type1585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListRateLimitsPoliciesUnit? Type1586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListRateLimitsPoliciesTarget? Type1587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetRateLimitsPolicyStatus? Type1588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListAccessPoliciesEffect? Type1589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsProviderIncludeTotal? Type1590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListSecretReferencesManagerType? Type1591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListDeploymentsStatus? Type1592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListDeploymentsType? Type1593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.Dictionary<string, string>>? Type1594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateCollectionsResponse? Type1595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetCollectionsResponse? Type1596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.CollectionWithDetails>? Type1597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreatePromptResponse? Type1598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreatePromptResponseObject? Type1599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListPromptsResponse? Type1600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PromptSummary>? Type1601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdatePromptResponse? Type1602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PromptVersionSummary>? Type1603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreatePromptPartialResponse? Type1604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PromptPartialSummary>? Type1605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdatePromptPartialResponse? Type1606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PromptPartialVersion>? Type1607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreatePromptCompletionResponse? Type1608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.CreateChatCompletionResponse, global::Portkey.CreateCompletionResponse>? Type1609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.CreateTranscriptionResponseJson, global::Portkey.CreateTranscriptionResponseVerboseJson>? Type1610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.CreateTranslationResponseJson, global::Portkey.CreateTranslationResponseVerboseJson>? Type1611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListConfigsResponse? Type1612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ListConfigsResponseDataItem>? Type1613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListConfigsResponseDataItem? Type1614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateConfigResponse? Type1615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateConfigResponseData? Type1616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetConfigResponse? Type1617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetConfigResponseData? Type1618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetConfigResponseDataConfig? Type1619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetConfigResponseDataConfigRetry? Type1620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetConfigResponseDataConfigCache? Type1621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetConfigResponseDataConfigStrategy? Type1622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetConfigResponseDataConfigTarget>? Type1623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetConfigResponseDataConfigTarget? Type1624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateConfigResponse? Type1625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.UpdateConfigResponseData? Type1626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListConfigVersionsResponse? Type1627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.ListConfigVersionsResponseDataItem>? Type1628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListConfigVersionsResponseDataItem? Type1629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetIntegrationsResponse? Type1630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetIntegrationsResponseObject? Type1631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.IntegrationList>? Type1632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateIntegrationsResponse? Type1633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetProvidersResponse? Type1634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetProvidersResponseObject? Type1635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.Providers>? Type1636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateProvidersResponse? Type1637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutProvidersResponse? Type1638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetVirtualKeysResponse? Type1639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetVirtualKeysResponseObject? Type1640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.VirtualKeys>? Type1641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetVirtualKeysResponse2? Type1642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetVirtualKeysResponseData? Type1643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVirtualKeysResponse? Type1644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVirtualKeysResponseData? Type1645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVirtualKeysResponse2? Type1646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateVirtualKeysResponseData2? Type1647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetVirtualKeysResponse3? Type1648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutVirtualKeysResponse2? Type1649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutVirtualKeysResponseData? Type1650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteVirtualKeysResponse2? Type1651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteVirtualKeysResponseData? Type1652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminUsersInvitesResendResponse? Type1653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetScimWorkspacesResponse? Type1654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetScimWorkspacesResponseMapping>? Type1655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetScimWorkspacesResponseMapping? Type1656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetScimWorkspacesResponseMappingRole? Type1657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.DeleteScimWorkspacesResponse? Type1658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSettingsResponse? Type1659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSettingsResponseObject? Type1660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSettingsResponse? Type1661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSettingsResponseObject? Type1662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsResponse? Type1663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsResponseObject? Type1664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsResponseSsoSettings? Type1665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsResponse? Type1666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsResponseObject? Type1667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsJwtResponse? Type1668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsJwtResponseObject? Type1669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsJwtResponseJwks? Type1670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsJwtResponse? Type1671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsJwtResponseObject? Type1672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsJwtResponseJwks? Type1673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsScimResponse? Type1674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsScimResponseObject? Type1675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsScimResponseScimSettings? Type1676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<int?, bool?>? Type1677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsScimResponse? Type1678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsScimResponseObject? Type1679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsScimResponseScimSettings? Type1680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponse? Type1681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponseObject? Type1682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponseMapping>? Type1683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponseMapping? Type1684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponseMappingRole? Type1685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponse? Type1686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponseObject? Type1687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminOrganisationAuthSettingsScimMappingsResponseRole? Type1688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponse? Type1689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponseObject? Type1690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationAuthSettingsScimMappingsResponseRole? Type1691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponse? Type1692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponseObject? Type1693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponseDomain>? Type1694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponseDomain? Type1695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminOrganisationAuthSettingsDomainsResponse? Type1696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAdminOrganisationAuthSettingsDomainsResponseObject? Type1697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSecuritySettingsPermissionsResponse? Type1698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSecuritySettingsPermissionsResponseObject? Type1699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSecuritySettingsPermissionsResponseWorkspaceOverrides? Type1700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsResponse? Type1701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsResponseObject? Type1702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsPermissionsResponseWorkspaceOverrides? Type1703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSecuritySettingsDataPlaneResponse? Type1704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSecuritySettingsDataPlaneResponseObject? Type1705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponse? Type1706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObject? Type1707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponse? Type1708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponseObject? Type1709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponseType? Type1710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationSecuritySettingsEncryptionResponseProvider? Type1711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponse? Type1712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseObject? Type1713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseType? Type1714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseProvider? Type1715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsDataPlaneResponse? Type1716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsDataPlaneResponseObject? Type1717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsDataPlaneResponse? Type1718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsDataPlaneResponseObject? Type1719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsMetadataSchemaResponse? Type1720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsMetadataSchemaResponseObject? Type1721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaResponse? Type1722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsMetadataSchemaResponseObject? Type1723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponse? Type1724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponseObject? Type1725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope>? Type1726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope? Type1727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponse? Type1728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseObject? Type1729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope>? Type1730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope? Type1731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponse? Type1732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponseObject? Type1733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponseDeniedField>? Type1734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponseDeniedField? Type1735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponse? Type1736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponseObject? Type1737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponseDeniedField>? Type1738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponseDeniedField? Type1739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.McpIntegrationWorkspacesListResponse, global::Portkey.McpIntegrationWorkspacesLegacyResponse>? Type1740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateKeysResponse? Type1741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateKeysResponseObject? Type1742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAccessPolicyResponse? Type1743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateAccessPolicyResponseObject? Type1744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListAccessPoliciesResponse? Type1745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListAccessPoliciesResponseObject? Type1746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.AccessPolicyListItem>? Type1747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsRequestsResponse? Type1748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsRequestsResponseSummary? Type1749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsRequestsResponseDataPoint>? Type1750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsRequestsResponseDataPoint? Type1751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsRequestsResponseObject? Type1752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCostResponse? Type1753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCostResponseSummary? Type1754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsCostResponseDataPoint>? Type1755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCostResponseDataPoint? Type1756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCostResponseObject? Type1757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsLatencyResponse? Type1758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsLatencyResponseSummary? Type1759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsLatencyResponseDataPoint>? Type1760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsLatencyResponseDataPoint? Type1761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsLatencyResponseObject? Type1762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsTokensResponse? Type1763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsTokensResponseSummary? Type1764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsTokensResponseDataPoint>? Type1765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsTokensResponseDataPoint? Type1766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsTokensResponseObject? Type1767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsUsersResponse? Type1768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsUsersResponseSummary? Type1769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsUsersResponseDataPoint>? Type1770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsUsersResponseDataPoint? Type1771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsUsersResponseObject? Type1772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsUsersRequestsResponse? Type1773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsUsersRequestsResponseSummary? Type1774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsUsersRequestsResponseDataPoint>? Type1775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsUsersRequestsResponseDataPoint? Type1776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsUsersRequestsResponseObject? Type1777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsResponse? Type1778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsResponseSummary? Type1779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsErrorsResponseDataPoint>? Type1780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsResponseDataPoint? Type1781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsResponseObject? Type1782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsRateResponse? Type1783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsRateResponseSummary? Type1784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsErrorsRateResponseDataPoint>? Type1785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsRateResponseDataPoint? Type1786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsRateResponseObject? Type1787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsStacksResponse? Type1788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsStacksResponseSummary? Type1789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsErrorsStacksResponseDataPoint>? Type1790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsStacksResponseDataPoint? Type1791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsErrorsStacksResponseDataPointStat>? Type1792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsStacksResponseDataPointStat? Type1793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsStacksResponseObject? Type1794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsStatusCodesResponse? Type1795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsStatusCodesResponseSummary? Type1796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsErrorsStatusCodesResponseDataPoint>? Type1797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsStatusCodesResponseDataPoint? Type1798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsErrorsStatusCodesResponseObject? Type1799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsRequestsRescuedResponse? Type1800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsRequestsRescuedResponseSummary? Type1801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsRequestsRescuedResponseDataPoint>? Type1802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsRequestsRescuedResponseDataPoint? Type1803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsRequestsRescuedResponseDataPointRetryItem>? Type1804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsRequestsRescuedResponseDataPointRetryItem? Type1805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsRequestsRescuedResponseObject? Type1806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCacheHitRateResponse? Type1807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCacheHitRateResponseSummary? Type1808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsCacheHitRateResponseDataPoint>? Type1809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCacheHitRateResponseDataPoint? Type1810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCacheHitRateResponseObject? Type1811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCacheLatencyResponse? Type1812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsCacheLatencyResponseDataPoint>? Type1813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCacheLatencyResponseDataPoint? Type1814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsCacheLatencyResponseObject? Type1815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksResponse? Type1816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksResponseSummary? Type1817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsFeedbacksResponseDataPoint>? Type1818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksResponseDataPoint? Type1819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksResponseObject? Type1820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksScoresResponse? Type1821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksScoresResponseSummary? Type1822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsFeedbacksScoresResponseDataPoint>? Type1823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksScoresResponseDataPoint? Type1824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksScoresResponseObject? Type1825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksWeightedResponse? Type1826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksWeightedResponseSummary? Type1827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsFeedbacksWeightedResponseDataPoint>? Type1828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksWeightedResponseDataPoint? Type1829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksWeightedResponseObject? Type1830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksAiModelsResponse? Type1831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGraphsFeedbacksAiModelsResponseDataPoint>? Type1832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksAiModelsResponseDataPoint? Type1833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGraphsFeedbacksAiModelsResponseObject? Type1834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsSummaryCacheResponse? Type1835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsSummaryCacheResponseSummary? Type1836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsSummaryCacheResponseObject? Type1837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsUsersResponse? Type1838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsUsersResponseObject? Type1839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGroupsUsersResponseDataItem>? Type1840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsUsersResponseDataItem? Type1841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsUsersResponseDataItemObject? Type1842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsAiModelsResponse? Type1843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsAiModelsResponseObject? Type1844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGroupsAiModelsResponseDataItem>? Type1845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsAiModelsResponseDataItem? Type1846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsAiModelsResponseDataItemObject? Type1847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsProviderResponse? Type1848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsProviderResponseObject? Type1849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGroupsProviderResponseDataItem>? Type1850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsProviderResponseDataItem? Type1851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsMetadataResponse? Type1852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsMetadataResponseObject? Type1853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGroupsMetadataResponseDataItem>? Type1854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsMetadataResponseDataItem? Type1855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsMetadataResponseDataItemObject? Type1856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsMcpResponse? Type1857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsMcpResponseObject? Type1858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGroupsMcpResponseDataItem>? Type1859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsMcpResponseDataItem? Type1860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsMcpResponseDataItemObject? Type1861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsA2aResponse? Type1862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsA2aResponseObject? Type1863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGroupsA2aResponseDataItem>? Type1864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsA2aResponseDataItem? Type1865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsA2aResponseDataItemObject? Type1866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsWorkspacesResponse? Type1867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsWorkspacesResponseObject? Type1868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.GetAnalyticsGroupsWorkspacesResponseDataItem>? Type1869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsWorkspacesResponseDataItem? Type1870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetAnalyticsGroupsWorkspacesResponseDataItemObject? Type1871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.GetModelPricingResponse? Type1872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListSecretReferencesResponse? Type1873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListSecretReferencesResponseObject? Type1874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.SecretReferenceListItem>? Type1875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSecretReferenceResponse? Type1876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateSecretReferenceResponseObject? Type1877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListDeploymentsResponse? Type1878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListDeploymentsResponseObject? Type1879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.DeploymentListItem>? Type1880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListEgressAllowlistResponse? Type1881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.ListEgressAllowlistResponseObject? Type1882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Portkey.EgressAllowlistEntry>? Type1883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateEgressAllowlistEntryResponse? Type1884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.CreateEgressAllowlistEntryResponseObject? Type1885 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.AnthropicTextContent, global::Portkey.AnthropicImageContent>>>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.AnthropicTextContent, global::Portkey.AnthropicImageContent>>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.List<global::Portkey.AnthropicContentBlock>>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AnthropicContentBlock>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AnthropicSystemContentVariant2Item>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AnthropicMessage>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AnthropicTool>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.ModelCalculateOperation, global::Portkey.ModelValueReference>>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.WorkspaceInvite>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Model>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.List<string>, global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<int>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.List<string>>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateCompletionResponseChoice>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<string, double>>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.List<global::Portkey.ChatCompletionRequestMessageContentPart>>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChatCompletionRequestMessageContentPart>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChatCompletionMessageToolCall>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.FileSearchToolCallResult>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OutputContent>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Annotation>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChatCompletionMessageContentBlock>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChatCompletionMessageToolCallChunk>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChatCompletionRequestMessage>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChatCompletionTool>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChatCompletionFunctions>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateChatCompletionResponseChoice>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChatCompletionTokenLogprob>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateChatCompletionFunctionResponseChoice>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<long>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChatCompletionTokenLogprobTopLogprob>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.FineTuningJob>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateChatCompletionStreamResponseChoice>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Image>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.InputContent>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateModerationResponseResult>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.List<global::Portkey.InputItem>>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.InputItem>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Includable>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OpenAIFile>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.FineTuningJobEvent>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.FineTuningJobCheckpoint>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Embedding>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.RerankDocument>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.RerankResult>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OcrPage>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OcrPageImage>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateTranscriptionRequestTimestampGranularitie>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.TranscriptionWord>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.TranscriptionSegment>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Coordinate>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.List<global::Portkey.InputContent>>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.FineTuningIntegration>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CodeInterpreterFileOutputFile>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CodeInterpreterToolOutput>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.ComparisonFilter, object>>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ComputerToolCallSafetyCheck>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ReasoningItemSummaryItem>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OutputItem>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ItemResource>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ResponseModalitie>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ResponseModalitiesTextOnlyItem>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Tool>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.AssistantToolsCode, global::Portkey.AssistantToolsFileSearch, global::Portkey.AssistantToolsFunction>>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateAssistantRequestToolResourcesFileSearchVectorStore>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AssistantObject>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.RunToolCallObject>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateMessageRequest>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.RunObject>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.SubmitToolOutputsRunRequestToolOutput>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateThreadRequestToolResourcesFileSearchVectorStore>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ThreadObject>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.MessageContentImageFileObject, global::Portkey.MessageContentImageUrlObject, global::Portkey.MessageContentTextObject>>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.MessageObjectAttachment>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.AssistantToolsCode, global::Portkey.AssistantToolsFileSearchTypeOnly>>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.MessageDeltaContentImageFileObject, global::Portkey.MessageDeltaContentTextObject, global::Portkey.MessageDeltaContentImageUrlObject>>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<string, global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.MessageContentImageFileObject, global::Portkey.MessageContentImageUrlObject, global::Portkey.MessageRequestContentTextObject>>>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.MessageContentImageFileObject, global::Portkey.MessageContentImageUrlObject, global::Portkey.MessageRequestContentTextObject>>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateMessageRequestAttachment>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.MessageObject>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.MessageContentTextAnnotationsFileCitationObject, global::Portkey.MessageContentTextAnnotationsFilePathObject>>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.MessageDeltaContentTextAnnotationsFileCitationObject, global::Portkey.MessageDeltaContentTextAnnotationsFilePathObject>>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.RunStepObject>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.OneOf<global::Portkey.RunStepDetailsToolCallsCodeOutputLogsObject, global::Portkey.RunStepDetailsToolCallsCodeOutputImageObject>>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.VectorStoreSearchResultContentObject>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.VectorStoreSearchResultItem>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.VectorStoreObject>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.VectorStoreFileObject>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.BatchErrorsDataItem>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Batch>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.SecretMapping>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.UsageLimits>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.RateLimits>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AzureDeploymentConfig>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.IntegrationModel>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ModelUpdateRequest>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.IntegrationWorkspace>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.WorkspaceUpdateRequest>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Invite>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.User>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.WorkspaceMember>? ListType102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Workspace>? ListType103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ChildCollection>? ListType104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Label>? ListType105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ExportItem>? ListType107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.LogExportsRequestedDataItem>? ListType108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AuditLogObjectListRecord>? ListType109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ApiKeyObjectRateLimit>? ListType110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ApiKeyObject>? ListType111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateApiKeyObjectRateLimit>? ListType112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.UpdateApiKeyObjectRateLimit>? ListType113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GuardrailCheck>? ListType114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GuardrailSummary>? ListType115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.McpServerMapping>? ListType116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.McpServerMappingRunOnItem>? ListType117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Guid>? ListType118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.BulkSyncMcpServerMappingsRequestMcpServersRunOnItem>? ListType119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.UpsertMcpServerMappingRequestRunOnItem>? ListType120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AllowedRequestTypesParametersAllowedType>? ListType121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AllowedRequestTypesParametersBlockedType>? ListType122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PillarScanParametersScanner>? ListType123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PortkeyModerationParametersCategorie>? ListType124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PortkeyPIIParametersCategorie>? ListType125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.MistralModerationParametersCategorie>? ListType126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AcuvityScanParametersPiiCategorie>? ListType127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AcuvityScanParametersSecretsCategorie>? ListType128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AzureContentSafetyParametersCategorie>? ListType129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Condition>? ListType130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GroupBy>? ListType131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.UsageLimitsPolicy>? ListType132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.UsageLimitsPolicyEntity>? ListType133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.RateLimitsPolicy>? ListType134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.McpIntegrationListItem>? ListType135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.McpIntegrationWorkspaceItem>? ListType136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.BulkUpdateMcpIntegrationWorkspacesWorkspace>? ListType137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.McpIntegrationCapabilityItem>? ListType138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.BulkUpdateMcpIntegrationCapabilitiesCapabilitie>? ListType139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.McpServerListItem>? ListType140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.McpServerCapabilityItem>? ListType141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.BulkUpdateMcpServerCapabilitiesCapabilitie>? ListType142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.McpServerUserAccessItem>? ListType143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.BulkUpdateMcpServerUserAccessUserAcces>? ListType144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.McpServerConnectionItem>? ListType145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.DeploymentDetailResponseVariant2Workspace>? ListType146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.AccessPolicyMcpServerTargetTools?, global::System.Collections.Generic.List<string>>? ListType147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.AccessPolicyProviderTargetModels?, global::System.Collections.Generic.List<string>>? ListType148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AccessPolicySubject>? ListType149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AccessPolicyTarget>? ListType150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AccessPolicySubjectDetails>? ListType151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateVirtualKeysRequestDeploymentConfigItem>? ListType152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PutVirtualKeysRequestDeploymentConfigItem>? ListType153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CreateAdminWorkspacesUsersRequestUser>? ListType154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope>? ListType155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PutAdminOrganisationEnforcementsLogExportsRequestDeniedField>? ListType156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Portkey.OneOf<global::Portkey.CustomLog, global::System.Collections.Generic.List<global::Portkey.CustomLog>>? ListType157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CustomLog>? ListType158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.CollectionWithDetails>? ListType159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PromptSummary>? ListType160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PromptVersionSummary>? ListType161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PromptPartialSummary>? ListType162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PromptPartialVersion>? ListType163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ListConfigsResponseDataItem>? ListType164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetConfigResponseDataConfigTarget>? ListType165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.ListConfigVersionsResponseDataItem>? ListType166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.IntegrationList>? ListType167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.Providers>? ListType168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.VirtualKeys>? ListType169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetScimWorkspacesResponseMapping>? ListType170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAdminOrganisationAuthSettingsScimMappingsResponseMapping>? ListType171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAdminOrganisationAuthSettingsDomainsResponseDomain>? ListType172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope>? ListType173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope>? ListType174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAdminOrganisationEnforcementsLogExportsResponseDeniedField>? ListType175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.PutAdminOrganisationEnforcementsLogExportsResponseDeniedField>? ListType176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.AccessPolicyListItem>? ListType177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsRequestsResponseDataPoint>? ListType178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsCostResponseDataPoint>? ListType179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsLatencyResponseDataPoint>? ListType180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsTokensResponseDataPoint>? ListType181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsUsersResponseDataPoint>? ListType182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsUsersRequestsResponseDataPoint>? ListType183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsErrorsResponseDataPoint>? ListType184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsErrorsRateResponseDataPoint>? ListType185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsErrorsStacksResponseDataPoint>? ListType186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsErrorsStacksResponseDataPointStat>? ListType187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsErrorsStatusCodesResponseDataPoint>? ListType188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsRequestsRescuedResponseDataPoint>? ListType189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsRequestsRescuedResponseDataPointRetryItem>? ListType190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsCacheHitRateResponseDataPoint>? ListType191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsCacheLatencyResponseDataPoint>? ListType192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsFeedbacksResponseDataPoint>? ListType193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsFeedbacksScoresResponseDataPoint>? ListType194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsFeedbacksWeightedResponseDataPoint>? ListType195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGraphsFeedbacksAiModelsResponseDataPoint>? ListType196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGroupsUsersResponseDataItem>? ListType197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGroupsAiModelsResponseDataItem>? ListType198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGroupsProviderResponseDataItem>? ListType199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGroupsMetadataResponseDataItem>? ListType200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGroupsMcpResponseDataItem>? ListType201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGroupsA2aResponseDataItem>? ListType202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.GetAnalyticsGroupsWorkspacesResponseDataItem>? ListType203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.SecretReferenceListItem>? ListType204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.DeploymentListItem>? ListType205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Portkey.EgressAllowlistEntry>? ListType206 { get; set; }
    }
}