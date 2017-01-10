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
    public class KaisoSiji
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
        public class operationKb {

            /// <summary>
            /// 回送指示
            /// </summary>
            public const string Siji = "0";

            /// <summary>
            /// 回送指示取消
            /// </summary>
            public const string SijiCancel = "1";

            /// <summary>
            /// 回送指示応対
            /// </summary>
            public const string SijiAnswer = "2";

            /// <summary>
            /// 回送指示応対取消
            /// </summary>
            public const string SijiAnswerCancel = "3";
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
        /// 回送指示/取消登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="Data"></param>
        /// <returns></returns>
        public int SetKaisoSiji(CommonKey ck, KaisoSiji Siji)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Set Begin. kaisyaCd:{0}, tenpoCd:{1}, vclId:{2}, rttCd:{3}, operationKb:{4}, prevParkingArea:{5}, nextParkingArea:{6}"
                                              , ck.KaisyaCd, ck.TenpoCd, Siji.vclId, Siji.rttId, Siji.operationKb, Siji.prevParkingArea, Siji.nextParkingArea));

            // 入力チェック
            if (Util.IsNullOrEmpty(ck.KaisyaCd))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " KaisyaCd)");
            if (Util.IsNullOrEmpty(Siji.operationKb))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " operationKb)");

            // 回送指示時には回送駐車エリアコード
            if (Siji.operationKb == operationKb.Siji)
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
                case operationKb.Siji:        // 回送指示
                    strSiji = L3Constant.DB.KB_KAISOST.SIJI_DOING;
                    strSijiHistory = L3Constant.DB.KB_KSSIJI.SIJI_REGIST;
                    break;
                case operationKb.SijiCancel:  // 回送キャンセル
                    strSiji = L3Constant.DB.KB_KAISOST.NONE;
                    strSijiHistory = L3Constant.DB.KB_KSSIJI.SIJI_CANCEL;
                    break;
                default:                      // 処理パターン無し：パラメータエラー
                    throw new ArgumentException("Argment Err (" + FUNC_ID + " operationKb："+ Siji.operationKb + ")");
            }

            DateTime nowTime = DateTime.Now;

            // 車両ステータス更新
            int cnt = this.DbContext.kaiso.SetKaisoSiji(ck.KaisyaCd, Siji.vclId, strSiji, Siji.prevParkingArea, Siji.nextParkingArea, nowTime);
            if (cnt == 0)
            {
                throw new ApplicationException("DB  Update Err (SC9L30601 SetKaisoSiji KaisyaCd:" + ck.KaisyaCd
                                                                                   + " vclId:" + Siji.vclId
                                                                                   + " siji:" + strSiji
                                                                                   + " prevParkingArea:" + (Siji.prevParkingArea == null ? "null" : Siji.prevParkingArea)
                                                                                   + " nextParkingArea:" + (Siji.nextParkingArea == null ? "null" : Siji.nextParkingArea));
            }

            // 回送指示履歴追加
            cnt = this.DbContext.kaiso.SetKaisoSijiHistory(ck.KaisyaCd, ck.TenpoCd, Siji.vclId, Siji.rttId, strSijiHistory, Siji.prevParkingArea, Siji.nextParkingArea, nowTime);
            if (cnt == 0)
            {
                throw new ApplicationException("DB  Update Err (SC9L30601 SetKaisoSijiHistory KaisyaCd:" + ck.KaisyaCd
                                                                                          + " TenpoCd:" + ck.TenpoCd
                                                                                          + " vclId:" + Siji.vclId
                                                                                          + " rttId:" + Siji.rttId
                                                                                          + " siji:" + strSiji
                                                                                          + " prevParkingArea:" + (Siji.prevParkingArea == null ? "null" : Siji.prevParkingArea)
                                                                                          + " nextParkingArea:" + (Siji.nextParkingArea == null ? "null" : Siji.nextParkingArea));
            }

            Log.Trace(string.Format("Set End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ReturnCode.SUCCESS;
        }
        #endregion

    }
}
