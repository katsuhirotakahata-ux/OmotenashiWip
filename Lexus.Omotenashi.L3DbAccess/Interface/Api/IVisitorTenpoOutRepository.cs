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
        /// <summary>
        /// 対象チップの区分取得
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        string GetChipKbn(VisitorStatusT_DTO dto, decimal chipNo);

        /// <summary>
        /// ゲートカメラ検知日時取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        DateTime? GetKentiDate(string cdKaisya, string cdTenpo, decimal rttId);

        /// <summary>
        /// チップ退店
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="strchipKbn">チップ区分</param>
        /// <param name="chipNo">チップNo</param>
        /// <returns></returns>
        int SetTaiten(VisitorStatusT_DTO dto, string strchipKbn, decimal chipNo = 0M);
        #endregion

        #region 退店取消

        /// <summary>
        /// 来店者/店内情報テーブルの更新 [AF対応]
        /// </summary>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <param name="tTableNo">テーブルNo<param>
        /// <returns></returns>
        int SetCancelTaiten(VisitorStatusT_DTO dto, decimal chipNo, string tAreaCd, string tTableNo);

// 使用しなくなったメソッド
//        /// <summary>
//        /// 来店者/店内情報テーブルの更新[AF対応前]
//        /// </summary>
//        /// <param name="dto">アップデートデータ</param>
//        /// <param name="chipNo">チップNo</param>
//        /// <returns></returns>
//        int SetCancelTaiten(VisitorStatusT_DTO dto, decimal chipNo);
        #endregion
    }
}
