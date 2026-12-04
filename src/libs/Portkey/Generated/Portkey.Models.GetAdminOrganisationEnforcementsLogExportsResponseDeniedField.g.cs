
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAdminOrganisationEnforcementsLogExportsResponseDeniedField
    {
        /// <summary>
        ///
        /// </summary>
        AiModel,
        /// <summary>
        ///
        /// </summary>
        AiOrg,
        /// <summary>
        ///
        /// </summary>
        Config,
        /// <summary>
        ///
        /// </summary>
        Cost,
        /// <summary>
        ///
        /// </summary>
        CostCurrency,
        /// <summary>
        ///
        /// </summary>
        CreatedAt,
        /// <summary>
        ///
        /// </summary>
        Id,
        /// <summary>
        ///
        /// </summary>
        Metadata,
        /// <summary>
        ///
        /// </summary>
        PromptSlug,
        /// <summary>
        ///
        /// </summary>
        ReqUnits,
        /// <summary>
        ///
        /// </summary>
        Request,
        /// <summary>
        ///
        /// </summary>
        RequestUrl,
        /// <summary>
        ///
        /// </summary>
        ResUnits,
        /// <summary>
        ///
        /// </summary>
        Response,
        /// <summary>
        ///
        /// </summary>
        ResponseStatusCode,
        /// <summary>
        ///
        /// </summary>
        ResponseTime,
        /// <summary>
        ///
        /// </summary>
        TotalUnits,
        /// <summary>
        ///
        /// </summary>
        TraceId,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAdminOrganisationEnforcementsLogExportsResponseDeniedFieldExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAdminOrganisationEnforcementsLogExportsResponseDeniedField value)
        {
            return value switch
            {
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.AiModel => "ai_model",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.AiOrg => "ai_org",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Config => "config",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Cost => "cost",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.CostCurrency => "cost_currency",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.CreatedAt => "created_at",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Id => "id",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Metadata => "metadata",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.PromptSlug => "prompt_slug",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.ReqUnits => "req_units",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Request => "request",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.RequestUrl => "request_url",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResUnits => "res_units",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Response => "response",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResponseStatusCode => "response_status_code",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResponseTime => "response_time",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.TotalUnits => "total_units",
                GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.TraceId => "trace_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAdminOrganisationEnforcementsLogExportsResponseDeniedField? ToEnum(string value)
        {
            return value switch
            {
                "ai_model" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.AiModel,
                "ai_org" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.AiOrg,
                "config" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Config,
                "cost" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Cost,
                "cost_currency" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.CostCurrency,
                "created_at" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.CreatedAt,
                "id" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Id,
                "metadata" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Metadata,
                "prompt_slug" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.PromptSlug,
                "req_units" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.ReqUnits,
                "request" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Request,
                "request_url" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.RequestUrl,
                "res_units" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResUnits,
                "response" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.Response,
                "response_status_code" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResponseStatusCode,
                "response_time" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResponseTime,
                "total_units" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.TotalUnits,
                "trace_id" => GetAdminOrganisationEnforcementsLogExportsResponseDeniedField.TraceId,
                _ => null,
            };
        }
    }
}