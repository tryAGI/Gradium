
#nullable enable

namespace Gradium
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Gradium.JsonConverters.BodyCreateVoiceVoicesPostLanguageJsonConverter),

            typeof(global::Gradium.JsonConverters.BodyCreateVoiceVoicesPostLanguageNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.VoiceGenerationRequestLanguageJsonConverter),

            typeof(global::Gradium.JsonConverters.VoiceGenerationRequestLanguageNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.VoiceEmbeddingResponseKindJsonConverter),

            typeof(global::Gradium.JsonConverters.VoiceEmbeddingResponseKindNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.LocalizeRequestTargetLanguageJsonConverter),

            typeof(global::Gradium.JsonConverters.LocalizeRequestTargetLanguageNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.LocalizeRequestGenderJsonConverter),

            typeof(global::Gradium.JsonConverters.LocalizeRequestGenderNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.LocalizeConfigGenderJsonConverter),

            typeof(global::Gradium.JsonConverters.LocalizeConfigGenderNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.BodyMatchVoicesMatchPostLanguageJsonConverter),

            typeof(global::Gradium.JsonConverters.BodyMatchVoicesMatchPostLanguageNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.PostTextToSpeechRequestOutputFormatJsonConverter),

            typeof(global::Gradium.JsonConverters.PostTextToSpeechRequestOutputFormatNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.PostSpeechToTextContentTypeJsonConverter),

            typeof(global::Gradium.JsonConverters.PostSpeechToTextContentTypeNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.PostSpeechToTextInputFormatJsonConverter),

            typeof(global::Gradium.JsonConverters.PostSpeechToTextInputFormatNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.SimilarVoicesVoicesVoiceUidSimilarGetLanguageJsonConverter),

            typeof(global::Gradium.JsonConverters.SimilarVoicesVoicesVoiceUidSimilarGetLanguageNullableJsonConverter),

            typeof(global::Gradium.JsonConverters.AnyOfJsonConverter<string, int?>),

            typeof(global::Gradium.JsonConverters.AnyOfJsonConverter<string, bool?>),

            typeof(global::Gradium.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.APIVoiceResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.ExportedTag>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.ExportedTag))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.BodyCreateVoiceVoicesPost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.BodyCreateVoiceVoicesPostLanguage), TypeInfoPropertyName = "BodyCreateVoiceVoicesPostLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.CreditsSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.HTTPValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.ValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PronunciationDictionaryCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.PronunciationRuleCreate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PronunciationRuleCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PronunciationDictionaryListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.PronunciationDictionaryResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PronunciationDictionaryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.PronunciationRuleResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PronunciationRuleResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PronunciationDictionaryUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.AnyOf<string, int?>), TypeInfoPropertyName = "AnyOfStringInt322")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.AnyOf<string, bool?>), TypeInfoPropertyName = "AnyOfStringBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceGeneratorConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceGenerationRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceGenerationRequestLanguage), TypeInfoPropertyName = "VoiceGenerationRequestLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.GeneratedEmbedding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceGenerationResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.GeneratedEmbedding>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceEmbeddingResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceEmbeddingResponseKind), TypeInfoPropertyName = "VoiceEmbeddingResponseKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.GenerateConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.LocalizeConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.EnhanceConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceEmbeddingListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.VoiceEmbeddingResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceFromEmbeddingCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceFromEmbeddingResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.AvailableAccentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.LocalizeRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.LocalizeRequestTargetLanguage), TypeInfoPropertyName = "LocalizeRequestTargetLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.LocalizeRequestGender), TypeInfoPropertyName = "LocalizeRequestGender2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.EnhanceRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.LocalizeConfigGender), TypeInfoPropertyName = "LocalizeConfigGender2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.BodyVerifyWatermarkPost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.Segment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VerifyResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.Segment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.VoiceMatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.MatchResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.VoiceMatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.BodyMatchVoicesMatchPost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.BodyMatchVoicesMatchPostLanguage), TypeInfoPropertyName = "BodyMatchVoicesMatchPostLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PostTextToSpeechRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PostTextToSpeechRequestOutputFormat), TypeInfoPropertyName = "PostTextToSpeechRequestOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PostSpeechToTextContentType), TypeInfoPropertyName = "PostSpeechToTextContentType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.PostSpeechToTextInputFormat), TypeInfoPropertyName = "PostSpeechToTextInputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.SimilarVoicesVoicesVoiceUidSimilarGetLanguage), TypeInfoPropertyName = "SimilarVoicesVoicesVoiceUidSimilarGetLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Gradium.APIVoiceResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.MatchVoicesMatchPostResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Gradium.SimilarVoicesVoicesVoiceUidSimilarGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.ExportedTag>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.PronunciationRuleCreate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.PronunciationDictionaryResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.PronunciationRuleResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.GeneratedEmbedding>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.VoiceEmbeddingResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.Segment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.VoiceMatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Gradium.APIVoiceResponse>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}