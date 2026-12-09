MeteorDetectionPipeline が FisheyeCalibration（星像校正）と FisheyeCameraModel（簡易モデル）のどちらでも使えるようにしました。C#のビルドは、この環境にコンパイラがないため確認していません。

変更内容

ISkyPixelTransform.cs を新規追加しました。画素⇔地平座標（北0度・東回り）の変換だけを定義した共通インターフェースです。
FisheyeCalibration と FisheyeCameraModel の両方に、このインターフェースを実装させました。既存のメソッドと同じシグネチャなので、クラスの宣言行以外は変えていません。
MeteorDetectionPipeline の CameraModel プロパティとコンストラクタ引数を、ISkyPixelTransform 型に変えました。UsageExample の引数も同じ型にしました。
従来の FisheyeCameraModel を渡している既存コードは、そのまま動くはずです。

使い方

csharp
var cal = FisheyeCalibration.Load(@"D:\skycal\calibration.json");
cal.UseEpochAt(DateTimeOffset.Now);      // 設置期間を時刻で選ぶ。省略すれば最新
var pipeline = new MeteorDetectionPipeline(detector, tracker, recorder, udp, cal);

挙動の注意

有効範囲外の画素では、パイプラインは今までどおり、UDPを送らずに記録だけ行います。FisheyeCalibration は像円の外側で false を返すので、非物理的な値が追尾カメラへ送られることはありません。
UDPの方位は、これまでどおり北0度・東回りから南0度・西回りへ変換して送ります。FisheyeCalibration の出力も北0度・東回りなので、パイプライン側の変換はそのまま使えます。
前回お伝えした方位の範囲の件は、まだ未確認です。パイプラインの AzSouthWrap360 は既定で −180〜+180 ですが、README の az_south は 0〜360 です。追尾カメラがどちらを想定しているか、確認してください。
ISkyPixelTransform
コード
·CS
MeteorDetectionPipeline
コード
·CS
FisheyeCalibration
コード
·CS
FisheyeCameraModel
コード
·CS
UsageExample
コード
·CS