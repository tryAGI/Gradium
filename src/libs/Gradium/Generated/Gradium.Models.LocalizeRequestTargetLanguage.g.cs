
#nullable enable

namespace Gradium
{
    /// <summary>
    /// Language the candidates will speak. May equal the source language: that is an accent change.
    /// </summary>
    public enum LocalizeRequestTargetLanguage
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
        /// that is an accent change.
        /// </summary>
        En,
        /// <summary>
        /// that is an accent change.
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
    public static class LocalizeRequestTargetLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LocalizeRequestTargetLanguage value)
        {
            return value switch
            {
                LocalizeRequestTargetLanguage.Ar => "ar",
                LocalizeRequestTargetLanguage.De => "de",
                LocalizeRequestTargetLanguage.En => "en",
                LocalizeRequestTargetLanguage.Es => "es",
                LocalizeRequestTargetLanguage.Fi => "fi",
                LocalizeRequestTargetLanguage.Fr => "fr",
                LocalizeRequestTargetLanguage.Hi => "hi",
                LocalizeRequestTargetLanguage.It => "it",
                LocalizeRequestTargetLanguage.Ja => "ja",
                LocalizeRequestTargetLanguage.Ko => "ko",
                LocalizeRequestTargetLanguage.Nl => "nl",
                LocalizeRequestTargetLanguage.No => "no",
                LocalizeRequestTargetLanguage.Pl => "pl",
                LocalizeRequestTargetLanguage.Pt => "pt",
                LocalizeRequestTargetLanguage.Sv => "sv",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LocalizeRequestTargetLanguage? ToEnum(string value)
        {
            return value switch
            {
                "ar" => LocalizeRequestTargetLanguage.Ar,
                "de" => LocalizeRequestTargetLanguage.De,
                "en" => LocalizeRequestTargetLanguage.En,
                "es" => LocalizeRequestTargetLanguage.Es,
                "fi" => LocalizeRequestTargetLanguage.Fi,
                "fr" => LocalizeRequestTargetLanguage.Fr,
                "hi" => LocalizeRequestTargetLanguage.Hi,
                "it" => LocalizeRequestTargetLanguage.It,
                "ja" => LocalizeRequestTargetLanguage.Ja,
                "ko" => LocalizeRequestTargetLanguage.Ko,
                "nl" => LocalizeRequestTargetLanguage.Nl,
                "no" => LocalizeRequestTargetLanguage.No,
                "pl" => LocalizeRequestTargetLanguage.Pl,
                "pt" => LocalizeRequestTargetLanguage.Pt,
                "sv" => LocalizeRequestTargetLanguage.Sv,
                _ => null,
            };
        }
    }
}