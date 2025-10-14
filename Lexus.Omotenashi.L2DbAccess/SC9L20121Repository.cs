using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L2DbAccess.Interface;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// SC9L20121_来店通知履歴のデータアクセスクラス
    /// </summary>
    class SC9L20121Repository : BaseRepository, ISC9L20121Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20121Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetRaitenInfoList(string kaisyaCd, string tenpoCd, string tuutiDt)
        {
            DataTable dt = new DataTable();
            
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T201.CD_RTT");
                sql.AppendLine("     , T203.MJ_SHASIN");
                sql.AppendLine("     , TO_CHAR(T201.DT_KENTI,'hh24:mi') AS DT_KENTI");
                sql.AppendLine("     , M201.MJ_GKAMERANM");
                sql.AppendLine("     , T201.KJ_RIKUSIM");
                sql.AppendLine("     , T201.KB_NOSYASYU");
                sql.AppendLine("     , T201.CD_NOGYOTAI");
                sql.AppendLine("     , T201.NO_NOSEIRI");
                sql.AppendLine("     , T201.MJ_VCLPICNM");
                sql.AppendLine("     , T202.MJ_SYASYU");
                sql.AppendLine("     , T202.CD_COLOR");
                sql.AppendLine("     , T202.MJ_COLOR");
                sql.AppendLine("     , T203.KN_MEIGIME");
                sql.AppendLine("     , T203.KJ_MEIGIME");
                sql.AppendLine("     , CASE WHEN T204.CD_RTT IS NULL THEN '0' else '1' END AS FLG_YYK");
                sql.AppendLine("     , T204.CD_MOKUTEKI");
                sql.AppendLine("     , T204.MJ_MOKUTEKI");
                sql.AppendLine("     , T204.MJ_KATUDO");
                sql.AppendLine("     , T204.MJ_DAISHA");
                sql.AppendLine("     , T204.MJ_ITI");
                sql.AppendLine("     , T203.KJ_TNTSC");
                sql.AppendLine("     , T203.KJ_TNTSV");
                sql.AppendLine("     , T203.MJ_KONYUTENPO");
                sql.AppendLine("     , CASE WHEN T205.CD_RTT IS NULL THEN '0' else '1' END AS FLG_ECA");
                sql.AppendLine("     , CASE WHEN T2061.CD_RYUUI IS NULL THEN '0' else '1' END AS FLG_VIP");
                sql.AppendLine("     , CASE WHEN T2062.CD_RTT IS NULL THEN '0' else '1' END AS FLG_IMP");
                sql.AppendLine("     , TO_CHAR(T201.DT_UKETSIKE,'hh24:mi') AS DT_UKETSIKE");
                sql.AppendLine("     , M214.KJ_SYAINMEI");
                sql.AppendLine("  FROM TVWL201T T201");
                sql.AppendLine("  LEFT JOIN TBV0214M@ai21j M214");
                sql.AppendLine("   ON T201.CD_KAISYA = M214.CD_KAISYA");
                sql.AppendLine("   AND T201.CD_UKESYA = M214.CD_SYAIN");
                sql.AppendLine("  LEFT JOIN TVWL201M M201");
                sql.AppendLine("   ON T201.CD_KAISYA = M201.CD_KAISYA");
                sql.AppendLine("   AND T201.CD_TENPO = M201.CD_TENPO");
                sql.AppendLine("   AND T201.CD_GKAMERA = M201.CD_GKAMERA");
                sql.AppendLine("  LEFT JOIN TVWL202T T202");
                sql.AppendLine("   ON T201.CD_RTT = T202.CD_RTT");
                sql.AppendLine("  LEFT JOIN TVWL203T T203");
                sql.AppendLine("   ON T201.CD_RTT = T203.CD_RTT");
                sql.AppendLine("  LEFT JOIN TVWL204T T204");
                sql.AppendLine("   ON T201.CD_RTT = T204.CD_RTT");
                sql.AppendLine("  LEFT JOIN (SELECT MAX(CD_ECARE),CD_RTT FROM TVWL205T GROUP BY CD_RTT) T205");
                sql.AppendLine("   ON T201.CD_RTT = T205.CD_RTT");
                sql.AppendLine("  LEFT JOIN TVWL206T T2061");
                sql.AppendLine("   ON T201.CD_RTT = T2061.CD_RTT");
                sql.AppendLine("   AND (T2061.CD_RYUUI = 'VIP' OR T2061.CD_RYUUI = 'vip')");
                sql.AppendLine("  LEFT JOIN (SELECT MAX(CD_RYUUI),CD_RTT FROM TVWL206T WHERE KB_RYUUI = '1' GROUP BY CD_RTT) T2062");
                sql.AppendLine("   ON T201.CD_RTT = T2062.CD_RTT");
                sql.AppendLine(" WHERE T201.CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND T201.CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND T201.KB_RTT = '0'");
                //sql.AppendLine("   AND T201.CD_UKEST IN ('1','2','3')");
                sql.AppendLine("   AND TO_CHAR(T201.DT_KENTI,'yyyymmdd') = :DT_KENTI");
                sql.AppendLine(" ORDER BY T201.DT_KENTI");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DT_KENTI", tuutiDt);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        #endregion
    }
}
