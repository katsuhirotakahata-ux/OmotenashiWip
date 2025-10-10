using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 施設予約処理クラス
    /// </summary>
    public class FacilityReservationRepository : BaseRepository, IFacilityReservationRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public FacilityReservationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 施設リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbSisetu">施設区分</param>
        /// <param name="dtYoyaku">取得日</param>
        /// <returns>施設リスト</returns>
        public List<FacilityDTO> GetFacilityList(string cdKaisya, string cdTenpo, string kbSisetu, string dtYoyaku)
        {
            // SQL構築
            string sql = "SELECT CD_SISETU "
                       + "     , MJ_SISETU "
                       + "     , MJ_BIKO1 "
                       + "     , MJ_BIKO2 "
                       + "  FROM TVWL110M "
                       + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
                       + "   AND CD_KAISYA = :CD_KAISYA "
                       + "   AND CD_TENPO = :CD_TENPO "
                       + "   AND KB_SISETU = :KB_SISETU "
                       + "   AND DD_KAISI <= :DD_KAISI "
                       + "   AND (DD_SYURYO >= :DD_SYURYO "
                       + "    OR DD_SYURYO IS NULL) "
                       + "   AND (KB_DELETE = :KB_DELETE "
                       + "    OR KB_DELETE IS NULL) "
                       + " ORDER BY NU_DISPORDR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":KB_SISETU", kbSisetu);
            command.Add(":DD_KAISI", dtYoyaku);
            command.Add(":DD_SYURYO", dtYoyaku);
            command.Add(":KB_DELETE", L1Constant.TVWL110MConst.KB_DELETE.UnDelete);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            List<FacilityDTO> list = new List<FacilityDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// 指定された予約IDの施設予約リストを取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>施設予約リスト</returns>
        public List<FacilityReservationDTO> GetFacilityReservationList(decimal cdYoyaku, string cdKaisya, string cdTenpo)
        {
            // SQL構築
            string sql = "SELECT TVWL111T.CD_SISETU "
                       + "     , TVWL110M.MJ_SISETU "
                       + "     , TVWL110M.MJ_BIKO1 "
                       + "     , TVWL110M.MJ_BIKO2 "
                       + "     , TVWL111T.CD_YOYAKU "
                       + "     , TVWL111T.NO_SEQ "
                       + "     , TVWL111T.DD_KAISI "
                       + "     , TVWL111T.DT_KAISI "
                       + "     , TVWL111T.DD_SYURYO "
                       + "     , TVWL111T.DT_SYURYO "
                       + "  FROM TVWL111T "
                       + "  LEFT JOIN TVWL110M "
                       + "    ON TVWL110M.CD_HANBAITEN = TVWL111T.CD_HANBAITEN "
                       + "   AND TVWL110M.CD_SISETU = TVWL111T.CD_SISETU "
                       + "   AND TVWL110M.CD_KAISYA = :CD_KAISYA "
                       + "   AND TVWL110M.CD_TENPO = :CD_TENPO "
                       + " WHERE TVWL111T.CD_HANBAITEN = :CD_HANBAITEN "
                       + "   AND TVWL111T.CD_YOYAKU = :CD_YOYAKU "
                       + " ORDER BY TVWL110M.NU_DISPORDR "
                       + "        , TVWL111T.DD_KAISI "
                       + "        , TVWL111T.DT_KAISI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);
            command.Add(":CD_KAISYA", cdKaisya ?? string.Empty);
            command.Add(":CD_TENPO", cdTenpo ?? string.Empty);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            List<FacilityReservationDTO> list = new List<FacilityReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// 指定された予約ID以外の施設予約リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbSisetu">施設区分</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtYoyaku">取得日</param>
        /// <returns>施設予約リスト</returns>
        public List<FacilityReservationDTO> GetFacilityOtherReservationList(string cdKaisya, string cdTenpo, string kbSisetu, decimal cdYoyaku, string dtYoyaku)
        {
            // SQL構築
            string sql = "SELECT TVWL111T.CD_SISETU "
                       + "     , TVWL111T.CD_YOYAKU "
                       + "     , TVWL111T.NO_SEQ "
                       + "     , TVWL111T.DD_KAISI "
                       + "     , TVWL111T.DT_KAISI "
                       + "     , TVWL111T.DD_SYURYO "
                       + "     , TVWL111T.DT_SYURYO "
                       + "  FROM TVWL111T "
                       + "  LEFT JOIN TVWL110M "
                       + "    ON TVWL110M.CD_HANBAITEN = TVWL111T.CD_HANBAITEN "
                       + "   AND TVWL110M.CD_SISETU = TVWL111T.CD_SISETU "
                       + " INNER JOIN TVWL101T "
                       + "    ON TVWL111T.CD_HANBAITEN = TVWL101T.CD_HANBAITEN "
                       + "   AND TVWL111T.CD_YOYAKU = TVWL101T.CD_YOYAKU "
                       + "   AND TVWL101T.CD_KAISYA = :CD_KAISYA "
                       + "   AND TVWL101T.CD_TENPO = :CD_TENPO "
                       + " WHERE TVWL110M.CD_HANBAITEN = :CD_HANBAITEN "
                       + "   AND TVWL110M.CD_KAISYA = :CD_KAISYA "
                       + "   AND TVWL110M.CD_TENPO = :CD_TENPO "
                       + "   AND TVWL110M.KB_SISETU = :KB_SISETU "
                       + "   AND TVWL111T.CD_YOYAKU <> :CD_YOYAKU "
                       + "   AND TVWL111T.DD_KAISI <= :DD_KAISI "
                       + "   AND TVWL111T.DD_SYURYO >= :DD_SYURYO "
                       + " ORDER BY TVWL110M.NU_DISPORDR "
                       + "        , TVWL111T.DD_KAISI "
                       + "        , TVWL111T.DT_KAISI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":KB_SISETU", kbSisetu);
            command.Add(":CD_YOYAKU", cdYoyaku);
            command.Add(":DD_KAISI", dtYoyaku);
            command.Add(":DD_SYURYO", dtYoyaku);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            List<FacilityReservationDTO> list = new List<FacilityReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
        }

        /// <summary>
        /// 施設予約を新規作成します。
        /// </summary>
        /// <param name="dto">施設予約情報</param>
        public void InsertFacilityReservation(FacilityReservationDTO dto)
        {
            // SQL構築
            string sql = "INSERT INTO TVWL111T( "
                       + "       CD_HANBAITEN "
                       + "     , CD_SISETU "
                       + "     , CD_YOYAKU "
                       + "     , NO_SEQ "
                       + "     , DD_KAISI "
                       + "     , DT_KAISI "
                       + "     , DD_SYURYO "
                       + "     , DT_SYURYO "
                       + "     , DT_SAKUSEI "
                       + "     , DT_KOSIN "
                       + "     , CD_SKSISYA "
                       + "     , CD_KSNSYA "
                       + "     , CD_SKSIKINO "
                       + "     , CD_KSNKINO "
                       + ") "
                       + "VALUES( "
                       + "       :CD_HANBAITEN "
                       + "     , :CD_SISETU1 "
                       + "     , :CD_YOYAKU1 "
                       + "     , (SELECT NVL(MAX(NO_SEQ), 0) + 1 "
                       + "          FROM TVWL111T "
                       + "         WHERE CD_HANBAITEN = :CD_HANBAITEN "
                       + "           AND CD_SISETU = :CD_SISETU2 "
                       + "           AND CD_YOYAKU = :CD_YOYAKU2) "
                       + "     , :DD_KAISI "
                       + "     , :DT_KAISI "
                       + "     , :DD_SYURYO "
                       + "     , :DT_SYURYO "
                       + "     , SYSDATE "
                       + "     , SYSDATE "
                       + "     , :CD_SKSISYA "
                       + "     , :CD_KSNSYA "
                       + "     , :CD_SKSIKINO "
                       + "     , :CD_KSNKINO "
                       + ") ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_SISETU1", dto.FacilityId);
            command.Add(":CD_YOYAKU1", dto.YoyakuId);
            command.Add(":CD_SISETU2", dto.FacilityId);
            command.Add(":CD_YOYAKU2", dto.YoyakuId);
            command.Add(":DD_KAISI", dto.DdKaisi);
            command.Add(":DT_KAISI", dto.TmKaisi);
            command.Add(":DD_SYURYO", dto.DdSyuryo);
            command.Add(":DT_SYURYO", dto.TmSyuryo);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 施設予約の削除処理
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        public void DeleteFacilityReservation(decimal cdYoyaku)
        {
            // SQL構築
            string sql = "DELETE "
                       + "  FROM TVWL111T "
                       + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
                       + "   AND CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 指定された来店目的の予約IDを取得します。
        /// </summary>
        /// <param name="cdMokuteki">来店目的コード</param>
        /// <param name="cdYoyaku">関連する予約IDの一つ</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>予約ID</returns>
        public decimal GetMokutekiYoyakuId(string cdMokuteki, decimal cdYoyaku, decimal cdRtt)
        {
            // 予約IDがある時のみ処理を行う
            if (cdYoyaku != 0)
            {
                string sql2 = "SELECT t2.CD_YOYAKU "
                  + "FROM @TABLE t1 "
                  + "JOIN @TABLE t2 "
                  + "  ON t2.CD_HANBAITEN = t1.CD_HANBAITEN "
                  + " AND t2.CD_KAISYA = t1.CD_KAISYA "
                  + " AND t2.CD_TENPO = t1.CD_TENPO "
                  + " AND (t2.DT_YOYAKU = t1.DT_YOYAKU AND t2.TM_YOTEI = t1.TM_YOTEI "
                  + "  OR t2.CD_RTT = t1.CD_RTT) "
                  + " AND t2.CD_VCL = t1.CD_VCL "
                  + " AND t2.CD_CSTMR = t1.CD_CSTMR "
                  + " AND t2.CD_MOKUTEKI = :CD_MOKUTEKI "
                  + " AND (t2.KB_DELETE = '0' OR t2.KB_DELETE IS NULL) "
                  + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
                  + "  AND t1.CD_YOYAKU = :CD_YOYAKU ";

                // 来店目的View（来店予定リストDBと来店目的ワークから生成される当日データ）を優先する
                DbCommand command3 = this.Connection.CreateCommand();
                command3.CommandText = sql2.Replace("@TABLE", "TVWL107V");
                command3.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command3.Add(":CD_MOKUTEKI", cdMokuteki);
                command3.Add(":CD_YOYAKU", cdYoyaku);
                var dt3 = new DataTable();
                Fill(dt3, command3);
                if (dt3.Rows.Count > 0)
                {
                    return Convert.ToDecimal(dt3.Rows[0][0]);
                }

                // 来店目的Viewに無い場合は来店予定リストDBを検索する
                DbCommand command4 = this.Connection.CreateCommand();
                command4.CommandText = sql2.Replace("@TABLE", "TVWL101T");
                command4.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command4.Add(":CD_MOKUTEKI", cdMokuteki);
                command4.Add(":CD_YOYAKU", cdYoyaku);
                var dt4 = new DataTable();
                Fill(dt4, command4);
                if (dt4.Rows.Count > 0)
                {
                    return Convert.ToDecimal(dt4.Rows[0][0]);
                }
            }

            // 来店通知IDがある時のみ処理を行う
            if (cdRtt != 0)
            {
                string sql1 = "SELECT CD_YOYAKU "
                            + "  FROM @TABLE "
                            + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
                            + "   AND CD_MOKUTEKI = :CD_MOKUTEKI "
                            + "   AND CD_RTT = :CD_RTT ";

                // 来店目的View（来店予定リストDBと来店目的ワークから生成される当日データ）を優先する
                DbCommand command1 = this.Connection.CreateCommand();
                command1.CommandText = sql1.Replace("@TABLE", "TVWL107V");
                command1.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command1.Add(":CD_MOKUTEKI", cdMokuteki);
                command1.Add(":CD_RTT", cdRtt);
                var dt1 = new DataTable();
                Fill(dt1, command1);
                if (dt1.Rows.Count > 0)
                {
                    return Convert.ToDecimal(dt1.Rows[0][0]);
                }

                // 来店目的Viewに無い場合は来店予定リストDBを検索する
                DbCommand command2 = this.Connection.CreateCommand();
                command2.CommandText = sql1.Replace("@TABLE", "TVWL101T");
                command2.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command2.Add(":CD_MOKUTEKI", cdMokuteki);
                command2.Add(":CD_RTT", cdRtt);
                var dt2 = new DataTable();
                Fill(dt2, command2);
                if (dt2.Rows.Count > 0)
                {
                    return Convert.ToDecimal(dt2.Rows[0][0]);
                }
            }

            return 0;
        }

        /// <summary>
        /// 施設予約情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDd">予約日</param>
        /// <param name="yoyakuCdList">予約IDリスト</param>
        /// <returns>施設予約リスト</returns>
        public DataTable GetReservationInfo(string cdKaisya, string cdTenpo, DateTime? yoyakuDd, decimal[] yoyakuCdList)
        {

            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT T2.CD_TAREA ");
            sql.AppendLine(" ,T2.MJ_TABLENO ");
            sql.AppendLine(" ,T3.CD_YOYAKU ");
            sql.AppendLine(" ,T3.CD_RTT ");
            sql.AppendLine(" ,T5.KN_OKYAKUSE ");
            sql.AppendLine(" ,T5.KN_OKYAKUME ");
            sql.AppendLine(" ,T5.KJ_OKYAKUM ");
            sql.AppendLine(" ,T3.MJ_MOKUA ");
            sql.AppendLine(" ,T1.DD_KAISI ");
            sql.AppendLine(" ,T1.DT_KAISI ");
            sql.AppendLine(" ,T1.DD_SYURYO ");
            sql.AppendLine(" ,T1.DT_SYURYO ");
            sql.AppendLine("   FROM TVWL111T T1 ");
            sql.AppendLine("   INNER JOIN TVWL110M T2 ");
            sql.AppendLine("      ON T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
            sql.AppendLine("     AND T1.CD_SISETU = T2.CD_SISETU ");
            sql.AppendLine("   INNER JOIN TVWL101T T3 ");
            sql.AppendLine("      ON T3.CD_HANBAITEN = T1.CD_HANBAITEN ");
            sql.AppendLine("     AND T3.CD_YOYAKU = T1.CD_YOYAKU ");
            sql.AppendLine("     AND T3.KB_DELETE <> :KB_DELETE ");
            sql.AppendLine("   INNER JOIN TVWL013T T4 ");
            sql.AppendLine("      ON T4.CD_HANBAITEN = T3.CD_HANBAITEN ");
            sql.AppendLine("     AND T4.CD_VCL = T3.CD_VCL ");
            sql.AppendLine("     AND T4.CD_CSTMR = T3.CD_CSTMR ");
            sql.AppendLine("     AND T4.KB_ZOKUGARA = :KB_ZOKUGARA ");
            sql.AppendLine("   INNER JOIN TVWL010T T5 ");
            sql.AppendLine("      ON T5.CD_HANBAITEN = T4.CD_HANBAITEN ");
            sql.AppendLine("     AND T5.CD_CSTMR = T4.CD_KANRENCSTMR ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND T2.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND T2.CD_TENPO = :CD_TENPO ");
            sql.AppendLine("    AND T3.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND T3.CD_TENPO = :CD_TENPO ");
            sql.AppendLine("    AND T2.CD_TAREA IS NOT NULL ");
            sql.AppendLine("    AND T2.MJ_TABLENO IS NOT NULL ");
            if (yoyakuDd != null)
            {
                sql.AppendLine("    AND T1.DD_KAISI <= :DD_YOYAKU ");
                sql.AppendLine("    AND T1.DD_SYURYO >= :DD_YOYAKU ");
            }
            if (yoyakuCdList != null && yoyakuCdList.Length > 0)
            {
                sql.AppendLine("    AND T3.CD_YOYAKU IN ( ");
                sql.AppendLine(string.Join(",", yoyakuCdList));
                sql.AppendLine(")");
            }

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":KB_DELETE", L1Constant.TVWL110MConst.KB_DELETE.Delete);
            command.Add(":KB_ZOKUGARA", L0Constant.TVWL013TConst.KB_ZOKUGARA.Principal);
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            if (yoyakuDd != null)
            {
                string date = ((DateTime)yoyakuDd).ToString("yyyyMMdd");
                command.Add(":DD_YOYAKU", date);
            }

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }
    }
}
