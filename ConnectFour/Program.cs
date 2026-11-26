using ConnectFour.Components;
using ConnectFour.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor components use Interactive Server so button clicks are handled by C#.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Scoped means each browser circuit gets its own game state. A Singleton would
// accidentally share one board between unrelated visitors.
builder.Services.AddScoped<GameState>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
