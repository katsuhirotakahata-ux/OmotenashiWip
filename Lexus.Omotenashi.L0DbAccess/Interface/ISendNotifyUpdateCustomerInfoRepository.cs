using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ISendNotifyUpdateCustomerInfoRepository
    {
        /// <summary>
        /// 顧客情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        UpdateCustomerInfo_DTO GetCustomerInfo(string kaisyaCd, string tenpoCd, decimal cdNotifyVisit, decimal customerId);

        /// <summary>
        /// 顧客情報の取得（来店通知の名義人基準）
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdNotifyVisit">来店通知ID</param>
        /// <param name="customerId">顧客ID</param>
        /// <returns>顧客情報</returns>
        UpdateCustomerInfo_DTO GetCustomerInfoMeigi(string kaisyaCd, string tenpoCd, decimal cdNotifyVisit, decimal customerId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        IEnumerable<UpdateCustomerInfo_DTO> GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<UpdateCustomerInfo_DTO> GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<UpdateCustomerInfo_DTO> GetDeletedCustomer(string kaisyaCd, string tenpoCd, decimal rttId);
    }
}
