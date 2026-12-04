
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
        Fr,
        /// <summary>
        ///
        /// </summary>
        Pt,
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
                BodyMatchVoicesMatchPostLanguage.De => "de",
                BodyMatchVoicesMatchPostLanguage.En => "en",
                BodyMatchVoicesMatchPostLanguage.Es => "es",
                BodyMatchVoicesMatchPostLanguage.Fr => "fr",
                BodyMatchVoicesMatchPostLanguage.Pt => "pt",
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
                "de" => BodyMatchVoicesMatchPostLanguage.De,
                "en" => BodyMatchVoicesMatchPostLanguage.En,
                "es" => BodyMatchVoicesMatchPostLanguage.Es,
                "fr" => BodyMatchVoicesMatchPostLanguage.Fr,
                "pt" => BodyMatchVoicesMatchPostLanguage.Pt,
                _ => null,
            };
        }
    }
}