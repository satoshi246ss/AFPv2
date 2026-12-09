// C# 7.3 / .NET Framework 4.8
namespace AllSkyCamera
{
    /// <summary>
    /// 全天魚眼カメラの 画素座標 ⇔ 地平座標 変換の共通インターフェース。
    /// FisheyeCameraModel（簡易モデル）と FisheyeCalibration（星像校正 calibration.json）が実装する。
    /// 検出パイプラインはこのインターフェースだけに依存するので、どちらの変換も差し替えて使える。
    ///
    /// 規約: 画素は左上画素の中心が(0,0)、方位は北0度・東回り [deg]、高度は水平0度・天頂90度 [deg]。
    /// </summary>
    public interface ISkyPixelTransform
    {
        /// <summary>地平座標 (方位[北0度・東回り], 高度) [deg] → 画素座標。視野外なら false。</summary>
        bool HorizontalToPixel(double azDeg, double altDeg, out double x, out double y);
        bool HorizontalToPixelSouth(double azDeg, double altDeg, out double x, out double y);

        /// <summary>画素座標 → 地平座標 (方位[北0度・東回り], 高度) [deg]。有効範囲外なら false。</summary>
        bool PixelToHorizontal(double x, double y, out double azDeg, out double altDeg);
        bool PixelToHorizontalSouth(double x, double y, out double azDeg, out double altDeg);
    }
}
