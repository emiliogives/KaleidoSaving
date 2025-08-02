using KaleidoSavingPlan.Core.Integrations.Kaleido;
using KaleidoSavingPlan.Core.Integrations.Kaleido.Implementations;
using KaleidoSavingPlan.Core.Integrations.SMTP.Implementations;
using KaleidoSavingPlan.Core.Integrations.SMTP;
using KaleidoSavingPlan.Core.Services.Implementations;
using KaleidoSavingPlan.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddKaleidoIOCore(this IServiceCollection services)
        {
            services.AddScoped<IClient, Client>();
            services.AddScoped<INodesInfo, NodesInfo>();
            services.AddScoped<IPowerStateController, PowerStateController>();

            services.AddScoped<ISimpleSmtp, SimpleSmtp>();

            services.AddScoped<IKaleidoNodeService, KaleidoNodeService>();
            services.AddScoped<INotificationService, NotificationService>();

            return services;
        }
    }
}
