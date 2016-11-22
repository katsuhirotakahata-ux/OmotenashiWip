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
        public int SetInitStatus(string kaisyaCd, string tenpoCd, int rttCd, int cstmrCd)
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
        public int DelVisitor(string kaisyaCd, string tenpoCd, int rttCd, int[] cstmrCd)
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
            for (int i = 0; i < cstmrCd.Length; i++ )
            {
                int cnt = 0;
                cnt = DelUpdateVisitor(kaisyaCd, tenpoCd, rttCd, cstmrCd[i]);
                
            }

            //TODO 顔写真登録を呼び出す
            var set = SetMainChipCustomer(kaisyaCd, tenpoCd, rttCd);
            if(set == 0)
                //TODO 顔写真登録をを呼び出して戻り値が失敗の場合記述

                Log.Info(string.Format("DelVisitor End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }
        
        private int DelUpdateVisitor(string kaisyaCd, string tenpoCd, int rttCd, int cstmrCd)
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
            return ret;
        }

        /// <summary>
        /// メインチップに表示する顧客の顔写真情報を登録する //TODO 2016/11/21 未実装
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public int SetMainChipCustomer(string kaisyaCd, string tenpoCd, int rttCd)
        {
            Log.Info(string.Format("SetPicture Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}"
                                  , kaisyaCd, tenpoCd, rttCd));
            var watch = Stopwatch.StartNew();
            var ret = (int)ErrCode.OK;
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            
            //SQL呼び出し
            List<OC9L00213DTO> list = new List<OC9L00213DTO>();
            list = GetCstmr(rttCd);
            if(list.Count >= 1){
                for (int i = 0; i < list.Count; i++ )
                {
                    
                }
            }

            //SQL呼び出し
            
            //SQL呼び出し


            Log.Info(string.Format("SetPicture End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }


        private List<OC9L00213DTO> GetCstmr(int rttCd)
        {
            List<OC9L00213DTO> getDate = new List<OC9L00213DTO>();
            SqlTraceLog(LogDiv.SQL_START, "GetCstmr");

            getDate = this.DbContext.VisitorRepository.GetCstmrDate(rttCd);
            
            if (getDate.Count == 0)
                throw new ApplicationException("DB Select Err (AC9L30312 GetCstmr " + " RttCd:" + rttCd.ToString());
            SqlTraceLog(LogDiv.SQL_END, "GetCstmr");
            return getDate;
        }

        private List<OC9L00213DTO> MinZokugara(string zokugaraKb, DateTime sakuseiDt)
        {
            List<OC9L00213DTO> list = new List<OC9L00213DTO>();
            SqlTraceLog(LogDiv.SQL_START, "MinZokugara");
            list = this.DbContext.VisitorRepository.GetMinCstmr(zokugaraKb, sakuseiDt);
            if (list.Count == 0)
                throw new ApplicationException("DB Update Err (AC9L30312 MinZokugara " +
                                                         "パラメータ:" + "zokugaraKb:" + zokugaraKb +
                                                         " sakuseiDt:" + sakuseiDt);
            SqlTraceLog(LogDiv.SQL_END, "MinZokugara");
            return list;
        }

        ////private int GetPicture(int rttCd)
        //{
        //    SqlTraceLog(LogDiv.SQL_START, "DelUpdeatVisitor");
        //    var ret = this.DbContext.VisitorRepository.UpdateVisitorDel(kaisyaCd, tenpoCd, rttCd, cstmrCd);
        //    if (ret == 0)
        //        throw new ApplicationException("DB Update Err (AC9L30312 DelUpdeatVisitor " +
        //                                                 "パラメータ:" + "kaisyaCd:" + kaisyaCd +
        //                                                 " tenpoCd:" + tenpoCd +
        //                                                 " RttCd:" + rttCd.ToString() +
        //                                                 " cstmrCd:" + cstmrCd.ToString());
        //    SqlTraceLog(LogDiv.SQL_END, "DelUpdeatVisitor");
        //    return ret;
        //}

        //private int GetPicture(int rttCd)
        //{
        //    SqlTraceLog(LogDiv.SQL_START, "DelUpdeatVisitor");
        //    var ret = this.DbContext.VisitorRepository.UpdateVisitorDel(kaisyaCd, tenpoCd, rttCd, cstmrCd);
        //    if (ret == 0)
        //        throw new ApplicationException("DB Update Err (AC9L30312 DelUpdeatVisitor " +
        //                                                 "パラメータ:" + "kaisyaCd:" + kaisyaCd +
        //                                                 " tenpoCd:" + tenpoCd +
        //                                                 " RttCd:" + rttCd.ToString() +
        //                                                 " cstmrCd:" + cstmrCd.ToString());
        //    SqlTraceLog(LogDiv.SQL_END, "DelUpdeatVisitor");
        //    return ret;
        //}

        //TODO 下記は使用不可

        /// <summary>
        /// 来店者ステータスに新規レコード作成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        //private void InsertVisitorStatus(CommonKey ck, ReceptionInfo arg, DateTime now, DbTransaction txn)
        //{
        //    var insertData = new VisitorTenpoInfoT_DTO(FUNC_ID, UserId);
        //    //insertData.CdKaisya = ck.KaisyaCd;
        //    //insertData.CdTenpo = ck.TenpoCd;
        //    insertData.CdRtt = arg.RttCd;
        //    //insertData.CdTarea = L3Constant.DB.KB_TAREA.ACCEPT_COMP;
        //    //insertData.KbZaiten = L3Constant.DB.KB_ZAITEN.STAY;

        //    Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-InsertVisitorStatus"));
        //    DbContext.Insert<VisitorTenpoInfoT_DTO>(insertData, false, DbContext.TransactionHolder.Transaction);
        //    Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-InsertVisitorStatus"));
        //}

        /// <summary>
        /// 呈茶ステータスに新規レコード作成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="seq">連番</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        //private void InsertTeicyaStatus(CommonKey ck, ReceptionInfo arg, int seq, DateTime now, DbTransaction txn)
        //{
        //    var insertData = new VisitorStatusT_DTO(FUNC_ID, UserId);
        //    insertData.CdKaisya = ck.KaisyaCd;
        //    insertData.CdTenpo = ck.TenpoCd;
        //    insertData.CdRtt = arg.RttCd;
        //    //insertData.NuSeq = seq;
        //    //insertData.KbTsiji = L3Constant.DB.KB_TSIJI.NONE;

        //    Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-InsertTeicyaStatus"));
        //    DbContext.Insert<VisitorStatusT_DTO>(insertData, false, DbContext.TransactionHolder.Transaction);
        //    Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-InsertTeicyaStatus"));
        //}

        /// <summary>
        /// 車両ステータステーブルに新規レコード作成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        //private void InsertSyaryoStatus(CommonKey ck, ReceptionInfo arg, DateTime now, DbTransaction txn)
        //{
        //    //var insertData = new TVWL306T_DTO(FUNC_ID, UserId);
        //    ////insertData.CdKaisya = ck.KaisyaCd;
        //    ////insertData.CdTenpo = ck.TenpoCd;
        //    //insertData.CdRtt = arg.RttCd;
        //    //insertData.CdParkingArea = arg.VisitVehicleInfo.PareaCd;
        //    //insertData.CdSttsWork = L3Constant.DB.CD_STTSWORK.WAIT;
        //    ////insertData.KbZaiten = L3Constant.DB.KB_ZAITEN.STAY;
        //    //insertData.KbSttsKaiso = L3Constant.DB.KB_KAISOST.NONE;

        //    //Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-InsertSyaryoStatus"));
        //    //DbContext.Insert<TVWL306T_DTO>(insertData, false, txn);
        //    //Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-InsertSyaryoStatus"));
        //}

        /// <summary>
        /// 車両移動履歴テーブルに新規レコード作成
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="arg">受付情報データクラス</param>
        /// <param name="now">現在時刻</param>
        /// <param name="txn">トランザクション</param>
        //private void InsertSyaryoIdoRirekiStatus(CommonKey ck, ReceptionInfo arg, DateTime now, DbTransaction txn)
        //{
        //    //var insertData = new TVWL307T_DTO(FUNC_ID, UserId);
        //    ////insertData.CdKaisya = ck.KaisyaCd;
        //    ////insertData.CdTenpo = ck.TenpoCd;
        //    //insertData.CdRtt = arg.RttCd;
        //    //insertData.NoIdouSeq = FIRST_SEQ_NO;
        //    //insertData.CdParkingArea = arg.VisitVehicleInfo.PareaCd;
        //    //insertData.DtNyujyo = arg.VisitVehicleInfo.AdmissionDateTime;

        //    //Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, insertData.TableName + "-InsertSyaryoIdoRirekiStatus"));
        //    //DbContext.Insert<TVWL307T_DTO>(insertData, false, txn);
        //    //Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, insertData.TableName + "-InsertSyaryoIdoRirekiStatus"));
        //}
                
       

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
            switch (logdiv) {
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
