using System.Text.Json.Serialization;

namespace BlazorCameraApp.Proxy.Models
{
    public class Go2rtcStreamInfo
    {
        [JsonPropertyName("producers")]
        public List<Go2rtcProducer>? Producers { get; set; }
    }

    public class Go2rtcProducer
    {
        [JsonPropertyName("remote_addr")]
        public string? RemoteAddr { get; set; }
    }
}