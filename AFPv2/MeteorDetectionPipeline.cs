// C# 7.3 / .NET Framework 4.8
// 依存: OpenCvSharp4 (4.5.2.20210404)
// 画素座標→方位角・高度角の変換は ISkyPixelTransform (AllSkyCamera 名前空間) を通して行う。
// FisheyeCalibration（星像校正 calibration.json）または FisheyeCameraModel（簡易モデル）を渡せる。
using System;
using OpenCvSharp;
using AllSkyCamera;
using System.Collections.Generic;

namespace MeteorDetection
{
    /// <summary>
    /// 検出(MeteorFrameDetector) → 追跡(TrackManager) → UDP通知(MeteorUdpSender)
    /// → 保存(DetectionRecorder) を1本のパイプラインとして統合するクラス。
    /// 呼び出し側はフレームが来るたびに ProcessFrame を呼ぶだけでよい。
    /// </summary>
    public sealed class MeteorDetectionPipeline : IDisposable
    {
        public MeteorFrameDetector Detector { get; }
        public TrackManager Tracker { get; }
        public DetectionRecorder Recorder { get; }
        public MeteorUdpSender UdpSender { get; }

        /// <summary>設定していれば画素座標を方位角・高度角に変換して送信・記録する。</summary>
        public ISkyPixelTransform CameraModel { get; set; }

        /// <summary>true: 確定後の毎フレーム画像を保存する。falseなら開始・終了時のみ。</summary>
        public bool SaveEveryFrame { get; set; } = true;

        /// <summary>保存クロップの中心からの片側マージン [px]</summary>
        public int CropMarginPx { get; set; } = 80;

        /// <summary>UDPの方位角(南0度・西回り)の範囲。false(既定): -180〜+180、true: 0〜360。</summary>
        public bool AzSouthWrap360 { get; set; } = false;

        public MeteorDetectionPipeline(MeteorFrameDetector detector, TrackManager tracker,
            DetectionRecorder recorder, MeteorUdpSender udpSender, ISkyPixelTransform cameraModel = null)
        {
            Detector = detector ?? throw new ArgumentNullException(nameof(detector));
            Tracker = tracker ?? throw new ArgumentNullException(nameof(tracker));
            Recorder = recorder;
            UdpSender = udpSender;
            CameraModel = cameraModel;

            Tracker.TrackConfirmed += tr => Emit(tr, MeteorUdpMessageType.Start, saveFrame: true);
            Tracker.TrackUpdated += tr => Emit(tr, MeteorUdpMessageType.Update, saveFrame: SaveEveryFrame);
            Tracker.TrackEnded += tr =>
            {
                Emit(tr, MeteorUdpMessageType.End, saveFrame: true);
                Recorder?.CloseTrack(tr.Id);
            };
        }

        private Mat _lastFrame;

        /// <summary>1フレーム分の処理を行う（撮像スレッドまたは処理スレッドから呼ぶ）。</summary>
        public void ProcessFrame(Mat frameGray8u, Mat img_mask8u_s, DateTime timestamp)
        {
            _lastFrame = frameGray8u;
            var detections = Detector.Process(frameGray8u, img_mask8u_s);
            if (detections.Count > 0)
            {              
                Console.WriteLine($"[{timestamp:HH:mm:ss.fff}] {detections.Count} detections");
            }
            Tracker.Step(detections, timestamp);
            _frameIndex++;
        }
        public List<MeteorDetection.Detection> ProcessFrameR(Mat frameGray8u, Mat img_mask8u_s, DateTime timestamp)
        {
            _lastFrame = frameGray8u;
            var detections = Detector.Process(frameGray8u, img_mask8u_s);
            if (detections.Count > 0)
            {
                //Form1.fifo.set_detections(detections, frame_id);
                Console.WriteLine($"[{timestamp:HH:mm:ss.fff}]  ID:{_frameIndex} {detections.Count} detections");
            }
            Tracker.Step(detections, timestamp);
            _frameIndex++;
            return detections;
        }


        private int _frameIndex;

        private void Emit(MeteorTrack tr, MeteorUdpMessageType type, bool saveFrame)
        {
            var pos = tr.Position;
            var vel = tr.VelocityPxPerSec;

            // 地平座標 (ISkyPixelTransform の出力: 南0度・西回り)
            double az = 0, alt = 0, velAz = 0, velAlt = 0;
            bool haveHorizontal = CameraModel != null && CameraModel.PixelToHorizontalSouth(pos.X, pos.Y, out az, out alt);
            if (haveHorizontal)
            {
                // 角速度は微小時間差分で近似する
                const double dt = 0.05;
                if (CameraModel.PixelToHorizontalSouth(pos.X + vel.X * dt, pos.Y + vel.Y * dt, out double az2, out double alt2))
                {
                    velAz = NormalizeDeltaDeg(az2 - az) / dt;
                    velAlt = (alt2 - alt) / dt;
                }
            }

            // UDPには画素座標を含めないため、地平座標が得られないときは送らない
            // （0を送ると追尾カメラが方位0・高度0へ向いてしまう）。記録・保存は下で通常どおり行う。
            if (haveHorizontal)
            {
                UdpSender?.Send(new MeteorUdpMessage
                {
                    Cmd = type,
                    T = MeteorUdpSender.ToUnixSeconds(tr.LastSeen),
                    // 北0度・東回り → 南0度・西回り（角速度は向きが同じなので変換不要）
                    AzSouthDeg = (float)MeteorUdpMessage.NorthEastToSouthWest(az, AzSouthWrap360),
                    AltDeg = (float)alt,
                    VazDegPerSec = (float)velAz,
                    ValtDegPerSec = (float)velAlt,
                    ThetaDeg = 0f // 将来用
                });
            }

            if (Recorder != null)
            {
                Recorder.LogDetection(tr,_frameIndex, tr.LastSeen, pos, az, alt);

                if (saveFrame && _lastFrame != null)
                {
                    var crop = new Rect((int)pos.X - CropMarginPx, (int)pos.Y - CropMarginPx,
                        CropMarginPx * 2, CropMarginPx * 2);
                    Recorder.SaveFrame(tr.Id, tr.LastSeen, _lastFrame, crop);
                }
            }
        }

        private static double NormalizeDeltaDeg(double d)
        {
            while (d > 180) d -= 360;
            while (d < -180) d += 360;
            return d;
        }

        public void Dispose()
        {
            UdpSender?.Dispose();
            Recorder?.Dispose();
        }
    }
}
