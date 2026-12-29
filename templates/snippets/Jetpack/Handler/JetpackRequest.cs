using Mediator;

namespace Jetpack.Handler;

public class JetpackRequest : IRequest<Unit>
{
    public required Guid Id { get; set; }
}
