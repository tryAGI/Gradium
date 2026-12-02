
#nullable enable

namespace Gradium
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BodyVerifyWatermarkPost
    {
        /// <summary>
        /// The recording to check, 1 second to 10 minutes long, sampled at 16 kHz or more.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_file")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] AudioFile { get; set; }

        /// <summary>
        /// The recording to check, 1 second to 10 minutes long, sampled at 16 kHz or more.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AudioFilename { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyVerifyWatermarkPost" /> class.
        /// </summary>
        /// <param name="audioFile">
        /// The recording to check, 1 second to 10 minutes long, sampled at 16 kHz or more.
        /// </param>
        /// <param name="audioFilename">
        /// The recording to check, 1 second to 10 minutes long, sampled at 16 kHz or more.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BodyVerifyWatermarkPost(
            byte[] audioFile,
            string audioFilename)
        {
            this.AudioFile = audioFile ?? throw new global::System.ArgumentNullException(nameof(audioFile));
            this.AudioFilename = audioFilename ?? throw new global::System.ArgumentNullException(nameof(audioFilename));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BodyVerifyWatermarkPost" /> class.
        /// </summary>
        public BodyVerifyWatermarkPost()
        {
        }

    }
}