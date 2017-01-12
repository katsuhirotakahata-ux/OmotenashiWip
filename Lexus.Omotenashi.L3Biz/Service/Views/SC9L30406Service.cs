using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.Common;

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;



namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private ISC9L30406Service _SC9L30406 = null;

        public ISC9L30406Service SC9L30406
        {
            get { return _SC9L30406 ?? (_SC9L30406 = new SC9L30406Service(this)); }
        }
    }
    #endregion
}


namespace Lexus.Omotenashi.L3Biz.Service.Views
{

    /// <summary>
    /// 動作選択サービス
    /// </summary>
    public class SC9L30406Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30406Service
    {

        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30406";

        private enum DBMode : int
        {
            DB_INSERT = 0,
            DB_UPDATE = 1
        }
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public SC9L30406Service(L3ServiceContext serviceContext)
            : base(serviceContext)
        {

        }
        #endregion

        #region メソッド

        /// <summary>
        /// 顧客・車両No情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来客通知ID</param>
        /// <param name="prevParkingArea">移動元駐車場コード</param>
        /// <param name="nextParkingArea">移動先駐車場コード</param>
        /// <param name="tanmatuID">端末コード</param>
        /// <returns></returns>
        public SC9L30406Model GetViewInfo(string kaisyaCd, string tenpoCd, decimal vclCd, string prevParkingArea, string nextParkingArea)
        {
            return null;
            //Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, tanmatuID));

            //// 入力チェック
            //if (Util.IsNullOrEmpty(cdKaisya, true) ||
            //    Util.IsNullOrEmpty(cdTenpo, true) ||
            //    Util.IsNullOrEmpty(tanmatuID, true) ||
            //    Util.IsNullOrEmpty(cdRtt, true) ||
            //    Util.IsNullOrEmpty(prevParkingArea, true) ||
            //    Util.IsNullOrEmpty(nextParkingArea, true))
            //{
            //    Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, tanmatuID, ReturnCode.ERR_ARG, cdRtt));
            //    return new SC9L30406Model()
            //    {
            //        Result = ReturnCode.ERR_ARG
            //        //SearchResult = new SC9L30406SearchResult()
            //    };
            //}

            //var ret = new SC9L30406Model();
            //try
            //{
            //    // 顧客・車両Noを検索
            //    Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, tanmatuID, FUNC_ID + "-GetViewInfo"));
            //    DataTable dt = this.DbContext.ISC9L30406.GetViewInfo(cdKaisya, cdTenpo, cdRtt, prevParkingArea, nextParkingArea, tanmatuID);
            //    Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, tanmatuID, FUNC_ID + "-GetViewInfo"));

            //    // DataTableから詰め替える
            //    var ResultData = new SC9L30406SearchResult();
            //    if (dt.Rows.Count >= 1)
            //    {
            //        CommonUtil.SetDTOValueFromDataTable(ResultData, dt);
            //    }
            //    else
            //    {
            //        ret.Result = ReturnCode.ERR_NOT_EXISTS;
            //        return ret;
            //    }

            //    var ckey = new CommonKey();
            //    ckey.KaisyaCd = cdKaisya;
            //    ckey.TenpoCd = cdTenpo;
            //    //ResultData.CD_PREV_PARKINGAREA = prevParkingArea;
            //    //ResultData.CD_NEXT_PARKINGAREA = nextParkingArea;
            //    ret.CKey = ckey;
            //    ret.CdRtt = int.Parse(cdRtt);
            //    ret.SearchResult = ResultData;
            //    ret.Result = ReturnCode.SUCCESS;


            //}
            //catch (Exception ex)
            //{
            //    Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, tanmatuID, ReturnCode.ERR_SEQUENCE, ex));
            //    return new SC9L30406Model()
            //    {
            //        Result = ReturnCode.ERR_SEQUENCE,
            //        SearchResult = new SC9L30406SearchResult()
            //    };
            //}

            //Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, tanmatuID));
            //return ret;
        }



        ///// <summary>
        ///// 車両移動登録
        ///// </summary>
        ///// <param name="commonKey">共通キー</param>
        ///// <param name="kaisoCar">回送指示車両情報</param>
        ///// <returns></returns>
        //public int VehicleMove(string cdKaisya, string cdTenpo, string cdRtt, string idoumoto, string idousaki, string tanmatuID)
        //{
        //    DBMode dbMode = DBMode.DB_INSERT;

