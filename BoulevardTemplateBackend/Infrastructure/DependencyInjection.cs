using System.Text;
using Application.Common.Interfaces.Assets;
using Application.Common.Interfaces.Db;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.IRepositories.MongoDB;
using Application.Common.Interfaces.Services;
using Application.Common.Interfaces.Services.Lucene;
using Application.Common.Interfaces.Services.Versioning;
using Application.Common.Interfaces.Services.Versioning.IRestoreVersion;
using Application.Common.Models.Identity;
using Application.Common.Models.MongoModels;
using Application.Utilities;
using Domain.Constants;
using Infrastructure.BackGroundServices;
using Infrastructure.BackGroundServices.Quartz;
using Infrastructure.Data;
using Infrastructure.Data.Interceptors;
using Infrastructure.Hubs;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Repositories.Assets;
using Infrastructure.Repositories.CachedRepositories;
using Infrastructure.Repositories.Mongo;
using Infrastructure.Services;
using Infrastructure.Services.Lucene;
using Infrastructure.Services.Versioning;
using Infrastructure.Services.Versioning.RestoreVersion;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Driver.Core.Events;
using Quartz;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            Guard.Against.Null(connectionString, message: "Connection string 'DefaultConnection' not found.");

            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
            services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());

#if (UseSQLite)
                options.UseSqlite(connectionString);
#else
                options.UseLazyLoadingProxies(false);
                options.UseSqlServer(connectionString);

#endif
            });

            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<AppDbContext>());

            services.AddScoped<ApplicationDbContextInitialiser>();

            services.AddSingleton<ApplicationQuartzInitialiser>();
            services.AddSingleton<QuartzJobScheduler>();
            services.AddSingleton<QuartzConfig>();

            services.AddMemoryCache();

            services.AddScoped(typeof(IRepositoryAsync<>), typeof(BaseRepository<>));
            services.AddScoped<IUnitOfWorkAsync, UnitOfWorkAsync>();
            services.AddScoped<ICountryRepository, CountryRepository>();
            services.AddScoped<ILanguageRepository, LanguageRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<INotificationGroupRepository, NotificationGroupRepository>();
            services.AddScoped<INotificationGroupDetailRepository, NotificationGroupDetailRepository>();
            services.AddScoped<IUserNotificationGroupRepository, UserNotificationGroupRepository>();
            services.AddScoped<IOnboardingPageRepository, OnboardingPageRepository>();
            services.AddScoped<IOnboardingPageLocalizationRepository, OnboardingPageLocalizationRepository>();
            services.AddScoped<IGlossaryRepository, GlossaryRepository>();
            services.AddScoped<IGlossaryLocalizationRepository, GlossaryLocalizationRepository>();
            //Register Here

            services.Decorate<ILanguageRepository, CachedLanguageRepository>();
            services.Decorate<IGlossaryLocalizationRepository, CachedGlossaryLocalizationRepository>();
            services.Decorate<IGlossaryRepository, CachedGlossaryRepository>();

            services.AddScoped<ICacheService, CacheService>();
            services.AddScoped<ISeedJobs, SeedJobs>();
            services.AddScoped<IVersioningService, VersioningService>();

            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ILocalizationService, LocalizationService>();
            services.AddScoped<IExcelService, ExcelService>();
            services.AddScoped<IPDFService, PDFService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IWordService, WordService>();

            services.AddScoped<IUserContext, UserContext>();
            services.AddScoped<IFileService, LocalFileService>();
            services.AddScoped<IFileValidationService, FileValidationService>();
            services.AddScoped(typeof(ISearchService<>), typeof(LuceneSearchService<>));
            services.AddScoped(typeof(SearchHelper<>));
            services.AddScoped<IEmailService, SmtpEmailService>();


            #region Mongo
            services.AddScoped(typeof(IMongoDbRepository<>), typeof(MongoBaseRepository<>));


            services.AddScoped<IBranchRestoreVersion, BranchRestoreVersion>();


            services.AddScoped<IMongoVersionRepository, MongoVersionRepository>();
            services.AddScoped<IMongoUserActionRepository, MongoUserActionRepository>();
            services.AddScoped<IMongoUserNotificationRepository, MongoUserNotificationRepository>();
            services.AddScoped<IMongoVehicleLocationRepository, MongoVehicleLocationRepository>();

            services.AddScoped<IUserNotificationService, UserNotificationService>();
            services.AddScoped<IVersioningService, VersioningService>();
            services.AddScoped<IUserActionService, UserActionService>();
            services.AddSingleton<IMongoClient>(sp =>
            {
                return new MongoClient(configuration.GetConnectionString("MongoDB"));
            });

            #endregion
            //services.AddScoped<IMongoClient>(sp =>
            //{
            //    new MongoClient(new MongoClientSettings
            //    {
            //        Server = new MongoServerAddress("localhost", 27017),
            //        ClusterConfigurator = cb =>
            //        {
            //            cb.Subscribe<CommandStartedEvent>(e =>
            //            {
            //                Console.WriteLine($"{e.CommandName} - {e.Command.ToJson(new JsonWriterSettings { Indent = true })}");
            //                Console.WriteLine(new String('-', 32));
            //            });
            //        }
            //    }

            //    );
            //services.AddSingleton<ISchedulerFactory>();
            //services.AddScoped<GroupStoreBase>();
            //services.AddScoped(typeof(IApplicationUserGroup), typeof(ApplicationUserGroup));

