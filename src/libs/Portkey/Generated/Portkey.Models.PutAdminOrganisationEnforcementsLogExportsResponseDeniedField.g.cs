
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationEnforcementsLogExportsResponseDeniedField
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
    public static class PutAdminOrganisationEnforcementsLogExportsResponseDeniedFieldExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationEnforcementsLogExportsResponseDeniedField value)
        {
            return value switch
            {
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.AiModel => "ai_model",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.AiOrg => "ai_org",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Config => "config",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Cost => "cost",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.CostCurrency => "cost_currency",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.CreatedAt => "created_at",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Id => "id",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Metadata => "metadata",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.PromptSlug => "prompt_slug",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.ReqUnits => "req_units",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Request => "request",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.RequestUrl => "request_url",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResUnits => "res_units",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Response => "response",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResponseStatusCode => "response_status_code",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResponseTime => "response_time",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.TotalUnits => "total_units",
                PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.TraceId => "trace_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationEnforcementsLogExportsResponseDeniedField? ToEnum(string value)
        {
            return value switch
            {
                "ai_model" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.AiModel,
                "ai_org" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.AiOrg,
                "config" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Config,
                "cost" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Cost,
                "cost_currency" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.CostCurrency,
                "created_at" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.CreatedAt,
                "id" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Id,
                "metadata" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Metadata,
                "prompt_slug" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.PromptSlug,
                "req_units" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.ReqUnits,
                "request" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Request,
                "request_url" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.RequestUrl,
                "res_units" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResUnits,
                "response" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.Response,
                "response_status_code" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResponseStatusCode,
                "response_time" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.ResponseTime,
                "total_units" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.TotalUnits,
                "trace_id" => PutAdminOrganisationEnforcementsLogExportsResponseDeniedField.TraceId,
                _ => null,
            };
        }
    }
}