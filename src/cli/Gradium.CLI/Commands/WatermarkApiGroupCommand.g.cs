#nullable enable

using System.CommandLine;

namespace Gradium.CLI.Commands;

internal static partial class WatermarkApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"watermark", @"Watermark endpoint commands.");
                         command.Subcommands.Add(WatermarkVerifyWatermarkPostCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}