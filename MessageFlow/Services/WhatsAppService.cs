using MessageFlow.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace MessageFlow.Services
{
    public class WhatsAppService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WhatsAppService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<WhatsAppSendResult> SendTextMessageAsync(
    string phoneNumber,
    string message)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            var accessToken =
                _configuration["WhatsApp:AccessToken"];

            var phoneNumberId =
                _configuration["WhatsApp:PhoneNumberId"];

            var apiVersion =
                _configuration["WhatsApp:ApiVersion"];

            var url =
                $"https://graph.facebook.com/{apiVersion}/{phoneNumberId}/messages";

            var requestBody = new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = phoneNumber,
                type = "text",

                text = new
                {
                    preview_url = false,
                    body = message
                }
            };

            return await SendApiRequestAsync(
                url,
                accessToken!,
                requestBody);
        }

        public async Task<string> UploadMediaAsync(
    string filePath,
    string contentType)
        {
            var accessToken =
                _configuration["WhatsApp:AccessToken"];

            var phoneNumberId =
                _configuration["WhatsApp:PhoneNumberId"];

            var apiVersion =
                _configuration["WhatsApp:ApiVersion"];

            var url =
                $"https://graph.facebook.com/{apiVersion}/{phoneNumberId}/media";

            using var form = new MultipartFormDataContent();

            await using var stream =
                new FileStream(filePath, FileMode.Open, FileAccess.Read);

            var fileContent =
                new StreamContent(stream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(contentType);

            form.Add(fileContent, "file", Path.GetFileName(filePath));
            form.Add(new StringContent("whatsapp"), "messaging_product");

            var request =
                new HttpRequestMessage(HttpMethod.Post, url);

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);

            request.Content = form;

            var response =
                await _httpClient.SendAsync(request);

            var responseBody =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(responseBody);
            }

            using var json =
                JsonDocument.Parse(responseBody);

            return json.RootElement
                .GetProperty("id")
                .GetString()!;
        }
        public async Task<WhatsAppSendResult> SendImageAsync(
    string phoneNumber,
    string mediaId,
    string? caption = null)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            var accessToken =
                _configuration["WhatsApp:AccessToken"];

            var phoneNumberId =
                _configuration["WhatsApp:PhoneNumberId"];

            var apiVersion =
                _configuration["WhatsApp:ApiVersion"];

            var url =
                $"https://graph.facebook.com/{apiVersion}/{phoneNumberId}/messages";

            var requestBody = new
            {
                messaging_product = "whatsapp",
                to = phoneNumber,
                type = "image",

                image = new
                {
                    id = mediaId,
                    caption = caption
                }
            };

            return await SendApiRequestAsync(
                url,
                accessToken!,
                requestBody);
        }

        public async Task<WhatsAppSendResult> SendDocumentAsync(
    string phoneNumber,
    string mediaId,
    string fileName,
    string? caption = null)
        {
            phoneNumber = NormalizePhoneNumber(phoneNumber);

            var accessToken =
                _configuration["WhatsApp:AccessToken"];

            var phoneNumberId =
                _configuration["WhatsApp:PhoneNumberId"];

            var apiVersion =
                _configuration["WhatsApp:ApiVersion"];

            var url =
                $"https://graph.facebook.com/{apiVersion}/{phoneNumberId}/messages";

            var requestBody = new
            {
                messaging_product = "whatsapp",
                to = phoneNumber,
                type = "document",

                document = new
                {
                    id = mediaId,
                    filename = fileName,
                    caption = caption
                }
            };

            return await SendApiRequestAsync(
                url,
                accessToken!,
                requestBody);
        }
        private string NormalizePhoneNumber(string phoneNumber)
        {
            if (phoneNumber.StartsWith("0"))
            {
                phoneNumber =
                    "90" + phoneNumber.Substring(1);
            }

            return phoneNumber
                .Replace("+", "")
                .Replace(" ", "");
        }
        private async Task<WhatsAppSendResult> SendApiRequestAsync(
     string url,
     string accessToken,
     object requestBody)
        {
            var json = JsonSerializer.Serialize(requestBody);

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                url);

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    accessToken);

            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(request);

            var responseBody =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(responseBody);
            }

            using var document =
                JsonDocument.Parse(responseBody);

            var messageId = document.RootElement
                .GetProperty("messages")[0]
                .GetProperty("id")
                .GetString();

            return new WhatsAppSendResult
            {
                Success = true,
                MessageId = messageId
            };
        }
    }
}