#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Gradium.CLI.Commands;

internal static partial class VoicesSimilarVoicesVoicesVoiceUidSimilarGetCommandApiCommand
{
    private static Argument<string> VoiceUid { get; } = new(
        name: @"voice-uid")
    {
        Description = @"UID of a catalog voice. Your organization's own voices don't have similar voices.",
    };

    private static Option<global::Gradium.SimilarVoicesVoicesVoiceUidSimilarGetLanguage> Language { get; } = new(
        name: @"--language")
    {
        Description = @"Only voices of this language: the voice's own for alternatives to it, or another for a similar voice in that language.",
        Required = true,
    };

    private static Option<int?> TopK { get; } = new(
        name: @"--top-k")
    {
        Description = @"How many voices to return, at most.",
    };

                    private static string FormatResponse(ParseResult parseResult, global::Gradium.MatchResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Gradium.MatchResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"similar-voices-voices-voice-uid-similar-get", @"Get Similar Voices
The catalog voices that sound closest to a catalog voice, closest first. Only voices of `language` are returned, and the voice itself never is. A catalog voice that has not been indexed yet (a voice added very recently) has no similar voices: an empty list, not an error.");
                        command.Arguments.Add(VoiceUid);
                        command.Options.Add(Language);
                        command.Options.Add(TopK);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var voiceUid = parseResult.GetRequiredValue(VoiceUid);
                        var language = parseResult.GetRequiredValue(Language);
                        var topK = parseResult.GetValue(TopK);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Voices.SimilarVoicesVoicesVoiceUidSimilarGetAsync(
                                    voiceUid: voiceUid,
                                    language: language,
                                    topK: topK,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::Gradium.SourceGenerationContext.Default,
                                        @"Matches",
                                        cancellationToken).ConfigureAwait(false))
                                {
                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::Gradium.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
                                }
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}