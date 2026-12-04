using Microsoft.OpenApi.Models;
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
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "YoutubeApi",
        Version = "v1",
        Description = "YoutubeApi swagger documentation",
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using" + " the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

});// AddSwaggerGen metodu çağırıldı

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
