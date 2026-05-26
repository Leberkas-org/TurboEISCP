using Akka.Actor;
using TurboEISCP.Connection;
using TurboEISCP.WebRemote;
using TurboEISCP.WebRemote.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton(_ => ActorSystem.Create("turbo-eiscp"));
builder.Services.AddTurboEISCP();
builder.Services.AddSingleton<ReceiverStateService>();
builder.Services.AddHostedService<ReceiverAutoConnectService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
