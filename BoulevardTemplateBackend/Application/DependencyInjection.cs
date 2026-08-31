using System.Reflection;
using Application.Common.Behaviours;
using Application.Common.Interfaces.Services.Lucene;
using Application.Common.Mappings;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //Register AutoMapper Resolvers
            //services.AddAutoMapper(Assembly.GetExecutingAssembly(), typeof(UserGroupNamesResolver).Assembly,Assembly.Load("Api"));
            //                       typeof(PriceTermGeographicalGroupsResolver).Assembly,
            services.AddAutoMapper(
                cfg => { },  // Action<IMapperConfigurationExpression> - فارغ أو تحط فيه إعدادات إضافية
                new[] { Assembly.GetExecutingAssembly(), Assembly.Load("Api") }, // IEnumerable<Assembly>
                ServiceLifetime.Transient // أو ServiceLifetime.Scoped
            );
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(PerformanceBehaviour<,>));
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(RetryPolicyBehavior<,>));
            });


            return services;
        }
    }
}