#if (UseApiOnly)
            services.AddAuthentication()
                .AddBearerToken(IdentityConstants.BearerScheme);

            services.AddAuthorizationBuilder();

            services
                .AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddApiEndpoints();
#else
            //services
            //    .AddDefaultIdentity<ApplicationUser>()
            //    .AddRoles<IdentityRole>()
            //    .AddEntityFrameworkStores<ApplicationDbContext>();
#endif

            services.AddSingleton(TimeProvider.System);
            services.AddQuartz(o =>
            {
                o.UseMicrosoftDependencyInjectionJobFactory();
            }

            );
            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);




            return services;
        }

        public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
            services.AddDbContext<CleanArchitectureIdentityDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("CleanArchitectureIdentityConnectionString"),
                                      b => b.MigrationsAssembly(typeof(CleanArchitectureIdentityDbContext).Assembly.FullName));
                options.UseLazyLoadingProxies(false);
            });





            services.AddIdentity<ApplicationUser, ApplicationRole>(opt => // TODO replace IdentityRole => ApplicationRole
            {
                opt.Password.RequireUppercase = true;
                opt.Password.RequireLowercase = true;
                opt.Password.RequireNonAlphanumeric = true;
                opt.Password.RequiredLength = 8;
            })
                .AddEntityFrameworkStores<CleanArchitectureIdentityDbContext>().AddDefaultTokenProviders();

            services.AddTransient<IAuthenticationService, AuthenticationService>();
            services.AddTransient<PasswordValidator<ApplicationUser>>();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(o =>
                {
                    o.RequireHttpsMetadata = false;
                    o.SaveToken = false;
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,
                        ValidIssuer = configuration["JwtSettings:Issuer"],
                        ValidAudience = configuration["JwtSettings:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]))
                    };
                    o.Authority = "GloboTicketIdentity";
                    o.Events = new JwtBearerEvents()
                    {
                        OnMessageReceived = c =>
                        {
                            var accessToken = c.Request.Query["access_token"];

                            // If the request is for our hub...
                            var path = c.HttpContext.Request.Path;
                            if (!string.IsNullOrEmpty(accessToken) &&
                                (path.StartsWithSegments("/hubs/notificationHub")))
                            {
                                // Read the token out of the query string
                                c.Token = accessToken;
                            }
                            return Task.CompletedTask;
                        }
                    };
                    //o.Events = new JwtBearerEvents()
                    //{
                    //    OnAuthenticationFailed = c =>
                    //    {
                    //        c.NoResult();
                    //        c.Response.StatusCode = 500;
                    //        c.Response.ContentType = "text/plain";
                    //        return c.Response.WriteAsync(c.Exception.ToString());
                    //    },
                    //    OnChallenge = context =>
                    //    {
                    //        context.HandleResponse();
                    //        context.Response.StatusCode = 401;
                    //        context.Response.ContentType = "application/json";
                    //        var result = JsonSerializer.Serialize("401 Not authorized");
                    //        return context.Response.WriteAsync(result);
                    //    },
                    //    OnForbidden = context =>
                    //    {
                    //        context.Response.StatusCode = 403;
                    //        context.Response.ContentType = "application/json";
                    //        var result = JsonSerializer.Serialize("403 Not authorized");
                    //        return context.Response.WriteAsync(result);
                    //    }
                    //};
                });

            services.AddTransient<IIdentityService, IdentityService>();
            //services.AddTransient<IApplicationGroupManager, ApplicationGroupManager>();
            services.AddTransient<IApplicationGroupManager>(x =>
                                                            new ApplicationGroupManager(
                                                             x.GetRequiredService<CleanArchitectureIdentityDbContext>(),
                                                             x.GetRequiredService<UserManager<ApplicationUser>>(),
                                                             x.GetRequiredService<RoleManager<ApplicationRole>>())
                                                            );

            //services.AddTransient<IUserChannelManager>(x => new UserChannelManager(
            //                                                x.GetRequiredService<CleanArchitectureIdentityDbContext>(),
            //                                                x.GetRequiredService<UserManager<ApplicationUser>>())
            //                                                );


            services.AddTransient<IApplicationPasswordValidator>(x =>
                                                                 new ApplicationPasswordValidator(
                                                                 x.GetRequiredService<UserManager<ApplicationUser>>(),
                                                                 x.GetRequiredService<PasswordValidator<ApplicationUser>>()));


            services.AddAuthorization(options =>
                options.AddPolicy(Policies.CanPurge, policy => policy.RequireRole(Roles.Administrator)));

            return services;
        }
    }
}
