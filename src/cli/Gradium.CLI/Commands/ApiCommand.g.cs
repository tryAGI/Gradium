#nullable enable

using System.CommandLine;

namespace Gradium.CLI.Commands;

internal static partial class ApiCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command("api", "Generated endpoint commands.");

                         command.Subcommands.Add(MeteringApiGroupCommand.Create());
                         command.Subcommands.Add(PronunciationsApiGroupCommand.Create());
                         command.Subcommands.Add(S2SApiGroupCommand.Create());
                         command.Subcommands.Add(STTApiGroupCommand.Create());
                         command.Subcommands.Add(TTSApiGroupCommand.Create());
                         command.Subcommands.Add(VoiceDesignApiGroupCommand.Create());
                         command.Subcommands.Add(VoiceEnhanceApiGroupCommand.Create());
                         command.Subcommands.Add(VoiceLocalizationApiGroupCommand.Create());
                         command.Subcommands.Add(VoicesApiGroupCommand.Create());
                         command.Subcommands.Add(WatermarkApiGroupCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}