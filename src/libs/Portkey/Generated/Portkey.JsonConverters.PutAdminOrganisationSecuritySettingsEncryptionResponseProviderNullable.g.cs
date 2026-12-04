#nullable enable

namespace Portkey.JsonConverters
{
    /// <inheritdoc />
    public sealed class PutAdminOrganisationSecuritySettingsEncryptionResponseProviderNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseProvider?>
    {
        /// <inheritdoc />
        public override global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseProvider? Read(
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
                        return global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseProviderExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseProvider)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseProvider?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseProvider? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Portkey.PutAdminOrganisationSecuritySettingsEncryptionResponseProviderExtensions.ToValueString(value.Value));
            }
        }
    }
}
