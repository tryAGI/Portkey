#nullable enable

namespace Portkey.JsonConverters
{
    /// <inheritdoc />
    public sealed class PutAdminOrganisationEnforcementsUserApiKeyResponseObjectNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseObject?>
    {
        /// <inheritdoc />
        public override global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseObject? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseObjectExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseObject)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseObject?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseObject? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseObjectExtensions.ToValueString(value.Value));
            }
        }
    }
}
