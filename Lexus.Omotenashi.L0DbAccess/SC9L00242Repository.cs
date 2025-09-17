using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// SC9L00242_顧客車両情報検索のデータアクセスクラス
    /// </summary>
    class SC9L00242Repository : BaseRepository, ISC9L00242Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public SC9L00242Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 顔通知IDに紐付くデータを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kaoTutiId">顔通知ID</param>
        /// <returns>車両情報</returns>
        public DataTable GetKaoTutiIdData(string kaisyaCd, string tenpoCd, decimal[] kaoTutiIdList)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT ");
            sql.AppendLine("   *");
            sql.AppendLine("FROM(");
            sql.AppendLine("  (");
            sql.AppendLine("    SELECT ");
            sql.AppendLine("      CD_KAOTUTI");
            sql.AppendLine("      , CD_KAOTOROKU");
            sql.AppendLine("      , MJ_SSKAOIMG");
            sql.AppendLine("      , MJ_SKAOIMG");
            sql.AppendLine("      , MJ_LKAOIMG");
            sql.AppendLine("      , KB_ZYOUTAI");
            sql.AppendLine("      , CD_GROUP");
            sql.AppendLine("      , CD_KCAMERA");
            sql.AppendLine("    FROM TVWL226T");
            sql.AppendLine("    WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("      AND NOT EXISTS(");
            sql.AppendLine("      SELECT ");
            sql.AppendLine("        CD_KAOTUTI");
            sql.AppendLine("        , 0");
            sql.AppendLine("        , ''");
            sql.AppendLine("        , MJ_SKAOIMG");
            sql.AppendLine("        , MJ_LKAOIMG");
            sql.AppendLine("        , '0'");
            sql.AppendLine("        , 0");
            sql.AppendLine("        , '00' ");
            sql.AppendLine("      FROM TVWL233M ");
            sql.AppendLine("      WHERE TVWL226T.CD_HANBAITEN = TVWL233M.CD_HANBAITEN");
            sql.AppendLine("        AND TVWL226T.CD_KAOTUTI = TVWL233M.CD_KAOTUTI");
            sql.AppendLine("    )");
            sql.AppendLine("    UNION");
            sql.AppendLine("    (");
            sql.AppendLine("      SELECT ");
            sql.AppendLine("        CD_KAOTUTI");
            sql.AppendLine("        , 0");
            sql.AppendLine("        , ''");
            sql.AppendLine("        , MJ_SKAOIMG");
            sql.AppendLine("        , MJ_LKAOIMG");
            sql.AppendLine("        , '0'");
            sql.AppendLine("        , 0");
            sql.AppendLine("        , '00'");
            sql.AppendLine("      FROM TVWL233M");
            sql.AppendLine("      WHERE TVWL233M.CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("    )");
            sql.AppendLine("  )");
            sql.AppendLine(") T1");
            sql.AppendLine("WHERE ");

            if (kaoTutiIdList != null && kaoTutiIdList.Count() >= 0)
            {
                sql.Append("   T1.CD_KAOTUTI IN (");
                sql.Append(string.Join(",", kaoTutiIdList));
                sql.AppendLine(")");
                sql.AppendLine("ORDER BY DECODE(T1.CD_KAOTUTI ");
                var i= 1;
                foreach (var item in kaoTutiIdList)
                {
                    sql.Append("," + item + "," + i);
                    i++;
                }
                sql.Append(")");
            }

            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// グループIDに紐付くデータを取得
        /// </summary>
        /// <param name="GroupId">グループID</param>
        /// <returns>車両情報</returns>
        public DataTable GetSameGroupIdData(string[] GroupId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.CD_KAOTUTI");
            sql.AppendLine("  , T1.CD_KAOTOROKU");
            sql.AppendLine("  , T1.MJ_SSKAOIMG");
            sql.AppendLine("  , T1.MJ_SKAOIMG");
            sql.AppendLine("  , T1.MJ_LKAOIMG");
            sql.AppendLine("  , T1.KB_ZYOUTAI");
            sql.AppendLine("  , T1.CD_GROUP");
            sql.AppendLine("  , T1.CD_KCAMERA");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL226T T1");
            sql.AppendLine("WHERE T1.CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND");

            if (GroupId != null && GroupId.Count() >= 0)
            {
                sql.Append("   T1.CD_GROUP IN (");
                sql.Append(string.Join(",", GroupId));
                sql.AppendLine(")");
            }

            sql.AppendLine("ORDER BY T1.DT_KAOTUTI DESC");

            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顔グループを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="GroupId">グループID</param>
        /// <returns>顔情報</returns>
        public DataTable GetFaceInfoListByGroupId(string kaisyaCd, string tenpoCd, string GroupId)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT * FROM ( ");
            sql.AppendLine(" SELECT T1.CD_KAOTUTI ");
            sql.AppendLine("      , T1.MJ_SKAOIMG ");
            sql.AppendLine("      , T1.MJ_LKAOIMG ");
            sql.AppendLine("      , T1.DT_KAOTUTI ");
            sql.AppendLine("      , T1.CD_GROUP ");
            sql.AppendLine("      , T1.CD_KCAMERA ");
            sql.AppendLine("   FROM TVWL226T T1 ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
            sql.AppendLine("    AND TO_CHAR(T1.DT_KAOTUTI,'yyyymmdd') = TO_CHAR(SYSDATE,'yyyymmdd') ");
            sql.AppendLine("    AND T1.KB_SAKUJYO = :KB_SAKUJYO ");
            sql.AppendLine("    AND T1.CD_GROUP = :CD_GROUP ");
            sql.AppendLine("  ORDER BY T1.DT_KAOTUTI DESC ");
            sql.AppendLine("         , T1.CD_KAOTUTI ");
            sql.AppendLine("  )  WHERE ROWNUM <= 5 ");

            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            command.Add(":KB_SAKUJYO", L2Constant.TVWL226TConst.KB_SAKUJYO.UnDelete);
            command.Add(":CD_GROUP", GroupId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }
        
        /// <summary>
        /// 店内行先エリアコードを取得
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param
        /// <returns>店内行先エリアコード</returns>
        public DataTable GetTareaCd(decimal cdRtt)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT NVL(T25.CD_TAREA,M23.CD_TAREA) CD_TAREA ");
            sql.AppendLine("  FROM TVWL225T T25 ");
            sql.AppendLine("         LEFT JOIN TVWL010T T10 ");
            sql.AppendLine("           ON  T25.CD_HANBAITEN = T10.CD_HANBAITEN ");
            sql.AppendLine("           AND T25.CD_CSTMR = T10.CD_CSTMR ");
            sql.AppendLine("           LEFT JOIN TVWL023M M23 ");
            sql.AppendLine("             ON  M23.CD_HANBAITEN = T25.CD_HANBAITEN ");
            sql.AppendLine("             AND M23.CD_KAISYA = T25.CD_KAISYA ");
            sql.AppendLine("             AND M23.CD_TENPO = T25.CD_TENPO ");
            sql.AppendLine("             AND M23.KB_KYAKUZOKUSEI = T10.KB_KYAKUZOKUSEI ");
            sql.AppendLine(" WHERE T25.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("   AND T25.CD_RTT = :CD_RTT ");

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);
            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 店内行先エリアコードと行先フロアコードを更新
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdRtt">店内行先エリアコード</param>
        /// <param name="cdRtt">行先フロアコード</param>
        /// <returns></returns>
        public int UpdateTAreaCdAndTFloorCd(decimal cdRtt,  string tAreaCd, string tFloorCd)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL225T ");
                    sql.AppendLine("    SET CD_TFLOOR = :CD_TFLOOR ");
                    sql.AppendLine("      , CD_TAREA = :CD_TAREA ");
                    sql.AppendLine("      , DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_RTT = :CD_RTT ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_TFLOOR", tFloorCd);
                    command.Add(":CD_TAREA", tAreaCd);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_RTT", cdRtt);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL225T Update Error", ex);
            }

            return ret;
        }

        #endregion
    }
}
