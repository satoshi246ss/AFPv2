MeteorUdpSender.csの
UDPデータのフォーマットを下記に変更してほしい。
   {
       public Int32 cmd;      // [4byte] 1：追尾カメラへの導入指令  2:追尾中の位置・速度の途中経過　18:検知終了
       public Double t;       // [8byte] 時刻
       public Single az_south;// [4byte] (deg) 目標方位、南が０度、西回り
       public Single alt;     // [4byte] (deg) 目標高度、天頂が90度、地平が0度
       public Single vaz;     // [4byte] (deg/s) 方位角の角速度 
       public Single valt;    // [4byte] (deg/s) 高度角の角速度
       public Single theta;   // [4byte] (deg) 将来。当面は0
   }

まず現行の MeteorUdpSender.cs と、それを使っている MeteorDetectionPipeline.cs を読み直します。

UsageExample.cs はコンストラクタ（host, port）しか使っておらず、変更不要です。UDPフォーマットの書き換えとパイプラインへの反映を行います。

MeteorUdpSender.cs を指定のフォーマットに変更し、MeteorDetectionPipeline.cs も新形式で送るよう直しました。C#のビルドはしていません。パケット長（32バイト）と方位変換の式は、Pythonに同じ式を移植して確認済みです。

新フォーマット（リトルエンディアン、パディングなし、計32バイト）

オフセット	型	項目
0	Int32	cmd（1:導入指令、2:途中経過、18:検知終了）
4	Double	t
12	Single	az_south
16	Single	alt
20	Single	vaz
24	Single	valt
28	Single	theta（当面0）

変更点

方位角は、FisheyeCameraModel の北0度・東回りから、南0度・西回りに変換して送ります（MeteorUdpMessage.NorthEastToSouthWest）。南は0、西は90、東は−90、北は±180になります。角速度は向きが同じなので変換していません。
受信側のパーサ（MeteorUdpParser）も新形式に合わせました。
旧フォーマットにあったトラックID、画素座標、画素速度、輝度は、新フォーマットに項目がないため送りません。検知情報のCSV保存には引き続き残ります。
地平座標を得られない場合（カメラモデル未設定、視野外）は、UDPを送らないようにしました。0を送ると追尾カメラが方位0・高度0へ向いてしまうためです。

確認したい点

t（時刻）の形式: 仕様書に8バイトの時刻とだけあり、形式の指定がなかったため、従来どおりUTCのUnix秒にしています。受信側がOLEオートメーション日付やローカル時刻などを想定していれば、変更しますので教えてください。
方位角の範囲: 既定は −180〜+180 です。北が±180の境目になり、南付近を連続した値で扱えます。0〜360にしたい場合は、パイプラインの AzSouthWrap360 = true にしてください。
受信側のC#構造体: 先頭のInt32の後に4バイトのパディングが入ると、Doubleの位置がずれます。受信側には [StructLayout(LayoutKind.Sequential, Pack = 1)] を指定してください。
MeteorUdpSender
コード
·CS
MeteorDetectionPipeline