
#nullable enable

namespace Gradium
{
    /// <summary>
    /// Language spoken in the audio sample.
    /// </summary>
    public enum BodyCreateVoiceVoicesPostLanguage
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
    public static class BodyCreateVoiceVoicesPostLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BodyCreateVoiceVoicesPostLanguage value)
        {
            return value switch
            {
                BodyCreateVoiceVoicesPostLanguage.Ar => "ar",
                BodyCreateVoiceVoicesPostLanguage.De => "de",
                BodyCreateVoiceVoicesPostLanguage.En => "en",
                BodyCreateVoiceVoicesPostLanguage.Es => "es",
                BodyCreateVoiceVoicesPostLanguage.Fi => "fi",
                BodyCreateVoiceVoicesPostLanguage.Fr => "fr",
                BodyCreateVoiceVoicesPostLanguage.Hi => "hi",
                BodyCreateVoiceVoicesPostLanguage.It => "it",
                BodyCreateVoiceVoicesPostLanguage.Ja => "ja",
                BodyCreateVoiceVoicesPostLanguage.Ko => "ko",
                BodyCreateVoiceVoicesPostLanguage.Nl => "nl",
                BodyCreateVoiceVoicesPostLanguage.No => "no",
                BodyCreateVoiceVoicesPostLanguage.Pl => "pl",
                BodyCreateVoiceVoicesPostLanguage.Pt => "pt",
                BodyCreateVoiceVoicesPostLanguage.Sv => "sv",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BodyCreateVoiceVoicesPostLanguage? ToEnum(string value)
        {
            return value switch
            {
                "ar" => BodyCreateVoiceVoicesPostLanguage.Ar,
                "de" => BodyCreateVoiceVoicesPostLanguage.De,
                "en" => BodyCreateVoiceVoicesPostLanguage.En,
                "es" => BodyCreateVoiceVoicesPostLanguage.Es,
                "fi" => BodyCreateVoiceVoicesPostLanguage.Fi,
                "fr" => BodyCreateVoiceVoicesPostLanguage.Fr,
                "hi" => BodyCreateVoiceVoicesPostLanguage.Hi,
                "it" => BodyCreateVoiceVoicesPostLanguage.It,
                "ja" => BodyCreateVoiceVoicesPostLanguage.Ja,
                "ko" => BodyCreateVoiceVoicesPostLanguage.Ko,
                "nl" => BodyCreateVoiceVoicesPostLanguage.Nl,
                "no" => BodyCreateVoiceVoicesPostLanguage.No,
                "pl" => BodyCreateVoiceVoicesPostLanguage.Pl,
                "pt" => BodyCreateVoiceVoicesPostLanguage.Pt,
                "sv" => BodyCreateVoiceVoicesPostLanguage.Sv,
                _ => null,
            };
        }
    }
}