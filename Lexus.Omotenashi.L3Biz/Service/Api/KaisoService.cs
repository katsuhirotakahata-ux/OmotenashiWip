using System;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private IKaisoService _kaiso = null;
        public IKaisoService kaiso
        {
            get { return _kaiso ?? (_kaiso = new KaisoService(this)); }
        }
    }
    #endregion

    #region 引数クラス
    /// <summary>
    /// 回送指示クラス
    /// </summary>
    public class KaisoSijiInfo
    {
        /// <summary>
        /// 車両ＩＤ
        /// </summary>
        public decimal vclId { get; set; }

        /// <summary>
        /// 来店通知ＩＤ
        /// </summary>
        public decimal? rttId { get; set; }

        /// <summary>
        /// 回送指示区分
        /// </summary>
        public string operationKb { get; set; }

        /// <summary>
        /// 回送元駐車エリアコード
        /// </summary>
        public string prevParkingArea { get; set; }

        /// <summary>
        /// 回送先駐車エリアコード
        /// </summary>
        public string nextParkingArea { get; set; }   

    }
    /// <summary>
    /// 回送応対クラス
    /// </summary>
    public class KaisoAnswerInfo
    {
        /// <summary>
        /// 車両ＩＤ
        /// </summary>
        public decimal vclId { get; set; }

        /// <summary>
        /// 来店通知ＩＤ
        /// </summary>
        public decimal? rttCd { get; set; }

        /// <summary>
        /// 回送指示区分
        /// </summary>
        public string operationKb { get; set; }

        /// <summary>
        /// 応対社員コード
        /// </summary>
        public string syainCd { get; set; }

    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class KaisoService : BaseService<L3ServiceContext, L3DbAccessContext>, IKaisoService
    {
        #region 変数/定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30601";

        /// <summary>
        /// 回送指示区分
        /// </summary>
        public class OperationKb {

            /// <summary>
            /// 回送指示
            /// </summary>
            public const string SIJI = "0";

            /// <summary>
            /// 回送指示取消
            /// </summary>
            public const string SIJI_CANCEL = "1";

            /// <summary>
            /// 回送指示応対
            /// </summary>
            public const string SIJI_ANSWER = "2";

            /// <summary>
            /// 回送指示応対取消
            /// </summary>
            public const string SIJI_ANSWER_CANCEL = "3";
        }

        /// <summary>
        /// 回送応対エラーコード
        /// </summary>
        public enum RetAnswerCode { 
            OK = 0,
            Regist_SijiNone = 1,
            Regist_Accepted = 2,
            Cancel_AcceptedNone = 3,
            Cancel_SyainUnMatch = 4
        }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public KaisoService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 回送指示 登録/取消
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="Data"></param>
        /// <returns></returns>
        public int SetKaisoSiji(CommonKey ck, KaisoSijiInfo Siji)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Set Begin. kaisyaCd:{0}, tenpoCd:{1}, vclId:{2}, rttCd:{3}, operationKb:{4}, prevParkingArea:{5}, nextParkingArea:{6}"
                                              , ck.KaisyaCd, ck.TenpoCd, Siji.vclId, Siji.rttId, Siji.operationKb, Siji.prevParkingArea, Siji.nextParkingArea));

            // 入力チェック
            if (Util.IsNullOrEmpty(ck.KaisyaCd))          // 会社コード
                throw new ArgumentException("Argment Err (" + FUNC_ID + " KaisyaCd)");
            if (Util.IsNullOrEmpty(Siji.operationKb))     // 指示区分チェック(null Or Empty)
                throw new ArgumentException("Argment Err (" + FUNC_ID + " operationKb)");
            if (IsKaisoSiji(Siji.operationKb) == false)   // 指示区分チェック
                throw new ArgumentException("Argment Err (" + FUNC_ID + " operationKb：" + Siji.operationKb + ")");

            // 回送指示時には回送駐車エリアコード
            if (Siji.operationKb == OperationKb.SIJI)
            {
                if (Util.IsNullOrEmpty(Siji.prevParkingArea))
                    throw new ArgumentException("Argment Err (" + FUNC_ID + " prevParkingArea)");
                if (Util.IsNullOrEmpty(Siji.nextParkingArea))
                    throw new ArgumentException("Argment Err (" + FUNC_ID + " nextParkingArea)");
            }

            string strSiji = "";
            string strSijiHistory = "";
            switch (Siji.operationKb)
            { 
                case OperationKb.SIJI:        // 回送指示
                    strSiji = L3Constant.DB.KB_KAISOST.SIJI_DOING;
                    strSijiHistory = L3Constant.DB.KB_KSSIJI.SIJI_REGIST;
                    break;
                case OperationKb.SIJI_CANCEL:  // 回送キャンセル
                    strSiji = L3Constant.DB.KB_KAISOST.NONE;
                    strSijiHistory = L3Constant.DB.KB_KSSIJI.SIJI_CANCEL;
                    break;
            }

            DateTime nowTime = DateTime.Now;

            // 車両ステータス更新
            int cnt = this.DbContext.kaiso.SetKaisoSiji(ck.KaisyaCd, Siji.vclId, strSiji, Siji.prevParkingArea, Siji.nextParkingArea, nowTime);
            if (cnt == 0)
            {
                throw new ApplicationException("DB Update Err (SC9L30601 SetKaisoSiji KaisyaCd:" + ck.KaisyaCd
                                                                                  + " vclId:" + Siji.vclId
                                                                                  + " siji:" + strSiji
                                                                                  + " prevParkingArea:" + Util.GetStringNullOrValue(Siji.prevParkingArea)
                                                                                  + " nextParkingArea:" + Util.GetStringNullOrValue(Siji.nextParkingArea));
            }

            // 回送指示履歴追加 (※履歴はシーケンス定義を使用するので件数チェックはしない)
            this.DbContext.kaiso.SetKaisoSijiHistory(ck.KaisyaCd, ck.TenpoCd, Siji.vclId, Siji.rttId, strSijiHistory, Siji.prevParkingArea, Siji.nextParkingArea, nowTime);

            Log.Trace(string.Format("Set End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 回送指示時にターゲットとする区分値
        /// </summary>
        /// <param name="Siji"></param>
        /// <returns></returns>
        private bool IsKaisoSiji(string Siji)
        {
            bool ret = true;
            switch (Siji)
            {
                case OperationKb.SIJI:        // 回送指示登録
                case OperationKb.SIJI_CANCEL:  // 回送指示取消
                    break;
                default:                      // 処理パターン無し：パラメータエラー
                    ret = false;
                    break;
            }
            return ret;
        }

        /// <summary>
        /// 回送応対 登録/取消
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="Data"></param>
        /// <returns></returns>
        public int SetKaisoAnswer(CommonKey ck, KaisoAnswerInfo Siji)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Set Begin. kaisyaCd:{0}, tenpoCd:{1}, vclId:{2}, rttCd:{3}, operationKb:{4}, syainCd:{5}"
                                              , ck.KaisyaCd, ck.TenpoCd, Siji.vclId, Siji.rttCd, Siji.operationKb, Siji.syainCd));

            // 入力チェック
            if (Util.IsNullOrEmpty(ck.KaisyaCd))　　　         // 会社コード
                throw new ArgumentException("Argment Err (" + FUNC_ID + " KaisyaCd)");
            if (Util.IsNullOrEmpty(Siji.syainCd))              // 社員コード
                throw new ArgumentException("Argment Err (" + FUNC_ID + " syainCd)");
            if (Util.IsNullOrEmpty(Siji.operationKb))          // 指示区分チェック(null Or Empty)
                throw new ArgumentException("Argment Err (" + FUNC_ID + " operationKb)");
            if (IsKaisoAnswerSiji(Siji.operationKb) == false)  // 指示区分チェック
                throw new ArgumentException("Argment Err (" + FUNC_ID + " operationKb：" + Siji.operationKb + ")");


            // 回送指示情報取得
            AC9L30601_DTO dto = this.DbContext.kaiso.GetKaisoInfo(ck.KaisyaCd, Siji.vclId);

            string strSiji = "";
            string strSijiHistory = "";
            switch (Siji.operationKb)
            {
                case OperationKb.SIJI_ANSWER:                // 回送応対登録
                    
                    // 指示無し
                    if (dto.dtKaisoSiji == null)
                        return KaisoAnswerErr(ck.KaisyaCd, Siji.vclId, "KaisoSiji SijiNone Err", RetAnswerCode.Regist_SijiNone);

                    // 応対済み
                    if (string.IsNullOrEmpty(dto.cdKaisoSyain) == false)
                        return KaisoAnswerErr(ck.KaisyaCd, Siji.vclId, "KaisoSiji AcceptComp Err", RetAnswerCode.Regist_Accepted);

                    // DB登録パラメータ
                    strSiji = L3Constant.DB.KB_KAISOST.ANSWER_DOING;
                    strSijiHistory = L3Constant.DB.KB_KSSIJI.ANSWER_REGIST;

                    break;
                case OperationKb.SIJI_ANSWER_CANCEL:          // 回送応対取消

                    // 応対なし
                    if (string.IsNullOrEmpty(dto.cdKaisoSyain))
                        return KaisoAnswerErr(ck.KaisyaCd, Siji.vclId, "KaisoSijiAnswer AcceptNone Err", RetAnswerCode.Cancel_AcceptedNone);

                    // 社員コード不一致
                    if (Siji.syainCd.Equals(dto.cdKaisoSyain) == false)
                        return KaisoAnswerErr(ck.KaisyaCd, Siji.vclId, "KaisoSijiAnswer SyainUnMatch Err", RetAnswerCode.Cancel_SyainUnMatch);

                    // DB登録パラメータ
                    strSiji = L3Constant.DB.KB_KAISOST.SIJI_DOING;
                    strSijiHistory = L3Constant.DB.KB_KSSIJI.ANSWER_CANCEL;

                    break;
            }

            // 車両ステータス更新
            int cnt = this.DbContext.kaiso.SetKaisoAnswer(ck.KaisyaCd, Siji.vclId, strSiji, Siji.syainCd);
            if (cnt == 0)
            {
                throw new ApplicationException("DB Update Err (SC9L30601 SetKaisoAnswer KaisyaCd:" + ck.KaisyaCd
                                                                                    + " vclId:" + Siji.vclId
                                                                                    + " siji:" + strSiji
                                                                                    + " syainCd:" + Util.GetStringNullOrValue(Siji.syainCd));
            }

            // 回送指示履歴追加 (※履歴はシーケンス定義を使用するので件数チェックはしない)
            KaisoHistoryT_DTO KhDto = new KaisoHistoryT_DTO(FUNC_ID, UserId);
            KhDto.CdKaisya = ck.KaisyaCd;                  // 会社コード
            KhDto.CdTenpo = ck.TenpoCd;                    // 店舗コード
            KhDto.CdVehicle = Siji.vclId;                  // 車両ＩＤ
            KhDto.CdRtt = Siji.rttCd;                      // 来店通知ＩＤ
            KhDto.KbKaisoSiji = strSijiHistory;            // 指示区分
            KhDto.CdKaisoOrgParking = dto.cdOrgParking;    // 回送元駐車場エリアコード
            KhDto.CdKaisoDstParking = dto.cdDstParking;    // 回送先駐車場エリアコード
            KhDto.DtKaisoSiji = dto.dtKaisoSiji;           // 回送指示時間
            KhDto.CdKaisoSyain = Siji.syainCd;             // 応対社員コード
            this.DbContext.kaiso.SetKaisoAnswerHistory(KhDto);

            Log.Trace(string.Format("Set End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return (int)RetAnswerCode.OK;
        }

        /// <summary>
        /// 回送指示応答時にターゲットとする区分値
        /// </summary>
        /// <param name="Siji"></param>
        /// <returns></returns>
        private bool IsKaisoAnswerSiji(string Siji) 
        {
            bool ret = true;
            switch (Siji)
            {
                case OperationKb.SIJI_ANSWER:               // 回送応対登録
                case OperationKb.SIJI_ANSWER_CANCEL:         // 回送応対取消
                    break;
                default:                                   // 処理パターン無し：パラメータエラー
                    ret = false;
                    break;
            }
            return ret;
        }

        /// <summary>
        /// 回送応答エラーログ出力
        /// </summary>
        /// <param name="errMsg"></param>
        /// <param name="errCode"></param>
        /// <returns></returns>
        private int KaisoAnswerErr(string KaisyaCd, decimal vclId, string errMsg, RetAnswerCode errCode)
        {
            int ret = (int)errCode;

            string logMsg = string.Format(errMsg + " kaisya:{0} vcl:{1} errCode:{2}", KaisyaCd, ((int)vclId).ToString(), ret.ToString());
            Log.Error(LogUtil.CreateCommonMsg(FUNC_ID, UserId, logMsg));

            return ret;
        }

        #endregion

    }
}
