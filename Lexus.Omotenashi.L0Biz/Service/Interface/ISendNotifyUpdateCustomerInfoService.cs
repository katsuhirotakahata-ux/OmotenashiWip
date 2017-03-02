using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ISendNotifyUpdateCustomerInfoService
    {
        /// <summary>
        /// apple watch向け顧客情報更新通知
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cstmrId"></param>
        /// <param name="isCreate">チップ新規作成フラグ</param>
        /// <returns></returns>
        int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, bool isCreate = false);

        /// <summary>
        /// apple watch向け顧客情報更新通知(店内エリア移動時)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="from"></param>
        /// <param name="tableNo"></param>
        /// <returns></returns>
        int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo, string fromArea, string fromTableNo);

        /// <summary>
        /// apple watch向け顧客情報更新通知(コピーチップ作成時)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="chipKb"></param>
        /// <returns></returns>
        int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, int chipNo, string chipKb = L3Constant.DB.KB_RCHIP.PARENT);

        /// <summary>
        /// 顧客情報更新通知(削除)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int SendNotifyDeleteCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 顧客情報更新通知(削除取消)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        int SendNotifyRestoreCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<UpdateCustomerModel> GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo);

        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<UpdateCustomerModel> GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId);
    }
}
