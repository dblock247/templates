using FluentValidation;
#if (UseWolverine)
using Jetpack.Application.Middleware;
#endif
//-:replacements:noEmit
using Jetpack.Results;
//+:replacements:noEmit
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
#if (UseWolverine)
using Wolverine;
#endif

namespace Jetpack.Application;

public static class Startup
{

    extension(IHostApplicationBuilder builder)
    {
        public IHostApplicationBuilder AddApplication()
        {

            // add services
            builder.Services.AddValidatorsFromAssemblyContaining<IApplicationMarker>(ServiceLifetime.Singleton, includeInternalTypes: true);

            // add results
//-:replacements:noEmit
            builder.Services.AddJetpackResults();
//+:replacements:noEmit

#if (UseMediator || UseMediator == null)
            // add mediator
            builder.Services.AddMediator(options
                => options.ServiceLifetime = ServiceLifetime.Scoped);
#endif
#if (UseWolverine)
            builder.UseWolverine(options=>
            {
                // mediator only
                options.Durability.Mode = DurabilityMode.MediatorOnly;

                // var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
                // options.PersistMessagesWithPostgresql(connectionString);

                options.Discovery.IncludeAssembly(typeof(IApplicationMarker).Assembly);
                // options.UseFluentValidation();

                options.Policies.AddMiddleware<PerformanceMiddleware>();
                options.Policies.AddMiddleware<ValidationMiddleware>();
                options.Policies.AddMiddleware<UnhandledExceptionMiddleware>();
                options.Policies.AddMiddleware<LoggingMiddleware>();
                // options.LocalQueue("important")
                // .UseDurableInbox();

                // Console.WriteLine(options.DescribeHandlerMatch(typeof(Handler)));
            });
#endif

            return builder;
        }
    }
}
