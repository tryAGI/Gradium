
#nullable enable

namespace Gradium
{
    /// <summary>
    /// Only voices of this language: normally the one spoken in the recording, or another for a similar voice in that language.<br/>
    /// Example: en
    /// </summary>
    public enum BodyMatchVoicesMatchPostLanguage
    {
        /// <summary>
        /// normally the one spoken in the recording, or another for a similar voice in that language.
        /// </summary>
        Ar,
        /// <summary>
        ///
        /// </summary>
        De,
        /// <summary>
        /// normally the one spoken in the recording, or another for a similar voice in that language.
        /// </summary>
        En,
        /// <summary>
        /// normally the one spoken in the recording, or another for a similar voice in that language.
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
        /// normally the one spoken in the recording, or another for a similar voice in that language.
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
        /// normally the one spoken in the recording, or another for a similar voice in that language.
        /// </summary>
        Nl,
        /// <summary>
        /// normally the one spoken in the recording, or another for a similar voice in that language.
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
    public static class BodyMatchVoicesMatchPostLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BodyMatchVoicesMatchPostLanguage value)
        {
            return value switch
            {
                BodyMatchVoicesMatchPostLanguage.Ar => "ar",
                BodyMatchVoicesMatchPostLanguage.De => "de",
                BodyMatchVoicesMatchPostLanguage.En => "en",
                BodyMatchVoicesMatchPostLanguage.Es => "es",
                BodyMatchVoicesMatchPostLanguage.Fi => "fi",
                BodyMatchVoicesMatchPostLanguage.Fr => "fr",
                BodyMatchVoicesMatchPostLanguage.Hi => "hi",
                BodyMatchVoicesMatchPostLanguage.It => "it",
                BodyMatchVoicesMatchPostLanguage.Ja => "ja",
                BodyMatchVoicesMatchPostLanguage.Ko => "ko",
                BodyMatchVoicesMatchPostLanguage.Nl => "nl",
                BodyMatchVoicesMatchPostLanguage.No => "no",
                BodyMatchVoicesMatchPostLanguage.Pl => "pl",
                BodyMatchVoicesMatchPostLanguage.Pt => "pt",
                BodyMatchVoicesMatchPostLanguage.Sv => "sv",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BodyMatchVoicesMatchPostLanguage? ToEnum(string value)
        {
            return value switch
            {
                "ar" => BodyMatchVoicesMatchPostLanguage.Ar,
                "de" => BodyMatchVoicesMatchPostLanguage.De,
                "en" => BodyMatchVoicesMatchPostLanguage.En,
                "es" => BodyMatchVoicesMatchPostLanguage.Es,
                "fi" => BodyMatchVoicesMatchPostLanguage.Fi,
                "fr" => BodyMatchVoicesMatchPostLanguage.Fr,
                "hi" => BodyMatchVoicesMatchPostLanguage.Hi,
                "it" => BodyMatchVoicesMatchPostLanguage.It,
                "ja" => BodyMatchVoicesMatchPostLanguage.Ja,
                "ko" => BodyMatchVoicesMatchPostLanguage.Ko,
                "nl" => BodyMatchVoicesMatchPostLanguage.Nl,
                "no" => BodyMatchVoicesMatchPostLanguage.No,
                "pl" => BodyMatchVoicesMatchPostLanguage.Pl,
                "pt" => BodyMatchVoicesMatchPostLanguage.Pt,
                "sv" => BodyMatchVoicesMatchPostLanguage.Sv,
                _ => null,
            };
        }
    }
}