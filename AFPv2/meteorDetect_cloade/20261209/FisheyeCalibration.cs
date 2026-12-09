// C# 7.3 / .NET Framework 4.8
// 外部ライブラリ不要（JSONは内蔵の簡易パーサで読む。System.Runtime.Serialization 等の参照追加も不要）。
//
// 星像校正アプリ (star_calibrate.py) が出力する calibration.json を読み込み、
// 画素座標 (x, y) ⇔ 地平座標 (方位, 高度) を変換する。
// 変換式は README_calibration.md の「校正式」をそのまま実装している。
//
// 使い方:
//   var cal = FisheyeCalibration.Load(@"D:\skycal\calibration.json");   // 既定は最新の設置期間
//   double az, alt;
//   if (cal.PixelToHorizontal(1500.0, 1200.0, out az, out alt)) { ... }   // az: 北0度・東回り
//   double x, y;
//   if (cal.HorizontalToPixel(120.0, 45.0, out x, out y)) { ... }
//   cal.PixelToHorizontalSouth(1500.0, 1200.0, out az, out alt);          // az: 南0度・西回り
//
// 座標の規約（calibration.json の conventions と同じ）
//   画素 : 画素中心が整数。左上画素の中心が (0,0)。x=右、y=下。
//   方位 : 北0度・東回り (az_north)。南0度・西回りは *South メソッド (az_south = (az_north-180) mod 360)。
//   高度 : 大気差を含む「見かけの高度」。水平0度・天頂90度。
//   変換に時刻は不要（設置期間の選択には時刻を使える: UseEpochAt）。

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace AllSkyCamera
{
    /// <summary>calibration.json の 1つの設置期間（カメラの取り付け姿勢）の情報。</summary>
    public sealed class FisheyeCalibrationEpoch
    {
        /// <summary>epochs 配列での番号（0始まり）。</summary>
        public int Index { get; }
        /// <summary>この設置期間の最初の校正動画の時刻（JST）。なければ null。</summary>
        public DateTimeOffset? FirstTime { get; }
        /// <summary>この設置期間の最後の校正動画の時刻（JST）。なければ null。</summary>
        public DateTimeOffset? LastTime { get; }
        /// <summary>校正に使った動画の本数。</summary>
        public int VideoCount { get; }
        /// <summary>校正に使った星の数。</summary>
        public int StarCount { get; }
        /// <summary>星の残差 RMS [px]。</summary>
        public double RmsPx { get; }
        /// <summary>光軸の方位 [deg]（北0度・東回り）。</summary>
        public double OpticalAxisAzNorthDeg { get; }
        /// <summary>光軸の高度 [deg]。</summary>
        public double OpticalAxisAltDeg { get; }
        /// <summary>光軸の天頂からの傾き [deg]。</summary>
        public double TiltFromZenithDeg { get; }
        /// <summary>画像上での北の向き [deg]。</summary>
        public double NorthDirectionInImageDeg { get; }

        /// <summary>ENU(東,北,天頂) → カメラ座標(x=右,y=下,z=光軸) の回転行列（行優先 3x3）。</summary>
        internal readonly double[] R;

        internal FisheyeCalibrationEpoch(int index, double[] r, DateTimeOffset? first, DateTimeOffset? last,
            int videos, int stars, double rmsPx, double axisAz, double axisAlt, double tilt, double northDir)
        {
            Index = index; R = r; FirstTime = first; LastTime = last;
            VideoCount = videos; StarCount = stars; RmsPx = rmsPx;
            OpticalAxisAzNorthDeg = axisAz; OpticalAxisAltDeg = axisAlt;
            TiltFromZenithDeg = tilt; NorthDirectionInImageDeg = northDir;
        }
    }

    /// <summary>
    /// 星像校正 (calibration.json) による 画素座標 ⇔ 方位・高度 の変換。
    /// 射影: r = f·(θ + k1θ³ + k2θ⁵ + k3θ⁷)（fθを基本にした歪み補正）、
    /// その後にドーム由来の残差を多項式 (PolyDelta) で補正する。姿勢は設置期間ごとの回転行列 R。
    /// </summary>
    public sealed class FisheyeCalibration
    {
        private const double Deg2Rad = Math.PI / 180.0;
        private const double Rad2Deg = 180.0 / Math.PI;
        private const int PolyInverseIterations = 8; // README の指定（画素→空でのPolyDelta逆変換の反復回数）
        private const int NewtonMaxIterations = 12;

        // ---- 射影パラメータ ----
        private double _f, _cx, _cy, _k1, _k2, _k3;
        // ---- ドーム補正 (poly_correction) ----
        private int _deg;
        private double _rn, _rhoMax, _cx0, _cy0, _aff1, _aff2;
        private double[] _cu, _cv;

        private List<FisheyeCalibrationEpoch> _epochs;
        private int _epochIndex;

        private FisheyeCalibration() { }

        // ---- 公開プロパティ ----

        /// <summary>JSONのformat（例 "fisheye_calibration/1"）。</summary>
        public string Format { get; private set; }
        /// <summary>画像の幅 [px]（JSONにimageがなければ0）。</summary>
        public int Width { get; private set; }
        /// <summary>画像の高さ [px]。</summary>
        public int Height { get; private set; }
        /// <summary>焦点距離 [px/rad]。</summary>
        public double FocalLengthPx { get { return _f; } }
        /// <summary>光学中心 x [px]。</summary>
        public double CenterX { get { return _cx; } }
        /// <summary>光学中心 y [px]。</summary>
        public double CenterY { get { return _cy; } }
        /// <summary>fθからの歪み係数 k1, k2, k3。</summary>
        public double K1 { get { return _k1; } }
        public double K2 { get { return _k2; } }
        public double K3 { get { return _k3; } }
        /// <summary>JSONのparity。1=鏡像なし。この値自体は変換式では使わない（READMEの式に現れないため）。</summary>
        public int Parity { get; private set; }

        /// <summary>観測地の緯度 [deg]（JSONにobserverがなければNaN）。</summary>
        public double ObserverLatDeg { get; private set; }
        /// <summary>観測地の経度 [deg]（東経が正）。</summary>
        public double ObserverLonDegEast { get; private set; }
        /// <summary>観測地の標高 [m]。</summary>
        public double ObserverHeightM { get; private set; }

        /// <summary>校正全体の星残差 RMS [px]（JSONのquality.rms_px。なければNaN）。</summary>
        public double QualityRmsPx { get; private set; }
        /// <summary>校正全体の星残差 95%点 [px]（quality.p95_px。なければNaN）。</summary>
        public double QualityP95Px { get; private set; }

        /// <summary>ドーム補正が有効な半径 [px]（(CenterX0, CenterY0) からの距離）。
        /// これより外側は縁の値で一定とする外挿になるため、精度が落ちる。</summary>
        public double PolyCorrectionRadiusPx { get { return _rhoMax * _rn; } }

        /// <summary>設置期間の一覧。</summary>
        public IReadOnlyList<FisheyeCalibrationEpoch> Epochs { get { return _epochs; } }

        /// <summary>変換に使う設置期間の番号。既定は最新（最後）。</summary>
        public int EpochIndex
        {
            get { return _epochIndex; }
            set
            {
                if (value < 0 || value >= _epochs.Count)
                    throw new ArgumentOutOfRangeException(nameof(value), "設置期間の番号が範囲外です。");
                _epochIndex = value;
            }
        }

        /// <summary>
        /// 変換を有効とする、光軸からの最大角 [deg]。既定100°。
        /// 校正に使った灯火（水平線の下約6.5°、光軸から約98°）まで含む。射影の多項式 g(θ) は
        /// 105°付近までしか単調でないため、105°を超える値は指定しないこと。
        /// これを超える方向・画素（像円の外側）は変換せず false を返す。
        /// </summary>
        public double MaxThetaDeg { get; set; } = 100.0;

        // ---- 読み込み ----

        /// <summary>calibration.json を読み込む。</summary>
        public static FisheyeCalibration Load(string path)
        {
            if (string.IsNullOrEmpty(path)) throw new ArgumentNullException(nameof(path));
            return FromJson(File.ReadAllText(path, Encoding.UTF8));
        }

        /// <summary>calibration.json の内容（文字列）から読み込む。</summary>
        public static FisheyeCalibration FromJson(string json)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));

            var root = AsObject(new JsonReader(json).ReadDocument(), "(ルート)");

            var cal = new FisheyeCalibration();

            string fmt = Req(root, "format", "(ルート)") as string;
            if (fmt == null || !fmt.StartsWith("fisheye_calibration/", StringComparison.Ordinal))
                throw new InvalidDataException("calibration.json: format が fisheye_calibration/* ではありません。");
            if (fmt != "fisheye_calibration/1")
                throw new NotSupportedException("未対応のフォーマットです: " + fmt + "（fisheye_calibration/1 のみ対応）");
            cal.Format = fmt;

            // image（任意）
            object imgObj;
            if (root.TryGetValue("image", out imgObj) && imgObj is Dictionary<string, object>)
            {
                var img = (Dictionary<string, object>)imgObj;
                cal.Width = (int)Math.Round(NumOr(img, "width", 0));
                cal.Height = (int)Math.Round(NumOr(img, "height", 0));
            }

            // observer（任意）
            cal.ObserverLatDeg = cal.ObserverLonDegEast = cal.ObserverHeightM = double.NaN;
            object obsObj;
            if (root.TryGetValue("observer", out obsObj) && obsObj is Dictionary<string, object>)
            {
                var obs = (Dictionary<string, object>)obsObj;
                cal.ObserverLatDeg = NumOr(obs, "lat_deg", double.NaN);
                cal.ObserverLonDegEast = NumOr(obs, "lon_deg_east", double.NaN);
                cal.ObserverHeightM = NumOr(obs, "height_m", double.NaN);
            }

            // projection
            var proj = AsObject(Req(root, "projection", "(ルート)"), "projection");
            cal._f = Num(proj, "f_px", "projection");
            cal._cx = Num(proj, "cx", "projection");
            cal._cy = Num(proj, "cy", "projection");
            double[] k = NumArray(Req(proj, "k", "projection"), "projection.k");
            if (k.Length != 3) throw new InvalidDataException("calibration.json: projection.k は3要素(k1,k2,k3)が必要です。");
            cal._k1 = k[0]; cal._k2 = k[1]; cal._k3 = k[2];
            cal.Parity = (int)Math.Round(NumOr(proj, "parity", 1));
            if (!(cal._f > 0)) throw new InvalidDataException("calibration.json: f_px が正の数ではありません。");

            // poly_correction
            var poly = AsObject(Req(root, "poly_correction", "(ルート)"), "poly_correction");
            cal._deg = (int)Math.Round(Num(poly, "deg", "poly_correction"));
            cal._rn = Num(poly, "rn", "poly_correction");
            cal._rhoMax = Num(poly, "rho_max", "poly_correction");
            cal._cx0 = Num(poly, "cx0", "poly_correction");
            cal._cy0 = Num(poly, "cy0", "poly_correction");
            double[] aff = NumArray(Req(poly, "aff", "poly_correction"), "poly_correction.aff");
            if (aff.Length != 2) throw new InvalidDataException("calibration.json: poly_correction.aff は2要素が必要です。");
            cal._aff1 = aff[0]; cal._aff2 = aff[1];
            cal._cu = NumArray(Req(poly, "cu", "poly_correction"), "poly_correction.cu");
            cal._cv = NumArray(Req(poly, "cv", "poly_correction"), "poly_correction.cv");
            int terms = 0;
            for (int s = 2; s <= cal._deg; s++) terms += s + 1; // s=2..deg, p=0..s
            if (cal._cu.Length != terms || cal._cv.Length != terms)
                throw new InvalidDataException("calibration.json: cu/cv の項数が deg=" + cal._deg
                    + " の期待値 " + terms + " と一致しません。");
            if (!(cal._rn > 0)) throw new InvalidDataException("calibration.json: rn が正の数ではありません。");

            // epochs
            var epochList = AsArray(Req(root, "epochs", "(ルート)"), "epochs");
            if (epochList.Count == 0) throw new InvalidDataException("calibration.json: epochs が空です。");
            cal._epochs = new List<FisheyeCalibrationEpoch>();
            for (int i = 0; i < epochList.Count; i++)
            {
                string ctx = "epochs[" + i + "]";
                var e = AsObject(epochList[i], ctx);
                var rows = AsArray(Req(e, "R", ctx), ctx + ".R");
                if (rows.Count != 3) throw new InvalidDataException("calibration.json: " + ctx + ".R は3x3行列が必要です。");
                var r = new double[9];
                for (int row = 0; row < 3; row++)
                {
                    double[] vals = NumArray(rows[row], ctx + ".R[" + row + "]");
                    if (vals.Length != 3) throw new InvalidDataException("calibration.json: " + ctx + ".R は3x3行列が必要です。");
                    r[row * 3] = vals[0]; r[row * 3 + 1] = vals[1]; r[row * 3 + 2] = vals[2];
                }

                cal._epochs.Add(new FisheyeCalibrationEpoch(i, r,
                    TimeOrNull(e, "t_first_jst"), TimeOrNull(e, "t_last_jst"),
                    (int)Math.Round(NumOr(e, "n_videos", 0)), (int)Math.Round(NumOr(e, "n_stars", 0)),
                    NumOr(e, "rms_px", double.NaN),
                    NumOr(e, "optical_axis_az_north_deg", double.NaN), NumOr(e, "optical_axis_alt_deg", double.NaN),
                    NumOr(e, "tilt_from_zenith_deg", double.NaN), NumOr(e, "north_direction_in_image_deg", double.NaN)));
            }
            cal._epochIndex = cal._epochs.Count - 1; // 既定は最新

            // quality（任意）
            cal.QualityRmsPx = cal.QualityP95Px = double.NaN;
            object qObj;
            if (root.TryGetValue("quality", out qObj) && qObj is Dictionary<string, object>)
            {
                var q = (Dictionary<string, object>)qObj;
                cal.QualityRmsPx = NumOr(q, "rms_px", double.NaN);
                cal.QualityP95Px = NumOr(q, "p95_px", double.NaN);
            }

            return cal;
        }

        // ---- 設置期間の選択 ----

        /// <summary>
        /// 時刻 t に対応する設置期間の番号を返す（t 以前で最も遅く始まった設置期間。
        /// 最後の動画より後も、次の設置期間が始まるまで同じ姿勢と仮定する）。
        /// t が全期間より前なら最も早い設置期間。時刻情報がなければ最新。
        /// </summary>
        public int FindEpochIndexAt(DateTimeOffset t)
        {
            int best = -1, earliest = -1;
            DateTimeOffset bestT = DateTimeOffset.MinValue, earliestT = DateTimeOffset.MaxValue;
            for (int i = 0; i < _epochs.Count; i++)
            {
                DateTimeOffset? ft = _epochs[i].FirstTime;
                if (!ft.HasValue) continue;
                if (ft.Value <= t && (best < 0 || ft.Value > bestT)) { best = i; bestT = ft.Value; }
                if (ft.Value < earliestT) { earliest = i; earliestT = ft.Value; }
            }
            if (best >= 0) return best;
            if (earliest >= 0) return earliest;
            return _epochs.Count - 1;
        }

        /// <summary>時刻 t に対応する設置期間を選び、EpochIndex に設定して、その番号を返す。</summary>
        public int UseEpochAt(DateTimeOffset t)
        {
            int idx = FindEpochIndexAt(t);
            _epochIndex = idx;
            return idx;
        }

        // ---- 方位の変換 ----

        /// <summary>北0度・東回りの方位 → 南0度・西回りの方位 (0〜360)。</summary>
        public static double AzNorthToSouth(double azNorthDeg)
        {
            double a = (azNorthDeg - 180.0) % 360.0;
            if (a < 0) a += 360.0;
            return a;
        }

        /// <summary>南0度・西回りの方位 → 北0度・東回りの方位 (0〜360)。</summary>
        public static double AzSouthToNorth(double azSouthDeg)
        {
            double a = (azSouthDeg + 180.0) % 360.0;
            if (a < 0) a += 360.0;
            return a;
        }

        // ---- 1. 地平座標 → 画素座標 ----

        /// <summary>地平座標 (方位[北0度・東回り], 高度) [deg] → 画素座標。現在の設置期間(EpochIndex)を使う。</summary>
        /// <returns>光軸から MaxThetaDeg を超える方向なら false</returns>
        public bool HorizontalToPixel(double azNorthDeg, double altDeg, out double x, out double y)
        {
            return SkyToPixelCore(_epochs[_epochIndex].R, azNorthDeg, altDeg, out x, out y);
        }

        /// <summary>設置期間を番号で指定して 地平座標 → 画素座標。</summary>
        public bool HorizontalToPixel(double azNorthDeg, double altDeg, int epochIndex, out double x, out double y)
        {
            return SkyToPixelCore(EpochR(epochIndex), azNorthDeg, altDeg, out x, out y);
        }

        /// <summary>地平座標 (方位[南0度・西回り], 高度) [deg] → 画素座標。</summary>
        public bool HorizontalToPixelSouth(double azSouthDeg, double altDeg, out double x, out double y)
        {
            return SkyToPixelCore(_epochs[_epochIndex].R, AzSouthToNorth(azSouthDeg), altDeg, out x, out y);
        }

        // ---- 2. 画素座標 → 地平座標 ----

        /// <summary>画素座標 → 地平座標 (方位[北0度・東回り 0〜360], 高度) [deg]。現在の設置期間(EpochIndex)を使う。</summary>
        /// <returns>像円の外側など、有効範囲外の画素なら false</returns>
        public bool PixelToHorizontal(double x, double y, out double azNorthDeg, out double altDeg)
        {
            return PixelToSkyCore(_epochs[_epochIndex].R, x, y, out azNorthDeg, out altDeg);
        }

        /// <summary>設置期間を番号で指定して 画素座標 → 地平座標。</summary>
        public bool PixelToHorizontal(double x, double y, int epochIndex, out double azNorthDeg, out double altDeg)
        {
            return PixelToSkyCore(EpochR(epochIndex), x, y, out azNorthDeg, out altDeg);
        }

        /// <summary>画素座標 → 地平座標 (方位[南0度・西回り 0〜360], 高度) [deg]。</summary>
        public bool PixelToHorizontalSouth(double x, double y, out double azSouthDeg, out double altDeg)
        {
            double azN;
            if (!PixelToSkyCore(_epochs[_epochIndex].R, x, y, out azN, out altDeg))
            {
                azSouthDeg = double.NaN;
                return false;
            }
            azSouthDeg = AzNorthToSouth(azN);
            return true;
        }

        /// <summary>画素座標が画像内（画素の端まで含む）にあるか。Width/Height がJSONにない場合は常に true。</summary>
        public bool IsInsideImage(double x, double y)
        {
            if (Width <= 0 || Height <= 0) return true;
            return x >= -0.5 && x < Width - 0.5 && y >= -0.5 && y < Height - 0.5;
        }

        // ---- 内部: 空 → 画素 ----

        private bool SkyToPixelCore(double[] R, double azDeg, double altDeg, out double x, out double y)
        {
            x = double.NaN; y = double.NaN;
            if (!IsFinite(azDeg) || !IsFinite(altDeg)) return false;

            // d = (cos alt·sin az, cos alt·cos az, sin alt) = (東, 北, 天頂)、 c = R·d
            double az = azDeg * Deg2Rad, alt = altDeg * Deg2Rad;
            double ca = Math.Cos(alt);
            double dE = ca * Math.Sin(az), dN = ca * Math.Cos(az), dU = Math.Sin(alt);
            double cx = R[0] * dE + R[1] * dN + R[2] * dU;
            double cy = R[3] * dE + R[4] * dN + R[5] * dU;
            double cz = R[6] * dE + R[7] * dN + R[8] * dU;

            double rho = Math.Sqrt(cx * cx + cy * cy);
            double theta = Math.Atan2(rho, cz);
            if (theta > MaxThetaDeg * Deg2Rad) return false;

            double r = _f * ThetaToG(theta);
            double u, v;
            if (rho <= 0.0) { u = _cx; v = _cy; }
            else { u = _cx + r * cx / rho; v = _cy + r * cy / rho; }

            double du, dv;
            PolyDelta(u, v, out du, out dv);
            x = u + du;
            y = v + dv;
            return true;
        }

        // ---- 内部: 画素 → 空 ----

        private bool PixelToSkyCore(double[] R, double px, double py, out double azDeg, out double altDeg)
        {
            azDeg = double.NaN; altDeg = double.NaN;
            if (!IsFinite(px) || !IsFinite(py)) return false;

            // 1. ドーム補正の逆変換: (uu,vv) = (u,v) − PolyDelta(uu,vv) を反復
            double uu = px, vv = py, du, dv;
            for (int i = 0; i < PolyInverseIterations; i++)
            {
                PolyDelta(uu, vv, out du, out dv);
                uu = px - du;
                vv = py - dv;
            }

            // 2. r = f·g(θ) を θ について解く（ニュートン法）
            double dx = uu - _cx, dy = vv - _cy;
            double r = Math.Sqrt(dx * dx + dy * dy);
            double thetaMax = MaxThetaDeg * Deg2Rad;
            double theta;
            if (r <= 0.0)
            {
                theta = 0.0;
            }
            else
            {
                if (r > _f * ThetaToG(thetaMax)) return false; // 像円の外側（逆変換の解が非物理的になる）
                theta = r / _f;
                for (int i = 0; i < NewtonMaxIterations; i++)
                {
                    double dg = _f * DThetaToG(theta);
                    if (dg <= 1e-9) return false;
                    double step = (_f * ThetaToG(theta) - r) / dg;
                    theta -= step;
                    if (Math.Abs(step) < 1e-14) break;
                }
                if (Math.Abs(_f * ThetaToG(theta) - r) > 1e-6 || theta < 0.0 || theta > thetaMax + 1e-9)
                    return false; // 収束しない/範囲外
            }

            // 3. c = (sinθ·cosφ, sinθ·sinφ, cosθ)、 d = Rᵀ·c = (東, 北, 天頂)
            double phi = Math.Atan2(dy, dx);
            double sinT = Math.Sin(theta);
            double cx = sinT * Math.Cos(phi), cy = sinT * Math.Sin(phi), cz = Math.Cos(theta);
            double E = R[0] * cx + R[3] * cy + R[6] * cz;
            double N = R[1] * cx + R[4] * cy + R[7] * cz;
            double U = R[2] * cx + R[5] * cy + R[8] * cz;

            altDeg = Math.Asin(Clamp(U, -1.0, 1.0)) * Rad2Deg;
            double az = Math.Atan2(E, N) * Rad2Deg;
            if (az < 0.0) az += 360.0;
            if (az >= 360.0) az -= 360.0;
            azDeg = az;
            return true;
        }

        // ---- 内部: 射影の多項式 g(θ) = θ + k1θ³ + k2θ⁵ + k3θ⁷ とその導関数 ----

        private double ThetaToG(double t)
        {
            double t2 = t * t;
            return t * (1.0 + t2 * (_k1 + t2 * (_k2 + t2 * _k3)));
        }

        private double DThetaToG(double t)
        {
            double t2 = t * t;
            return 1.0 + t2 * (3.0 * _k1 + t2 * (5.0 * _k2 + t2 * 7.0 * _k3));
        }

        // ---- 内部: ドーム補正 PolyDelta(u,v) ----

        private void PolyDelta(double u, double v, out double du, out double dv)
        {
            double a = (u - _cx0) / _rn;
            double b = (v - _cy0) / _rn;
            double rho = Math.Sqrt(a * a + b * b);
            if (rho > _rhoMax)
            {
                double s = _rhoMax / rho; // 範囲外は rho_max の円周上の値で一定
                a *= s; b *= s;
            }

            double sumU = 0.0, sumV = 0.0;
            int idx = 0;
            for (int s = 2; s <= _deg; s++)
            {
                for (int p = 0; p <= s; p++)
                {
                    double basis = IPow(a, s - p) * IPow(b, p); // a^(s-p)·b^p
                    sumU += _cu[idx] * basis;
                    sumV += _cv[idx] * basis;
                    idx++;
                }
            }

            // 画像の伸びとせん断 aff=(s1,s2)
            du = sumU + _rn * (_aff1 * a + _aff2 * b);
            dv = sumV + _rn * (-_aff1 * b + _aff2 * a);
        }

        private static double IPow(double x, int n)
        {
            double r = 1.0;
            for (int i = 0; i < n; i++) r *= x;
            return r;
        }

        private static double Clamp(double v, double lo, double hi)
        {
            return v < lo ? lo : (v > hi ? hi : v);
        }

        private static bool IsFinite(double v)
        {
            return !double.IsNaN(v) && !double.IsInfinity(v);
        }

        private double[] EpochR(int epochIndex)
        {
            if (epochIndex < 0 || epochIndex >= _epochs.Count)
                throw new ArgumentOutOfRangeException(nameof(epochIndex), "設置期間の番号が範囲外です。");
            return _epochs[epochIndex].R;
        }

        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture,
                "FisheyeCalibration f={0:F2}px center=({1:F2},{2:F2}) epochs={3} (使用: {4}) rms={5:F2}px",
                _f, _cx, _cy, _epochs.Count, _epochIndex, QualityRmsPx);
        }

        // ================================================================
        //  JSON 読み取りの補助
        // ================================================================

        private static Dictionary<string, object> AsObject(object o, string what)
        {
            var d = o as Dictionary<string, object>;
            if (d == null) throw new InvalidDataException("calibration.json: '" + what + "' がオブジェクトではありません。");
            return d;
        }

        private static List<object> AsArray(object o, string what)
        {
            var a = o as List<object>;
            if (a == null) throw new InvalidDataException("calibration.json: '" + what + "' が配列ではありません。");
            return a;
        }

        private static object Req(Dictionary<string, object> d, string key, string ctx)
        {
            object o;
            if (!d.TryGetValue(key, out o) || o == null)
                throw new InvalidDataException("calibration.json: " + ctx + " に '" + key + "' がありません。");
            return o;
        }

        private static double Num(Dictionary<string, object> d, string key, string ctx)
        {
            object o = Req(d, key, ctx);
            if (!(o is double)) throw new InvalidDataException("calibration.json: " + ctx + "." + key + " が数値ではありません。");
            return (double)o;
        }

        private static double NumOr(Dictionary<string, object> d, string key, double fallback)
        {
            object o;
            if (d.TryGetValue(key, out o) && o is double) return (double)o;
            return fallback;
        }

        private static double[] NumArray(object o, string what)
        {
            var list = AsArray(o, what);
            var r = new double[list.Count];
            for (int i = 0; i < r.Length; i++)
            {
                if (!(list[i] is double))
                    throw new InvalidDataException("calibration.json: " + what + "[" + i + "] が数値ではありません。");
                r[i] = (double)list[i];
            }
            return r;
        }

        private static DateTimeOffset? TimeOrNull(Dictionary<string, object> d, string key)
        {
            object o;
            string s = (d.TryGetValue(key, out o) ? o as string : null);
            DateTimeOffset dto;
            if (s != null && DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out dto))
                return dto;
            return null;
        }

        /// <summary>
        /// 最小限のJSONパーサ。オブジェクト→Dictionary、配列→List、数値→double、文字列→string、
        /// true/false→bool、null→null。Python の json.dump が出力しうる NaN / Infinity / -Infinity も読める。
        /// </summary>
        private sealed class JsonReader
        {
            private readonly string _s;
            private int _i;

            public JsonReader(string s) { _s = s; _i = 0; }

            public object ReadDocument()
            {
                if (_s.Length > 0 && _s[0] == '\uFEFF') _i = 1; // BOM
                object v = ReadValue();
                SkipWs();
                if (_i != _s.Length) throw Error("末尾に余分な文字があります");
                return v;
            }

            private object ReadValue()
            {
                SkipWs();
                if (_i >= _s.Length) throw Error("予期しない終端です");
                char c = _s[_i];
                switch (c)
                {
                    case '{': return ReadObject();
                    case '[': return ReadArray();
                    case '"': return ReadString();
                    case 't': ExpectWord("true"); return true;
                    case 'f': ExpectWord("false"); return false;
                    case 'n': ExpectWord("null"); return null;
                    case 'N': ExpectWord("NaN"); return double.NaN;
                    case 'I': ExpectWord("Infinity"); return double.PositiveInfinity;
                    default: return ReadNumber();
                }
            }

            private Dictionary<string, object> ReadObject()
            {
                var d = new Dictionary<string, object>();
                _i++; // '{'
                SkipWs();
                if (Peek() == '}') { _i++; return d; }
                while (true)
                {
                    SkipWs();
                    if (Peek() != '"') throw Error("オブジェクトのキーは文字列である必要があります");
                    string key = ReadString();
                    SkipWs();
                    if (Peek() != ':') throw Error("':' がありません");
                    _i++;
                    d[key] = ReadValue();
                    SkipWs();
                    char c = Peek();
                    if (c == ',') { _i++; continue; }
                    if (c == '}') { _i++; return d; }
                    throw Error("',' または '}' が必要です");
                }
            }

            private List<object> ReadArray()
            {
                var list = new List<object>();
                _i++; // '['
                SkipWs();
                if (Peek() == ']') { _i++; return list; }
                while (true)
                {
                    list.Add(ReadValue());
                    SkipWs();
                    char c = Peek();
                    if (c == ',') { _i++; continue; }
                    if (c == ']') { _i++; return list; }
                    throw Error("',' または ']' が必要です");
                }
            }

            private string ReadString()
            {
                _i++; // 開始の '"'
                var sb = new StringBuilder();
                while (true)
                {
                    if (_i >= _s.Length) throw Error("文字列が閉じていません");
                    char c = _s[_i++];
                    if (c == '"') return sb.ToString();
                    if (c != '\\') { sb.Append(c); continue; }

                    if (_i >= _s.Length) throw Error("文字列が閉じていません");
                    char e = _s[_i++];
                    switch (e)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (_i + 4 > _s.Length) throw Error("\\u エスケープが不完全です");
                            int code;
                            if (!int.TryParse(_s.Substring(_i, 4), NumberStyles.AllowHexSpecifier,
                                CultureInfo.InvariantCulture, out code))
                                throw Error("\\u エスケープが不正です");
                            sb.Append((char)code);
                            _i += 4;
                            break;
                        default: throw Error("不明なエスケープです");
                    }
                }
            }

            private object ReadNumber()
            {
                int start = _i;
                if (_i < _s.Length && _s[_i] == '-' && string.CompareOrdinal(_s, _i, "-Infinity", 0, 9) == 0)
                {
                    _i += 9;
                    return double.NegativeInfinity;
                }
                while (_i < _s.Length)
                {
                    char c = _s[_i];
                    if ((c >= '0' && c <= '9') || c == '-' || c == '+' || c == '.' || c == 'e' || c == 'E') _i++;
                    else break;
                }
                if (_i == start) throw Error("予期しない文字です '" + _s[_i] + "'");
                double v;
                if (!double.TryParse(_s.Substring(start, _i - start), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out v))
                    throw Error("数値として読めません");
                return v;
            }

            private void ExpectWord(string w)
            {
                if (string.CompareOrdinal(_s, _i, w, 0, w.Length) != 0) throw Error("予期しない文字列です");
                _i += w.Length;
            }

            private char Peek() { return _i < _s.Length ? _s[_i] : '\0'; }

            private void SkipWs()
            {
                while (_i < _s.Length)
                {
                    char c = _s[_i];
                    if (c == ' ' || c == '\t' || c == '\r' || c == '\n') _i++;
                    else break;
                }
            }

            private Exception Error(string msg)
            {
                return new InvalidDataException("calibration.json の解析エラー (位置 " + _i + "): " + msg);
            }
        }
    }
}
