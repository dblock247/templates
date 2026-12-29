using Mediator;

namespace Jetpack.Handler;

public class JetpackHandler : IRequestHandler<JetpackRequest, Unit>
{
    public JetpackHandler()
    {

    }

    public async ValueTask<Unit> Handle(JetpackRequest jetpackRequest, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
