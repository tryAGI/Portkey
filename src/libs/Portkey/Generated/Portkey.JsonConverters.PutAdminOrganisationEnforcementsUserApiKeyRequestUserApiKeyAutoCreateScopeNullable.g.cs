#nullable enable

namespace Portkey.JsonConverters
{
    /// <inheritdoc />
    public sealed class PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScopeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope?>
    {
        /// <inheritdoc />
        public override global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope? Read(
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
                        return global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScopeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScope? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Portkey.PutAdminOrganisationEnforcementsUserApiKeyRequestUserApiKeyAutoCreateScopeExtensions.ToValueString(value.Value));
            }
        }
    }
}
