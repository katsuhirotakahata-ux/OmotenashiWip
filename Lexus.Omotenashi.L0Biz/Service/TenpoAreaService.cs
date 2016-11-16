using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Web.Management;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class TenpoAreaService : BaseService<L0ServiceContext, L0DbAccessContext>, ITenpoAreaService
    {

        #region コンストラクタ
        public TenpoAreaService(L0ServiceContext serviceContext)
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
        #endregion

        #region メソッド

        /// <summary>
        /// 店内エリアの情報を登録する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="ChipNo"></param>
        /// <param name="TAreaCd"></param>
        /// <param name="TableNo"></param>
        /// <returns></returns>
        public void SetTenpoAreaInfo(string kaisyaCd, string tenpoCd, int RttCd, int ChipNo, string TAreaCd, string TableNo)
        {
            string dbaccess = "";

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("SetTenpoAreaInfo Begin. kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, ChipNo:{3}, TAreaCd:{4}, TableNo:{5}"
                                    , kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo));

            // 必須項目エラー
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (AC9L30325 kaisyaCd)");
            }

            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (AC9L30325 tenpoCd)");
            }

            dbaccess = "UpdateVisitorTable";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            int cnt = this.DbContext.VisitorTable.UpdateVisitorTable(kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);
            if (cnt <= 0){
                throw new ApplicationException("DB Update Err (AC9L30325 " + dbaccess + 
                                 string.Format(" kaisyaCd:{0}, tenpoCd:{1}, rttCd:{2}, ChipNo:{3}, TAreaCd:{4}, TableNo:{5} )",
                                               kaisyaCd, tenpoCd, RttCd, ChipNo, TAreaCd, TableNo));
            }

            Log.Info(string.Format("SetTenpoAreaInfo End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
        }

        #region "ログ出力"
        /// <summary>
        /// Sqlログ出力
        /// </summary>
        /// <param name="logdiv"></param>
        /// <param name="SqlName"></param>
        private void SqlTraceLog(LogDiv logdiv, string SqlName)
        {
            // 共通メッセージ
            string msg = (this.ProgramId == null ? "機能ID:<null>" : this.ProgramId) + ", ユーザID:" + UserId;
            switch (logdiv)
            {
                case LogDiv.SQL_START:
                    Log.Trace(msg + ",Sql Start [" + SqlName + "]");
                    break;
                case LogDiv.SQL_END:
                    Log.Trace(msg + ",Sql End   [" + SqlName + "]");
                    break;
            }
        }
        #endregion
        #endregion
    }
}