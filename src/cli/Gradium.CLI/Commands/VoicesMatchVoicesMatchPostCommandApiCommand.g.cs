#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Gradium.CLI.Commands;

internal static partial class VoicesMatchVoicesMatchPostCommandApiCommand
{
    private static Option<byte[]> AudioFile { get; } = new(
        name: @"--audio-file")
    {
        Description = @"The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.",
        Required = true,
    };

    private static Option<string> AudioFilename { get; } = new(
        name: @"--audio-filename")
    {
        Description = @"The recording: one person speaking, with no music or other voices. Only the first 5 seconds are compared. Any common audio format (wav, mp3, ogg, opus, m4a, webm, flac), read from the filename's extension.",
        Required = true,
    };

    private static Option<global::Gradium.BodyMatchVoicesMatchPostLanguage> Language { get; } = new(
        name: @"--language")
    {
        Description = @"Only voices of this language: normally the one spoken in the recording, or another for a similar voice in that language.",
        Required = true,
    };

    private static Option<int?> TopK { get; } = new(
        name: @"--top-k")
    {
        Description = @"How many voices to return, at most.",
    };
      private static Option<string?> Input { get; } = new(@"--input")
      {
          Description = "Load request JSON from a file path, '-' for stdin, or an inline JSON object/array string.",
      };

      private static Option<string?> RequestJson { get; } = new(@"--request-json")
      {
          Description = "Request body as JSON.",
          Hidden = true,
      };

      private static Option<string?> RequestFile { get; } = new(@"--request-file")
      {
          Description = "Path to a JSON request file, or '-' for stdin.",
          Hidden = true,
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
        var command = new Command(commandName ?? @"match-voices-match-post", @"Match Voices to a Recording
The catalog voices that sound closest to a recording, closest first. Only the first 5 seconds of the recording are compared, and only voices of `language` are returned. Nothing is stored and no voice is created.");
                        command.Options.Add(AudioFile);
                        command.Options.Add(AudioFilename);
                        command.Options.Add(Language);
                        command.Options.Add(TopK);
          command.Options.Add(Input);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(Input) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --input, --request-json, or --request-file.");
              }
          });

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::Gradium.BodyMatchVoicesMatchPost>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::Gradium.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var audioFile = parseResult.GetRequiredValue(AudioFile);
                        var audioFilename = parseResult.GetRequiredValue(AudioFilename);
                        var language = parseResult.GetRequiredValue(Language);
                        var topK = CliRuntime.WasSpecified(parseResult, TopK) ? parseResult.GetValue(TopK) : (__requestBase is { } __TopKBaseValue ? __TopKBaseValue.TopK : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Voices.MatchVoicesMatchPostAsync(
                                    audioFile: audioFile,
                                    audioFilename: audioFilename,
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