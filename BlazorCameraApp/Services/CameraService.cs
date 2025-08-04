//Services/CameraService.cs
//用途： 提供攝影機的設定清單。
using BlazorCameraApp.Models;
using System.Collections.Generic;

// ↓↓↓↓ 這行命名空間宣告至關重要！它必須和你的資料夾結構匹配 ↓↓↓↓
namespace BlazorCameraApp.Services;

public class CameraService
{
    // 在真實應用中，這份清單可能來自於資料庫或設定檔
    private readonly List<CameraInfo> _cameras = new()
    {
        new CameraInfo("cam1", "辦公室", "cam1"),
        new CameraInfo("cam2", "辦公入口", "cam2"),
        new CameraInfo("cam3", "3F走道", "cam3"),
        new CameraInfo("cam4", "倉庫 A", "cam4"),
        new CameraInfo("cam5", "倉庫 B", "cam5"),
        new CameraInfo("cam6", "小東路", "cam6"),
        new CameraInfo("cam7", "府連路", "cam7"),
        new CameraInfo("cam8", "十三佃", "cam8")

    };
    // 提供一個公開的方法來獲取攝影機清單
    public IReadOnlyList<CameraInfo> GetCameras() => _cameras;
}