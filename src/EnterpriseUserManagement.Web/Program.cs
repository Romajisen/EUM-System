var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // In development, the .csproj file is configured to proxy requests to the React dev server.
    // No explicit proxy configuration is needed here.
}
else
{
    // In production, serve the static files from the React build output.
    app.UseDefaultFiles();
    app.UseStaticFiles();
}

app.UseRouting();

// For client-side routing, all navigation requests that are not for static files
// should be handled by the index.html page.
app.MapFallbackToFile("index.html");

app.Run();
