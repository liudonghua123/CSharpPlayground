using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using CSharpPlayground;
using CSharpPlayground.Services; // 确保引用了命名空间

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// --- 关键代码 ---
builder.Services.AddScoped<CSharpCompilerService>(); 
// ----------------

await builder.Build().RunAsync();
