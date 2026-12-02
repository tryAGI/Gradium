
#nullable enable

namespace Gradium
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Segment
    {
        /// <summary>
        /// Start of the span, in seconds from the start of the recording.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_s")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StartS { get; set; }

        /// <summary>
        /// End of the span, in seconds from the start of the recording.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_s")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double EndS { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Segment" /> class.
        /// </summary>
        /// <param name="startS">
        /// Start of the span, in seconds from the start of the recording.
        /// </param>
        /// <param name="endS">
        /// End of the span, in seconds from the start of the recording.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Segment(
            double startS,
            double endS)
        {
            this.StartS = startS;
            this.EndS = endS;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Segment" /> class.
        /// </summary>
        public Segment()
        {
        }

    }
}