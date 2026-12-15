using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net.Http;
using System.Text;
using System.Web;
using EasyPost._base;
using EasyPost.Utilities.Internal;

namespace EasyPost.Http
{
#pragma warning disable CA1001
    /// <summary>
    ///     Represents an HTTP request being sent to the EasyPost API.
    /// </summary>
    internal sealed class Request
#pragma warning restore CA1001
    {
        /// <summary>
        ///     The <see cref="HttpRequestMessage"/> being executed by an <see cref="HttpClient"/>.
        /// </summary>
        private readonly HttpRequestMessage _requestMessage;

        /// <summary>
        ///     A <see cref="Dictionary{TKey,TValue}"/> of parameters to include in the HTTP request, either in the body or query.
        /// </summary>
        private readonly Dictionary<string, object> _parameters;

        /// <summary>
        ///     The <see cref="Method"/> being used for the HTTP request.
        /// </summary>
        private readonly Method _method;

        /// <summary>
        ///     Initializes a new instance of the <see cref="Request"/> class.
        /// </summary>
        /// <param name="domain">The EasyPost API domain for the HTTP request (e.g. <c>https://api.easypost.com</c>).</param>
        /// <param name="endpoint">The EasyPost API endpoint for the HTTP request (e.g. <c>/address</c>).</param>
        /// <param name="method">The <see cref="Method"/> for the HTTP request.</param>
        /// <param name="apiVersion">The <see cref="ApiVersion"/> of EasyPost to target for the HTTP request.</param>
        /// <param name="parameters">Optional parameters to include in the HTTP request.</param>
        /// <param name="headers">Optional headers to include in the HTTP request.</param>
        // ReSharper disable once SuggestBaseTypeForParameterInConstructor
        internal Request(string domain, string endpoint, Method method, ApiVersion apiVersion, Dictionary<string, object>? parameters = null, Dictionary<string, string>? headers = null)
        {
            // store method for later use
            _method = method;

            // reject an empty or dot segment (only an unencoded path parameter can produce one), which Uri would otherwise resolve
            UrlPath.CheckSegments(endpoint);

            // build the request URL, then request message
            Uri url = new($"{domain}/{apiVersion.Value}/{endpoint}");
            _requestMessage = new HttpRequestMessage(_method.HttpMethod, url);

            // store parameters for later use
            _parameters = parameters ?? new Dictionary<string, object>();

            // set the headers (user-agent, auth, and content-type should have been included in the headers dictionary)
            if (headers == null) return;
            foreach (KeyValuePair<string, string> header in headers)
            {
                _requestMessage.Headers.Add(header.Key, header.Value);
            }
        }

        /// <summary>
        ///     Construct an <see cref="HttpRequestMessage"/> from this <see cref="Request"/>'s configuration.
        /// </summary>
        /// <returns>A <see cref="HttpRequestMessage"/> with prepared parameters and headers.</returns>
        internal HttpRequestMessage AsHttpRequestMessage()
        {
            // wait until the last possible moment to set the content
            BuildParameters();

            return _requestMessage;
        }

        /// <summary>
        ///     Build the parameters, either as body parameters or query parameters depending on the <see cref="Method"/>.
        /// </summary>
        private void BuildParameters()
        {
            if (_parameters.Count == 0)
            {
                return;
            }

            var @switch = new SwitchCase
            {
                // equality of two HttpMethod objects falls back to their inner strings, so we can compare these objects directly
                { Method.Get.HttpMethod, BuildQueryParameters },
                { Method.Delete.HttpMethod, BuildQueryParameters },
                { Method.Post.HttpMethod, BuildBodyParameters },
                { Method.Put.HttpMethod, BuildBodyParameters },
                { Method.Patch.HttpMethod, BuildBodyParameters },
            };

            @switch.MatchFirst(_method.HttpMethod);
        }

        /// <summary>
        ///     Build a request body and assign it to the <see cref="_requestMessage"/>.
        /// </summary>
        private void BuildBodyParameters()
        {
            string body = JsonSerialization.ConvertObjectToJson(_parameters);
            _requestMessage.Content = new StringContent(body, Encoding.UTF8, "application/json");
        }

        /// <summary>
        ///     Build a request query string and assign it to the <see cref="_requestMessage"/>.
        /// </summary>
        private void BuildQueryParameters()
        {
            // add query parameters
            NameValueCollection query = HttpUtility.ParseQueryString(string.Empty);

            // Separately store the list parameters to add them last
            List<string> listParameters = new();

            // build query string from parameters
            foreach (KeyValuePair<string, object> param in _parameters)
            {
                // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
                if (param.Value == null)
                {
                    continue;
                }

                var @switch = new SwitchCase
                {
                    { param.Value is IList, () => listParameters = AddListQueryParameter(listParameters, param.Key, (IList)param.Value) },
                    { SwitchCaseScenario.Default, () => query[param.Key] = param.Value.ToString() },
                };
                @switch.MatchFirstTrue();
            }

            // Finalize the query string
            string queryString = query.ToString() ?? string.Empty;

            // Add list parameters to the query string
            string parameterCharacter = queryString.Length == 0 ? "?" : "&";
            foreach (string pair in listParameters)
            {
                queryString += $"{parameterCharacter}{pair}";
                parameterCharacter = "&";
            }

            // rebuild the request URL with the query string appended
            var uriBuilder = new UriBuilder(_requestMessage.RequestUri!)
            {
                Query = queryString,
            };

            // _requestMessage.RequestUri = new Uri(uriBuilder.ToString());
            _requestMessage.RequestUri = uriBuilder.Uri;
        }

        private static List<string> AddListQueryParameter(List<string> pairs, string key, IList value)
        {
            string keyPrefix = $"{HttpUtility.UrlEncode(key)}[]";
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (object? item in value)
            {
                string? itemString = item?.ToString();
                if (itemString == null)
                {
                    continue;
                }

                string pair = $"{keyPrefix}={HttpUtility.UrlEncode(itemString)}";
                pairs.Add(pair);
            }

            return pairs;
        }
    }
}
