#nullable enable

namespace Gradium
{
    public partial interface IVoicesClient
    {
        /// <summary>
        /// Create Voice<br/>
        /// Create a new voice for an organization with audio file upload. New voice clones are enhanced by default. Set the multipart form field `enhance` to `false` to create a clone without enhancement.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.VoiceCreateResponse> CreateVoiceVoicesPostAsync(

            global::Gradium.BodyCreateVoiceVoicesPost request,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Voice<br/>
        /// Create a new voice for an organization with audio file upload. New voice clones are enhanced by default. Set the multipart form field `enhance` to `false` to create a clone without enhancement.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.AutoSDKHttpResponse<global::Gradium.VoiceCreateResponse>> CreateVoiceVoicesPostAsResponseAsync(

            global::Gradium.BodyCreateVoiceVoicesPost request,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Voice<br/>
        /// Create a new voice for an organization with audio file upload. New voice clones are enhanced by default. Set the multipart form field `enhance` to `false` to create a clone without enhancement.
        /// </summary>
        /// <param name="audioFile"></param>
        /// <param name="audioFilename"></param>
        /// <param name="name"></param>
        /// <param name="inputFormat">
        /// Audio format. If omitted, inferred from the audio_file extension.
        /// </param>
        /// <param name="description"></param>
        /// <param name="language">
        /// Language spoken in the audio sample.
        /// </param>
        /// <param name="startS">
        /// Default Value: 0
        /// </param>
        /// <param name="enhance">
        /// Enhance the new voice clone. Set to false to opt out of enhancement.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="timeoutS">
        /// Default Value: 10
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.VoiceCreateResponse> CreateVoiceVoicesPostAsync(
            byte[] audioFile,
            string audioFilename,
            string name,
            global::Gradium.BodyCreateVoiceVoicesPostLanguage language,
            string? inputFormat = default,
            string? description = default,
            double? startS = default,
            bool? enhance = default,
            double? timeoutS = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Voice<br/>
        /// Create a new voice for an organization with audio file upload. New voice clones are enhanced by default. Set the multipart form field `enhance` to `false` to create a clone without enhancement.
        /// </summary>
        /// <param name="audioFile">
        /// The stream to send as the multipart 'audio_file' file part.
        /// </param>
        /// <param name="audioFilename"></param>
        /// <param name="name"></param>
        /// <param name="inputFormat">
        /// Audio format. If omitted, inferred from the audio_file extension.
        /// </param>
        /// <param name="description"></param>
        /// <param name="language">
        /// Language spoken in the audio sample.
        /// </param>
        /// <param name="startS">
        /// Default Value: 0
        /// </param>
        /// <param name="enhance">
        /// Enhance the new voice clone. Set to false to opt out of enhancement.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="timeoutS">
        /// Default Value: 10
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.VoiceCreateResponse> CreateVoiceVoicesPostAsync(
            global::System.IO.Stream audioFile,
            string audioFilename,
            string name,
            global::Gradium.BodyCreateVoiceVoicesPostLanguage language,
            string? inputFormat = default,
            string? description = default,
            double? startS = default,
            bool? enhance = default,
            double? timeoutS = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Voice<br/>
        /// Create a new voice for an organization with audio file upload. New voice clones are enhanced by default. Set the multipart form field `enhance` to `false` to create a clone without enhancement.
        /// </summary>
        /// <param name="audioFile">
        /// The stream to send as the multipart 'audio_file' file part.
        /// </param>
        /// <param name="audioFilename"></param>
        /// <param name="name"></param>
        /// <param name="inputFormat">
        /// Audio format. If omitted, inferred from the audio_file extension.
        /// </param>
        /// <param name="description"></param>
        /// <param name="language">
        /// Language spoken in the audio sample.
        /// </param>
        /// <param name="startS">
        /// Default Value: 0
        /// </param>
        /// <param name="enhance">
        /// Enhance the new voice clone. Set to false to opt out of enhancement.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="timeoutS">
        /// Default Value: 10
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.AutoSDKHttpResponse<global::Gradium.VoiceCreateResponse>> CreateVoiceVoicesPostAsResponseAsync(
            global::System.IO.Stream audioFile,
            string audioFilename,
            string name,
            global::Gradium.BodyCreateVoiceVoicesPostLanguage language,
            string? inputFormat = default,
            string? description = default,
            double? startS = default,
            bool? enhance = default,
            double? timeoutS = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Voice<br/>
        /// Create a new voice for an organization with audio file upload. New voice clones are enhanced by default. Set the multipart form field `enhance` to `false` to create a clone without enhancement.
        /// </summary>
        /// <param name="audioFile">
        /// The memory to send as the multipart 'audio_file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioFilename"></param>
        /// <param name="name"></param>
        /// <param name="inputFormat">
        /// Audio format. If omitted, inferred from the audio_file extension.
        /// </param>
        /// <param name="description"></param>
        /// <param name="language">
        /// Language spoken in the audio sample.
        /// </param>
        /// <param name="startS">
        /// Default Value: 0
        /// </param>
        /// <param name="enhance">
        /// Enhance the new voice clone. Set to false to opt out of enhancement.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="timeoutS">
        /// Default Value: 10
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.VoiceCreateResponse> CreateVoiceVoicesPostAsync(
            global::System.ReadOnlyMemory<byte> audioFile,
            string audioFilename,
            string name,
            global::Gradium.BodyCreateVoiceVoicesPostLanguage language,
            string? inputFormat = default,
            string? description = default,
            double? startS = default,
            bool? enhance = default,
            double? timeoutS = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Voice<br/>
        /// Create a new voice for an organization with audio file upload. New voice clones are enhanced by default. Set the multipart form field `enhance` to `false` to create a clone without enhancement.
        /// </summary>
        /// <param name="audioFile">
        /// The sequence to send as the multipart 'audio_file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioFilename"></param>
        /// <param name="name"></param>
        /// <param name="inputFormat">
        /// Audio format. If omitted, inferred from the audio_file extension.
        /// </param>
        /// <param name="description"></param>
        /// <param name="language">
        /// Language spoken in the audio sample.
        /// </param>
        /// <param name="startS">
        /// Default Value: 0
        /// </param>
        /// <param name="enhance">
        /// Enhance the new voice clone. Set to false to opt out of enhancement.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="timeoutS">
        /// Default Value: 10
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Gradium.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Gradium.VoiceCreateResponse> CreateVoiceVoicesPostAsync(
            global::System.Buffers.ReadOnlySequence<byte> audioFile,
            string audioFilename,
            string name,
            global::Gradium.BodyCreateVoiceVoicesPostLanguage language,
            string? inputFormat = default,
            string? description = default,
            double? startS = default,
            bool? enhance = default,
            double? timeoutS = default,
            global::Gradium.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}