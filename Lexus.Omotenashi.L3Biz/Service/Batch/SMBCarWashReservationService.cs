using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3Biz.Interface.Api;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISMBCarWashReservationService _SMBCarWashReservation = null;
        public ISMBCarWashReservationService SMBCarWashReservation
        {
            get { return _SMBCarWashReservation ?? (_SMBCarWashReservation = new SMBCarWashReservationService(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class SMBCarWashReservationService : BaseService<L3ServiceContext, L3DbAccessContext>, ISMBCarWashReservationService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SMBCarWashReservationService(L3ServiceContext context)
            : base(context)
        {
            m_UpdateRttList = new List<string>();
        }
        #endregion

        #region 変数

        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30901";


        /// <summary>
        /// 更新有り来店通知IDリスト
        /// </summary>
        private List<string> m_UpdateRttList;

#if false
        /// <summary>
        /// 項目コード：会社コード
        /// </summary>
        private const string KAISYA_CD_CODE = "001";

        /// <summary>
        /// 項目コード：店舗コード
        /// </summary>
        private const string TENPO_CD_CODE = "002";

        /// <summary>
        /// 項目コード：洗車計画日
        /// </summary>
        private const string WASHPLAN_DD_CODE = "003";

        /// <summary>
        /// 項目コード：洗車No
        /// </summary>
        private const string WASH_NO_CODE = "004";

        /// <summary>
        /// 項目コード：予約ID
        /// </summary>
        private const string YOYAKU_CD_CODE = "005";

        /// <summary>
        /// 項目コード：来店通知ID
        /// </summary>
        private const string RTT_CD_CODE = "006";

        /// <summary>
        /// 項目サイズ：会社コード
        /// </summary>
        private const int KAISYA_CD_SIZE = 2;

        /// <summary>
        /// 項目サイズ：店舗コード
        /// </summary>
        private const int TENPO_CD_SIZE = 3;

        /// <summary>
        /// 項目サイズ：洗車計画日
        /// </summary>
        private const int WASHPLAN_DD_SIZE = 8;

        /// <summary>
        /// 項目サイズ：洗車No
        /// </summary>
        private const int WASH_NO_SIZE = 4;

        /// <summary>
        /// 項目サイズ：予約ID
        /// </summary>
        private const int YOYAKU_CD_SIZE = 10;

        /// <summary>
        /// 項目サイズ：来店通知ID
        /// </summary>
        private const int RTT_CD_SIZE = 10;

        /// <summary>
        /// デフォルトの年月日
        /// </summary>
        private const string DEFAULT_DD = "20000101";

        /// <summary>
        /// デフォルトの数値
        /// </summary>
        private const string DEFAULT_NO = "0";
#endif
        #endregion

        #region メソッド

        private DateTime GetWashCompDate(string CdNyusyuko, string ddSgyoEd, string tmSgyoEd, string ddHyotei, string TmHkyoi) 
        {

#if false
            dtYoyaku = "20161225";
            ddSagyoEnd = "20161225";
            tmSagyoEnd = "1225";
#endif
            DateTime washCompDt = new DateTime();

            // 待ち判定
            if (CdNyusyuko == "10")
            {   // 待ちの場合
                washCompDt = DateTime.Parse(ddSgyoEd.Insert(4, "/").Insert(7, "/") + " " + tmSgyoEd.Insert(2, ":"));
            }
            else 
            {   // 当日作業の場合
                // 作業完了予定日時を洗車完了予定日時に設定する
                washCompDt = DateTime.Parse(ddHyotei.Insert(4, "/").Insert(7, "/") + " " + TmHkyoi.Insert(2, ":")).AddMinutes(-45);
            }
            
            return washCompDt;        
        }

        /// <summary>
        /// SMB洗車予約更新メイン関数
        /// </summary>
        public void SMBCarWashReserv(string kaisyaCd, string tenpoCd) 
        {
            // 来店予定TBLと洗車リストTBLを比較し、予約取消されたデータを削除する
            List<MC9L30901DTO> delCarWashReserv = DbContext.SMBCarWashReservation.SelectRemoveReserv(kaisyaCd, tenpoCd);
            if (delCarWashReserv  != null)
            {
                DbContext.SMBCarWashReservation.DeleteRemoveReserv(kaisyaCd, tenpoCd);
            }

            // 来店予定TBLと洗車リストTBLを比較し、追加・更新されたデータを更新する
            List<MC9L30901DTO> carWashReserv = DbContext.SMBCarWashReservation.SelectCarWashResev(kaisyaCd, tenpoCd);

            // 変更対象件数が0件の場合
            if (carWashReserv != null)
            {
                // SMBの予約テーブルに追加する
                var context = new L0ServiceContext(FUNC_ID, ServiceContext);
                DateTime dtWashComp = new DateTime();

                // 更新件数分洗車予約作成処理を行う
                foreach (MC9L30901DTO info in carWashReserv)
                {
                    // 洗車完了予定日時取得
                    dtWashComp = this.GetWashCompDate(info.CdNyusyuko, info.DdSgyoEd, info.TmSgyoEd, info.DdHyotei, info.TmHkyoi);

                    // 洗車予約作成を行う
                    context.VehicleWash.SetReservWashSMB(info.CdKaisya, info.CdTenpo, info.CdYoyaku, info.CdVcl, info.CdRtt, dtWashComp, info.DdSgyoEd, info.TmSgyoEd);

                    // 更新された洗車予約リストに追加する
                    m_UpdateRttList.Add(info.CdRtt.ToString());
                }
            }
            
            return ;
        }

        /// <summary>
        /// 更新有り来店通知IDリスト 取得関数
        /// </summary>
        public List<string> GetUpdateCdRttList()
        {
            return m_UpdateRttList;
        }

#if false
        /// <summary>
        /// 洗車予約キャンセル
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="washPlanDd">洗車計画日</param>
        /// <param name="washNo">洗車No</param>
        /// <returns>終了コード</returns>
        public int CancelCarWashReservation(string kaisyaCd, string tenpoCd, string washPlanDd, string washNo)
        {
            try
            {
                // 入力チェック
                int errorCheck = ErrorCheck(kaisyaCd, tenpoCd, washPlanDd, washNo, DEFAULT_NO, DEFAULT_NO);
                if (errorCheck != 0)
                {
                    return errorCheck;
                }

                // 洗車リスト更新処理
                if (this.DbContext.CancelCarWashReservation.CancelCarWashReservation(kaisyaCd, tenpoCd, washPlanDd, washNo) == 0)
                {
                    // 更新失敗
                    Log.Error(WebServiceUtil.ErrorTypeMessage.Update);
                    return int.Parse(WebServiceUtil.ErrorType.Update + "00");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                return int.Parse(WebServiceUtil.SystemError);
            }
            return 0;
        }

        /// <summary>
        /// 洗車予約キャンセル
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>終了コード</returns>
        public int CancelCarWashReservationByYoyaku(string kaisyaCd, string tenpoCd, string yoyakuCd)
        {
            try
            {
                // 入力チェック
                int errorCheck = ErrorCheck(kaisyaCd, tenpoCd, DEFAULT_DD, DEFAULT_NO, yoyakuCd, DEFAULT_NO);
                if (errorCheck != 0)
                {
                    return errorCheck;
                }

                // 洗車リスト更新処理
                if (this.DbContext.CancelCarWashReservation.CancelCarWashReservationByYoyaku(kaisyaCd, tenpoCd, yoyakuCd) == 0)
                {
                    // 更新失敗
                    Log.Error(WebServiceUtil.ErrorTypeMessage.Update);
                    return int.Parse(WebServiceUtil.ErrorType.Update + "00");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                return int.Parse(WebServiceUtil.SystemError);
            }
            return 0;
        }

        /// <summary>
        /// 洗車予約キャンセル
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>終了コード</returns>
        public int CancelCarWashReservationByRaiten(string kaisyaCd, string tenpoCd, string rttCd)
        {
            try
            {
                // 入力チェック
                int errorCheck = ErrorCheck(kaisyaCd, tenpoCd, DEFAULT_DD, DEFAULT_NO, DEFAULT_NO, rttCd);
                if (errorCheck != 0)
                {
                    return errorCheck;
                }

                // 洗車リスト更新処理
                if (this.DbContext.CancelCarWashReservation.CancelCarWashReservationByRaiten(kaisyaCd, tenpoCd, rttCd) == 0)
                {
                    // 更新失敗
                    Log.Error(WebServiceUtil.ErrorTypeMessage.Update);
                    return int.Parse(WebServiceUtil.ErrorType.Update + "00");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                return int.Parse(WebServiceUtil.SystemError);
            }
            return 0;
        }

        /// <summary>
        /// 入力チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="washPlanDd">洗車計画日</param>
        /// <param name="washNo">洗車No</param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>終了コード</returns>
        private int ErrorCheck(string kaisyaCd, string tenpoCd, string washPlanDd, string washNo, string yoyakuCd, string rttCd)
        {
            int returnCode = 0;

            try
            {
                // 会社コードのチェック
                WebServiceUtil.CheckItemValue(kaisyaCd, KAISYA_CD_CODE, WebServiceUtil.ItemType.MANDATORY, KAISYA_CD_SIZE, WebServiceUtil.ValueType.OTHER);
                if (kaisyaCd.Length != KAISYA_CD_SIZE)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Length + KAISYA_CD_CODE, WebServiceUtil.ErrorTypeMessage.Length);
                }

                // 店舗コードのチェック
                WebServiceUtil.CheckItemValue(tenpoCd, TENPO_CD_CODE, WebServiceUtil.ItemType.MANDATORY, TENPO_CD_SIZE, WebServiceUtil.ValueType.OTHER);
                if (tenpoCd.Length != TENPO_CD_SIZE)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Length + TENPO_CD_CODE, WebServiceUtil.ErrorTypeMessage.Length);
                }

                // 洗車計画日のチェック
                WebServiceUtil.CheckItemValue(washPlanDd, WASHPLAN_DD_CODE, WebServiceUtil.ItemType.MANDATORY, WASHPLAN_DD_SIZE, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);
                try
                {
                    DateTime.Parse(washPlanDd.Substring(0, 4) + "/" + washPlanDd.Substring(4, 2) + "/" + washPlanDd.Substring(6, 2));
                }
                catch
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Type + WASHPLAN_DD_CODE, WebServiceUtil.ErrorTypeMessage.Type);
                }
                if (washPlanDd.Length != WASHPLAN_DD_SIZE)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Length + WASHPLAN_DD_CODE, WebServiceUtil.ErrorTypeMessage.Length);
                }

                // 洗車Noのチェック
                WebServiceUtil.CheckItemValue(washNo, WASH_NO_CODE, WebServiceUtil.ItemType.MANDATORY, WASH_NO_SIZE, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

                // 予約IDのチェック
                WebServiceUtil.CheckItemValue(yoyakuCd, YOYAKU_CD_CODE, WebServiceUtil.ItemType.MANDATORY, YOYAKU_CD_SIZE, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);

                // 来店通知IDのチェック
                WebServiceUtil.CheckItemValue(rttCd, RTT_CD_CODE, WebServiceUtil.ItemType.MANDATORY, RTT_CD_SIZE, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);
            }
            catch (WebServiceException wse)
            {
                Log.Error(wse.Message);
                Log.Error(wse.StackTrace);
                returnCode = int.Parse(wse.ResultCode);
            }

            return returnCode;
        }
#endif
        #endregion メソッド
    }

}
