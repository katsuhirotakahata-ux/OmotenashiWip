using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IVehicleWorkStatusSerive
    {
        /// <summary>
        /// 作業状況登録
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <returns></returns>
        int SetWorkStatus(CommonKey commonKey, string fromDate);

        /// <summary>
        /// 作業完了予定日時更新対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<ChangedWorkEndModel> GetChangedWorkEnd(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 作業完了予定日時更新処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        void UpdateChangedWorkEnd(ChangedWorkEndDateDTO info);




        List<string> GetUpdateCdRttList();
    }
}
