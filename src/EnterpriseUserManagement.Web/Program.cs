var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// The SpaProxy is configured in the .csproj file to proxy requests to the React dev server.
builder.Services.AddSpaProxy();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // In production, the React files will be served from this directory
    app.UseStaticFiles();
}

app.UseRouting();

// Map a fallback route to the SPA proxy.
// This ensures that requests that don't match other routes are sent to the React app.
app.MapSpaProxy();

app.Run();