        //    // DB更新
        //    DbTransaction txn = null;
        //    // 現在時刻の取得
        //    DateTime dtNow = DateTime.Now;

        //    Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, tanmatuID));

        //    // NULLチェック
        //    if (Util.IsNullOrEmpty(cdKaisya) ||
        //        Util.IsNullOrEmpty(cdTenpo) ||
        //        Util.IsNullOrEmpty(cdRtt) ||
        //        Util.IsNullOrEmpty(idoumoto) ||
        //        Util.IsNullOrEmpty(idousaki) ||
        //        Util.IsNullOrEmpty(tanmatuID))
        //    {
        //        //Log.Error(
        //        //    LogUtil.CreateArgErrMsg(
        //        //    FUNC_ID,
        //        //    tanmatuID,
        //        //    ReturnCode.ERR_ARG,
        //        //    commonKey,
        //        //    kaisoCar));
        //        return ReturnCode.ERR_ARG;
        //    }

        //    try
        //    {
        //        //DB接続
        //        DbContext.Connection.Open();

        //        var user = "TestUser";    // TODO: ユーザー名取得元未定のため暫定値

        //        //車両ステータス情報の取得 (TVWL306T)
        //        Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, tanmatuID, FUNC_ID + "-VehicleMove"));
        //        DataTable dt = this.DbContext.ISC9L30406ResultList.GetViewInfo(cdKaisya, cdTenpo, cdRtt, tanmatuID);
        //        Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, tanmatuID, FUNC_ID + "-VehicleMove"));

        //        // DataTableから詰め替える
        //        var ResultSyaryoStatus = new SyaryoStatusDTO(FUNC_ID, user);
        //        if (dt.Rows.Count >= 1)
        //        {
        //            Util.SetDTOValueFromDataTable(ResultSyaryoStatus, dt);

        //            //データありの場合は更新
        //            dbMode = DBMode.DB_UPDATE;
        //            ResultSyaryoStatus.CdParkingArea = idousaki;
        //            ResultSyaryoStatus.CdKsnsya = user;
        //            ResultSyaryoStatus.CdKsnkino = FUNC_ID;
        //        }
        //        else
        //        { 
        //            //データなしの場合は登録
        //            dbMode = DBMode.DB_INSERT;
        //            ResultSyaryoStatus.CdKaisya = cdKaisya;
        //            ResultSyaryoStatus.CdTenpo = cdTenpo;
        //            ResultSyaryoStatus.CdRtt = int.Parse(cdRtt);
        //            ResultSyaryoStatus.CdParkingArea = idousaki;
        //            ResultSyaryoStatus.CdSttsWork = ""; //todo:要確認
        //            ResultSyaryoStatus.KbSttsKaiso = DBConst.KaisoStatus.SIJINASHI;
        //            ResultSyaryoStatus.KbZaiten = DBConst.VehicleZaitenKbn.ZAITEN;  //todo:要確認
        //            ResultSyaryoStatus.CdPaNousya = ""; //todo:要確認
        //            ResultSyaryoStatus.CdTanmatu = tanmatuID;
        //            ResultSyaryoStatus.DtSakusei = dtNow;
        //            ResultSyaryoStatus.DtKosin = dtNow;
        //            ResultSyaryoStatus.CdSksisya = user;
        //            ResultSyaryoStatus.CdKsnsya = user;
        //            ResultSyaryoStatus.CdSksikino = FUNC_ID;
        //            ResultSyaryoStatus.CdKsnkino = FUNC_ID;
        //        }


        //        //トランザクション開始
        //        txn = DbContext.Connection.BeginTransaction();

        //        //車両ステータスの更新/登録
        //        LogUtil.SqlTraceTimeStart(FUNC_ID, tanmatuID, ResultSyaryoStatus.TableName + (dbMode == DBMode.DB_INSERT ? "-Insert":"-UpDate"));
        //        if (dbMode == DBMode.DB_UPDATE)
        //        {
        //            DbContext.Update<SyaryoStatusDTO>(ResultSyaryoStatus, false, txn);
        //        }
        //        else if (dbMode == DBMode.DB_INSERT)
        //        {
        //            DbContext.Insert<SyaryoStatusDTO>(ResultSyaryoStatus, false, txn);
        //        }
        //        LogUtil.SqlTraceTimeEnd(FUNC_ID, tanmatuID, ResultSyaryoStatus.TableName + (dbMode == DBMode.DB_INSERT ? "-Insert" : "-UpDate"));

