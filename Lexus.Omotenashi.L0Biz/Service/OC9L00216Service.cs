using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class OC9L00216Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00216Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public OC9L00216Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #region 定数
        public enum ErrCode
        {
            OK = 0 /* Errなし */
        }

        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 呈茶実績画面の画面情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="rchipNo">チップNo</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        public OC9L00216Model GetTeicyaJissekiInfo(string kaisyaCd, string tenpoCd, decimal rttCd, int rchipNo)
        {

            var watch = Stopwatch.StartNew();

            Log.Info(string.Format("GetTeicyaJissekiInfo OC9L00216Service Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            OC9L00216Model model = new OC9L00216Model();

            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (OC9L00216:GetTeicyaJissekiInfo  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (OC9L00216:GetTeicyaJissekiInfo  CdTenpo)");

            // 呈茶マスタ情報の取得
            string dbaccess = "GetTeicyaMaster";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            List<OC9L00216DTO.OC9L00216_Drink_DTO> teicyaMaster = 
                DbContext.OC9L00216.GetTeicyaMaster(kaisyaCd, tenpoCd);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            // 来店者情報の取得
            dbaccess = "GetCustomerData";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            List<OC9L00216DTO.OC9L00216_Visitor_DTO> customerData = 
                DbContext.OC9L00216.GetCustomerData(kaisyaCd, tenpoCd, rttCd);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            // 座席情報の取得
            dbaccess = "GetMyLocation";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            OC9L00216DTO.OC9L00216_MyLocation_DTO seatData =
                DbContext.OC9L00216.GetMyLocation(kaisyaCd, tenpoCd, rttCd, rchipNo);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            // テーブルNoの取得
            dbaccess = "GetTableNo";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            List<OC9L00216DTO.OC9L00216_TableNo_DTO> tableList = 
                DbContext.OC9L00216.GetTableNo(kaisyaCd, tenpoCd, rttCd, rchipNo);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            // 結果の格納
            model.SetRepository(teicyaMaster, customerData, tableList, seatData);
            model.Result = (int)ErrCode.OK;

            Log.Info(string.Format("GetTeicyaJissekiInfo OC9L00216Service End. elapsed:{0}"
                , watch.Elapsed.ToString("s'.'ffff")));
            return model;
        }

        /// <summary>
        /// 呈茶リストの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>呈茶実績登録画面モデル</returns>
        public OC9L00216Model GetTeicyaList(string kaisyaCd, string tenpoCd)
        {
            var watch = Stopwatch.StartNew();

            Log.Info(string.Format("GetTeicyaJissekiInfo OC9L00216Service Begin. kaisyaCd:{0}, tenpoCd:{1}"
                        , kaisyaCd, tenpoCd));

            OC9L00216Model model = new OC9L00216Model();

            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (OC9L00216:GetTeicyaJissekiInfo  kaisyaCd)");

            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (OC9L00216:GetTeicyaJissekiInfo  CdTenpo)");

            // 呈茶マスタ情報の取得
            string dbaccess = "GetTeicyaMaster";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            List<OC9L00216DTO.OC9L00216_Drink_DTO> teicyaMaster =
                DbContext.OC9L00216.GetTeicyaMaster(kaisyaCd, tenpoCd);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            // 結果の格納
            model.SetRepository(teicyaMaster, null, null, null);
            model.Result = (int)ErrCode.OK;

            Log.Info(string.Format("GetTeicyaJissekiInfo OC9L00216Service End. elapsed:{0}"
                , watch.Elapsed.ToString("s'.'ffff")));
            return model;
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
