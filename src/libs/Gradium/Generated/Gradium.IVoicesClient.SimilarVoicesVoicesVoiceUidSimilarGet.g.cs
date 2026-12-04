#nullable enable

namespace Gradium
{
    public partial interface IVoicesClient
    {
        /// <summary>
        /// Get Similar Voices<br/>
        /// The catalog voices that sound closest to a catalog voice, closest first. Only voices of `language` are returned, and the voice itself never is. A catalog voice that has not been indexed yet (a voice added very recently) has no similar voices: an empty list, not an error.
        /// </summary>
        /// <param name="voiceUid">
        /// Example: vjFyp2BcCyTlUmYb
        /// </param>
        /// <param name="language">
        /// Example: en
        /// </param>
        /// <param name="topK">
        /// Default Value: 5
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.MatchResponse> SimilarVoicesVoicesVoiceUidSimilarGetAsync(
            string voiceUid,
            global::Gradium.SimilarVoicesVoicesVoiceUidSimilarGetLanguage language,
            int? topK = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Similar Voices<br/>
        /// The catalog voices that sound closest to a catalog voice, closest first. Only voices of `language` are returned, and the voice itself never is. A catalog voice that has not been indexed yet (a voice added very recently) has no similar voices: an empty list, not an error.
        /// </summary>
        /// <param name="voiceUid">
        /// Example: vjFyp2BcCyTlUmYb
        /// </param>
        /// <param name="language">
        /// Example: en
        /// </param>
        /// <param name="topK">
        /// Default Value: 5
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.AutoSDKHttpResponse<global::Gradium.MatchResponse>> SimilarVoicesVoicesVoiceUidSimilarGetAsResponseAsync(
            string voiceUid,
            global::Gradium.SimilarVoicesVoicesVoiceUidSimilarGetLanguage language,
            int? topK = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}