        //        //車両移動履歴の最大シーケンス番号取得
        //        Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, tanmatuID, FUNC_ID + "-VehicleMove"));
        //        int MaxSyaroIdo = this.DbContext.ISC9L30406ResultList.GetMaxSeqNo(cdKaisya, cdTenpo, cdRtt, txn) + 1;
        //        Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, tanmatuID, FUNC_ID + "-VehicleMove"));

        //        //車両移動履歴情報をセット
        //        var ResultSyaroIdo = new SyaryoIdoRirekiDTO(FUNC_ID, user);
        //        ResultSyaroIdo.CdKaisya = cdKaisya;
        //        ResultSyaroIdo.CdTenpo = cdTenpo;
        //        ResultSyaroIdo.CdRtt = int.Parse(cdRtt);
        //        ResultSyaroIdo.NoIdouSeq = MaxSyaroIdo;
        //        ResultSyaroIdo.CdParkingArea = idousaki;    //移動後の駐車エリア
        //        ResultSyaroIdo.DtNyujyo = DateTime.Now;
        //        ResultSyaroIdo.CdTanmatu = tanmatuID;
        //        ResultSyaroIdo.DtSakusei = dtNow;
        //        ResultSyaroIdo.DtKosin = dtNow;
        //        ResultSyaroIdo.CdSksisya = user;
        //        ResultSyaroIdo.CdKsnsya = user;
        //        ResultSyaroIdo.CdSksikino = FUNC_ID;
        //        ResultSyaroIdo.CdKsnkino = FUNC_ID;

        //        // 車両移動履歴テーブルへ登録
        //        LogUtil.SqlTraceTimeStart(FUNC_ID, tanmatuID, ResultSyaroIdo.TableName + "-Insert");
        //        var count = DbContext.Insert<SyaryoIdoRirekiDTO>(ResultSyaroIdo, false, txn);
        //        LogUtil.SqlTraceTimeEnd(FUNC_ID, tanmatuID, ResultSyaroIdo.TableName + "-Insert");

        //        //コミット
        //        txn.Commit();

        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(LogUtil.CreateDbErrMsg(FUNC_ID, tanmatuID, ex));
        //        if (txn != null)
        //            txn.Rollback();
        //        return ReturnCode.ERR_DB_UPDATE;
        //    }

        //    Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, tanmatuID));
        //    return ReturnCode.SUCCESS;
        //}

        ///// <summary>
        ///// 車両移動
        ///// </summary>
        ///// <param name="cdKaisya"></param>
        ///// <param name="cdTenpo"></param>
        ///// <param name="cdRtt"></param>
        ///// <param name="idoumoto"></param>
        ///// <param name="idousaki"></param>
        ///// <param name="tanmatuID"></param>
        ///// <returns></returns>
        //public int MoveVehicle(string cdKaisya, string cdTenpo, string cdRtt, string idoumoto, string idousaki, string tanmatuID)
        //{ 
        //    Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, tanmatuID));

        //    // 入力チェック
        //    if (Util.IsNullOrEmpty(cdRtt, true))
        //    {
        //        Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, tanmatuID, cdRtt));
        //        return ReturnCode.ERR_VALUE;
        //    }

        //    var ret = new SC9L30406Model();
        //    try
        //    {
        //        // 顧客・車両Noを検索
        //        Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, tanmatuID, FUNC_ID + "-GetViewInfo"));

        //        DataTable dt = this.DbContext.ISC9L30406ResultList.GetViewInfo(cdKaisya, cdTenpo, cdRtt, tanmatuID);

        //        Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, tanmatuID, FUNC_ID + "-GetViewInfo"));

        //        // DataTableから詰め替える
        //        var ResultData = new SC9L30406SearchResult();
        //        if (dt.Rows.Count >= 1)
        //        {
        //            Util.SetDTOValueFromDataTable(ResultData, dt);
        //        }
        //        ret.SearchResult = ResultData;
        //        ret.Result = (int)RetCode.SUCCESS;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(LogUtil.CreateSequenceErrMsg(FUNC_ID, tanmatuID, (int)RetCode.ERR_SEQUENCE, ex));
        //        return ReturnCode.ERR_SEQUENCE;
        //    }

        //    Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, tanmatuID));
        //    return ReturnCode.SUCCESS;
        // }


        #endregion
    }
}
