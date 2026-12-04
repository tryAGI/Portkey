#nullable enable

namespace Portkey.JsonConverters
{
    /// <inheritdoc />
    public sealed class PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScopeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope?>
    {
        /// <inheritdoc />
        public override global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope? Read(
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
                        return global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScopeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScope? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyResponseUserApiKeyAutoCreateScopeExtensions.ToValueString(value.Value));
            }
        }
    }
}
