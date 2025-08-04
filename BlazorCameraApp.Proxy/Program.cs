//BlazorCameraApp.Proxy/Program.cs
//用途： 應用程式的進入點，設定並啟動所有服務和中介軟體。

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Text.Json;
using BlazorCameraApp.Proxy.Models;

// 建立 ASP.NET Core Web 應用程式產生器
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

// 將反向代理服務加入到依賴注入容器中，並從 appsettings.json 載入設定
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// 建置應用程式
var app = builder.Build();

// --- 中介軟體管線 (Middleware Pipeline) ---
// 中介軟體的順序至關重要

// 啟用 Blazor WebAssembly 的框架檔案服務 (例如 _framework/blazor.boot.json)
app.UseBlazorFrameworkFiles();

// 啟用靜態檔案服務 (提供 index.html, css, js 等位於 wwwroot 的檔案)
app.UseStaticFiles();

// 啟用路由功能
app.UseRouting();

// --- ↓↓↓↓ 這是最終的、採用動態探索的健康檢查 API ↓↓↓↓ ---
app.MapGet("/health", async (IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient();
    client.Timeout = TimeSpan.FromSeconds(5);
    var statusReport = new ConcurrentDictionary<string, bool>();

    try
    {
        // --- 探索階段 ---
        var listResponse = await client.GetAsync("http://localhost:1984/api/streams");
        listResponse.EnsureSuccessStatusCode();
        var json = await listResponse.Content.ReadAsStringAsync();
        var streams = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
        if (streams == null || streams.Keys.Count == 0)
        {
            return Results.Ok(statusReport);
        }
        var cameraNames = streams.Keys;

        // --- 檢查階段 ---
        var tasks = new List<Task>();

        foreach (var name in cameraNames)
        {
            tasks.Add(Task.Run(async () =>
            {
                try
                {
                    // ↓↓↓↓↓↓ 核心修正在此處：在 URL 最後加上 &video ↓↓↓↓↓↓
                    var response = await client.GetAsync($"http://localhost:1984/api/streams?src={name}&video=all&audio=all&microphone");

                    statusReport[name] = response.IsSuccessStatusCode;
                }
                catch
                {
                    statusReport[name] = false;
                }
            }));
        }

        await Task.WhenAll(tasks);

        return Results.Ok(statusReport);
    }
    catch (Exception)
    {
        return Results.StatusCode((int)HttpStatusCode.ServiceUnavailable);
    }
});
// --- ↑↑↑↑ 健康檢查 API 結束 ↑↑↑↑ ---

// 啟用反向代理，YARP 會根據設定檔中的路由規則開始工作
app.MapReverseProxy();

// 設定 SPA 的後備路由。
// 如果一個請求沒有被靜態檔案或任何 API 端點匹配到，
// 就回傳 index.html，讓 Blazor 的客戶端路由接管。
app.MapFallbackToFile("index.html");

//#region go2rtc Process Management
//Process? go2rtcProcess = null;
//var exePath = Path.Combine(AppContext.BaseDirectory, "go2rtc.exe");
//if (File.Exists(exePath))
//{
//    var startInfo = new ProcessStartInfo
//    {
//        FileName = exePath,
//        WorkingDirectory = AppContext.BaseDirectory,
//        CreateNoWindow = true,
//        UseShellExecute = false,
//        RedirectStandardInput = true
//    };
//    go2rtcProcess = Process.Start(startInfo);
//    if (go2rtcProcess != null)
//    {
//        app.Logger.LogInformation("go2rtc process started with PID: {pid}", go2rtcProcess.Id);
//    }
//}
//#endregion

app.Run();