using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{
    /// <summary>
    /// 動作選択サービス
    /// </summary>
    public interface ISC9L30406Service
    {
        /// <summary>
        /// 画面描画情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="prevPArea">移動元駐車エリアコード</param>
        /// <param name="nextPArea">移動先駐車エリアコード</param>
        /// <returns></returns>
        SC9L30406Model GetViewInfo(string kaisyaCd, string tenpoCd, decimal vclCd, string prevPArea, string nextPArea);

        /// <summary>
        /// 回送指示登録APIの呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">回送指示クラス</param>
        /// <returns></returns>
        int RegisterKaisoSiji(CommonKey ck, KaisoSijiInfo arg);

        /// <summary>
        /// 駐車場エリア登録APIの呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">駐車場エリアクラス</param>
        /// <returns></returns>
        int RegisterPArea(CommonKey ck, ParkingAreaInfo arg);
    }
}
