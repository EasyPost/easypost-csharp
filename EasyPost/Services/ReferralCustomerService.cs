using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EasyPost._base;
using EasyPost.Exceptions.API;
using EasyPost.Exceptions.General;
using EasyPost.Http;
using EasyPost.Models.API;
using EasyPost.Utilities.Internal;
using EasyPost.Utilities.Internal.Attributes;
using EasyPost.Utilities.Internal.Extensions;

namespace EasyPost.Services
{
    /// <summary>
    ///     Class representing a set of <a href="https://docs.easypost.com/docs/users/referral-customers">referral customer-related functionality</a>.
    /// </summary>
    public class ReferralCustomerService : EasyPostService
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="ReferralCustomerService"/> class.
        /// </summary>
        /// <param name="client">The <see cref="EasyPostClient"/> to tie to this service and use for API calls.</param>
        internal ReferralCustomerService(EasyPostClient client)
            : base(client)
        {
        }

        #region CRUD Operations

        /// <summary>
        ///     Create a <see cref="ReferralCustomer"/> for the account associated with the API key used.
        ///     This function should be called against a <see cref="EasyPost.Client"/> configured with the white label partner's API key.
        ///     <a href="https://docs.easypost.com/docs/users/referral-customers#create-a-referralcustomer">Referral Customer API documentation</a>.
        /// </summary>
        /// <param name="parameters">Data to use to create the <see cref="ReferralCustomer"/>.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A <see cref="ReferralCustomer"/> instance.</returns>
        [CrudOperations.Create]
        public async Task<ReferralCustomer> CreateReferral(Dictionary<string, object> parameters, CancellationToken cancellationToken = default)
        {
            parameters = parameters.Wrap("user");
            return await RequestAsync<ReferralCustomer>(Method.Post, "referral_customers", cancellationToken, parameters);
        }

        /// <summary>
        ///     Create a <see cref="ReferralCustomer"/> for the account associated with the API key used.
        ///     This function should be called against a <see cref="EasyPost.Client"/> configured with the white label partner's API key.
        ///     <a href="https://docs.easypost.com/docs/users/referral-customers#create-a-referralcustomer">Related API documentation</a>.
        /// </summary>
        /// <param name="parameters">Data to use to create the <see cref="ReferralCustomer"/>.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A <see cref="ReferralCustomer"/> instance.</returns>
        [CrudOperations.Create]
        public async Task<ReferralCustomer> CreateReferral(Parameters.ReferralCustomer.CreateReferralCustomer parameters, CancellationToken cancellationToken = default)
        {
            // Because the normal CreateReferral method does wrapping internally, we can't simply pass the parameters object to it, otherwise it will wrap the parameters twice.
            return await RequestAsync<ReferralCustomer>(Method.Post, "referral_customers", cancellationToken, parameters.ToDictionary());
        }

        /// <summary>
        ///     List all <see cref="ReferralCustomer"/>s.
        ///     This function should be called against a <see cref="EasyPost.Client"/> configured with the white label partner's API key.
        ///     <a href="https://docs.easypost.com/docs/users/referral-customers#retrieve-all-referralcustomers">Related API documentation</a>.
        /// </summary>
        /// <param name="parameters">Parameters to filter the list of <see cref="ReferralCustomer"/>s.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A <see cref="ReferralCustomerCollection"/> instance.</returns>
        [CrudOperations.Read]
        public async Task<ReferralCustomerCollection> All(Dictionary<string, object>? parameters = null, CancellationToken cancellationToken = default)
        {
            ReferralCustomerCollection collection = await RequestAsync<ReferralCustomerCollection>(Method.Get, "referral_customers", cancellationToken, parameters);
            collection.Filters = Parameters.ReferralCustomer.All.FromDictionary(parameters);
            return collection;
        }

        /// <summary>
        ///     List all <see cref="ReferralCustomer"/>s.
        ///     This function should be called against a <see cref="EasyPost.Client"/> configured with the white label partner's API key.
        ///     <a href="https://docs.easypost.com/docs/users/referral-customers#retrieve-all-referralcustomers">Related API documentation</a>.
        /// </summary>
        /// <param name="parameters">Parameters to filter the list of <see cref="ReferralCustomer"/>s.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A <see cref="ReferralCustomerCollection"/> instance.</returns>
        [CrudOperations.Read]
        public async Task<ReferralCustomerCollection> All(Parameters.ReferralCustomer.All parameters, CancellationToken cancellationToken = default)
        {
            ReferralCustomerCollection collection = await RequestAsync<ReferralCustomerCollection>(Method.Get, "referral_customers", cancellationToken, parameters.ToDictionary());
            collection.Filters = parameters;
            return collection;
        }

        /// <summary>
        ///     Get the next page of a paginated <see cref="ReferralCustomerCollection"/>.
        ///     <a href="https://docs.easypost.com/docs/users/referral-customers#retrieve-all-referralcustomers">Related API documentation</a>.
        /// </summary>
        /// <param name="collection">The <see cref="ReferralCustomerCollection"/> to get the next page of.</param>
        /// <param name="pageSize">The size of the next page.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>The next page, as a <see cref="ReferralCustomerCollection"/> instance.</returns>
        /// <exception cref="EndOfPaginationError">Thrown if there is no next page to retrieve.</exception>
        [CrudOperations.Read]
        public async Task<ReferralCustomerCollection> GetNextPage(ReferralCustomerCollection collection, int? pageSize = null, CancellationToken cancellationToken = default) => await collection.GetNextPage<ReferralCustomerCollection, Parameters.ReferralCustomer.All>(async parameters => await All(parameters, cancellationToken), collection.ReferralCustomers, pageSize);

