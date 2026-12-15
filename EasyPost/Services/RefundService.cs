using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EasyPost._base;
using EasyPost.Exceptions.General;
using EasyPost.Http;
using EasyPost.Models.API;
using EasyPost.Utilities.Internal;
using EasyPost.Utilities.Internal.Attributes;
using EasyPost.Utilities.Internal.Extensions;

namespace EasyPost.Services
{
    /// <summary>
    ///     Class representing a set of <a href="https://docs.easypost.com/docs/refunds">refund-related functionality</a>.
    /// </summary>
    // ReSharper disable once ClassNeverInstantiated.Global
    public class RefundService : EasyPostService
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="RefundService" /> class.
        /// </summary>
        /// <param name="client">The <see cref="EasyPostClient"/> to tie to this service and use for API calls.</param>
        internal RefundService(EasyPostClient client)
            : base(client)
        {
        }

        #region CRUD Operations

        /// <summary>
        ///     Create a <see cref="Refund"/>.
        ///     <a href="https://docs.easypost.com/docs/refunds#create-a-refund">Related API documentation</a>.
        /// </summary>
        /// <param name="parameters">Data to use to create the <see cref="Refund"/>.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A list of <see cref="Refund"/> objects.</returns>
        [CrudOperations.Create]
        public async Task<List<Refund>> Create(Dictionary<string, object> parameters, CancellationToken cancellationToken = default)
        {
            parameters = parameters.Wrap("refund");
            return await RequestAsync<List<Refund>>(Method.Post, "refunds", cancellationToken, parameters);
        }

        /// <summary>
        ///     Create a <see cref="Refund"/>.
        ///     <a href="https://docs.easypost.com/docs/refunds#create-a-refund">Related API documentation</a>.
        /// </summary>
        /// <param name="parameters">Data to use to create the <see cref="Refund"/>.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A list of <see cref="Refund"/> objects.</returns>
        [CrudOperations.Create]
        public async Task<List<Refund>> Create(Parameters.Refund.Create parameters, CancellationToken cancellationToken = default)
        {
            // Because the normal Create method does wrapping internally, we can't simply pass the parameters object to it, otherwise it will wrap the parameters twice.
            return await RequestAsync<List<Refund>>(Method.Post, "refunds", cancellationToken, parameters.ToDictionary());
        }

        /// <summary>
        ///     List all <see cref="Refund"/>s.
        ///     <a href="https://docs.easypost.com/docs/refunds#retrieve-all-refunds">Related API documentation</a>.
        /// </summary>
        /// <param name="parameters">Parameters to filter the list of <see cref="Refund"/>s on. Refer to <see cref="Parameters.Refund.All"/> for more information.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A <see cref="RefundCollection"/> instance.</returns>
        [CrudOperations.Read]
        public async Task<RefundCollection> All(Dictionary<string, object>? parameters = null, CancellationToken cancellationToken = default)
        {
            RefundCollection collection = await RequestAsync<RefundCollection>(Method.Get, "refunds", cancellationToken, parameters);
            collection.Filters = Parameters.Refund.All.FromDictionary(parameters);
            return collection;
        }

        /// <summary>
        ///     List all <see cref="Refund"/>s.
        ///     <a href="https://docs.easypost.com/docs/refunds#retrieve-all-refunds">Related API documentation</a>.
        /// </summary>
        /// <param name="parameters">Parameters to filter the list of <see cref="Refund"/>s on.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>A <see cref="RefundCollection"/> instance.</returns>
        [CrudOperations.Read]
        public async Task<RefundCollection> All(Parameters.Refund.All parameters, CancellationToken cancellationToken = default)
        {
            RefundCollection collection = await RequestAsync<RefundCollection>(Method.Get, "refunds", cancellationToken, parameters.ToDictionary());
            collection.Filters = parameters;
            return collection;
        }

        /// <summary>
        ///     Get the next page of a paginated <see cref="RefundCollection"/>.
        ///     <a href="https://docs.easypost.com/docs/refunds#retrieve-all-refunds">Related API documentation</a>.
        /// </summary>
        /// <param name="collection">The <see cref="RefundCollection"/> to get the next page of.</param>
        /// <param name="pageSize">The size of the next page.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>The next page, as a <see cref="RefundCollection"/> instance.</returns>
        /// <exception cref="EndOfPaginationError">Thrown if there is no next page to retrieve.</exception>
        [CrudOperations.Read]
        public async Task<RefundCollection> GetNextPage(RefundCollection collection, int? pageSize = null, CancellationToken cancellationToken = default) => await collection.GetNextPage<RefundCollection, Parameters.Refund.All>(async parameters => await All(parameters, cancellationToken), collection.Refunds, pageSize);

        /// <summary>
        ///     Retrieve a <see cref="Refund"/>.
        ///     <a href="https://docs.easypost.com/docs/refunds#retrieve-a-refund">Related API documentation</a>.
        /// </summary>
        /// <param name="id">The ID of the <see cref="Refund"/> to retrieve.</param>
        /// <param name="cancellationToken"><see cref="CancellationToken"/> to use for the HTTP request.</param>
        /// <returns>The requested <see cref="Refund"/>.</returns>
        [CrudOperations.Read]
        public async Task<Refund> Retrieve(string id, CancellationToken cancellationToken = default) => await RequestAsync<Refund>(Method.Get, $"refunds/{UrlPath.Segment(id)}", cancellationToken);

        #endregion
    }
}
