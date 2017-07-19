using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class CreateReservationService : BaseService<L0ServiceContext, L0DbAccessContext>, ICreateReservationService
    {
        public CreateReservationService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        /// <summary>
        /// 項目コード：会社コード
        /// </summary>
        private const string KAISYA_CD_CODE = "001";

        /// <summary>
        /// 項目コード：店舗コード
        /// </summary>
        private const string TENPO_CD_CODE = "002";

        /// <summary>
        /// 項目コード：予約年月日
        /// </summary>
        private const string YOYAKU_DT_CODE = "003";

        /// <summary>
        /// 項目コード：予約時間
        /// </summary>
        private const string YOTEI_TM_CODE = "004";

        /// <summary>
        /// 項目コード：来店目的コード
        /// </summary>
        private const string MOKUTEKI_CD_CODE = "005";

        /// <summary>
        /// 項目コード：入出庫区分
        /// </summary>
        private const string NYUSYUKKO_CD_CODE = "006";

        /// <summary>
        /// 項目コード：車両ID
        /// </summary>
        private const string VCL_CD_CODE = "007";

        /// <summary>
        /// 項目コード：顧客ID
        /// </summary>
        private const string CSTMR_CD_CODE = "008";

        /// <summary>
        /// 項目サイズ：会社コード
        /// </summary>
        private const int KAISYA_CD_SIZE = 2;

        /// <summary>
        /// 項目サイズ：店舗コード
        /// </summary>
        private const int TENPO_CD_SIZE = 3;

        /// <summary>
        /// 項目サイズ：予約年月日
        /// </summary>
        private const int YOYAKU_DT_SIZE = 8;

        /// <summary>
        /// 項目サイズ：予約時間
        /// </summary>
        private const int YOTEI_TM_SIZE = 4;

        /// <summary>
        /// 項目サイズ：来店目的コード
        /// </summary>
        private const int MOKUTEKI_CD_SIZE = 2;

        /// <summary>
        /// 項目サイズ：入出庫区分
        /// </summary>
        private const int NYUSYUKKO_CD_SIZE = 2;

        /// <summary>
        /// 項目サイズ：車両ID
        /// </summary>
        private const int VCL_CD_SIZE = 10;

        /// <summary>
        /// 項目サイズ：顧客ID
        /// </summary>
        private const int CSTMR_CD_SIZE = 10;

        /// <summary>
        /// 登録します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時間</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="nyusyukkoCd">入出庫区分</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>終了コード</returns>
        public int CreateReservation(string kaisyaCd, string tenpoCd, string yoyakuDt, string yoteiTm, string mokutekiCd, string nyusyukkoCd, decimal vclCd, decimal cstmrCd)
        {
            // 入出庫区分がnullの場合、空文字に置き換える
            if (nyusyukkoCd == null)
            {
                nyusyukkoCd = string.Empty;
            }

            try
            {
                // 入力チェック
                int errorCheck = ErrorCheck(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd);
                if (errorCheck != 0)
                {
                    return errorCheck;
                }

                // DBチェック(顧客基本)
                if (this.DbContext.CreateReservation.CheckClient(cstmrCd) < 1)
                {
                    // 顧客情報が存在しない
                    return int.Parse(WebServiceUtil.ErrorType.Existence + CSTMR_CD_CODE.Substring(1, 2));
                }

                // DBチェック(来店予定リスト)
                if (this.DbContext.CreateReservation.CheckReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd) != 0)
                {
                    // 既にデータが存在する
                    return int.Parse(WebServiceUtil.ErrorType.Duplicate + "00");
                }

                // eケアフラグの設定
                string extecareKb = "0";
                DateTime date = DateTime.Parse(yoyakuDt.Substring(0, 4) + "/" + yoyakuDt.Substring(4, 2) + "/" + yoyakuDt.Substring(6, 2)).AddMonths(-6);
                DateTime lastDate = DbContext.CustomerDetails.GetLastEnterTheShedDate(vclCd, cstmrCd);
                if (date < lastDate)
                {
                    date = lastDate;
                }
                var eCareList = ServiceContext.ECareService.GetECareList(kaisyaCd, tenpoCd, vclCd, cstmrCd);
                if (eCareList.Count > 0)
                {
                    extecareKb = "1";
                }

                // 登録処理
                if (this.DbContext.CreateReservation.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd, extecareKb) == 0)
                {
                    // 登録に失敗
                    return int.Parse(WebServiceUtil.ErrorType.Update + "00");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Log.Error(ex.StackTrace);
                return int.Parse(WebServiceUtil.SystemError);
            }

            // 正常終了
            return 0;
        }

        /// <summary>
        /// 入力チェックをします。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時間</param>
        /// <param name="mokutekiCd">来店目的コード</param>
        /// <param name="nyusyukkoCd">入出庫区分</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>終了コード</returns>
        private int ErrorCheck(string kaisyaCd, string tenpoCd, string yoyakuDt, string yoteiTm, string mokutekiCd, string nyusyukkoCd, decimal vclCd, decimal cstmrCd)
        {
            int returnCode = 0;

            try
            {
                WebServiceUtil.CheckItemValue(kaisyaCd, KAISYA_CD_CODE, WebServiceUtil.ItemType.MANDATORY, KAISYA_CD_SIZE, WebServiceUtil.ValueType.OTHER);
                if (kaisyaCd.Length != KAISYA_CD_SIZE)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Length + KAISYA_CD_CODE, WebServiceUtil.ErrorTypeMessage.Length);
                }
                WebServiceUtil.CheckItemValue(tenpoCd, TENPO_CD_CODE, WebServiceUtil.ItemType.MANDATORY, TENPO_CD_SIZE, WebServiceUtil.ValueType.OTHER);
                if (tenpoCd.Length != TENPO_CD_SIZE)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Length + TENPO_CD_CODE, WebServiceUtil.ErrorTypeMessage.Length);
                }
                WebServiceUtil.CheckItemValue(yoyakuDt, YOYAKU_DT_CODE, WebServiceUtil.ItemType.MANDATORY, YOYAKU_DT_SIZE, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);
                try
                {
                    DateTime.Parse(yoyakuDt.Substring(0, 4) + "/" + yoyakuDt.Substring(4, 2) + "/" + yoyakuDt.Substring(6, 2));
                }
                catch
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Type + YOYAKU_DT_CODE, WebServiceUtil.ErrorTypeMessage.Type);
                }
                if (yoyakuDt.Length != YOYAKU_DT_SIZE)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Length + YOYAKU_DT_CODE, WebServiceUtil.ErrorTypeMessage.Length);
                }
                WebServiceUtil.CheckItemValue(yoteiTm, YOTEI_TM_CODE, WebServiceUtil.ItemType.MANDATORY, YOTEI_TM_SIZE, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);
                if (yoteiTm.Length != YOTEI_TM_SIZE)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Length + YOTEI_TM_CODE, WebServiceUtil.ErrorTypeMessage.Length);
                }
                WebServiceUtil.CheckItemValue(mokutekiCd, MOKUTEKI_CD_CODE, WebServiceUtil.ItemType.MANDATORY, MOKUTEKI_CD_SIZE, WebServiceUtil.ValueType.OTHER);
                if (mokutekiCd.Length != MOKUTEKI_CD_SIZE)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Length + MOKUTEKI_CD_CODE, WebServiceUtil.ErrorTypeMessage.Length);
                }
                WebServiceUtil.CheckItemValue(nyusyukkoCd, NYUSYUKKO_CD_CODE, WebServiceUtil.ItemType.OPTIONAL, NYUSYUKKO_CD_SIZE, WebServiceUtil.ValueType.OTHER);
                if (nyusyukkoCd.Length > 0 && nyusyukkoCd.Length < NYUSYUKKO_CD_SIZE)
                {
                    throw new WebServiceException(WebServiceUtil.ErrorType.Length + NYUSYUKKO_CD_CODE, WebServiceUtil.ErrorTypeMessage.Length);
                }
                WebServiceUtil.CheckItemValue(vclCd.ToString(), VCL_CD_CODE, WebServiceUtil.ItemType.MANDATORY, VCL_CD_SIZE, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);
                WebServiceUtil.CheckItemValue(cstmrCd.ToString(), CSTMR_CD_CODE, WebServiceUtil.ItemType.MANDATORY, CSTMR_CD_SIZE, WebServiceUtil.ValueType.HALFWIDTHNUMBERS);
            }
            catch(WebServiceException wse)
            {
                returnCode = int.Parse(wse.ResultCode);
            }

            return returnCode;
        }
    }
}