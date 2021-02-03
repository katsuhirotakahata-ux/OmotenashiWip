using System;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 作業状況APIリポジトリ
    /// </summary>
    public interface INoticeWorkWarningRepository : IL3BaseRepository
    {
        #region 作業状況登録

        /// <summary>
        /// 作業警告対象取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<MC9L30340DTO> SelectWarning(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 再呈茶通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        int UpdateNoticedTeicyaFlg(MC9L30340DTO updateData, DateTime now);

        /// <summary>
        /// 初回呈茶通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        int UpdateNoticedFirstTeicyaFlg(MC9L30340DTO updateData, DateTime now);

        /// <summary>
        /// 作業報告実績データ存在チェック
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        bool ExistsWorkHoukokuOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd);

        /// <summary>
        /// 作業応対登録
        /// <param name="insertData">送信データ</param>
        /// <param name="kbnInsert">挿入区分 1:作業完了通知 2:作業遅延通知</param>
        /// <returns></returns>
        int InsertWorkHoukoku(MC9L30340DTO insertData, string kbnInsert);

        /// <summary>
        /// 作業状況通知フラグ更新
        /// </summary>
        /// <param name="updateData">更新データ</param>
        /// <param name="now">現在日時</param>
        /// <param name="kbnUpdate">更新区分 1:作業完了通知 2:作業遅延通知</param>
        /// <returns></returns>
        int UpdateNoticedWorkFlg(MC9L30340DTO updateData, DateTime now, string kbnUpdate);
        
        #endregion
    }
}
