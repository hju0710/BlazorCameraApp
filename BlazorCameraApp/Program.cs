//用途： Blazor WASM 應用的用戶端進入點，用於設定服務。
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorCameraApp;
using BlazorCameraApp.Services; 

// 建立 WebAssembly 主機產生器
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 註冊內建的 HttpClient 服務，用於未來的 API 請求
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// 以「單例 (Singleton)」模式註冊我們的 CameraService，讓整個應用共享同一個攝影機清單實例
builder.Services.AddSingleton<CameraService>();

// 建置並執行應用程式
await builder.Build().RunAsync();
