using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ITeicyaRepository
    {

        #region 呈茶指示登録
        /// <summary>
        /// 呈茶指示登録 (来店者_店内情報テーブル:作成)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        int UpdateTeicyaSiji(string kaisyaCd, string tenpoCd, decimal rttCd, decimal chipNo, string tsiji, DateTime now); 


        /// <summary>
        /// 呈茶指示登録 (呈茶指示履歴テーブル:登録)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="instructKbn"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        int InsertTeicyaSiji(string kaisyaCd, string tenpoCd, decimal rttCd, decimal chipNo, string instructKbn, DateTime now);

        /// <summary>
        /// 来店客リストの呈茶不要を取消
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="chipNo"></param>
        /// <param name="tsiji"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        int UpdateTeicyaHuyoCancel(string kaisyaCd, string tenpoCd, decimal rttCd, DateTime now);

        #endregion

        #region 呈茶実績登録

        /// <summary>
        /// 来店者_店内情報の更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="tableNo"></param>
        /// <param name="teicyaSijiKb"></param>
        /// <param name="nextTeicyaTime"></param>
        /// <param name="isTeicyaTime"></param>
        /// <returns></returns>
        int UpdateVisitorTenpoInfo(string kaisyaCd, string tenpoCd, decimal rttCd, decimal noChip, string teicyaSijiKb, string nextTeicyaTime, string isTeicyaTime);

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="thuyoKb"></param>
        /// <param name="drinkCd"></param>
        /// <param name="drinkCd2"></param>
        /// <returns></returns>
        int CreateVisitor(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, string thuyoKb, string drinkCd, string drinkCd2);

        /// <summary>
        /// 来店者/同伴者ステータスを更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="thuyoKb"></param>
        /// <param name="drinkCd"></param>
        /// <returns></returns>
        int UpdateVisitorStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, string thuyoKb, string drinkCd, string drinkCd2);
        int UpdateVisitorStatusDel(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd, string thuyoKb, string drinkCd, string drinkCd2, DateTime? dtJisseki);

        /// <summary>
        /// 呈茶実績履歴を追加する
        /// </summary>
        /// <param name="seq"></param>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="drinkCd"></param>
        /// <param name="tareaCd"></param>
        /// <param name="tableNo"></param>
        /// <returns></returns>
        int InsertTeicyaActualHistory(string kaisyaCd, string tenpoCd, decimal rttCd,
            decimal cstmrCd, string drinkCd, string drinkNamePC, string drinkNameAW, string tareaCd, string tableNo, int seq, decimal chipNo
            , string drinkCd2, string drinkNamePC2, string drinkNameAW2, DateTime? nextTeicya);

        /// <summary>
        /// 呈茶実績履歴を論理削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="seq"></param>
        /// <returns></returns>
        int UpdateTeicyaActualHistoryDel(string kaisyaCd, string tenpoCd, decimal rttId, decimal Seq);

        /// <summary>
        /// 来店者_店内情報の更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="nextTeicyaTime"></param>
        /// <returns></returns>
        int UpdateVisitorTenpoNextTeicya(string kaisyaCd, string tenpoCd, decimal rttCd, DateTime? nextTeicyaTime);

        /// <summary>
        /// TVWL303Sの次の値を取得
        /// </summary>
        /// <returns></returns>
        int GetNextSeq();

        /// <summary>
        /// 店内エリアコード、テーブルNoの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="noChip"></param>
        /// <returns></returns>
        TeicyaAreaDTO GetVisitorTenpoAreaInfo(string kaisyaCd, string tenpoCd, decimal rttCd, decimal noChip);

        #endregion

        #region 呈茶実績取得

        /// <summary>
        /// 来店通知IDより来店者リストを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<TeicyaServiceCustomerDTO> GetTeicyaCustomer(string kaisyaCd, string tenpoCd, decimal rttId);


        /// <summary>
        /// 来店通知IDより呈茶実績を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<TeicyaServiceJissekiDTO> GetTeicyaJisseki(string kaisyaCd, string tenpoCd, List<decimal> cstmr);

        /// <summary>
        /// 来店通知IDより次回呈茶予定日時を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<TeicyaJissekiDeleteDTO> GetNextTeicya(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 来店通知IDより呈茶実績を降順で取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<TeicyaJissekiDeleteDTO> GetLatestTeicyaJisseki(string kaisyaCd, string tenpoCd, decimal rttId);
        #endregion

        #region 呈茶・再呈茶アラート設定
        /// <summary>
        /// 呈茶・再呈茶アラート設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="dtNTeicya"></param>
        /// <param name="tsijiKb"></param>
        /// <param name="flFTeicya"></param>
        /// <param name="flNTeicya"></param>
        /// <param name="now"></param>
        /// <returns></returns>
        int UpdateSetTeicyaAlert(string kaisyaCd, string tenpoCd, decimal rttCd, DateTime? dtNTeicya, string tsijiKb, string flFTeicya, string flNTeicya, DateTime now);

        #endregion
    }
}
