using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0Biz.Service
{

    public class VisitorService : BaseService<L0ServiceContext, L0DbAccessContext>, IVisitorService
    {

        #region コンストラクタ
        public VisitorService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }

        public enum ErrCode
        {
            OK = 0                            /* Errなし                    */
        }


        #endregion

        #region メソッド

        /// <summary>
        /// 受付後、人・車管理で必要な情報を作成する //TODO 2016/11/21 復元をお願い致します。
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>終了コード</returns>
        public int SetInitStatus(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            Log.Info(string.Format("SetInitStatus Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}"
                                   , kaisyaCd, tenpoCd, rttCd, cstmrCd));
            var watch = Stopwatch.StartNew();
            var ret = (int)ErrCode.OK;
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");


            DateTime now = DateTime.Now; // 現在時刻

            //// 来店者情報を作成
            //if (arg.VisitorInfo != null)
            //{
            //    // 来店者ステータスに新規レコード作成
            //    InsertVisitorStatus(ck, arg, now, txn);

            //    // 呈茶ステータスに来店者の数だけ新規レコード作成
            //    for (var seq = 1; seq <= arg.VisitorInfo.VisitorCount; seq++)
            //    {
            //        InsertTeicyaStatus(ck, arg, seq, now, txn);
            //    }
            //}

            //// 車両情報を作成
            //if (arg.VisitVehicleInfo != null)
            //{
            //    // 車両ステータステーブルに新規レコード作成
            //    InsertSyaryoStatus(ck, arg, now, txn);

            //    // 車両移動履歴テーブルに新規レコード作成
            //    InsertSyaryoIdoRirekiStatus(ck, arg, now, txn);
            //}

            Log.Info(string.Format("SetInitStatus End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;

        }

        /// <summary>
        /// 来店者単位でデータを削除する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        /// <returns></returns>
        public int DelVisitor(string kaisyaCd, string tenpoCd, decimal rttCd, decimal[] cstmrCd)
        {
            var ret = (int)ErrCode.OK;
            Log.Info(string.Format("DelVisitor Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, CstmrCd:{3}"
                                   , kaisyaCd, tenpoCd, rttCd, cstmrCd));
            var watch = Stopwatch.StartNew();
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            //顧客IDの数だけループ開始
            for (int i = 0; i < cstmrCd.Length; i++)
            {
                DelUpdateVisitor(kaisyaCd, tenpoCd, rttCd, cstmrCd[i]);
            }

            // 顔写真登録を呼び出す
            ret = SetMainChipCustomer(kaisyaCd, tenpoCd, rttCd);

            Log.Info(string.Format("DelVisitor End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }

        /// <summary>
        /// 来店者削除 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        private void DelUpdateVisitor(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "DelUpdateVisitor");
            var ret = this.DbContext.VisitorRepository.UpdateVisitorDel(kaisyaCd, tenpoCd, rttCd, cstmrCd);
            if (ret == 0)
                throw new ApplicationException("DB Update Err (AC9L30312 DelUpdateVisitor " +
                                                         "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                         " tenpoCd:" + tenpoCd +
                                                         " RttCd:" + rttCd.ToString() +
                                                         " cstmrCd:" + cstmrCd.ToString());
            SqlTraceLog(LogDiv.SQL_END, "DelUpdateVisitor");
        }

        /// <summary>
        /// メインチップに表示する顧客の顔写真情報を登録する 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public int SetMainChipCustomer(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            Log.Info(string.Format("SetMainChipCustomer Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}"
                                  , kaisyaCd, tenpoCd, rttCd));
            var watch = Stopwatch.StartNew();
            var ret = (int)ErrCode.OK;
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            //来店客情報取得 
            List<VisitorCustomerInfoDTO> list = GetAllCustomer(rttCd);

            if (list.Count >= 0)
            {
                //来店者情報_最少の続柄で顧客IDを更新
                SetNearCustomer(kaisyaCd, tenpoCd, rttCd, list[0].cstmrCd);
            }
            else
            {
                //来店者情報_メインチップ更新
                SetMainCustomer(kaisyaCd, tenpoCd, rttCd);
            }

            Log.Info(string.Format("SetMainChipCustomer End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }

        /// <summary>
        /// 来店客情報取得
        /// </summary>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        private List<VisitorCustomerInfoDTO> GetAllCustomer(decimal rttCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "GetAllCustomer");
            List<VisitorCustomerInfoDTO> getDate = this.DbContext.VisitorRepository.GetCustomerData(rttCd);
            SqlTraceLog(LogDiv.SQL_END, "GetAllCustomer");
            return getDate;
        }

        /// <summary>
        /// 来店者情報_最少の続柄で顧客IDを更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="cstmrCd"></param>
        private void SetNearCustomer(string kaisyaCd, string tenpoCd, decimal rttCd, decimal cstmrCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "SetNearCustomer");
            var ret = this.DbContext.VisitorRepository.UpdateNearCustomer(kaisyaCd, tenpoCd, rttCd, cstmrCd);
            if (ret == 0)
                throw new ApplicationException("DB Update Err (AC9L30312 SetNearCustomer " +
                                                         " パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                         " tenpoCd:" + tenpoCd +
                                                         " rttCd:" + rttCd.ToString() +
                                                         " cstmrCd:" + cstmrCd.ToString());
            SqlTraceLog(LogDiv.SQL_END, "SetNearCustomer");
        }

        /// <summary>
        /// 来店者情報_メインチップ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        private void SetMainCustomer(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            SqlTraceLog(LogDiv.SQL_START, "SetMainCustomer");
            var ret = this.DbContext.VisitorRepository.UpdateMainChipCustomer(kaisyaCd, tenpoCd, rttCd);
            if (ret == 0)
                throw new ApplicationException("DB Update Err (AC9L30312 SetMainCustomer " +
                                                         "パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                         " tenpoCd:" + tenpoCd +
                                                         " RttCd:" + rttCd.ToString());
            SqlTraceLog(LogDiv.SQL_END, "SetMainCustomer");
        }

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

        #endregion
    }
}
