using IdentityService.DataAccess.Postgress.Context;
using IdentityService.DataAccess.Postgress.Repository;
using IdentityService.Entities;
using IdentityService.Interfaces.DataAccessInterfaces;
using IdentityService.Interfaces.MediatorRInteraces;
using IdentityService.UseCases;
using IdentityService.UseCases.UserQueries.GetAll;
using IdentityService.UseCases.UserQueries.GetById;
using IdentityService.Web.Extensions;
using IdentityService.Web.Mapper;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
var connectionString = builder.Configuration["ConnectionStrings:PostgresConnection"];
builder.Services.AddDbContext<DataContext>(option =>
{
    option.UseNpgsql(connectionString, optionBuilder =>
        optionBuilder.MigrationsAssembly("IdentityService.DataAccess.Postgress"));
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IRepositoryBase<User, Guid>, UserRepository>();
builder.Services.AddTransient<HashProducer>();
builder.Services.AddCustomJWTAuthentification(builder.Configuration);
builder.Services.ConfigureMapper();
builder.Services.AddTransient<IRequestHandler<GetAllUserQuery, User>, GetAllUserQueryHandler>();
builder.Services.AddTransient<IRequestHandler<GetUserQuery, User>, GetUserQueryHandler>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
