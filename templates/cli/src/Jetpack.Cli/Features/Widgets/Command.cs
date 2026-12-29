using Oakton;

namespace Jetpack.Cli.Features.Widgets;

public class Command : OaktonAsyncCommand<Input>
{
    public Command()
    {
        Usage("default")
            .ValidFlags(x => x.NameFlag);
    }

    public override async Task<bool> Execute(Input input)
    {
        // var mediator = input.GetRequiredService<IMediator>();

        // var request = input.Adapt<Request>();
        // var result = await mediator.Send(request);
        //
        // if (result.IsFailed)
        //     return false;
        //
        // var table = new Table()
        //     .AddColumn("Files Decrypted")
        //     .AddColumn("Elapsed Time");
        //
        // table.AddRow($"{result.Value.FileCount}", $"{result.Value.ElapsedTime}");
        //
        // AnsiConsole.Write(table);

        return true;

    }
}
