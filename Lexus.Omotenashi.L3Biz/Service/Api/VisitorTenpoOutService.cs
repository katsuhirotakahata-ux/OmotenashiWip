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
        private IVisitorTenpoOutService _visitorTenpoOut = null;
        public IVisitorTenpoOutService visitorTenpoOut
        {
            get { return _visitorTenpoOut ?? (_visitorTenpoOut = new VisitorTenpoOutService(this)); }
        }
    }
    #endregion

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

        ///// <summary>
        ///// 顧客ID
        ///// </summary>
        //public int[] CstmrCd { get; set; }   

       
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
            Log.Info(string.Format("Set Begin. kaisyaCd:{0}, tenpoCd:{1}, registOutside.ExistKbn:{2}"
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
            string strchipKbn = string.Empty;
            decimal customerID = 0M;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, visitor.TableName + String.Format("-Update(退店区分={0})", registOutside.ExistKbn)));

            // 退店区分が　0　の場合
            if (registOutside.ExistKbn == KB_TAITEN.CANCEL)
            {
                //===退店取消===
                // 来店者/店内情報テーブルの更新
                SqlTraceLog(LogDiv.SQL_START, "SetCancelTaiten");
                count = this.DbContext.visitorTenpoOut.SetCancelTaiten(visitor, registOutside.ChipNo);
                SqlTraceLog(LogDiv.SQL_END, "SetCancelTaiten");
                if (count == 0)
                {
                    throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.SetCancelTaiten "
                                                        + " visitor.CdKaisya:" + visitor.CdKaisya
                                                        + " visitor.CdTenpo:" + visitor.CdTenpo
                                                        + " visitor.CdRtt:" + visitor.CdRtt.ToString()
                                                        + " registOutside.ChipNo:" + registOutside.ChipNo.ToString());
                }

                // 退店取消対象の顧客ID取得
                SqlTraceLog(LogDiv.SQL_START, "GetTargetCustomer");
                customerID = this.DbContext.visitorTenpoOut.GetTargetCustomer(ck.KaisyaCd, ck.TenpoCd, registOutside.RttCd, registOutside.ChipNo);
                SqlTraceLog(LogDiv.SQL_END, "GetTargetCustomer");
                if (customerID == 0)
                {
                    //0件の場合はError
                    throw new ApplicationException("DB  Value Err (SC9L30319 visitorTenpoOut.GetTargetCustomer "
                                                        + " visitor.CdKaisya:" + visitor.CdKaisya
                                                        + " visitor.CdTenpo:" + visitor.CdTenpo
                                                        + " visitor.CdRtt:" + visitor.CdRtt.ToString()
                                                        + " registOutside.ChipNo:" + registOutside.ChipNo.ToString());
                }

                // 呈茶履歴より対象顧客の呈茶履歴を取得
                DateTime dtTeicya = new DateTime();
                string cdDrink = string.Empty;
                SqlTraceLog(LogDiv.SQL_START, "GetTargetCustomerTeicyaRireki");
                int teicyacount = DbContext.visitorTenpoOut.GetTargetCustomerTeicyaRireki(visitor, customerID, ref dtTeicya, ref cdDrink);
                SqlTraceLog(LogDiv.SQL_END, "GetTargetCustomerTeicyaRireki");
                //if (teicyacount == 0)
                //{
                //    //0件の場合はError
                //    throw new ApplicationException("DB  Value Err (SC9L30319 visitorTenpoOut.GetTargetCustomerTeicyaRireki "
                //                                        + " visitor.CdKaisya:" + visitor.CdKaisya
                //                                        + " visitor.CdTenpo:" + visitor.CdTenpo
                //                                        + " visitor.CdRtt:" + visitor.CdRtt.ToString()
                //                                        + " customerID:" + customerID.ToString());
                //}

                //ドリンクIDが"00"である場合、又は該当する呈茶履歴レコードが存在しない場合
                if (cdDrink.Equals("00") || teicyacount == 0)
                {
                    // 来店者/同伴者ステータステーブルの更新
                    SqlTraceLog(LogDiv.SQL_START, "ClearTeicya");
                    count = DbContext.visitorTenpoOut.ClearTeicya(visitor, customerID, dtTeicya, cdDrink, teicyacount);
                    SqlTraceLog(LogDiv.SQL_END, "ClearTeicya");
                    if (count == 0)
                    {
                        throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.ClearTeicya "
                                                            + " visitor.CdKaisya:" + visitor.CdKaisya
                                                            + " visitor.CdTenpo:" + visitor.CdTenpo
                                                            + " visitor.CdRtt:" + visitor.CdRtt.ToString()
                                                            + " customerID:" + customerID.ToString()
                                                            + " dtTeicya:" + dtTeicya.ToString()
                                                            + " cdDrink:" + cdDrink
                                                            + " teicyacount:" + teicyacount.ToString()
                                                            );
                    }
                }

            }
            // 退店区分が　1　の場合
            else if (registOutside.ExistKbn == KB_TAITEN.REGISTER)
            {
                // ===退店登録===
                // 対象チップの区分取得
                SqlTraceLog(LogDiv.SQL_START, "GetChipKbn");
                strchipKbn = this.DbContext.visitorTenpoOut.GetChipKbn(visitor, registOutside.ChipNo);
                SqlTraceLog(LogDiv.SQL_END, "GetChipKbn");
                switch (strchipKbn)
                {
                    case L3Constant.DB.KB_RCHIP.PARENT:
                        // チップ区分:1 チップ退店
                        SqlTraceLog(LogDiv.SQL_START, "SetTaiten");
                        count = this.DbContext.visitorTenpoOut.SetTaiten(visitor, strchipKbn, registOutside.ChipNo);
                        SqlTraceLog(LogDiv.SQL_END, "SetTaiten");
                        if (count == 0)
                        {
                            //更新0件の場合はError
                            throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.SetTaiten "
                                                                + " visitor.CdKaisya:" + visitor.CdKaisya
                                                                + " visitor.CdTenpo:"  + visitor.CdTenpo
                                                                + " visitor.CdRtt:"    + visitor.CdRtt.ToString());
                        }
                        break;

                    case L3Constant.DB.KB_RCHIP.CHILD:
                        // チップ区分:2 チップ退店
                        SqlTraceLog(LogDiv.SQL_START, "SetTaiten");
                        count = this.DbContext.visitorTenpoOut.SetTaiten(visitor, strchipKbn, registOutside.ChipNo);
                        SqlTraceLog(LogDiv.SQL_END, "SetTaiten");
                        if (count == 0)
                        {
                            //更新0件の場合はError
                            throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.SetTaiten "
                                                                + " visitor.CdKaisya:"     + visitor.CdKaisya
                                                                + " visitor.CdTenpo:"      + visitor.CdTenpo
                                                                + " visitor.CdRtt:"        + visitor.CdRtt.ToString()
                                                                + " registOutside.ChipNo:" + registOutside.ChipNo.ToString());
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

                //退店登録した退店通知IDに紐付く顧客全ての呈茶情報をクリア
                SqlTraceLog(LogDiv.SQL_START, "ClearTeicya");
                count = this.DbContext.visitorTenpoOut.ClearTeicya(visitor,strchipKbn, customerID);
                SqlTraceLog(LogDiv.SQL_END, "ClearTeicya");
                //if (count == 0)
                //{
                //    //更新0件の場合はError
                //    throw new ApplicationException("DB  Update Err (SC9L30319 visitorTenpoOut.ClearTeicya "
                //                                        + " visitor.CdKaisya:" + visitor.CdKaisya
                //                                        + " visitor.CdTenpo:"  + visitor.CdTenpo
                //                                        + " visitor.CdRtt:"    + visitor.CdRtt.ToString());
                //}
            }
            

            // 予約ステータス変更API実行
            var l0context = new L0ServiceContext(ServiceContext.ProgramId, ServiceContext);
            if (registOutside.ExistKbn == KB_TAITEN.REGISTER)
            {
                l0context.ReservationsCustomer.Leave(registOutside.RttCd);
            }
            else if (registOutside.ExistKbn == KB_TAITEN.CANCEL)
            {
                l0context.ReservationsCustomer.LeaveCancel(registOutside.RttCd);
            }


            //Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, visitor.TableName + String.Format("-Update(退店区分={0})", registOutside.ExistKbn)));
            Log.Info(string.Format("Set End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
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
