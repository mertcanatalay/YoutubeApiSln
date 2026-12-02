using YoutubeApi.Application;
using YoutubeApi.Application.Exceptions;
using YoutubeApi.Infrastructure;
using YoutubeApi.Mapper;
using YoutubeApi.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var env = builder.Environment; // env aldık
builder.Configuration.SetBasePath(env.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);

builder.Services.AddPersistence(builder.Configuration);// AddPersistence metodu çağırıldı
builder.Services.AddInfrastructure(builder.Configuration);// AddInfrastructure metodu çağırıldı
builder.Services.AddApplication();// AddApplication metodu çağırıldı
builder.Services.AddCustomMapper();// AddCustomMapper metodu çağırıldı

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.ConfigureExceptionHandlingMiddleware(); // ConfigureExceptionHandlingMiddleware metodu çağırıldı

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
