using ClassCast.Web.Components;
using ClassCast.Web.Services;
using ClassCast.Shared;
using ClassCast.Web.Hubs;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<SessionService>();


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<ClassCast.Web.Services.HandService>();
builder.Services.AddSingleton<ClassCast.Web.Services.AnnouncementService>();
builder.Services.AddSignalR();
builder.Services.AddHostedService<TeacherNotifier>();
builder.WebHost.UseUrls($"http://0.0.0.0:{StreamSettings.WebPort}");
builder.Services.AddScoped<ClassCast.Web.Services.QuizService>();

var app = builder.Build();
Console.WriteLine("TEST CODE: " + app.Services.GetRequiredService<ClassCast.Web.Services.SessionService>().CreateSession());

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapHub<ClassroomHub>(HubMessages.HubPath);

app.Run();
