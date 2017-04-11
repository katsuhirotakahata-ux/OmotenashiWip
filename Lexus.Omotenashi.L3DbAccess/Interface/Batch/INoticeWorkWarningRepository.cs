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
        /// 再呈茶対象取得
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
        /// 作業状況通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        int UpdateNoticedWorkFlg(MC9L30340DTO updateData, DateTime now, string kbnUpdate);
        
        #endregion
    }
}
