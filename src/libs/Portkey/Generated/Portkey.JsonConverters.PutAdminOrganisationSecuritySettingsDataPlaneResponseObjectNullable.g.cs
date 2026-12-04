#nullable enable

namespace Portkey.JsonConverters
{
    /// <inheritdoc />
    public sealed class PutAdminOrganisationSecuritySettingsDataPlaneResponseObjectNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObject?>
    {
        /// <inheritdoc />
        public override global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObject? Read(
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
                        return global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObjectExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObject)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObject?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObject? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Portkey.PutAdminOrganisationSecuritySettingsDataPlaneResponseObjectExtensions.ToValueString(value.Value));
            }
        }
    }
}
