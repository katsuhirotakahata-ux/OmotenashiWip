using System;
using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 退店登録APIリポジトリ
    /// </summary>
    public interface IVisitorTenpoOutRepository : IL3BaseRepository
    {

        #region 退店登録

        ///// <summary>
        ///// 退店登録する
        ///// </summary>
        ///// <param name="dto">アップデートデータ</param>
        ///// <param name="cstmrCd">顧客ID</param>
        ///// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        ///// <param name="txn">トランザクション</param>
        ///// <returns>更新件数</returns>
        //int RegisterTaiten(VisitorStatusT_DTO dto, int[] cstmrCd);

        /// <summary>
        /// 対象チップの区分取得
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        string GetChipKbn(VisitorStatusT_DTO dto, decimal chipNo);


        /// <summary>
        /// チップ退店
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="strchipKbn">チップ区分</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        int SetTaiten(VisitorStatusT_DTO dto, string strchipKbn, decimal chipNo = 0M);

        /// <summary>
        /// 退店登録した来客通知IDに紐付く顧客全ての呈茶指示情報をクリアする
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="strchipKbn"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        int ClearTeicya(VisitorStatusT_DTO dto, string strchipKbn, decimal cstmrCd);

        #endregion


        #region 退店取消

        /// <summary>
        /// 退店取消対象の顧客ID取得
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        decimal GetTargetCustomer(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo);

        /// <summary>
        /// 来店者/店内情報テーブルの更新
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        int SetCancelTaiten(VisitorStatusT_DTO dto, decimal chipNo);

        /// <summary>
        /// 呈茶履歴より対象顧客の呈茶履歴を取得
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        int GetTargetCustomerTeicyaRireki(VisitorStatusT_DTO dto, decimal cstmrCd, ref DateTime dtteicya, ref string cdDrink);

        /// <summary>
        /// 来店者/同伴者ステータステーブルの更新
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cstmrCd"></param>
        /// <param name="dtteicya"></param>
        /// <param name="cdDrink"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        int ClearTeicya(VisitorStatusT_DTO dto, decimal cstmrCd, DateTime dtteicya, string cdDrink, int count);

        ///// <summary>
        ///// 退店取消する
        ///// </summary>
        ///// <param name="dto">アップデートデータ</param>
        ///// <param name="cstmrCd">顧客ID</param>
        ///// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        ///// <param name="txn">トランザクション</param>
        ///// <returns>更新件数</returns>
        //int CancelTaiten(VisitorStatusT_DTO dto, int[] cstmrCd);
        #endregion
    }
}
