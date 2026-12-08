
#nullable enable

namespace Gradium
{
    /// <summary>
    /// Language the voice will speak. Shapes the accent and the delivery.
    /// </summary>
    public enum VoiceGenerationRequestLanguage
    {
        /// <summary>
        ///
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
        ///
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
        ///
        /// </summary>
        Hi,
        /// <summary>
        ///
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
        ///
        /// </summary>
        Nl,
        /// <summary>
        ///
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
    public static class VoiceGenerationRequestLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VoiceGenerationRequestLanguage value)
        {
            return value switch
            {
                VoiceGenerationRequestLanguage.Ar => "ar",
                VoiceGenerationRequestLanguage.De => "de",
                VoiceGenerationRequestLanguage.En => "en",
                VoiceGenerationRequestLanguage.Es => "es",
                VoiceGenerationRequestLanguage.Fi => "fi",
                VoiceGenerationRequestLanguage.Fr => "fr",
                VoiceGenerationRequestLanguage.Hi => "hi",
                VoiceGenerationRequestLanguage.It => "it",
                VoiceGenerationRequestLanguage.Ja => "ja",
                VoiceGenerationRequestLanguage.Ko => "ko",
                VoiceGenerationRequestLanguage.Nl => "nl",
                VoiceGenerationRequestLanguage.No => "no",
                VoiceGenerationRequestLanguage.Pl => "pl",
                VoiceGenerationRequestLanguage.Pt => "pt",
                VoiceGenerationRequestLanguage.Sv => "sv",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VoiceGenerationRequestLanguage? ToEnum(string value)
        {
            return value switch
            {
                "ar" => VoiceGenerationRequestLanguage.Ar,
                "de" => VoiceGenerationRequestLanguage.De,
                "en" => VoiceGenerationRequestLanguage.En,
                "es" => VoiceGenerationRequestLanguage.Es,
                "fi" => VoiceGenerationRequestLanguage.Fi,
                "fr" => VoiceGenerationRequestLanguage.Fr,
                "hi" => VoiceGenerationRequestLanguage.Hi,
                "it" => VoiceGenerationRequestLanguage.It,
                "ja" => VoiceGenerationRequestLanguage.Ja,
                "ko" => VoiceGenerationRequestLanguage.Ko,
                "nl" => VoiceGenerationRequestLanguage.Nl,
                "no" => VoiceGenerationRequestLanguage.No,
                "pl" => VoiceGenerationRequestLanguage.Pl,
                "pt" => VoiceGenerationRequestLanguage.Pt,
                "sv" => VoiceGenerationRequestLanguage.Sv,
                _ => null,
            };
        }
    }
}