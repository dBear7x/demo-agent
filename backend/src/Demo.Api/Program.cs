using System.Text.Json.Serialization;
using Demo.Api.Models;
using Demo.Api.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<DemoDbSettings>(builder.Configuration.GetSection("MongoDb"));
builder.Services.Configure<DecompositionServiceOptions>(builder.Configuration.GetSection("Decomposition"));
builder.Services.AddSingleton<DemoMongoContext>();
builder.Services.AddScoped<SignalGeneratorService>();
builder.Services.AddSingleton<FourierDecompositionService>();
builder.Services.AddSingleton<DecompositionQueueService>();
builder.Services.AddHostedService<DecompositionBackgroundService>();

var corsName = "frontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(corsName, policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200",
                "http://127.0.0.1:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    o.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(System.Text.Json.JsonNamingPolicy.CamelCase));
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo { Title = "Demo API", Version = "v1" }));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(corsName);
// Dev-friendly: work over http://localhost:5xxx from Angular without forcing HTTPS.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
