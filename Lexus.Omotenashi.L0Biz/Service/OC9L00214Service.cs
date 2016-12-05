using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class OC9L00214Service : BaseService<L0ServiceContext, L0DbAccessContext>, IOC9L00214Service
    {
        public OC9L00214Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #region 定数
        public const string funcId = "OC9L00215";
        public enum LogDiv
        {
            SQL_START = 0,
            SQL_END
        }
        #endregion

        /// <summary>
        /// 作業状況を取得する
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="rtt"></param>
        /// <returns></returns>
        public OC9L00214Model GetWorkStatus(string CdKaisya, string CdTenpo, decimal rttId)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. CdKaisya:{0}, CdTenpo:{1}, rttId:{2} ", CdKaisya, CdTenpo, rttId));

            OC9L00214Model ret = new OC9L00214Model();
            ret.CdKaisya = CdKaisya;
            ret.CdTenpo = CdTenpo;
            ret.rttCd = rttId;

            // 会社コードエラー
            if (String.IsNullOrEmpty(CdKaisya))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // 店舗コードエラー
            if (String.IsNullOrEmpty(CdTenpo))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // 作業状況を取得
            string dbaccess = "GetCustomerDetailsWorkStatus";
            SqlTraceLog(LogDiv.SQL_START, dbaccess);
            OC9L00214DTO rData = this.DbContext.OC9L00214.GetCustomerDetailsWorkStatus(CdKaisya, CdTenpo, rttId);
            SqlTraceLog(LogDiv.SQL_END, dbaccess);

            ret.SetRepositoryDto(rData);
            
            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ret;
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
            string msg = "機能ID:" + funcId + ", ユーザID:" + UserId;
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
