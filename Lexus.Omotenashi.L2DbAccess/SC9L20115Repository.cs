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
    /// SC9L20115_来店表示(管理モニター)のデータアクセスクラス
    /// </summary>
    class SC9L20115Repository : BaseRepository, ISC9L20115Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L20115Repository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 端末情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kinouCd">機能ID</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>端末情報</returns>
        public DataTable GetTanmatuInfo(string kaisyaCd, string tenpoCd, string kinouCd, string syainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_TANMATU");
                sql.AppendLine("     , CD_ZYOGAI");
                sql.AppendLine("  FROM TVWL212T");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
                sql.AppendLine("   AND CD_KINOU = :CD_KINOU");
                sql.AppendLine("   AND CD_SYAIN = :CD_SYAIN");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_KINOU", kinouCd);
                command.Add(":CD_SYAIN", syainCd);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// ゲートカメラ情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>ゲートカメラ情報</returns>
        public DataTable GetGkameraInfoList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_GKAMERA");
                sql.AppendLine("     , MJ_GKAMERANM");
                sql.AppendLine("  FROM TVWL201M");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 来店通知情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdZyogai">通知除外設定</param>
        /// <returns>来店通知情報</returns>
        public DataTable GetRaitenInfoList(string kaisyaCd, string tenpoCd, string cdZyogai)
        {
            DataTable dt = new DataTable();
            
            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT T.* FROM (");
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
                //sql.AppendLine("     , TO_CHAR(T204.DT_RTYOTEI,'hh24:mi') AS DT_RTYOTEI");
                sql.AppendLine("     , T203.KJ_TNTSC");
                sql.AppendLine("     , T203.KJ_TNTSV");
                sql.AppendLine("     , T203.MJ_KONYUTENPO");
                sql.AppendLine("     , CASE WHEN T205.CD_RTT IS NULL THEN '0' else '1' END AS FLG_ECA");
                sql.AppendLine("     , CASE WHEN T2061.CD_RYUUI IS NULL THEN '0' else '1' END AS FLG_VIP");
                sql.AppendLine("     , CASE WHEN T2062.CD_RTT IS NULL THEN '0' else '1' END AS FLG_IMP");
                sql.AppendLine("     , ROW_NUMBER() OVER (ORDER BY T201.DT_KENTI DESC) RNUM");
                sql.AppendLine("  FROM TVWL201T T201");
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
                sql.AppendLine("   AND T201.CD_UKEST = '0'");
                sql.AppendLine("   AND TO_CHAR(T201.DT_KENTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd')");
                if (!string.IsNullOrEmpty(cdZyogai))
                {
                    sql.AppendLine("   AND T201.CD_GKAMERA NOT IN (" + cdZyogai + ")");
                }
                sql.AppendLine(" ORDER BY T201.DT_KENTI) T");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }
            return dt;
        }

        /// <summary>
        /// 来店目的情報を取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>来店目的情報</returns>
        public DataTable GetRaitenmokutekiList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT CD_KAISYA");
                sql.AppendLine("     , CD_TENPO");
                sql.AppendLine("     , CD_MOKUTEKI");
                sql.AppendLine("     , MJ_MOKUTEKI");
                sql.AppendLine("     , CD_PGM");
                sql.AppendLine("     , MJ_SIYO");
                sql.AppendLine("  FROM TVWL206M");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 未紐づけ顔情報リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>未紐づけ顔情報リスト</returns>
        public DataTable GetNotPeggingFaceInfoList(string kaisyaCd, string tenpoCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                // TODO:SQLまだ
                sql.AppendLine("SELECT CD_KAISYA");
                sql.AppendLine("     , CD_TENPO");
                sql.AppendLine("     , CD_HTSYUBETU");
                sql.AppendLine("     , MJ_HTNM");
                sql.AppendLine("     , DT_SAKUSEI");
                sql.AppendLine("     , DT_KOSIN");
                sql.AppendLine("     , CD_SKSISYA");
                sql.AppendLine("     , CD_KSNSYA");
                sql.AppendLine("     , CD_SKSIKINO");
                sql.AppendLine("     , CD_KSNKINO");
                sql.AppendLine("  FROM TVWL202M");
                sql.AppendLine(" WHERE CD_KAISYA = :CD_KAISYA");
                sql.AppendLine("   AND CD_TENPO = :CD_TENPO");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);

                // 実行
                this.Fill(dt, command);
            }

            return dt;
        }
        #endregion
    }
}