        /// <summary>
        ///     Add a credit card to EasyPost for a <see cref="ReferralCustomer"/> with a payment method ID from Stripe.
        ///     This function requires the <see cref="ReferralCustomer"/>'s API key.
        ///     <a href="https://docs.easypost.com/docs/users/billing#store-the-payment-method-with-easypost">Related API documentation</a>.
        /// </summary>
        /// <param name="referralApiKey">API key of the referral user.</param>
        /// <param name="paymentMethodId">Payment method ID from Stripe.</param>
        /// <param name="priority">Priority of the credit card (e.g., "primary" or "secondary").</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A <see cref="PaymentMethod"/> object.</returns>
        /// <exception cref="ApiError">When the request fails.</exception>
        [CrudOperations.Update]
        public async Task<PaymentMethod> AddCreditCardFromStripe(
            string referralApiKey,
            string paymentMethodId,
            PaymentMethod.Priority priority,
            CancellationToken cancellationToken = default)
        {
            Dictionary<string, object> creditCardParams = new()
            {
                { "payment_method_id", paymentMethodId },
                { "priority", priority.ToString().ToLowerInvariant() },
            };

            Dictionary<string, object> parameters = new()
            {
                { "credit_card", creditCardParams },
            };

            // Temporarily switch to the referral user's API key
            string originalApiKey = Client.ApiKeyInUse;
            Client.ApiKeyInUse = referralApiKey;

            try
            {
                return await Client.RequestAsync<PaymentMethod>(
                    Method.Post,
                    "credit_cards",
                    ApiVersion.Current,
                    cancellationToken,
                    parameters);
            }
            finally
            {
                // Restore the original API key
                Client.ApiKeyInUse = originalApiKey;
            }
        }

        /// <summary>
        ///     Add a bank account to EasyPost for a <see cref="ReferralCustomer"/>.
        ///     This function requires the <see cref="ReferralCustomer"/>'s API key.
        ///     <a href="https://docs.easypost.com/docs/users/billing#create-a-bank-account">Related API documentation</a>.
        /// </summary>
        /// <param name="referralApiKey">API key of the referral user.</param>
        /// <param name="financialConnectionsId">Financial connections ID from Stripe.</param>
        /// <param name="mandateData">Mandate data for the bank account.</param>
        /// <param name="priority">Priority of the bank account (e.g., "primary" or "secondary").</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A <see cref="PaymentMethod"/> object.</returns>
        /// <exception cref="ApiError">When the request fails.</exception>
        [CrudOperations.Update]
        public async Task<PaymentMethod> AddBankAccountFromStripe(
            string referralApiKey,
            string financialConnectionsId,
            Dictionary<string, object> mandateData,
            PaymentMethod.Priority priority,
            CancellationToken cancellationToken = default)
        {
            Dictionary<string, object> parameters = new()
            {
                { "financial_connections_id", financialConnectionsId },
                { "mandate_data", mandateData },
                { "priority", priority.ToString().ToLowerInvariant() },
            };

            // Temporarily switch to the referral user's API key
            string originalApiKey = Client.ApiKeyInUse;
            Client.ApiKeyInUse = referralApiKey;

            try
            {
                return await Client.RequestAsync<PaymentMethod>(
                    Method.Post,
                    "bank_accounts",
                    ApiVersion.Current,
                    cancellationToken,
                    parameters);
            }
            finally
            {
                // Restore the original API key
                Client.ApiKeyInUse = originalApiKey;
            }
        }

        /// <summary>
        ///     Update a <see cref="ReferralCustomer"/>'s email.
        ///     This function should be called against a <see cref="EasyPost.Client"/> configured with the white label partner's API key.
        ///     <a href="https://docs.easypost.com/docs/users/referral-customers#update-a-referralcustomer">Related API documentation</a>.
        /// </summary>
        /// <param name="referralId">The ID of the <see cref="ReferralCustomer"/> to update.</param>
        /// <param name="email">The new email address for the <see cref="ReferralCustomer"/>.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>None.</returns>
        [CrudOperations.Update]
        public async Task UpdateReferralEmail(string referralId, string email, CancellationToken cancellationToken = default)
        {
            Dictionary<string, object> parameters = new() { { "user", new Dictionary<string, object> { { "email", email } } } };

            await RequestAsync(Method.Put, $"referral_customers/{UrlPath.Segment(referralId)}", cancellationToken, parameters);
        }

        #endregion

        /// <summary>
        ///     Retrieve EasyPost Stripe API key.
        /// </summary>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>EasyPost Stripe API key.</returns>
        public async Task<string?> RetrieveEasypostStripeApiKey(CancellationToken cancellationToken = default)
        {
            Dictionary<string, object> response = await RequestAsync<Dictionary<string, object>>(Method.Get, "partners/stripe_public_key", cancellationToken);

            response.TryGetValue("public_key", out object? easypostStripePublicKey);

            // ReSharper disable once MergeConditionalExpression
            return easypostStripePublicKey == null ? null : (string)easypostStripePublicKey;
        }
    }
}
