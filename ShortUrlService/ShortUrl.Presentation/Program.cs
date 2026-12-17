using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.CircuitBreaker;
using Polly.Timeout;
using Serilog;
using Serilog.Core;
using ShortUrl.Application.Behaviors;
using ShortUrl.Application.DTO;
using ShortUrl.Application.Interfaces;
using ShortUrl.Application.UseCases.Analitycs;
using ShortUrl.Application.UseCases.Buffer;
using ShortUrl.Application.UseCases.ClickUpdate;
using ShortUrl.Application.UseCases.Redirect;
using ShortUrl.Application.UseCases.Shorten;
using ShortUrl.Application.UseCases.UserUpdate;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Infrastructure;
using ShortUrl.Infrastructure.BackgroundServices;
using ShortUrl.Infrastructure.Repository;
using ShortUrl.Infrastructure.Services;
using ShortUrl.Presentation;
using ShortUrl.Presentation.Endpoints;
using ShortUrl.Presentation.ExceptionHandlers;
using StackExchange.Redis;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<HostOptions>(opts => opts.ShutdownTimeout = TimeSpan.FromSeconds(60));


builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services));


builder.Services.AddStackExchangeRedisCache(options =>
{
    options.InstanceName = "ShortUrl_";

    var connectionString = builder.Configuration.GetConnectionString("Redis")!;
    var configOptions = StackExchange.Redis.ConfigurationOptions.Parse(connectionString);

    configOptions.ConnectTimeout = 150;
    configOptions.SyncTimeout = 150;
    configOptions.AsyncTimeout = 150;
    configOptions.AbortOnConnectFail = false;
    configOptions.ConnectRetry = 0;

    options.ConfigurationOptions = configOptions;
});



builder.Services.AddResiliencePipeline("redis-fallback-pipeline", pipelineBuilder =>
{
    var isDown = 0;
    pipelineBuilder.AddCircuitBreaker(new CircuitBreakerStrategyOptions
    {
        FailureRatio = 0.5,
        SamplingDuration = TimeSpan.FromSeconds(10),
        MinimumThroughput = 2,
        BreakDuration = TimeSpan.FromSeconds(60),
        ShouldHandle = new PredicateBuilder()
            .Handle<RedisConnectionException>()
            .Handle<RedisTimeoutException>()
            .Handle<TimeoutRejectedException>(),

        OnOpened = args =>
        {
            if (Interlocked.Exchange(ref isDown, 1) == 0)
                Log.Warning("Redis недоступен, цепь разомкнута");
            return ValueTask.CompletedTask;
        },
        OnClosed = args =>
        {
            if (Interlocked.Exchange(ref isDown, 0) == 1)
                Log.Information("Redis восстановлен, цепь замкнута");
            return ValueTask.CompletedTask;
        },
        OnHalfOpened = args =>
        {
            Log.Debug("Пробный запрос в half-open");
            return ValueTask.CompletedTask;
        }

    });
    pipelineBuilder.AddTimeout(TimeSpan.FromMilliseconds(150));
});



var Assembly1 = typeof(RedirectCommand).Assembly;
var Assembly2 = typeof(ShortenCommand).Assembly;
var Assembly3 = typeof(BufferQuery).Assembly;
var Assembly4 = typeof(ClickUpdateCommand).Assembly;
var Assembly5 = typeof(UserUpdateCommand).Assembly;
var Assembly6 = typeof(AnalyticsQuery).Assembly;


builder.Services.AddValidatorsFromAssembly(Assembly1);
builder.Services.AddValidatorsFromAssembly(Assembly2);
builder.Services.AddValidatorsFromAssembly(Assembly3);
builder.Services.AddValidatorsFromAssembly(Assembly4);
builder.Services.AddValidatorsFromAssembly(Assembly5);
builder.Services.AddValidatorsFromAssembly(Assembly6);

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(Assembly1);
    cfg.RegisterServicesFromAssembly(Assembly2);
    cfg.RegisterServicesFromAssembly(Assembly3);
    cfg.RegisterServicesFromAssembly(Assembly4);
    cfg.RegisterServicesFromAssembly(Assembly5);
    cfg.RegisterServicesFromAssembly(Assembly6);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Postgres"),
        b => b.MigrationsAssembly("ShortUrl.Infrastructure")
    ));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton(typeof(IBackgroundChannelTask<>), typeof(ChannelControl<>));
builder.Services.AddScoped<IChannelHandler<RedirectDTO>, ClickChannelHandler>();
builder.Services.AddHostedService<ChannelSenderWorker<RedirectDTO>>();

builder.Services.AddProblemDetails();


builder.Services.AddScoped<IClientInfoParser, ClientInfoParser>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILinkRepository, LinkRepository>();
builder.Services.AddScoped<IClickRepository, ClickRepository>();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();
builder.Services.AddHostedService<CleanupAnonymousUserService>();
builder.Services.AddHostedService<CleanupDetectorCacheService>();


var app = builder.Build();




app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.UseAuthorization();

app.UseSerilogRequestLogging(options =>
{
    options.GetLevel = (httpContext, elapsed, ex) =>
    {
        if (httpContext.Response.StatusCode == 499 || ex is OperationCanceledException)
            return Serilog.Events.LogEventLevel.Debug;

        return Serilog.Events.LogEventLevel.Information;
    };
});

app.UseStaticFiles();
app.UseRouting();
app.UseMiddleware<Middleware>();
app.MapControllers();
app.MapLinkEndpoints();
app.MapAnalyticsEndpoints();
app.MapUpdateEndpoints();
app.CreatingEndpoints();


app.Run();

public record UrlRequest(string LongUrl);