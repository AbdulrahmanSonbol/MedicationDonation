
using Domain.Contracts;
using MedicationDonationWeb.CustomMiddlewares;
using MedicationDonationWeb.Extentions;
using MedicationDonationWeb.Factorys;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Presistance.Data.DataSeed;
using Presistance.Data.DBContexts;
using Presistance.Repository;
using Service;
using Service.MappingProfiles;
using ServiceAbstraction;
using StackExchange.Redis;

namespace MedicationDonation
{
    public class Program
    { 
        // AMS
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

            // 2- Data Initializer
            builder.Services.AddScoped<IDataInitializer, DataInitializer>();

            // 3-  Unit Of Work 
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // 4- MedicineService
            builder.Services.AddScoped<IMedicineService, MedicineService>();

            // 5- Auto Mapp

            //builder.Services.AddAutoMapper(typeof(ServiceAssemplyReference).Assembly);
            builder.Services.AddAutoMapper(X => X.AddProfile<MedicineProfiles>());
            builder.Services.AddAutoMapper(X => X.AddProfile<BasketProfiles>());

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

            //app.UseAuthorization();


            app.MapControllers();


            /// 
            

            #region Dataseeding Extentions

            await app.MigrateDatabaseAsync();

            await app.SeedDataAsync();

            #endregion


            ///

            #endregion

            app.Run();

        }
    }
}
