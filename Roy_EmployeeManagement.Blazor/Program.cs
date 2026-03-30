using Roy_EmployeeManagement.Blazor.Components;

var builder = WebApplication.CreateBuilder(args);

//  Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//  HttpClient apuntando a tu API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5082/")
});

//  Servicios
builder.Services.AddScoped<ApiService>();

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();