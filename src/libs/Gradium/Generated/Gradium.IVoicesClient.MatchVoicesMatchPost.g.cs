#nullable enable

namespace Gradium
{
    public partial interface IVoicesClient
    {
        /// <summary>
        /// Match Voices to a Recording<br/>
        /// The catalog voices that sound closest to a recording, closest first. Only the first 5 seconds of the recording are compared, and only voices of `language` are returned. Nothing is stored and no voice is created.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.MatchResponse> MatchVoicesMatchPostAsync(

            global::Gradium.BodyMatchVoicesMatchPost request,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Match Voices to a Recording<br/>
        /// The catalog voices that sound closest to a recording, closest first. Only the first 5 seconds of the recording are compared, and only voices of `language` are returned. Nothing is stored and no voice is created.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.AutoSDKHttpResponse<global::Gradium.MatchResponse>> MatchVoicesMatchPostAsResponseAsync(

            global::Gradium.BodyMatchVoicesMatchPost request,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Match Voices to a Recording<br/>
        /// The catalog voices that sound closest to a recording, closest first. Only the first 5 seconds of the recording are compared, and only voices of `language` are returned. Nothing is stored and no voice is created.
        /// </summary>
        /// <param name="audioFile">
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </param>
        /// <param name="audioFilename">
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </param>
        /// <param name="language">
        /// Only voices of this language: normally the one spoken in the recording, or another for a similar voice in that language.<br/>
        /// Example: en
        /// </param>
        /// <param name="topK">
        /// How many voices to return, at most.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.MatchResponse> MatchVoicesMatchPostAsync(
            byte[] audioFile,
            string audioFilename,
            global::Gradium.BodyMatchVoicesMatchPostLanguage language,
            int? topK = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Match Voices to a Recording<br/>
        /// The catalog voices that sound closest to a recording, closest first. Only the first 5 seconds of the recording are compared, and only voices of `language` are returned. Nothing is stored and no voice is created.
        /// </summary>
        /// <param name="audioFile">
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </param>
        /// <param name="audioFilename">
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </param>
        /// <param name="language">
        /// Only voices of this language: normally the one spoken in the recording, or another for a similar voice in that language.<br/>
        /// Example: en
        /// </param>
        /// <param name="topK">
        /// How many voices to return, at most.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.MatchResponse> MatchVoicesMatchPostAsync(
            global::System.IO.Stream audioFile,
            string audioFilename,
            global::Gradium.BodyMatchVoicesMatchPostLanguage language,
            int? topK = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Match Voices to a Recording<br/>
        /// The catalog voices that sound closest to a recording, closest first. Only the first 5 seconds of the recording are compared, and only voices of `language` are returned. Nothing is stored and no voice is created.
        /// </summary>
        /// <param name="audioFile">
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </param>
        /// <param name="audioFilename">
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </param>
        /// <param name="language">
        /// Only voices of this language: normally the one spoken in the recording, or another for a similar voice in that language.<br/>
        /// Example: en
        /// </param>
        /// <param name="topK">
        /// How many voices to return, at most.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.AutoSDKHttpResponse<global::Gradium.MatchResponse>> MatchVoicesMatchPostAsResponseAsync(
            global::System.IO.Stream audioFile,
            string audioFilename,
            global::Gradium.BodyMatchVoicesMatchPostLanguage language,
            int? topK = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Match Voices to a Recording<br/>
        /// The catalog voices that sound closest to a recording, closest first. Only the first 5 seconds of the recording are compared, and only voices of `language` are returned. Nothing is stored and no voice is created.
        /// </summary>
        /// <param name="audioFile">
        /// The memory to send as the multipart 'audio_file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioFilename">
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </param>
        /// <param name="language">
        /// Only voices of this language: normally the one spoken in the recording, or another for a similar voice in that language.<br/>
        /// Example: en
        /// </param>
        /// <param name="topK">
        /// How many voices to return, at most.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.MatchResponse> MatchVoicesMatchPostAsync(
            global::System.ReadOnlyMemory<byte> audioFile,
            string audioFilename,
            global::Gradium.BodyMatchVoicesMatchPostLanguage language,
            int? topK = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Match Voices to a Recording<br/>
        /// The catalog voices that sound closest to a recording, closest first. Only the first 5 seconds of the recording are compared, and only voices of `language` are returned. Nothing is stored and no voice is created.
        /// </summary>
        /// <param name="audioFile">
        /// The sequence to send as the multipart 'audio_file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioFilename">
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </param>
        /// <param name="language">
        /// Only voices of this language: normally the one spoken in the recording, or another for a similar voice in that language.<br/>
        /// Example: en
        /// </param>
        /// <param name="topK">
        /// How many voices to return, at most.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.MatchResponse> MatchVoicesMatchPostAsync(
            global::System.Buffers.ReadOnlySequence<byte> audioFile,
            string audioFilename,
            global::Gradium.BodyMatchVoicesMatchPostLanguage language,
            int? topK = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}