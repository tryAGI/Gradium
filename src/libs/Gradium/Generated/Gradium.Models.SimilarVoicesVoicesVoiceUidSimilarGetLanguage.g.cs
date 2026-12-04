
#nullable enable

namespace Gradium
{
    /// <summary>
    /// Example: en
    /// </summary>
    public enum SimilarVoicesVoicesVoiceUidSimilarGetLanguage
    {
        /// <summary>
        ///
        /// </summary>
        De,
        /// <summary>
        ///
        /// </summary>
        En,
        /// <summary>
        /// the voice's own for alternatives to it, or another for a similar voice in that language.
        /// </summary>
        Es,
        /// <summary>
        ///
        /// </summary>
        Fr,
        /// <summary>
        ///
        /// </summary>
        Pt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SimilarVoicesVoicesVoiceUidSimilarGetLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SimilarVoicesVoicesVoiceUidSimilarGetLanguage value)
        {
            return value switch
            {
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.De => "de",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.En => "en",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Es => "es",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Fr => "fr",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Pt => "pt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SimilarVoicesVoicesVoiceUidSimilarGetLanguage? ToEnum(string value)
        {
            return value switch
            {
                "de" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.De,
                "en" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.En,
                "es" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Es,
                "fr" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Fr,
                "pt" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Pt,
                _ => null,
            };
        }
    }
}