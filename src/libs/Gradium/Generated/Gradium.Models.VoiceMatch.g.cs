
#nullable enable

namespace Gradium
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class VoiceMatch
    {
        /// <summary>
        /// The response sent to the user in the API for external user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Gradium.APIVoiceResponse Voice { get; set; }

        /// <summary>
        /// Cosine similarity to the recording or voice, from -1 to 1. Use it to order, not as a threshold: the closest few voices are usually about equally close.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("similarity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Similarity { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VoiceMatch" /> class.
        /// </summary>
        /// <param name="voice">
        /// The response sent to the user in the API for external user.
        /// </param>
        /// <param name="similarity">
        /// Cosine similarity to the recording or voice, from -1 to 1. Use it to order, not as a threshold: the closest few voices are usually about equally close.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VoiceMatch(
            global::Gradium.APIVoiceResponse voice,
            double similarity)
        {
            this.Voice = voice ?? throw new global::System.ArgumentNullException(nameof(voice));
            this.Similarity = similarity;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VoiceMatch" /> class.
        /// </summary>
        public VoiceMatch()
        {
        }

    }
}