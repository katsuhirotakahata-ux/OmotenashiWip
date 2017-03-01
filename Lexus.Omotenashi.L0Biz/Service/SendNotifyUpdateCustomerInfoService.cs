using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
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

        #region パラメータ名
        /// <summary>
        /// 来店通知ID
        /// </summary>
        private const string RTT = "TUTI";
        /// <summary>
        /// 顧客ID
        /// </summary>
        private const string CUSTOMER = "CUSTOMER";
        /// <summary>
        /// エリア
        /// </summary>
        private const string AREA = "AREA";
        /// <summary>
        /// テーブルNo
        /// </summary>
        private const string TABLE = "TABLE";
        /// <summary>
        /// お客様姓
        /// </summary>
        private const string OKYAKUSEI = "OKYAKUSEI";
        /// <summary>
        /// お客様名
        /// </summary>
        private const string OKYAKUMEI = "OKYAKUMEI";
        /// <summary>
        /// 顔画像URL
        /// </summary>
        private const string IMAGEURL = "IMAGEURL";
        /// <summary>
        /// 留意事項フラグ
        /// </summary>
        private const string RYUI = "RYUI";
        /// <summary>
        /// 移動前エリア
        /// </summary>
        private const string FROMAREA = "FROMAREA";
        /// <summary>
        /// 移動前テーブルNo
        /// </summary>
        private const string FROMTABLE = "FROMTABLE";
        #endregion

        /// <summary>
        /// apple watch向け顧客情報更新通知
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="cstmrId">顧客ID</param>
        /// <param name="isCreate">チップ新規作成フラグ</param>
        /// <returns></returns>
        public int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, bool isCreate = false)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo kaisyaCd)", FUNC_ID));
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo tenpoCd)", FUNC_ID));

            var info = GetUpdateCustomerInfo(kaisyaCd, tenpoCd, rttId);

            // 顧客情報の取得（客リストの基準）
            var customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfo(kaisyaCd, tenpoCd, rttId, info.CustomerId);

            if (customerDTO.CustomerID == null)
            {   // 客リストにデータが存在しない場合

                // 顧客情報の取得（来店通知の名義人基準）
                customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, rttId, info.CustomerId);
            }

            var param = new Dictionary<string, string>();
            param[RTT] = rttId.ToString();                          // 来店通知ID
            param[CUSTOMER] = customerDTO.CustomerID.ToString();    // 顧客ID
            param[TABLE] = customerDTO.TableNo;                     // テーブルNo
            param[OKYAKUSEI] = customerDTO.OkyakuSei;               // お客様姓(カナ)
            param[OKYAKUMEI] = customerDTO.OkyakuMei;               // お客様名(カナ)
            param[AREA] = customerDTO.TAreaCd;                      // 店内エリアコード
            param[RYUI] = customerDTO.RyuiFlag;                     // 留意事項フラグ
            // 顔画像パス
            if (!string.IsNullOrEmpty(customerDTO.KaoImag))
                param[IMAGEURL] = ConfigurationManager.AppSettings["FacePicturePathAppleWatch"] + customerDTO.KaoImag.Replace('\\', '/');
            else
                param[IMAGEURL] = customerDTO.KaoImag;

            if (isCreate)
            {
                param[FROMAREA] = null;                             // 移動前エリアコード
                param[FROMTABLE] = null;                            // 移動前テーブルNo
            }
            else
            {
                param[FROMAREA] = customerDTO.TAreaCd;              // 移動前エリアコード
                param[FROMTABLE] = customerDTO.TableNo;             // 移動前テーブルNo
            }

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
        public int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal cstmrId, string fromArea, string tableNo)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo kaisyaCd)",FUNC_ID));
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo tenpoCd)", FUNC_ID));
            // 移動元エリア
            if (string.IsNullOrEmpty(fromArea))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo fromArea)", FUNC_ID));
            // テーブルNoはnullの場合がありえる

            // 顧客情報の取得（客リストの基準）
            var customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfo(kaisyaCd, tenpoCd, rttId, cstmrId);

            if (customerDTO.CustomerID == null)
            {   // 客リストにデータが存在しない場合

                // 顧客情報の取得（来店通知の名義人基準）
                customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, rttId, cstmrId);
            }

            var param = new Dictionary<string, string>();
            param[RTT] = rttId.ToString();                          // 来店通知ID
            param[CUSTOMER] = customerDTO.CustomerID.ToString();    // 顧客ID
            param[TABLE] = customerDTO.TableNo;                     // テーブルNo
            param[OKYAKUSEI] = customerDTO.OkyakuSei;               // お客様姓(カナ)
            param[OKYAKUMEI] = customerDTO.OkyakuMei;               // お客様名(カナ)
            param[AREA] = customerDTO.TAreaCd;                      // 店内エリアコード
            param[RYUI] = customerDTO.RyuiFlag;                     // 留意事項フラグ
            // 顔画像パス
            if (!string.IsNullOrEmpty(customerDTO.KaoImag))
                param[IMAGEURL] = ConfigurationManager.AppSettings["FacePicturePathAppleWatch"] + customerDTO.KaoImag.Replace('\\', '/');
            else
                param[IMAGEURL] = customerDTO.KaoImag;

            param[FROMAREA] = fromArea;                             // 移動前エリアコード
            param[FROMTABLE] = tableNo;                             // 移動前テーブルNo
            
            // 顧客情報更新通知
            ServiceContext.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, NOTIFY_ID, param);

            return SUCCESS;
        }

        /// <summary>
        /// 顧客情報更新通知(チップコピー時)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="chipKb"></param>
        /// <returns></returns>
        public int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, int chipNo, string chipKb)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo kaisyaCd)", FUNC_ID));
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo tenpoCd)", FUNC_ID));
            // チップ区分
            if (string.IsNullOrEmpty(chipKb))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo chipKb)", FUNC_ID));

            var ucm = GetUpdateCustomerInfo(kaisyaCd, tenpoCd, rttId, chipNo);

            var customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfo(kaisyaCd, tenpoCd, rttId, ucm.CustomerId);
            if (customerDTO.CustomerID == null)
            {   // 客リストにデータが存在しない場合

                // 顧客情報の取得（来店通知の名義人基準）
                customerDTO = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, rttId, ucm.CustomerId);
            }

            var param = new Dictionary<string, string>();
            param[RTT] = rttId.ToString();                          // 来店通知ID
            param[CUSTOMER] = customerDTO.CustomerID.ToString();    // 顧客ID
            param[TABLE] = customerDTO.TableNo;                     // テーブルNo
            param[OKYAKUSEI] = customerDTO.OkyakuSei;               // お客様姓(カナ)
            param[OKYAKUMEI] = customerDTO.OkyakuMei;               // お客様名(カナ)
            param[AREA] = customerDTO.TAreaCd;                      // 店内エリアコード
            param[RYUI] = customerDTO.RyuiFlag;                     // 留意事項フラグ
            // 顔画像パス
            if (!string.IsNullOrEmpty(customerDTO.KaoImag))
                param[IMAGEURL] = ConfigurationManager.AppSettings["FacePicturePathAppleWatch"] + customerDTO.KaoImag.Replace('\\', '/');
            else
                param[IMAGEURL] = customerDTO.KaoImag;

            param[FROMAREA] = customerDTO.TAreaCd;                  // 移動前エリアコード
            param[FROMTABLE] = customerDTO.TableNo;                 // 移動前テーブルNo

            // 顧客情報更新通知
            ServiceContext.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, NOTIFY_ID, param);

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
        public UpdateCustomerModel GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException(string.Format("Argument Err ({0} GetUpdateCustomerInfo kaisyaCd)", FUNC_ID));
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException(string.Format("Argument Err ({0} GetUpdateCustomerInfo tenpoCd)", FUNC_ID));

            var result = new UpdateCustomerModel();
            var dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetUpdateCustomerInfo(kaisyaCd, tenpoCd, rttId, chipNo);
            result.CustomerId = dto.CustomerID.HasValue ? dto.CustomerID.Value : default(decimal);
            result.TableNo = dto.TableNo;
            result.TAreaCd = dto.TAreaCd;
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public UpdateCustomerModel GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException(string.Format("Argument Err ({0} GetUpdateCustomerInfo kaisyaCd)", FUNC_ID));
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException(string.Format("Argument Err ({0} GetUpdateCustomerInfo tenpoCd)", FUNC_ID));

            var result = new UpdateCustomerModel();
            var dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetUpdateCustomerInfo(kaisyaCd, tenpoCd, rttId);
            result.CustomerId = dto.CustomerID.HasValue ? dto.CustomerID.Value : default(decimal);
            result.TableNo = dto.TableNo;
            result.TAreaCd = dto.TAreaCd;
            return result;
        }
    }
}
