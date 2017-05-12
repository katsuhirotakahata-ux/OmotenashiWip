using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Data;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20134_お出迎え回答受信IF
    /// </summary>
    class IC9L20134Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20134Service
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L20134Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// お出迎え対応スタッフ情報を更新する
        /// </summary>
        /// <param name="xmlData">入力XMLデータ</param>
        /// <returns></returns>
        public string UpdateWelcomeStaffInfo(IC9L20134RequestXmlData xmlData)
        {
            string retCode = WebServiceUtil.Succeed;
            int ret;

            try
            {
                // 非通知種別情報を取得
                ret = this.DbContext.IC9L20134Repository.UpdateWelcomeStaffInfo(
                        xmlData.NotifyVisitId
                      , xmlData.TransmissionDate
                      , xmlData.WelcomeStaffCode
                      , xmlData.WelcomeStaffName
                      , L2Constant.TVWL225TConst.CD_UKEST.Welcome);
            }
            catch (Exception e)
            {
                throw new WebServiceException("9001", WebServiceUtil.ErrorTypeMessage.Update);
            }

            // 更新結果0件の場合、データ存在エラーとする。
            if (ret == 0)
            {
                throw new WebServiceException("1101", WebServiceUtil.ErrorTypeMessage.Existence);
            }
            
            return retCode;
        }

        /// <summary>
        /// お出迎え対応スタッフ情報を更新する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns></returns>
        public string UpdateWelcomeStaffInfo(string notifyVisitId)
        {
            string retCode = WebServiceUtil.Succeed;
            int ret;

            try
            {
                // 非通知種別情報を取得
                ret = this.DbContext.IC9L20134Repository.UpdateWelcomeStaffInfo(notifyVisitId, null, null, null, L2Constant.TVWL225TConst.CD_UKEST.Untreated);
            }
            catch (Exception e)
            {
                throw new WebServiceException("9001", WebServiceUtil.ErrorTypeMessage.Update);
            }

            // 更新結果0件の場合、データ存在エラーとする。
            if (ret == 0)
            {
                throw new WebServiceException("1101", WebServiceUtil.ErrorTypeMessage.Existence);
            }

            return retCode;
        }

        /// <summary>
        /// 来店通知情報を取得する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <returns>来店通知情報</returns>
        public TVW240VDTO GetNotifyVisitInfo(string notifyVisitId)
        {
            try
            {
                DataTable dt = this.DbContext.IC9L20134Repository.GetNotifyVisitInfo(notifyVisitId);

                // 来店通知情報該当無の場合
                if (dt.Rows.Count <= 0)
                {
                    return null;
                }

                TVW240VDTO dto = new TVW240VDTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);

                if (string.IsNullOrEmpty(dto.CdGcamera))
                {
                    throw new WebServiceException("1102", "データ存在エラー");
                }

                return dto;
            }
            catch (OracleException oex)
            {
                if (oex.Code == 54)
                {
                    throw new WebServiceException("5001", "排他エラー");
                }

                Log.Error(oex.Message);
                Log.Error(oex.StackTrace);
                throw;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                throw;
            }
        }
        
        /// <summary>
        /// 応対中かどうか判定する
        /// </summary>
        /// <param name="welcomeStaffCode">お出迎えスタッフコード</param>
        /// <returns>応対中かどうか</returns>
        public bool IsWelcoming(string welcomeStaffCode)
        {
            DataTable dt = this.DbContext.IC9L20134Repository.GetOutaichuRaitenTutiData(welcomeStaffCode);

            // 来店通知情報該当無の場合
            if (dt == null || dt.Rows.Count == 0)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tmSagyoed">作業終了時間</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20134ResponseXmlData CreateResponseXml(string retCode, string msg, string tmSagyoed, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20134ResponseXmlData createResponse = new IC9L20134ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20134ResponseXmlData.RootHead createRespHead = new IC9L20134ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString(WebServiceUtil.DTFormatYMD_HMS),
                TransmissionDate = DateTime.Now.ToString(WebServiceUtil.DTFormatYMD_HMS)
            };

            // Detailクラス生成
            IC9L20134ResponseXmlData.RootDetail createRespDetail = new IC9L20134ResponseXmlData.RootDetail()
            {
                ResultCode = retCode,
                Message = msg,
                TmSagyoEd = tmSagyoed
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// 来店通知テーブルの無料洗車予約情報を更新する
        /// </summary>
        /// <param name="notifyVisitId">来店通知ID</param>
        /// <param name="waitInfo">洗車情報</param>
        /// <param name="isCancel">キャンセルか否か</param>
        /// <returns></returns>
        public void UpdateCarWashInfo(decimal notifyVisitId, WashWaitInfo waitInfo, bool isCancel)
        {
            var loSvcCon = new L0ServiceContext(this.ProgramId, this.ServiceContext);
            var rttDto = loSvcCon.ReceptionService.GetRaitenTuti(notifyVisitId);
            if (isCancel)
            {
                this.DbContext.IC9L20134Repository.UpdateCarWashInfo(notifyVisitId, rttDto.CdCstmr, rttDto.CdVcl, string.Empty, string.Empty, string.Empty);
            }
            else
            {
                this.DbContext.IC9L20134Repository.UpdateCarWashInfo(notifyVisitId, rttDto.CdCstmr, rttDto.CdVcl, L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait, waitInfo.WashEndTime.ToString("yyyyMMdd"), waitInfo.WashEndTime.ToString("HHmm"));
            }
        }
        #endregion
    }
}
