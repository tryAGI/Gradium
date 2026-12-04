
#nullable enable

namespace Gradium
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyMatchVoicesMatchPost
    {
        /// <summary>
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_file")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] AudioFile { get; set; }

        /// <summary>
        /// The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AudioFilename { get; set; }

        /// <summary>
        /// Only voices of this language: normally the one spoken in the recording, or another for a similar voice in that language.<br/>
        /// Example: en
        /// </summary>
        /// <example>en</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Gradium.JsonConverters.BodyMatchVoicesMatchPostLanguageJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Gradium.BodyMatchVoicesMatchPostLanguage Language { get; set; }

        /// <summary>
        /// How many voices to return, at most.<br/>
        /// Default Value: 5
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("top_k")]
        public int? TopK { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyMatchVoicesMatchPost" /> class.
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyMatchVoicesMatchPost(
            byte[] audioFile,
            string audioFilename,
            global::Gradium.BodyMatchVoicesMatchPostLanguage language,
            int? topK)
        {
            this.AudioFile = audioFile ?? throw new global::System.ArgumentNullException(nameof(audioFile));
            this.AudioFilename = audioFilename ?? throw new global::System.ArgumentNullException(nameof(audioFilename));
            this.Language = language;
            this.TopK = topK;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyMatchVoicesMatchPost" /> class.
        /// </summary>
        public BodyMatchVoicesMatchPost()
        {
        }

    }
}