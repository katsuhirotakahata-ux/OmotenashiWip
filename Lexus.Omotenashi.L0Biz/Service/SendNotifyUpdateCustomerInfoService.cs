using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 機能ID:30331 顧客情報更新通知
    /// </summary>
    public class SendNotifyUpdateCustomerInfoService : BaseService<L0ServiceContext, L0DbAccessContext>, ISendNotifyUpdateCustomerInfoService
    {
        #region コンストラクタ
        public SendNotifyUpdateCustomerInfoService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "AC9L30331";

        /// <summary>
        /// 通知ID
        /// </summary>
        private const string NOTIFY_ID = "4260";

        /// <summary>
        /// 成功
        /// </summary>
        private const int SUCCESS = 0;

        /// <summary>
        /// apple watch向け顧客情報更新通知
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cstmrId">顧客ID</param>
        /// <returns></returns>
        public int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId)
        {
            // 顧客情報の取得（客リストの基準）
            var customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfo(kaisyaCd, tenpoCd, rttId, cstmrId);

            if (customerDTO.CustomerID == null)
            {   // 客リストにデータが存在しない場合

                // 顧客情報の取得（来店通知の名義人基準）
                customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, rttId, cstmrId);
            }

            var param = new Dictionary<string, string>();
            param["CdNotifyVisit"] = rttId.ToString();      // 来店通知ID
            param["CustomerId"] = customerDTO.CustomerID;   // 顧客ID
            param["Okyakusei"] = customerDTO.OkyakuSei;
            param["Okyakumei"] = customerDTO.OkyakuMei;
            param["TAreaCd"] = customerDTO.TAreaCd;         // 店内エリアコード
            param["RyuuiFlag"] = customerDTO.RyuiFlag;      // 留意事項フラグ
            param["ImageUrl"] = customerDTO.KaoImag;        // 顔画像パス
            ServiceContext.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, NOTIFY_ID, param); // 顧客情報更新通知

            return SUCCESS;
        }

        /// <summary>
        /// 顧客情報更新通知(エリア移動時)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="cstmrId"></param>
        /// <param name="fromArea"></param>
        /// <param name="toArea"></param>
        /// <returns></returns>
        public int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId, string fromArea, string toArea)
        {
            // 顧客情報の取得（客リストの基準）
            var customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfo(kaisyaCd, tenpoCd, rttId, cstmrId);

            if (customerDTO.CustomerID == null)
            {   // 客リストにデータが存在しない場合

                // 顧客情報の取得（来店通知の名義人基準）
                customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, rttId, cstmrId);
            }

            var param = new Dictionary<string, string>();
            param["CdNotifyVisit"] = rttId.ToString();      // 来店通知ID
            param["CustomerId"] = customerDTO.CustomerID;   // 顧客ID
            param["FromTAreaCd"] = fromArea;                // 移動前エリアコード
            param["Okyakusei"] = customerDTO.OkyakuSei;
            param["Okyakumei"] = customerDTO.OkyakuMei;
            param["TAreaCd"] = toArea;                      // 店内エリアコード
            param["RyuuiFlag"] = customerDTO.RyuiFlag;      // 留意事項フラグ
            param["ImageUrl"] = customerDTO.KaoImag;        // 顔画像パス
            ServiceContext.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, NOTIFY_ID, param); // 顧客情報更新通知

            return SUCCESS;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public decimal GetCustomerId(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo)
        {
            return DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerId(kaisyaCd, tenpoCd, rttId, chipNo);
        }
    }
}
