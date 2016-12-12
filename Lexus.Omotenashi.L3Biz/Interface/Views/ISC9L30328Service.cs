using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{
    /// <summary>
    /// 店内利用状況詳細Model
    /// </summary>
    public interface ISC9L30328Service
    {
        /// <summary>
        /// 店内利用状況詳細データの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>取得結果</returns>
        SC9L30328Model GetUsingAreaInfo(string kaisyaCd, string tenpoCd, string tAreaCd);

        /// <summary>
        /// 満席フラグの更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <param name="mansekiKb">満席フラグ</param>
        /// <returns>更新結果</returns>
        int UpdateKbManseki(string kaisyaCd, string tenpoCd, string tAreaCd, string mansekiKb);
    }
}
