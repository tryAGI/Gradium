
#nullable enable

namespace Gradium
{
    /// <summary>
    /// Example: en
    /// </summary>
    public enum SimilarVoicesVoicesVoiceUidSimilarGetLanguage
    {
        /// <summary>
        /// the voice's own for alternatives to it, or another for a similar voice in that language.
        /// </summary>
        Ar,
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
        Fi,
        /// <summary>
        ///
        /// </summary>
        Fr,
        /// <summary>
        /// the voice's own for alternatives to it, or another for a similar voice in that language.
        /// </summary>
        Hi,
        /// <summary>
        /// the voice's own for alternatives to it, or another for a similar voice in that language.
        /// </summary>
        It,
        /// <summary>
        ///
        /// </summary>
        Ja,
        /// <summary>
        ///
        /// </summary>
        Ko,
        /// <summary>
        /// the voice's own for alternatives to it, or another for a similar voice in that language.
        /// </summary>
        Nl,
        /// <summary>
        /// the voice's own for alternatives to it, or another for a similar voice in that language.
        /// </summary>
        No,
        /// <summary>
        ///
        /// </summary>
        Pl,
        /// <summary>
        ///
        /// </summary>
        Pt,
        /// <summary>
        ///
        /// </summary>
        Sv,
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
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Ar => "ar",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.De => "de",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.En => "en",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Es => "es",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Fi => "fi",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Fr => "fr",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Hi => "hi",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.It => "it",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Ja => "ja",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Ko => "ko",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Nl => "nl",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.No => "no",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Pl => "pl",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Pt => "pt",
                SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Sv => "sv",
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
                "ar" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Ar,
                "de" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.De,
                "en" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.En,
                "es" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Es,
                "fi" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Fi,
                "fr" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Fr,
                "hi" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Hi,
                "it" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.It,
                "ja" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Ja,
                "ko" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Ko,
                "nl" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Nl,
                "no" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.No,
                "pl" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Pl,
                "pt" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Pt,
                "sv" => SimilarVoicesVoicesVoiceUidSimilarGetLanguage.Sv,
                _ => null,
            };
        }
    }
}