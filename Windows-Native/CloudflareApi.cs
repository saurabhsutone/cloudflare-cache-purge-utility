using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CloudflareCachePurge
{
    public static class CloudflareApi
    {
        private static readonly HttpClient client = new HttpClient();

        static CloudflareApi()
        {
            client.Timeout = TimeSpan.FromSeconds(15);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Cloudflare-Cache-Purge/1.1.0");
        }

        public static async Task<PurgeResult> PurgeCacheAsync(string zoneId, string apiToken, string url)
        {
            var result = new PurgeResult();

            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"https://api.cloudflare.com/client/v4/zones/{Uri.EscapeDataString(zoneId)}/purge_cache");

                request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {apiToken}");
                request.Content = JsonContent(new { files = new[] { url } });

                using var response = await client.SendAsync(request);
                result.StatusCode = (int)response.StatusCode;

                if ((int)response.StatusCode == 429)
                {
                    result.ErrorMessage = "Cloudflare API rate limit reached.";
                    result.RetryAfter = GetHeader(response, "Retry-After");
                    return result;
                }

                var content = await response.Content.ReadAsStringAsync();
                return PopulatePurgeResult(response.IsSuccessStatusCode, content, result);
            }
            catch (TaskCanceledException)
            {
                result.ErrorMessage = "Request timed out.";
            }
            catch (HttpRequestException)
            {
                result.ErrorMessage = "Connection or DNS failure.";
            }
            catch (Exception)
            {
                result.ErrorMessage = "An unexpected local error occurred.";
            }

            return result;
        }

        public static async Task<CacheCheckResult> CheckCacheAsync(string url)
        {
            var result = new CacheCheckResult();

            try
            {
                using var headRequest = new HttpRequestMessage(HttpMethod.Head, url);
                using var headResponse = await client.SendAsync(headRequest);

                if (headResponse.StatusCode != System.Net.HttpStatusCode.MethodNotAllowed &&
                    headResponse.Headers.Contains("CF-Cache-Status"))
                {
                    PopulateCacheHeaders(headResponse, result);
                    return result;
                }

                using var getRequest = new HttpRequestMessage(HttpMethod.Get, url);
                using var getResponse = await client.SendAsync(getRequest);
                PopulateCacheHeaders(getResponse, result);
            }
            catch (TaskCanceledException)
            {
                result.Success = false;
                result.ErrorMessage = "Request timed out.";
            }
            catch (HttpRequestException)
            {
                result.Success = false;
                result.ErrorMessage = "Connection or DNS failure.";
            }
            catch (Exception)
            {
                result.Success = false;
                result.ErrorMessage = "An unexpected local error occurred.";
            }

            return result;
        }

        public static async Task<PurgeResult> PurgeEverythingAsync(string zoneId, string apiToken)
        {
            var result = new PurgeResult();

            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"https://api.cloudflare.com/client/v4/zones/{Uri.EscapeDataString(zoneId)}/purge_cache");

                request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {apiToken}");
                request.Content = JsonContent(new { purge_everything = true });

                using var response = await client.SendAsync(request);
                result.StatusCode = (int)response.StatusCode;
                result.RetryAfter = GetHeader(response, "Retry-After");

                var content = await response.Content.ReadAsStringAsync();
                return PopulatePurgeResult(response.IsSuccessStatusCode, content, result);
            }
            catch (TaskCanceledException)
            {
                result.ErrorMessage = "Request timed out.";
            }
            catch (HttpRequestException)
            {
                result.ErrorMessage = "Connection or DNS failure.";
            }
            catch (Exception)
            {
                result.ErrorMessage = "An unexpected local error occurred.";
            }

            return result;
        }

        private static StringContent JsonContent<T>(T value)
        {
            return new StringContent(
                JsonSerializer.Serialize(value),
                Encoding.UTF8,
                "application/json");
        }

        private static PurgeResult PopulatePurgeResult(
            bool httpSuccess,
            string content,
            PurgeResult result)
        {
            try
            {
                var payload = JsonSerializer.Deserialize<CloudflareApiResponse>(
                    content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                result.Success = httpSuccess && payload?.Success == true;

                if (payload?.Result?.Id != null)
                    result.RequestId = payload.Result.Id;

                if (payload?.Errors != null && payload.Errors.Count > 0)
                {
                    result.ErrorCode = payload.Errors[0].Code?.ToString();
                    result.ErrorMessage = payload.Errors[0].Message;
                }

                if (!result.Success && string.IsNullOrWhiteSpace(result.ErrorMessage))
                    result.ErrorMessage = "Cloudflare API returned an unsuccessful response.";
            }
            catch (JsonException)
            {
                result.Success = false;
                result.ErrorMessage = "Cloudflare returned an unreadable response.";
            }

            return result;
        }

        private static void PopulateCacheHeaders(HttpResponseMessage response, CacheCheckResult result)
        {
            result.StatusCode = (int)response.StatusCode;
            result.Success = true;

            string[] desiredHeaders =
            {
                "CF-Cache-Status",
                "Age",
                "CF-Ray",
                "Cache-Control",
                "Content-Type"
            };

            foreach (var header in desiredHeaders)
            {
                var value = GetHeader(response, header);

                if (value == null && response.Content != null &&
                    response.Content.Headers.TryGetValues(header, out var contentValues))
                {
                    value = string.Join(", ", contentValues);
                }

                if (value != null)
                    result.Headers[header] = value;
            }
        }

        private static string GetHeader(HttpResponseMessage response, string name)
        {
            if (response.Headers.TryGetValues(name, out var values))
                return string.Join(", ", values);

            if (response.Content != null &&
                response.Content.Headers.TryGetValues(name, out var contentValues))
                return string.Join(", ", contentValues);

            return null;
        }
    }

    public class CloudflareApiResponse
    {
        public bool Success { get; set; }
        public CloudflareResult Result { get; set; }
        public List<CloudflareError> Errors { get; set; }
    }

    public class CloudflareResult
    {
        public string Id { get; set; }
    }

    public class CloudflareError
    {
        public int? Code { get; set; }
        public string Message { get; set; }
    }

    public class PurgeResult
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string RequestId { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string RetryAfter { get; set; }
    }

    public class CacheCheckResult
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string ErrorMessage { get; set; }
        public Dictionary<string, string> Headers { get; set; }

        public CacheCheckResult()
        {
            Headers = new Dictionary<string, string>();
        }
    }
}
