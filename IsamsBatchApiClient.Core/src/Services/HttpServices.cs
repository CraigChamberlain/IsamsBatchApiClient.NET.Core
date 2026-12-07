using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using IsamsBatchApiClient.Core.Errors;
using Polly;

namespace IsamsBatchApiClient.Core.Services
{
    /// <summary>
    /// A class containing services with which to comunicate with the iSAMS batch API.
    /// Instantiate using the <see cref="CreateHttpServices(string, int, Func{int, TimeSpan}, HttpClient)"/> factory method.
    /// </summary>
    public class HttpServices
    {
        private static readonly string Api = "/api/batch/1.0/";
        private static readonly string Example = @"https://your-school.isams.cloud";
        private static readonly string BaseUrlPattern = @"http(s)?://[\w-]+(.[\w-]+)*.\w+";
        private static readonly Regex BaseUrlRegex = new(BaseUrlPattern);
        private static readonly Func<int, TimeSpan> DefaultSleepDurationProvider = times => TimeSpan.FromMilliseconds(100 * times * times);
        private static readonly HashSet<HttpStatusCode> HttpStatusCodesWorthRetrying = new()
        {
           HttpStatusCode.RequestTimeout, // 408

           // HttpStatusCode.InternalServerError, // 500  -- Needs to be handled by reading the reply.
           HttpStatusCode.BadGateway, // 502
           HttpStatusCode.ServiceUnavailable, // 503
           HttpStatusCode.GatewayTimeout, // 504
        };

        private readonly string methodRoot;

        private readonly Polly.Retry.AsyncRetryPolicy<HttpResponseMessage> policy;

        protected HttpServices(
            HttpClient client,
            string apiRoot,
            Polly.Retry.AsyncRetryPolicy<HttpResponseMessage> retryPolicy,
            Deserialiser deserialiser,
            RequestSeserialiser requestSeserialiser)
        {
            this.Client = client ?? throw new ArgumentNullException(nameof(client));
            this.policy = retryPolicy ?? throw new ArgumentNullException(nameof(retryPolicy));
            this.Deserialiser = deserialiser ?? throw new ArgumentNullException(nameof(deserialiser));
            this.RequestSeserialiser = requestSeserialiser ?? throw new ArgumentNullException(nameof(requestSeserialiser));

            ArgumentNullException.ThrowIfNull(apiRoot);

            var match = BaseUrlRegex.Match(apiRoot);

            if (!match.Success)
            {
                throw new ArgumentException(
                    "Pattern should match " +
                    BaseUrlPattern +
                    System.Environment.NewLine +
                    "e.g. " + Example +
                    System.Environment.NewLine +
                    "Use the helper method ValidateApiRoot to validate your root.");
            }

            this.ApiRoot = match.Value;
            this.methodRoot = match.Value + Api + "xml.ashx";
        }

        protected HttpClient Client { get; }

        protected string ApiRoot { get; }

        protected RequestSeserialiser RequestSeserialiser { get; }

        protected Deserialiser Deserialiser { get; }

        /// <summary>
        /// Helper to determine if ApiRoot matches required pattern.
        /// </summary>
        /// <param name="apiRoot">The ApiRoot you intend to validate.</param>
        /// <returns><c>bool</c> value to indicate if the provided string is valid.</returns>
        public static bool ValidateApiRoot(string apiRoot)
        {
            return BaseUrlRegex.IsMatch(apiRoot);
        }

        /// <summary>
        /// Helper to produce a complete and valid Url by appending the given an Api key as a query string.
        /// </summary>
        /// <param name="key">The Api key for the endpoint you wish to target. e.g. "A25F7D3B-5CF5-4DAC-A33B-3305562261C2".</param>
        /// <returns>The Api root appended by the key. e.g. "https://your-school.isams.cloud/api/batch/1.0/xml.ashx?apiKey=A25F7D3B-5CF5-4DAC-A33B-3305562261C2".</returns>
        public string ComposeUrl(string key)
        {
            return this.methodRoot + "?apiKey=" + key;
        }

        protected static Polly.Retry.AsyncRetryPolicy<HttpResponseMessage> CreateDefaultPolicy(
            int maxRetry = 5,
            Func<int, TimeSpan>? retrySleepDurationProvider = null)
        {
            if (retrySleepDurationProvider is null)
            {
                retrySleepDurationProvider = DefaultSleepDurationProvider;
            }

            return Policy
                    .Handle<HttpRequestException>()
                    .Or<RecoverableException>()
                    .OrResult<HttpResponseMessage>(r => HttpStatusCodesWorthRetrying.Contains(r.StatusCode))
                    .WaitAndRetryAsync(maxRetry, retrySleepDurationProvider);
        }

        protected async Task<Stream> PostRequestAsync(string url, StreamContent? body = null)
        {
            var message = await this.policy.ExecuteAsync(async () =>
                {
                    var resp = await this.Client.PostAsync(url, body);
                    if (
                        resp.StatusCode == HttpStatusCode.InternalServerError || // Lock related Errors
                        resp.StatusCode == HttpStatusCode.Forbidden || // MethodsNotAllocatedToKeyException
                        resp.StatusCode == HttpStatusCode.Unauthorized) // InvalidApiKey
                    {
                        throw await ApiErrorHandler.ErrorFromStream(await resp.Content.ReadAsStreamAsync());
                    }

                    return resp;
                });

#if DEBUG
            var str = await message.Content.ReadAsStringAsync();
#endif
            if (!message.IsSuccessStatusCode)
            {
                throw new HttpRequestException(message.StatusCode.ToString(), null, message.StatusCode);
            }

            return await message.Content.ReadAsStreamAsync();
        }

        protected async Task<Stream> PostRequestAsync(string url, Stream body)
        {
            return await this.PostRequestAsync(url, new StreamContent(body));
        }
    }
}