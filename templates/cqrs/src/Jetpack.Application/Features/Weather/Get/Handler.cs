using Mediator;

namespace Jetpack.Application.Features.Weather.Get;

public class Handler : IRequestHandler<Request, IEnumerable<Response>>
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    public async ValueTask<IEnumerable<Response>> Handle(Request request, CancellationToken cancellationToken)
    {
        return Enumerable.Range(1, 5).Select(index => new Response
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
    }
}
