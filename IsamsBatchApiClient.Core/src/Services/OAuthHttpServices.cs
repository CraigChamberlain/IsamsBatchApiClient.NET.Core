using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Duende.IdentityModel.Client;
using IsamsBatchApiClient.Core.Collections;
using IsamsBatchApiClient.Core.DTO.Filters;
using IsamsBatchApiClient.Core.Requests;

namespace IsamsBatchApiClient.Core.Services
{
    /// <summary>
    /// A class containing services with which to comunicate with the iSAMS batch API.
    /// Instantiate using the <see cref="CreateHttpServices(string, int, Func{int, TimeSpan}, HttpClient)"/> factory method.
    /// </summary>
    public class OAuthHttpServices : HttpServices, IAsyncDisposable
    {
        private readonly string clientId;
        private readonly string clientSecret;

        private readonly TimeSpan gracePeriod = new TimeSpan(50000000);
        private string? accessToken;
        private string methodUrl;
        private DateTime tokenExpiry;

        protected OAuthHttpServices(
            HttpClient client,
            string apiRoot,
            string clientID,
            string clientSecret,
            Polly.Retry.AsyncRetryPolicy<HttpResponseMessage> retryPolicy,
            Deserialiser deserialiser,
            RequestSeserialiser requestSeserialiser)
        : base(client, apiRoot, retryPolicy, deserialiser, requestSeserialiser)
        {
            this.clientId = clientID;
            this.clientSecret = clientSecret;
            this.methodUrl = this.ComposeUrl(clientID);
        }

        /// <summary>
        /// Factory method to create <see cref="HttpServices"/> instance.
        /// </summary>
        /// <param name="apiRoot">The domain of your iSAMS instance e.g. "https://your-school.isams.cloud". Use the helper method <see cref="ValidateApiRoot(string)"/> to check format.</param>
        /// <param name="clientID">The iSAMS Batch API Client ID.</param>
        /// <param name="clientSecret">The iSAMS Batch API Secret.</param>
        /// <param name="maxRetry">The number of times to retry a request which fails with a transient error.</param>
        /// <param name="retrySleepDurationProvider">A funtion to determine the period of incremental retries in the case of a retryable failure.</param>
        /// <param name="client">An optional <see cref="HttpClient"/> instance, it must be configured with a handler to process the OAuth Headders.  If this is ommited one will be enstantiated.</param>
        /// <param name="deserialiser">An optional <see cref="Deserialiser"/> instance.  If this is ommited one will be enstantiated.</param>
        /// <param name="requestSeserialiser">An optional <see cref="RequestSeserialiser"/> instance.  If this is ommited one will be enstantiated.</param>
        /// <returns><see cref="HttpServices"/>.</returns>
        public static async Task<OAuthHttpServices> AsyncCreateServices(
                string apiRoot,
                string clientID,
                string clientSecret,
                int maxRetry = 5,
                Func<int, TimeSpan>? retrySleepDurationProvider = null,
                HttpClient? client = null,
                Deserialiser? deserialiser = null,
                RequestSeserialiser? requestSeserialiser = null)
        {
            if (client is null)
            {
                client = new HttpClient();
            }

            if (deserialiser is null)
            {
                deserialiser = Deserialiser.CreateDeserialiser();
            }

            if (requestSeserialiser is null)
            {
                requestSeserialiser = RequestSeserialiser.CreateSerialiser();
            }

            var policy = CreateDefaultPolicy(maxRetry, retrySleepDurationProvider);

            var services = new OAuthHttpServices(
                client,
                apiRoot,
                clientID,
                clientSecret,
                policy,
                deserialiser,
                requestSeserialiser);

            await services.AcquireToken();

            return services;
        }

        public async Task<Isams?> MethodRequestAsync(Method method)
        {
            return await this.MethodRequestAsync(new Filters(method));
        }

        public async Task<T> MethodRequestAsync<T>(StreamContent? body = null)
        {
            // Renew if required
            if (this.TokenExpired())
            {
                await this.AcquireToken();
            }

            var response = await this.PostRequestAsync(this.methodUrl, body);
#if DEBUG
            StreamReader sr = new (response);
            var s = sr.ReadToEnd();
            response.Position = 0;
#endif

            // TODO try catch? Should not happen unless fatal error?
            // Maybe should be popped in an error rather than an exception.
            var isams = this.Deserialiser.DeserialiseStream<T>(response);
            return isams;
        }

        public async Task<Isams?> MethodRequestAsync(StreamContent? body = null)
        {
            return await MethodRequestAsync<Isams>(body);
        }

        public async Task<T> MethodRequestAsync<T,U>(U filters)
        {
            MemoryStream ms = new();
            this.RequestSeserialiser.SerialiseToStream<U>(ms, filters);
            return await this.MethodRequestAsync<T>(new StreamContent(ms));
        }

        public async Task<Isams?> MethodRequestAsync(Filters filters)
        {
            return await MethodRequestAsync<Isams, Filters>(filters);
        }

        public ValueTask DisposeAsync()
        {
            return new ValueTask(this.RevokeToken());
        }

        protected async Task AcquireToken()
        {
            var request = new ClientCredentialsTokenRequest
            {
                Address = this.ApiRoot + "/auth/connect/token",
                ClientId = this.clientId,
                ClientSecret = this.clientSecret,
                Scope = "apiv1",
            };

            var requestTime = DateTime.Now;

            // TODO add retry policy?
            var response = await this.Client.RequestClientCredentialsTokenAsync(request);

            if (response.IsError)
            {
                throw new Exception(response.Error);
            }

            if (response.AccessToken is null)
            {
                throw new Exception("AccessToken is null");
            }

            this.accessToken = response.AccessToken;
            this.tokenExpiry = requestTime.AddSeconds(response.ExpiresIn);

            this.Client.SetBearerToken(response.AccessToken);
        }

        private async Task RevokeToken()
        {
            if (this.TokenExpired() || this.accessToken is null)
            {
                return;
            }

            var response = await this.Client.RevokeTokenAsync(
                new TokenRevocationRequest
                {
                    Address = this.ApiRoot + "/auth/connect/revocation",
                    ClientId = this.clientId,
                    ClientSecret = this.clientSecret,
                    Token = this.accessToken,
                });

            if (response.IsError)
            {
                throw new Exception(response.Error);
            }
        }

        private bool TokenExpired()
        {
            return this.tokenExpiry.Subtract(DateTime.Now) < this.gracePeriod;
        }
    }
}