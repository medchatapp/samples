using ExternalBotSample;
using ExternalBotSample.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Configure Medchat settings from appsettings.json
var medchatConfig = builder.Configuration.GetSection("Medchat").Get<MedchatConfiguration>();
if (medchatConfig == null)
    throw new InvalidOperationException("Medchat configuration section is missing. Please check your appsettings.json file.");

builder.Services.AddSingleton(medchatConfig);
builder.Services.AddSingleton<MockServiceBus>();
builder.Services.AddTransient<MedchatEventHandler>();
builder.Services.AddTransient<MedchatClient>();
builder.Services.AddHostedService<BackgroundProcessorService>();

// Configure HttpClient for Medchat API calls
builder.Services.AddHttpClient("MedchatApi", client =>
{
    client.BaseAddress = new Uri(medchatConfig.BaseMedchatUrl);
    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", medchatConfig.ApiAccessToken);
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

var app = builder.Build();

app.MapControllers();

Console.WriteLine("🚀 Starting ExternalBotSample...");
app.Run();
