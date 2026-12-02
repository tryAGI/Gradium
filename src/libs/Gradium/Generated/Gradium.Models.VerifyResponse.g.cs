
#nullable enable

namespace Gradium
{
    /// <summary>
    /// Example: {"generated_by_gradium":true,"confidence":1.0,"duration_s":96.1,"segments":[{"start_s":50.0,"end_s":96.1}]}
    /// </summary>
    public sealed partial class VerifyResponse
    {
        /// <summary>
        /// Whether the fingerprint of Gradium's audio codec was found in the recording.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generated_by_gradium")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool GeneratedByGradium { get; set; }

        /// <summary>
        /// How sure the detector is of the verdict, from 0 to 1. A heuristic, not a calibrated probability.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Confidence { get; set; }

        /// <summary>
        /// Duration of the recording, in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_s")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double DurationS { get; set; }

        /// <summary>
        /// The spans where the fingerprint was found, at a resolution of about 5 seconds. Empty when `generated_by_gradium` is false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("segments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Gradium.Segment> Segments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VerifyResponse" /> class.
        /// </summary>
        /// <param name="generatedByGradium">
        /// Whether the fingerprint of Gradium's audio codec was found in the recording.
        /// </param>
        /// <param name="confidence">
        /// How sure the detector is of the verdict, from 0 to 1. A heuristic, not a calibrated probability.
        /// </param>
        /// <param name="durationS">
        /// Duration of the recording, in seconds.
        /// </param>
        /// <param name="segments">
        /// The spans where the fingerprint was found, at a resolution of about 5 seconds. Empty when `generated_by_gradium` is false.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VerifyResponse(
            bool generatedByGradium,
            double confidence,
            double durationS,
            global::System.Collections.Generic.IList<global::Gradium.Segment> segments)
        {
            this.GeneratedByGradium = generatedByGradium;
            this.Confidence = confidence;
            this.DurationS = durationS;
            this.Segments = segments ?? throw new global::System.ArgumentNullException(nameof(segments));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VerifyResponse" /> class.
        /// </summary>
        public VerifyResponse()
        {
        }

    }
}