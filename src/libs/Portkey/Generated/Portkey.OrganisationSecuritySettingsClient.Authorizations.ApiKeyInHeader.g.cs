
#nullable enable

namespace Portkey
{
    public sealed partial class OrganisationSecuritySettingsClient
    {

        /// <inheritdoc/>
        public void AuthorizeUsingApiKeyInHeader(
            string apiKey)
        {
            apiKey = apiKey ?? throw new global::System.ArgumentNullException(nameof(apiKey));

            for (var i = Authorizations.Count - 1; i >= 0; i--)
            {
                var __authorization = Authorizations[i];
                if (__authorization.Type == "ApiKey" &&
                    __authorization.Location == "Header" &&
                    __authorization.Name == "x-portkey-api-key")
                {
                    Authorizations.RemoveAt(i);
                }
            }

            Authorizations.Add(new global::Portkey.EndPointAuthorization
            {
                Type = "ApiKey",
                SchemeId = "ApikeyXPortkeyApiKey",
                Location = "Header",
                Name = "x-portkey-api-key",
                Value = apiKey,
            });
        }
    }
}