using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Constant;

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
        /// 顧客表示名称(カナ)
        /// </summary>
        private const string KANAMEI = "KANAMEI";
        /// <summary>
        /// 顧客表示名称(漢字)
        /// </summary>
        private const string KANJIMEI = "KANJIMEI";
        /// <summary>
        /// 様不要フラグ
        /// </summary>
        private const string FGSAMA = "FGSAMA";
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

            foreach (var info in GetUpdateCustomerInfo(kaisyaCd, tenpoCd, rttId))
            {

                // 顧客情報の取得（客リストの基準）
                UpdateCustomerInfo_DTO dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfo(kaisyaCd, tenpoCd, rttId, info.ChipNo);

                if (dto.CustomerID == null)
                {   // 客リストにデータが存在しない場合

                    // 顧客情報の取得（来店通知の名義人基準）
                    dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, rttId, info.ChipNo);
                }

                if (isCreate)
                {
                    SendNotifyUpdateCustomerInfoRaw(kaisyaCd, tenpoCd, rttId, null, null, dto);
                }
                else
                {
                    SendNotifyUpdateCustomerInfoRaw(kaisyaCd, tenpoCd, rttId, dto.TAreaCd, dto.TableNo, dto);
                }
            }
            return SUCCESS;
        }

        /// <summary>
        /// 顧客情報更新通知(エリア移動時)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="fromArea"></param>
        /// <param name="toArea"></param>
        /// <returns></returns>
        public int SendNotifyUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo, string fromArea, string tableNo)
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
            UpdateCustomerInfo_DTO dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfo(kaisyaCd, tenpoCd, rttId, chipNo);

            if (dto.CustomerID == null)
            {   // 客リストにデータが存在しない場合

                // 顧客情報の取得（来店通知の名義人基準）
                dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, rttId, chipNo);
            }

            return SendNotifyUpdateCustomerInfoRaw(kaisyaCd, tenpoCd, rttId, fromArea, tableNo, dto);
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

            foreach (var ucm in GetUpdateCustomerInfo(kaisyaCd, tenpoCd, rttId, chipNo))
            {

                UpdateCustomerInfo_DTO dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfo(kaisyaCd, tenpoCd, rttId, ucm.ChipNo);
                if (dto.CustomerID == null)
                {   // 客リストにデータが存在しない場合

                    // 顧客情報の取得（来店通知の名義人基準）
                    dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, rttId, ucm.ChipNo);
                }

                SendNotifyUpdateCustomerInfoRaw(kaisyaCd, tenpoCd, rttId, dto.TAreaCd, dto.TableNo, dto);
            }

            return SUCCESS;
        }

        /// <summary>
        /// 顧客情報更新通知(削除)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public int SendNotifyDeleteCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo kaisyaCd)", FUNC_ID));
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo tenpoCd)", FUNC_ID));

            foreach (UpdateCustomerInfo_DTO dto in DbContext.SendNotifyUpdateCustomerInfoRepository.GetDeletedCustomer(kaisyaCd, tenpoCd, rttId))
            {
                var fromArea = dto.TAreaCd;
                var fromTable = dto.TableNo;
                dto.TAreaCd = null;
                dto.TableNo = null;
                SendNotifyUpdateCustomerInfoRaw(kaisyaCd, tenpoCd, rttId, fromArea, fromTable, dto);
            }

            return SUCCESS;
        }

        /// <summary>
        /// 顧客情報更新通知(削除取消)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public int SendNotifyRestoreCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo kaisyaCd)", FUNC_ID));
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException(string.Format("Argument Err ({0} SendNotifyUpdateCustomerInfo tenpoCd)", FUNC_ID));

            foreach (var info in GetUpdateCustomerInfo(kaisyaCd, tenpoCd, rttId).Where(row => row.KbDelete == L3Constant.DB.KB_DELETE.NO_DELETE && row.DdTaiten == null))
            {
                // 顧客情報の取得（客リストの基準）
                UpdateCustomerInfo_DTO dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfo(kaisyaCd, tenpoCd, rttId, info.CustomerId);

                if (dto.CustomerID == null)
                {   // 客リストにデータが存在しない場合

                    // 顧客情報の取得（来店通知の名義人基準）
                    dto = DbContext.SendNotifyUpdateCustomerInfoRepository.GetCustomerInfoMeigi(kaisyaCd, tenpoCd, rttId, info.CustomerId);
                }

                SendNotifyUpdateCustomerInfoRaw(kaisyaCd, tenpoCd, rttId, null, null, dto);
            }

            return SUCCESS;
        }

        /// <summary>
        /// 内部共通処理
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        private int SendNotifyUpdateCustomerInfoRaw(string kaisyaCd, string tenpoCd, decimal rttId, string fromArea, string fromTable, UpdateCustomerInfo_DTO dto)
        {
            var param = new Dictionary<string, string>();
            param[RTT] = rttId.ToString();                  // 来店通知ID
            param[CUSTOMER] = dto.CustomerID.ToString();    // 顧客ID
            param[KANAMEI] = dto.OkyakuSei;                 // 顧客表示名称(ｶﾅ)
            if (!string.IsNullOrEmpty(dto.OkyakuMei))
            {
                param[KANAMEI] += " " + dto.OkyakuMei;
            }
            param[KANJIMEI] = dto.OkyakuKanji;              // 顧客表示名称(漢字)
            param[FGSAMA] = dto.newFlag;                    // 様不要フラグ
            param[RYUI] = dto.RyuiFlag;                     // 留意事項フラグ
            // 顔画像パス
            if (!string.IsNullOrEmpty(dto.KaoImag))
                param[IMAGEURL] = Path.Combine(ConfigurationManager.AppSettings["FacePicturePathAppleWatch"], dto.KaoImag.Replace('\\', '/'));
            else
                param[IMAGEURL] = dto.KaoImag;

            if (dto.ddTaiten != null ||
                dto.kbDelete == L3Constant.DB.KB_DELETE.DELETE ||
                dto.kbDelete == L3Constant.DB.KB_DELETE.DELETE_MERGE)
            {
                param[AREA] = null;                         // 店内エリアコード
                param[TABLE] = null;                        // テーブルNo
            }
            else
            {
                param[AREA] = dto.TAreaCd;                  // 店内エリアコード
                param[TABLE] = dto.TableNo;                 // テーブルNo
            }

            param[FROMAREA] = fromArea;                     // 移動前エリアコード
            param[FROMTABLE] = fromTable;                   // 移動前テーブルNo

            param["LTCFLG"] = dto.CustomerID == null ? null : DbContext.CustomerDetails.GetLtcFlag(dto.CustomerID.Value, kaisyaCd);

            // 顧客情報更新通知
            ServiceContext.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd, NOTIFY_ID, param);

            string strparam = "";
            foreach (var key in param.Keys)
                strparam += string.Format("[{0}:{1}]", key, param[key]);
            Log.Info(string.Format("{0},{1},{2}", FUNC_ID.ToString(), UserId, " Push Notify Send Complete (ID:" + NOTIFY_ID.ToString() + " param:" + strparam + ")"));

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
        public IEnumerable<UpdateCustomerModel> GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId, decimal chipNo)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException(string.Format("Argument Err ({0} GetUpdateCustomerInfo kaisyaCd)", FUNC_ID));
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException(string.Format("Argument Err ({0} GetUpdateCustomerInfo tenpoCd)", FUNC_ID));

            foreach (var dto in DbContext.SendNotifyUpdateCustomerInfoRepository.GetUpdateCustomerInfo(kaisyaCd, tenpoCd, rttId, chipNo))
            {
                var result = new UpdateCustomerModel();
                result.ChipNo = dto.NoRChip;
                result.CustomerId = dto.CustomerID.HasValue ? dto.CustomerID.Value : default(decimal);
                result.TableNo = dto.TableNo;
                result.TAreaCd = dto.TAreaCd;
                result.KbDelete = dto.kbDelete;
                result.DdTaiten = dto.ddTaiten;
                yield return result;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public IEnumerable<UpdateCustomerModel> GetUpdateCustomerInfo(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException(string.Format("Argument Err ({0} GetUpdateCustomerInfo kaisyaCd)", FUNC_ID));
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException(string.Format("Argument Err ({0} GetUpdateCustomerInfo tenpoCd)", FUNC_ID));

            foreach (var dto in DbContext.SendNotifyUpdateCustomerInfoRepository.GetUpdateCustomerInfo(kaisyaCd, tenpoCd, rttId))
            {
                var result = new UpdateCustomerModel();
                result.ChipNo = dto.NoRChip;
                result.CustomerId = dto.CustomerID.HasValue ? dto.CustomerID.Value : default(decimal);
                result.TableNo = dto.TableNo;
                result.TAreaCd = dto.TAreaCd;
                result.KbDelete = dto.kbDelete;
                result.DdTaiten = dto.ddTaiten;
                yield return result;
            }
        }
    }
}
