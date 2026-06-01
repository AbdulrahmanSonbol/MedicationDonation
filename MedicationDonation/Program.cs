
using Domain.Contracts;
using Domain.Entities.Identityodule;
using MedicationDonationWeb.CustomMiddlewares;
using MedicationDonationWeb.Extentions;
using MedicationDonationWeb.Factorys;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Presistance.Data.DataSeed;
using Presistance.Data.DBContexts;
using Presistance.IdentityData.DataSeed;
using Presistance.IdentityData.DBContexts;
using Presistance.Repository;
using Service;
using Service.MappingProfiles;
using ServiceAbstraction;
using StackExchange.Redis;
using System.Text;

namespace MedicationDonation
{
    public class Program 
    { 
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            #region Add services to the container

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            // -------

            // 1- Add DbContext
            builder.Services.AddDbContext<MedicineDBContext>(options =>

                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))

            );

            // 2- Data Initializer & 14- key
            builder.Services.AddKeyedScoped<IDataInitializer, DataInitializer>("Default");
            builder.Services.AddKeyedScoped<IDataInitializer, IdentityDataInitializer>("Identity");

            // 3-  Unit Of Work 
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // 4- MedicineService
            builder.Services.AddScoped<IMedicineService, MedicineService>();

            // 5- Auto Mapp

            //builder.Services.AddAutoMapper(typeof(ServiceAssemplyReference).Assembly);
            //builder.Services.AddAutoMapper(X => X.AddProfile<MedicineProfiles>());
            //builder.Services.AddAutoMapper(X => X.AddProfile<BasketProfiles>());
            //builder.Services.AddAutoMapper(X => X.AddProfile<OrderProfiles>());
            //builder.Services.AddAutoMapper(X => X.AddProfile<DonationProfile>());

            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MedicineProfiles>();
                cfg.AddProfile<BasketProfiles>();
                cfg.AddProfile<OrderProfiles>();
                cfg.AddProfile<DonationProfile>();
            });

            // 6- IConnectionMultiplexer 
            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                //return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!);
                var connectionString = builder.Configuration.GetConnectionString("RedisConnection");
                var options = ConfigurationOptions.Parse(connectionString ?? "localhost:6379");
                options.AbortOnConnectFail = false; 
                options.ConnectTimeout = 5000;
                return ConnectionMultiplexer.Connect(options);
            });
            
            // 7- IBasketRepository
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();


            // 8- IBasketService
            builder.Services.AddScoped<IBasketService, BasketService>();

            // 9- ICacheRepository
            builder.Services.AddScoped<ICacheRepository, CacheRepository>();

            // 10- ICacheService
            builder.Services.AddScoped<ICacheService, CacheService>();

            // 11- 
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponseFactory.GenerateApiValidationResponse;
            });

            // 12- Identity
            builder.Services.AddDbContext<MedeicineIdentityDBContexts>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });


            // 13- identity services
            //bu
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //ilder.Services.AddIdentityCore<ApplicationUser>()
            //    .AddRoles<IdentityRole>()
            //    .AddEntityFrameworkStores<MedeicineIdentityDBContexts>();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<MedeicineIdentityDBContexts>()
            .AddDefaultTokenProviders();

            // 15- AuthenticationService
            builder.Services.AddScoped<ServiceAbstraction.IAuthenticationService, Service.AuthenticationService>();

            // 16- AddAuthentication

            builder.Services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => false;
                options.MinimumSameSitePolicy = SameSiteMode.Unspecified;
            });

            builder.Services.AddAuthentication(Options =>
            {
                Options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                Options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

                //Options.DefaultSignInScheme = IdentityConstants.ExternalScheme;

                //Options.DefaultScheme = IdentityConstants.ApplicationScheme;
                //Options.DefaultSignInScheme = IdentityConstants.ExternalScheme;

            })
            .AddJwtBearer(Options =>
                {
                    Options.SaveToken = true;

                    Options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuer = true,
                        RequireAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["JWTOptions:Issuer"],
                        ValidAudience = builder.Configuration["JWTOptions:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWTOptions:SecretKey"])),
                        ClockSkew = TimeSpan.Zero
                    };
                }
            ).AddGoogle(options =>
            {
                IConfiguration goodleAuthSection = builder.Configuration.GetSection("Authentication:Google");
                options.ClientId = goodleAuthSection["ClientId"];
                options.ClientSecret = goodleAuthSection["ClientSecret"];
                options.CallbackPath = "/signin-google";

                options.SignInScheme = IdentityConstants.ExternalScheme;


                options.CorrelationCookie.SameSite = SameSiteMode.Unspecified; 
                options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always; 

                options.Scope.Add("profile");
                options.Scope.Add("email");
                options.SaveTokens = true;


                options.Events = new OAuthEvents
                {
                    OnRemoteFailure = context =>
                    {
                        System.Diagnostics.Debug.WriteLine("Google Auth Error: " + context.Failure.Message);

                        context.Response.Redirect("/api/Authentication/LoginFailure"); 
                        context.HandleResponse();
                        return Task.CompletedTask;
                    }
                };

            });

            // Authorization 

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy(AuthPolicies.AdminOnly, policy =>
                    policy.RequireRole(AppRoles.Admin));

                options.AddPolicy(AuthPolicies.AuthenticatedUser, policy =>
                    policy.RequireAuthenticatedUser());

                options.AddPolicy(AuthPolicies.UserOnly, policy =>
                    policy.RequireRole(AppRoles.User));
            });


            // 17 - IOrderService
            builder.Services.AddScoped<IOrderService, OrderService>();

            // 18- cors
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolicy", policy =>
                {
                    policy.AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowAnyOrigin();
                });
            });

            //19 
            builder.Services.AddScoped<IDonationService, DonationService>();
            builder.Services.AddScoped<IRequestService, RequestService>();

            

            // -------
            #endregion

            var app = builder.Build();

            #region Configure the HTTP request pipeline


            app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

            if (app.Environment.IsDevelopment())
            {

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseCookiePolicy();

            app.UseRouting(); 
            app.UseCors("MyPolicy");
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            /// 

            #region Dataseeding Extentions

            try
            {
                await app.MigrateDatabaseAsync();
                await app.MigrateIdentityDatabaseAsync();
                await app.SeedDatabaseAsync();
                await app.SeedIdentityDatabaseAsync();
            }
            catch (Exception ex)
            {
                var logger = app.Services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "An error occurred during migration or seeding.");
            }

            //await app.MigrateDatabaseAsync();
            //await app.MigrateIdentityDatabaseAsync();
            //await app.SeedDatabaseAsync();
            //await app.SeedIdentityDatabaseAsync();

            #endregion

            ///

            #endregion

            app.Run();

        }
    }
}
