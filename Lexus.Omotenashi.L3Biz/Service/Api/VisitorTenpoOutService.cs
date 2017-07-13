using System;
using System.Diagnostics;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region 引数クラス
    /// <summary>
    /// 退店登録クラス
    /// </summary>
    public class RegistOutside
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal RttCd { get; set; }

        /// <summary>
        /// 退店区分
        /// （0：取消、1：登録）
        /// </summary>
        public string ExistKbn { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }   

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal CstmrCd { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        public string kbRChip { get; set; }   

    }
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class VisitorTenpoOutService : BaseService<L3ServiceContext, L3DbAccessContext>, IVisitorTenpoOutService
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "AC9L30319";

        /// <summary>
        /// 退店区分
        /// </summary>
        public static class KB_TAITEN
        {
            /// <summary>
            /// 取消
            /// </summary>
            public const string CANCEL = "0";

            /// <summary>
            /// 登録
            /// </summary>
            public const string REGISTER = "1";
        }

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        
        
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VisitorTenpoOutService(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public int Set(CommonKey ck, RegistOutside registOutside)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Set Begin. kaisyaCd:{0}, tenpoCd:{1}, registOutside.ExistKbn:{2}"
                        , ck.KaisyaCd, ck.TenpoCd, registOutside.ExistKbn));


            // 入力チェック
            if (ck == null)
                throw new ArgumentException("Argment Err (" + FUNC_ID + " CommonKey)");
            if (Util.IsNullOrEmpty(ck.KaisyaCd))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " KaisyaCd)");
            if (Util.IsNullOrEmpty(ck.TenpoCd))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " TenpoCd)");
            if (registOutside == null)
                throw new ArgumentException("Argment Err (" + FUNC_ID + " registOutside)");
            if (Util.IsNullOrEmpty(registOutside.ExistKbn))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " ExistKbn)");

            // 来店者/同伴者ステータスの生成、情報設定
            var visitor = new VisitorStatusT_DTO(FUNC_ID, UserId);
            visitor.CdKaisya = ck.KaisyaCd;
            visitor.CdTenpo = ck.TenpoCd;
            visitor.CdRtt = registOutside.RttCd;

            int count = 0;

            // 対象チップの区分取得
            SqlTraceLog(LogDiv.SQL_START, "GetChipKbn");
            string strchipKbn = this.DbContext.visitorTenpoOut.GetChipKbn(visitor, registOutside.ChipNo);
            SqlTraceLog(LogDiv.SQL_END, "GetChipKbn");

            // 退店区分が　0　の場合
            if (registOutside.ExistKbn == KB_TAITEN.CANCEL)
            {
                //===退店取消===
                // 来店者/店内情報テーブルの更新
                count = this.DbContext.visitorTenpoOut.SetCancelTaiten(visitor, registOutside.ChipNo);
                if (count == 0)
                {
                    throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.SetCancelTaiten "
                                                        + " visitor.CdKaisya:" + visitor.CdKaisya
                                                        + " visitor.CdTenpo:" + visitor.CdTenpo
                                                        + " visitor.CdRtt:" + visitor.CdRtt.ToString()
                                                        + " registOutside.ChipNo:" + registOutside.ChipNo.ToString());
                }

            }
            // 退店区分が　1　の場合
            else if (registOutside.ExistKbn == KB_TAITEN.REGISTER)
            {
                // ===退店登録===
                switch (strchipKbn)
                {
                    case L3Constant.DB.KB_RCHIP.PARENT:
                    case L3Constant.DB.KB_RCHIP.CHILD:
                        // チップ区分:1 チップ退店
                        count = this.DbContext.visitorTenpoOut.SetTaiten(visitor, strchipKbn, registOutside.ChipNo);
                        if (count == 0)
                        {
                            //更新0件の場合はError
                            throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.SetTaiten "
                                                                + " CdKaisya:" + visitor.CdKaisya
                                                                + " CdTenpo:"  + visitor.CdTenpo
                                                                + " CdRtt:" + visitor.CdRtt.ToString()
                                                                + " ChipNo:" + registOutside.ChipNo.ToString());
                        }
                        break;
                    default:
                        // 設定エラー
                        throw new ArgumentException("Argment Err (SC9L30319 visitorTenpoOut.ClearTeicya "
                                    + " visitor.CdKaisya:" + visitor.CdKaisya
                                    + " visitor.CdTenpo:" + visitor.CdTenpo
                                    + " visitor.CdRtt:" + visitor.CdRtt.ToString()
                                    + " registOutside.ChipNo:" + registOutside.ChipNo.ToString()
                                    );
                }
            }
            
            // 予約ステータス変更API実行
            if (strchipKbn == L3Constant.DB.KB_RCHIP.PARENT)
            {
                var l0context = new L0ServiceContext(ServiceContext.ProgramId, ServiceContext);
                switch (registOutside.ExistKbn)
                {
                    case KB_TAITEN.REGISTER:
                        l0context.ReservationsCustomer.Leave(registOutside.RttCd);
                        break;
                    case KB_TAITEN.CANCEL:
                        l0context.ReservationsCustomer.LeaveCancel(registOutside.RttCd);
                        break;
                }
            }

            Log.Trace(string.Format("Set End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ReturnCode.SUCCESS;
        }


        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public int Set(CommonParameter cp, RegistOutside registOutside)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Set Begin. kaisyaCd:{0}, tenpoCd:{1}, registOutside.ExistKbn:{2}"
                        , cp.cdKaisya, cp.cdTenpo, registOutside.ExistKbn));


            // 入力チェック
            if (cp == null)
                throw new ArgumentException("Argment Err (" + FUNC_ID + " CommonKey)");
            if (Util.IsNullOrEmpty(cp.cdKaisya))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " TenpoCd)");
            if (registOutside == null)
                throw new ArgumentException("Argment Err (" + FUNC_ID + " registOutside)");
            if (Util.IsNullOrEmpty(registOutside.ExistKbn))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " ExistKbn)");

            // 来店者/同伴者ステータスの生成、情報設定
            var visitor = new VisitorStatusT_DTO(FUNC_ID, UserId);
            visitor.CdKaisya = cp.cdKaisya;
            visitor.CdTenpo = cp.cdTenpo;
            visitor.CdRtt = registOutside.RttCd;

            int count = 0;

            // 対象チップの区分取得
            SqlTraceLog(LogDiv.SQL_START, "GetChipKbn");
            string strchipKbn = this.DbContext.visitorTenpoOut.GetChipKbn(visitor, registOutside.ChipNo);
            SqlTraceLog(LogDiv.SQL_END, "GetChipKbn");

            // 退店区分が　0　の場合
            if (registOutside.ExistKbn == KB_TAITEN.CANCEL)
            {
                //===退店取消===
                // 来店者/店内情報テーブルの更新
                var l0context = new L0ServiceContext(ServiceContext.ProgramId, ServiceContext);
                cp.GetSettingMaster(L3Constant.L03, l0context);
                var tAreaCd = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.LEAVE_CANCEL_AREA);
                count = this.DbContext.visitorTenpoOut.SetCancelTaiten(visitor, registOutside.ChipNo, tAreaCd);
                if (count == 0)
                {
                    throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.SetCancelTaitenToRC "
                                                        + " visitor.CdKaisya:" + visitor.CdKaisya
                                                        + " visitor.CdTenpo:" + visitor.CdTenpo
                                                        + " visitor.CdRtt:" + visitor.CdRtt.ToString()
                                                        + " registOutside.ChipNo:" + registOutside.ChipNo.ToString());
                }

            }
            // 退店区分が　1　の場合
            else if (registOutside.ExistKbn == KB_TAITEN.REGISTER)
            {
                // ===退店登録===
                switch (strchipKbn)
                {
                    case L3Constant.DB.KB_RCHIP.PARENT:
                    case L3Constant.DB.KB_RCHIP.CHILD:
                        // チップ区分:1 チップ退店
                        count = this.DbContext.visitorTenpoOut.SetTaiten(visitor, strchipKbn, registOutside.ChipNo);
                        if (count == 0)
                        {
                            //更新0件の場合はError
                            throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.SetTaiten "
                                                                + " visitor.CdKaisya:" + visitor.CdKaisya
                                                                + " visitor.CdTenpo:" + visitor.CdTenpo
                                                                + " visitor.CdRtt:" + visitor.CdRtt.ToString());
                        }
                        break;
                    default:
                        // 設定エラー
                        throw new ArgumentException("Argment Err (SC9L30319 visitorTenpoOut.ClearTeicya "
                                    + " visitor.CdKaisya:" + visitor.CdKaisya
                                    + " visitor.CdTenpo:" + visitor.CdTenpo
                                    + " visitor.CdRtt:" + visitor.CdRtt.ToString()
                                    + " registOutside.ChipNo:" + registOutside.ChipNo.ToString()
                                    );
                }
            }

            // 予約ステータス変更API実行
            if (strchipKbn == L3Constant.DB.KB_RCHIP.PARENT)
            {
                var l0context = new L0ServiceContext(ServiceContext.ProgramId, ServiceContext);
                switch (registOutside.ExistKbn)
                {
                    case KB_TAITEN.REGISTER:
                        l0context.ReservationsCustomer.Leave(registOutside.RttCd);
                        break;
                    case KB_TAITEN.CANCEL:
                        l0context.ReservationsCustomer.LeaveCancel(registOutside.RttCd);
                        break;
                }
            }

            Log.Trace(string.Format("Set End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns>終了コード</returns>
        public int SetTaiten(CommonParameter cp, RegistOutside ro)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Set Begin. kaisyaCd:{0}, tenpoCd:{1}, registOutside.ExistKbn:{2}", cp.cdKaisya, cp.cdTenpo, ro.ExistKbn));

            // 入力チェック
            if (cp == null)
                throw new ArgumentException("Argment Err (" + FUNC_ID + " CommonParameter)");
            if (Util.IsNullOrEmpty(cp.cdKaisya))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " KaisyaCd)");
            if (Util.IsNullOrEmpty(cp.cdTenpo))
                throw new ArgumentException("Argment Err (" + FUNC_ID + " TenpoCd)");
            if (ro == null)
                throw new ArgumentException("Argment Err (" + FUNC_ID + " registOutside)");

            if ((ro.kbRChip != L3Constant.DB.KB_RCHIP.PARENT) &&
                (ro.kbRChip != L3Constant.DB.KB_RCHIP.CHILD))
                throw new ArgumentException(string.Format("Argment Err (" + FUNC_ID + " kbRChip:{0})", ro.kbRChip));

            int ret = ReturnCode.SUCCESS;

            // 退店/退店キャンセル登録
            switch (ro.ExistKbn)
            {
                case KB_TAITEN.REGISTER:
                    // 退店登録
                    ret = this.SetTaiten(cp, ro.RttCd, ro.ChipNo, ro.kbRChip);
                    break;
                case KB_TAITEN.CANCEL:
                    // 退店登録
                    ret = this.SetTaitenCancel(cp, ro.RttCd, ro.ChipNo, ro.kbRChip);
                    break;
            }


            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="registOutside"></param>
        /// <returns></returns>
        private int SetTaiten(CommonParameter cp, decimal rttId, decimal chipNo, string kbRChip)
        {

            // 退店登録
            var visitor = new VisitorStatusT_DTO(FUNC_ID, UserId);
            visitor.CdKaisya = cp.cdKaisya;
            visitor.CdTenpo = cp.cdTenpo;
            visitor.CdRtt = rttId;
            int count = this.DbContext.visitorTenpoOut.SetTaiten(visitor, kbRChip, chipNo);
            if (count == 0)
            {
                //更新0件の場合はError
                throw new ApplicationException("DB Update Err (SC9L30319 visitorTenpoOut.SetTaiten "
                                                                     + " visitor.CdKaisya:" + visitor.CdKaisya
                                                                     + " visitor.CdTenpo:" + visitor.CdTenpo
                                                                     + " visitor.CdRtt:" + visitor.CdRtt.ToString());
            }

            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="registOutside"></param>
        /// <returns></returns>
        private int SetTaitenCancel(CommonParameter cp, decimal rttId, decimal chipNo, string kbRChip)
        {

            //===退店取消===
            var l0context = new L0ServiceContext(ServiceContext.ProgramId, ServiceContext);
            cp.GetSettingMaster(L3Constant.L03, l0context);
            var tAreaCd = cp.GetDbSettingVal(L3Constant.L03, L3Constant.CD_SETTING.LEAVE_CANCEL_AREA);

            // 退店キャンセル
            var visitor = new VisitorStatusT_DTO(FUNC_ID, UserId);
            visitor.CdKaisya = cp.cdKaisya;
            visitor.CdTenpo = cp.cdTenpo;
            visitor.CdRtt = rttId;
            int count = this.DbContext.visitorTenpoOut.SetCancelTaiten(visitor, chipNo, tAreaCd);
            if (count == 0)
            {
                throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.SetCancelTaitenToRC "
                                                    + " visitor.CdKaisya:" + visitor.CdKaisya
                                                    + " visitor.CdTenpo:" + visitor.CdTenpo
                                                    + " visitor.CdRtt:" + visitor.CdRtt.ToString()
                                                    + " registOutside.ChipNo:" + chipNo.ToString());
            }

            return ReturnCode.SUCCESS;
        }

        #endregion

        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string sqlName)
        {
            // 共通メッセージ
            string msg = "機能ID:" + (this.ProgramId == null ? "<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + sqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + sqlName + "]");
                    break;
            }
        }
        #endregion
    }
}
