using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        /// <returns></returns>
        int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId);

        /// <summary>
        /// apple watch向け顧客情報更新通知(店内エリア移動時)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cstmrId"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="tableNo"></param>
        /// <returns></returns>
        int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId, string from, string to, string tableNo);

        /// <summary>
        /// 顧客情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        UpdateCustomerModel GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo);
    }
}
