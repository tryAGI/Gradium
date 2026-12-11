#nullable enable

namespace Gradium
{
    public partial interface IVoicesClient
    {
        /// <summary>
        /// Get Voices<br/>
        /// List voices for the authenticated organization.
        /// </summary>
        /// <param name="skip">
        /// Default Value: 0
        /// </param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="includeCatalog">
        /// Default Value: false
        /// </param>
        /// <param name="language"></param>
        /// <param name="locale"></param>
        /// <param name="gender"></param>
        /// <param name="useCase"></param>
        /// <param name="channel"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<global::Gradium.APIVoiceResponse>> GetVoicesVoicesGetAsync(
            int? skip = default,
            int? limit = default,
            bool? includeCatalog = default,
            string? language = default,
            string? locale = default,
            string? gender = default,
            string? useCase = default,
            string? channel = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Voices<br/>
        /// List voices for the authenticated organization.
        /// </summary>
        /// <param name="skip">
        /// Default Value: 0
        /// </param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="includeCatalog">
        /// Default Value: false
        /// </param>
        /// <param name="language"></param>
        /// <param name="locale"></param>
        /// <param name="gender"></param>
        /// <param name="useCase"></param>
        /// <param name="channel"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.AutoSDKHttpResponse<global::System.Collections.Generic.IList<global::Gradium.APIVoiceResponse>>> GetVoicesVoicesGetAsResponseAsync(
            int? skip = default,
            int? limit = default,
            bool? includeCatalog = default,
            string? language = default,
            string? locale = default,
            string? gender = default,
            string? useCase = default,
            string? channel = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}