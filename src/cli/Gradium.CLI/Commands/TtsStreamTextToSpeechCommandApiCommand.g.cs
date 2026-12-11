#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Gradium.CLI.Commands;

internal static partial class TtsStreamTextToSpeechCommandApiCommand
{


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"stream-text-to-speech", @"TTS WebSocket Stream
Connect to this endpoint via WebSocket for real-time text-to-speech conversion with low latency audio streaming.

**Connection URL:**

```
wss://api.gradium.ai/api/speech/tts
```

**Authentication:**
Include your API key in the WebSocket connection header:
- Header: `x-api-key: your_api_key`

---

## Quick Reference

| Direction | Message Type | Example |
|-----------|-------------|---------|
| 🔵⬆️ Client→Server | Setup (first) | `{""type"": ""setup"", ""voice_id"": ""Bla6SbVMczYnOhfK"", ""model_name"": ""default"", ""output_format"": ""wav""}` |
| 🟢⬇️ Server→Client | Ready | `{""type"": ""ready"", ""request_id"": ""uuid""}` |
| 🔵⬆️ Client→Server | Text (stream) | `{""type"": ""text"", ""text"": ""Hello, world!""}` |
| 🟢⬇️ Server→Client | Audio (stream) | `{""type"": ""audio"", ""audio"": ""base64...""}` |
| 🟢⬇️ Server→Client | Text (stream) | `{""type"": ""text"", ""text"": ""Hello"", ""start_s"": 0.2, ""stop_s"": 0.6}` |
| 🔵⬆️ Client→Server | EndOfStream | `{""type"": ""end_of_stream""}` |
| 🟢⬇️ Server→Client | AEndOfStream | `{""type"": ""end_of_stream""}` |
| 🔴⬇️ Server→Client | Error | `{""type"": ""error"", ""message"": ""Error description"", ""code"": 1008}` |

---

## Message Types

### 1. Setup Message (First Message)

**Direction:** Client → Server
**Format:** JSON Object

```json
{
  ""type"": ""setup"",
  ""model_name"": ""default"",
  ""voice_id"": ""Bla6SbVMczYnOhfK"",
  ""output_format"": ""wav""
}
```

**Fields:**
- `type` (string, required): Must be ""setup""
- `model_name` (string, optional): The TTS model to use (default: ""default"")
- `voice_id` (string, recommended): Voice ID from the library (e.g., ""Bla6SbVMczYnOhfK"" for Marlowe's voice) or custom voice ID
- `output_format` (string, optional): Audio format (default: ""wav""). One of ""wav"", ""pcm"", ""opus"", ""ulaw_8000"", ""mulaw_8000"", ""alaw_8000"", ""pcm_8000"", ""pcm_16000"", ""pcm_22050"", ""pcm_24000"", ""pcm_44100"", ""pcm_48000"".

**Important:** This must be the very first message sent after connection. The server will close the connection if any other message is sent first.

---

### 2. Ready Message

**Direction:** Server → Client
**Format:** JSON Object

```json
{
  ""type"": ""ready"",
  ""request_id"": ""550e8400-e29b-41d4-a716-446655440000""
}
```

**Fields:**
- `type` (string): Will be ""ready""
- `request_id` (string): Unique identifier for the session

This message is sent by the server after receiving the setup message, indicating that the connection is ready to receive text messages.

---

### 3. Text Message (Subsequent Messages)

**Direction:** Client → Server
**Format:** JSON Object

```json
{
  ""type"": ""text"",
  ""text"": ""Hello, world!""
}
```

**Fields:**
- `type` (string, required): Must be ""text""
- `text` (string, required): The text to be converted to speech

Send text messages to be converted to speech. You can send multiple text messages in sequence. The server will stream audio back as it's generated.

**Important: split on whitespace, not inside words or before punctuation.** When you send multiple text messages, the server inserts a single whitespace between the contents of consecutive messages. Sending `""foo""` followed by `""bar""` is therefore equivalent to sending `""foo bar""` (a whitespace is added between them), not `""foobar""`. Splitting a word across two messages will change its pronunciation. For the same reason, do not split trailing punctuation into its own message: sending `""foo""` followed by `"".""` yields `""foo .""` rather than `""foo.""`. Keep each message aligned to a whitespace boundary, with any trailing punctuation attached to the preceding word.

---

### 4. Audio Response

**Direction:** Server → Client
**Format:** JSON Object

```json
{
  ""type"": ""audio"",
  ""audio"": ""base64_encoded_audio_data...""
}
```

**Fields:**
- `type` (string): Will be ""audio""
- `audio` (string): Base64-encoded audio data in the requested format

When using `""pcm""` output format, the audio will adhere to the following
specifications:
- **Sample Rate**: 48000 Hz (48kHz)
- **Format**: PCM (Pulse Code Modulation)
- **Bit Depth**: 16-bit signed integer
- **Channels**: Single channel (mono)
- **Chunk Size**: 3840 samples per chunk (80ms at 48kHz)

When using the `""wav""` output format, the audio chunks are in WAV format,
at 48kHz, 16-bit signed integer mono.

When using the `""opus""` output format, the audio chunks use the Opus codec
wrapped in an Ogg container.

Alternative output formats include `""ulaw_8000""`, `""alaw_8000""`, `""pcm_8000""`,
`""pcm_16000""`, and `""pcm_24000""`.

**Important:** Multiple audio messages will be streamed for each text message. Continue receiving until you detect the end of speech or receive a new message type.

---

### 5. Text Response

**Direction:** Server → Client
**Format:** JSON Object

```json
{
  ""type"": ""text"",
  ""text"": ""Hello"",
  ""start_s"": 0.2,
  ""stop_s"": 0.6
}
```

**Fields:**
- `type` (string): Will be ""text""
- `text` (string): The portion of text that has been generated into speech
- `start_s` (float): Start time in seconds of this text segment in the audio
- `stop_s` (float): Stop time in seconds of this text segment in the audio

The server sends text messages back to indicate which parts of the input text
have been processed into speech as well as the associated timestamps in the
audio stream.

---

### 6. End Of Stream

**Direction:** Client → Server and Server → Client
**Format:** JSON Object

```json
{
  ""type"": ""end_of_stream"",
}
```

This message is sent by the client when it has submitted all the text that it
wants to be considered. The server will then send back all the remaining audio
until all the text has been processed, then an `EndOfStream` message, and then
closes the websocket connection.

---

## Error Handling

When errors occur, the server sends an error message as JSON before closing the connection:

**Error Message Format:**
```json
{
  ""type"": ""error"",
  ""message"": ""Error description explaining what went wrong"",
  ""code"": 1008
}
```

**Common Error Codes:**
- `1002`: Protocol error (e.g., missing setup message)
- `1008`: Policy Violation (e.g., invalid API key)
- `1011`: Internal Server Error (unexpected server-side error)

---

## Best Practices

1. **Always send setup first**: The server expects a setup message immediately after connection
2. **Handle audio streaming**: Audio responses are streamed in chunks - buffer and process appropriately
3. **Implement reconnection logic**: Network issues happen - build in automatic reconnection with exponential backoff
4. **Monitor connection health**: Implement ping/pong or periodic checks to detect stale connections
5. **Graceful error handling**: Parse error messages and handle different error codes appropriately
6. **Reuse connections**: For multiple utterances, keep the connection alive and send multiple text messages
7. **Close cleanly**: Always close WebSocket connections properly when done

---
");



        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {

                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.Tts.StreamTextToSpeechAsync(

                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}