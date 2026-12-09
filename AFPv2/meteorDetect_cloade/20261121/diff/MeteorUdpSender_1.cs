// C# 7.3 / .NET Framework 4.8
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace MeteorDetection
{
    /// <summary>UDPコマンド種別（cmd, Int32）</summary>
    public enum MeteorUdpMessageType : int
    {
        /// <summary>追尾カメラへの導入指令（流星候補確定）</summary>
        Start = 1,
        /// <summary>追尾中の位置・速度の途中経過</summary>
        Update = 2,
        /// <summary>検知終了</summary>
        End = 18
    }

    /// <summary>追尾カメラへ送る1メッセージ分のデータ。</summary>
    public sealed class MeteorUdpMessage
    {
        /// <summary>[4byte] コマンド。1:導入指令 2:途中経過 18:検知終了</summary>
        public MeteorUdpMessageType Cmd;

        /// <summary>[8byte] 時刻。UTC, 1970-01-01 からの秒数（Unix時刻）。</summary>
        public double T;

        /// <summary>[4byte] 目標方位 [deg]。南が0度、西回り（南0 → 西90）。</summary>
        public float AzSouthDeg;

        /// <summary>[4byte] 目標高度 [deg]。天頂90度、地平0度。</summary>
        public float AltDeg;

        /// <summary>[4byte] 方位角の角速度 [deg/s]（西回りが正）。</summary>
        public float VazDegPerSec;

        /// <summary>[4byte] 高度角の角速度 [deg/s]（上向きが正）。</summary>
        public float ValtDegPerSec;

        /// <summary>[4byte] 将来用 [deg]。当面は0。</summary>
        public float ThetaDeg;

        /// <summary>
        /// 北0度・東回りの方位角（FisheyeCameraModelの出力）を、南0度・西回りの方位角へ変換する。
        /// （北0/東90/南180/西270 → 南0/西90/北±180/東-90）
        /// 角速度は向きが同じ（どちらも 南→西→北 の向きが正）なので変換不要。
        /// </summary>
        /// <param name="azNorthDeg">北0度・東回りの方位角 [deg]</param>
        /// <param name="wrap360">true: 0〜360 に正規化 / false(既定): -180〜+180 に正規化</param>
        public static double NorthEastToSouthWest(double azNorthDeg, bool wrap360 = false)
        {
            double a = (azNorthDeg - 180.0) % 360.0;
            if (a < 0) a += 360.0;                    // [0, 360)
            if (!wrap360 && a >= 180.0) a -= 360.0;   // [-180, 180)
            return a;
        }
    }

    /// <summary>
    /// 流星追尾カメラへUDPで指令を送信する。固定長バイナリ（32バイト、リトルエンディアン、パディングなし）。
    /// バイト列レイアウト:
    ///   [0:4)    Int32   cmd        1:導入指令 2:途中経過 18:検知終了
    ///   [4:12)   Double  t          時刻（UTC Unix秒）
    ///   [12:16)  Single  az_south   方位 [deg] 南0度・西回り
    ///   [16:20)  Single  alt        高度 [deg] 天頂90度・地平0度
    ///   [20:24)  Single  vaz        方位角速度 [deg/s]
    ///   [24:28)  Single  valt       高度角速度 [deg/s]
    ///   [28:32)  Single  theta      将来用 [deg]、当面0
    /// 受信側のC#構造体で読む場合は [StructLayout(LayoutKind.Sequential, Pack = 1)] を指定すること
    /// （指定しないと Int32 の後にパディングが入り、Doubleの位置がずれる）。
    /// </summary>
    public sealed class MeteorUdpSender : IDisposable
    {
        public const int PacketSize = 32;

        private readonly UdpClient _client;
        private readonly IPEndPoint _endpoint;

        public MeteorUdpSender(string host, int port)
        {
            IPAddress addr;
            if (!IPAddress.TryParse(host, out addr))
                addr = Dns.GetHostAddresses(host).First(a => a.AddressFamily == AddressFamily.InterNetwork);

            _client = new UdpClient();
            _endpoint = new IPEndPoint(addr, port);
        }

        public void Send(MeteorUdpMessage m)
        {
            using (var ms = new MemoryStream(PacketSize))
            using (var w = new BinaryWriter(ms))
            {
                w.Write((int)m.Cmd);
                w.Write(m.T);
                w.Write(m.AzSouthDeg);
                w.Write(m.AltDeg);
                w.Write(m.VazDegPerSec);
                w.Write(m.ValtDegPerSec);
                w.Write(m.ThetaDeg);

                var bytes = ms.ToArray();
                _client.Send(bytes, bytes.Length, _endpoint);
            }
        }

        public static double ToUnixSeconds(DateTime t) =>
            (t.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;

        public void Dispose() => _client.Close();
    }

    /// <summary>
    /// 受信側（追尾カメラ）向けの参考パーサ。MeteorUdpSenderと対になるバイト列を復元する。
    /// </summary>
    public static class MeteorUdpParser
    {
        public static MeteorUdpMessage Parse(byte[] data)
        {
            if (data == null || data.Length < MeteorUdpSender.PacketSize)
                throw new ArgumentException("パケット長が不正です。");

            using (var ms = new MemoryStream(data))
            using (var r = new BinaryReader(ms))
            {
                return new MeteorUdpMessage
                {
                    Cmd = (MeteorUdpMessageType)r.ReadInt32(),
                    T = r.ReadDouble(),
                    AzSouthDeg = r.ReadSingle(),
                    AltDeg = r.ReadSingle(),
                    VazDegPerSec = r.ReadSingle(),
                    ValtDegPerSec = r.ReadSingle(),
                    ThetaDeg = r.ReadSingle()
                };
            }
        }
    }
}
