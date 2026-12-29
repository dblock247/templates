using Jetpack.Cli.Models;
using Oakton;

namespace Jetpack.Cli.Features.Widgets;

[Description("Widgets Factory", Name = "widgets")]
public class Input : BaseInput
{
    [FlagAlias("name", 'n')]
    [Description("Widgets Name")]
    public required string NameFlag { get; set; }
}
