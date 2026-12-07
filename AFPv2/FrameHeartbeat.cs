// FrameHeartbeat.cs  (C# 7.3 / .NET Framework 4.8)
// 観測ソフトの frame_id を1秒に1回、同一PC上の監視エージェント(agent.py / agent27.py)へUDP(127.0.0.1:8766)で通知する。
// 使い方:
//   起動時:        var hb = new FrameHeartbeat(); hb.Start();
//   1フレーム取得毎: hb.SetFrameId(frame_id);     // Interlocked代入のみ。負荷はほぼゼロ
//   終了時:        hb.Dispose();
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public sealed class FrameHeartbeat : IDisposable
{
    private readonly UdpClient _udp = new UdpClient();
    private readonly IPEndPoint _ep;
    private long _frameId = -1;
    private Timer _timer;

    public FrameHeartbeat(int port = 8766)
    {
        _ep = new IPEndPoint(IPAddress.Loopback, port);
    }

    public void Start(int intervalMs = 1000)
    {
        _timer = new Timer(_ => Send(), null, 0, intervalMs);
    }

    public void SetFrameId(long frameId)
    {
        Interlocked.Exchange(ref _frameId, frameId);
    }

    private void Send()
    {
        long id = Interlocked.Read(ref _frameId);
        if (id < 0) return;                       // 最初のフレーム取得前は送らない
        try
        {
            byte[] b = Encoding.ASCII.GetBytes(id.ToString());
            _udp.Send(b, b.Length, _ep);
        }
        catch { /* 送信失敗は観測に影響させない */ }
    }

    public void Dispose()
    {
        _timer?.Dispose();
        _udp.Close();
    }
}
