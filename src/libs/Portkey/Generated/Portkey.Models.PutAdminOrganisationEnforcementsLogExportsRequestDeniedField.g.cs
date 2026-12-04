
#nullable enable

namespace Portkey
{
    /// <summary>
    ///
    /// </summary>
    public enum PutAdminOrganisationEnforcementsLogExportsRequestDeniedField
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
    public static class PutAdminOrganisationEnforcementsLogExportsRequestDeniedFieldExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutAdminOrganisationEnforcementsLogExportsRequestDeniedField value)
        {
            return value switch
            {
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.AiModel => "ai_model",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.AiOrg => "ai_org",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Config => "config",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Cost => "cost",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.CostCurrency => "cost_currency",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.CreatedAt => "created_at",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Id => "id",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Metadata => "metadata",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.PromptSlug => "prompt_slug",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.ReqUnits => "req_units",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Request => "request",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.RequestUrl => "request_url",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.ResUnits => "res_units",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Response => "response",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.ResponseStatusCode => "response_status_code",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.ResponseTime => "response_time",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.TotalUnits => "total_units",
                PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.TraceId => "trace_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutAdminOrganisationEnforcementsLogExportsRequestDeniedField? ToEnum(string value)
        {
            return value switch
            {
                "ai_model" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.AiModel,
                "ai_org" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.AiOrg,
                "config" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Config,
                "cost" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Cost,
                "cost_currency" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.CostCurrency,
                "created_at" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.CreatedAt,
                "id" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Id,
                "metadata" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Metadata,
                "prompt_slug" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.PromptSlug,
                "req_units" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.ReqUnits,
                "request" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Request,
                "request_url" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.RequestUrl,
                "res_units" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.ResUnits,
                "response" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.Response,
                "response_status_code" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.ResponseStatusCode,
                "response_time" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.ResponseTime,
                "total_units" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.TotalUnits,
                "trace_id" => PutAdminOrganisationEnforcementsLogExportsRequestDeniedField.TraceId,
                _ => null,
            };
        }
    }
}