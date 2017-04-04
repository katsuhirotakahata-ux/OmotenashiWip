using System;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// 作業状況APIリポジトリ
    /// </summary>
    public interface IWorkWarningNoticeRepository : IL3BaseRepository
    {

        #region 作業状況登録
        /// <summary>
        /// 引渡予定日時変更取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        List<MC9L30501ChangedHikiwatashiDateDTO> GetChangedHikiwatashi(string kaisyaCd, string tenpoCd, DateTime? lastUpdateDt);
        #endregion
    }
}
