using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30328Repository
    {
        /// <summary>
        /// 最大収容組数表示区分の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>最大収容組数表示区分の値</returns>
        SC9L30328_DISPCAPA_DTO GetKbDispcapa(string kaisyaCd, string tenpoCd, string tAreaCd);

        /// <summary>
        /// テーブル人数の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>テーブル人数の値</returns>
        SC9L30328_NOPEOPLE_DTO GetNoPeople(string kaisyaCd, string tenpoCd, string tAreaCd);

                /// <summary>
        /// 満席フラグの更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <param name="mansekiKb">満席フラグ</param>
        /// <returns>更新結果</returns>
        int UpdateKbManseki(TenpoAreaM_DTO dto);
    }
}
