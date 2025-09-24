using CalConnect.Api;
using CalConnect.Api.Endpoints;
using CalConnect.Api.Extensions;
using CalConnect.Api.Meetings;
using CalConnect.Api.Users.Infrastructure;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandling();

builder.Services.AddPersistence(builder.Configuration);

builder.Services.AddApiServices(builder.Configuration);

builder.Services.AddAuthenticationAndAuthorization(builder.Configuration);

builder.Services.Scan(scan =>
    scan.FromAssemblies(typeof(Program).Assembly)
        .AddClasses(
            filter => filter.Where(t => t.IsAssignableTo(typeof(IUseCase))),
            publicOnly: false)
        .AsSelf()
        .WithScopedLifetime());

builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<TokenProvider>();
builder.Services.AddScoped<EmailVerificationLinkFactory>();

// ends with Service (ITransient, IScoped, ISingleton)
builder.Services.AddScoped<MeetingPolicyService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// ICalendarSyncService -> LoggingCalendarSyncService ( -> CalendarSyncService)
// -> SyncMeetingToExternalCalendars -> LoggingCalendarSyncService.SyncMeetingToExternalCalendars
//                                   -> CalendarSyncService.SyncMeetingToExternalCalendars
builder.Services.AddScoped<ICalendarSyncService, CalendarSyncService>();
builder.Services.Decorate<ICalendarSyncService, LoggingCalendarSyncService>();

builder.Services.AddEndpoints();

builder.AddOpenTelemetry();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.ApplyMigrations();
}

app.MapEndpoints();

app.UseExceptionHandler();
//app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseAuthentication();

app.UseAuthorization();

app.Run();
