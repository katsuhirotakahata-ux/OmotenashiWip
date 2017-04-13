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
        /// 作業報告実績データ存在チェック
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        bool ExistsWorkHoukokuOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd);

        /// <summary>
        /// 作業応対登録
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        int InsertWorkOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string otaiCd);

        /// <summary>
        /// 作業状況通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        int UpdateNoticedWorkFlg(MC9L30340DTO updateData, DateTime now, string kbnUpdate);
        
        #endregion
    }
}
