using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class GoyomeiRepository : BaseRepository, IGoyomeiRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public GoyomeiRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 受付ステータスを取得します。
        /// </summary>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        private string GetUketukeStatus(decimal cdRtt)
        {
            string sql =
                "SELECT CD_UKEST "
              + "FROM TVWL225T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "AND CD_RTT = :CD_RTT ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 1)
            {
                return dt.Rows[0].Field<string>(0);
            }

            return null;
        }


        /// <summary>
        /// 来店通知IDを取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>ステータスコード</returns>
        private decimal GetCdRtt(decimal cdYoyaku)
        {
            string sql =
                "SELECT CD_RTT "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "AND CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 1 && dt.Rows[0][0] != DBNull.Value)
            {
                return Convert.ToDecimal(dt.Rows[0][0]);
            }

            return 0;
        }

        /// <summary>
        /// ステータスコードを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <returns>ステータスコード</returns>
        private decimal GetCdRtt(string cdKaisya, string cdTenpo, decimal cdCstmr, string dtYoyaku, string tmYotei)
        {
            string sql =
                "SELECT DISTINCT CD_RTT "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA "
              + "  AND CD_TENPO  = :CD_TENPO "
              + "  AND CD_CSTMR  = :CD_CSTMR "
              + "  AND DT_YOYAKU = :DT_YOYAKU "
              + "  AND TM_YOTEI  = :TM_YOTEI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":DT_YOYAKU", dtYoyaku);
            command.Add(":TM_YOTEI", tmYotei);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 1 && dt.Rows[0][0] != DBNull.Value)
            {
                return Convert.ToDecimal(dt.Rows[0][0]);
            }

            return 0;
        }

        /// <summary>
        /// ご用命リストを取得します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtuke">来店通知ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <returns>ご用命リスト</returns>
        public List<GoyomeiDTO> GetGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string yoyakuDt, string yoteiTm)
        {
            bool isSearchRttCd = false; // 来店通知IDで検索するか
            decimal cdRtt = cdRtuke;
            if (cdRtt != 0)
            {
                string sts = GetUketukeStatus(cdRtt);
                if (L2Constant.TVWL225TConst.CD_UKEST.Leaving.Equals(sts)
                    || L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete.Equals(sts))
                {
                    isSearchRttCd = true;
                }
            }
            else
            {
                // 予約から来店通知IDが取れた場合（来店済以降の場合）、来店通知IDで検索を行う
                if(cdYoyaku != 0) {
                    cdRtt = GetCdRtt(cdYoyaku);
                }
                else if (!string.IsNullOrEmpty(yoyakuDt) && !string.IsNullOrEmpty(yoteiTm))
                {
                    cdRtt = GetCdRtt(cdKaisya, cdTenpo, cdCstmr, yoyakuDt, yoteiTm);
                }
                if (cdRtt != 0)
                {
                    isSearchRttCd = true;
                }
            }

            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT CD_GYMELIST");
            sql.AppendLine("     , CD_RTUKE");
            sql.AppendLine("     , CD_GOYOMEI");
            sql.AppendLine("     , MJ_VALUE");
            sql.AppendLine("     , CD_STATUS");
            sql.AppendLine("     , CD_SKSIKINO");
            sql.AppendLine("     , KB_GOYOMEI");
            sql.AppendLine("  FROM TVWL021T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("   AND CD_CSTMR = :CD_CSTMR");
            sql.AppendLine("   AND CD_VCL = :CD_VCL");
            if (isSearchRttCd)
            {
                // 受付完了以降
                sql.AppendLine("   AND CD_RTUKE = :CD_RTUKE");
            }
            else if (cdRtt == 0)
            {
                // 予約画面
                sql.AppendLine("   AND ((DT_YOYAKU = :DT_YOYAKU AND TM_YOTEI = :TM_YOTEI)");
                sql.AppendLine("     OR (CD_YOYAKU IS NULL AND CD_RTUKE IS NULL AND TRUNC(DT_SAKUSEI) = TRUNC(SYSDATE)))");
                sql.AppendLine("   AND KB_DELRESERVE = :KB_DELRESERVE");
            }
            else if (cdYoyaku == 0 && cdRtt != 0)
            {
                // 予約の無い来店
                sql.AppendLine("   AND CD_YOYAKU IS NULL AND CD_RTUKE IS NULL AND TRUNC(DT_SAKUSEI) = TRUNC(SYSDATE)");
            }
            else
            {
                // 予約の有る来店
                sql.AppendLine("   AND ((DT_YOYAKU = :DT_YOYAKU AND TM_YOTEI = :TM_YOTEI)");
                sql.AppendLine("     OR (CD_YOYAKU IS NULL AND CD_RTUKE IS NULL AND TRUNC(DT_SAKUSEI) = TRUNC(SYSDATE)))");
                sql.AppendLine("   AND KB_DELRESERVE = :KB_DELRESERVE");
            }
            sql.AppendLine("ORDER BY KB_GOYOMEI, CD_GYMELIST");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            if (isSearchRttCd)
            {
                // 受付完了以降
                command.Add(":CD_RTUKE", cdRtt);
            }
            else if (cdYoyaku != 0 && cdRtt == 0)
            {
                // 予約画面(未削除予約に限る)
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":TM_YOTEI", yoteiTm);
                command.Add(":KB_DELRESERVE", L0Constant.TVWL021TConst.KB_DELRESERVE.Alive);
            }
            else if (cdYoyaku == 0 && cdRtt != 0)
            {
                // 予約の無い来店
            }
            else
            {
                // 予約の有る来店(未削除予約に限る)
                command.Add(":DT_YOYAKU", yoyakuDt);
                command.Add(":TM_YOTEI", yoteiTm);
                command.Add(":KB_DELRESERVE", L0Constant.TVWL021TConst.KB_DELRESERVE.Alive);
            }

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<GoyomeiDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// ご用命リストを作成します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtuke">来店通知ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjValue">内容</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約時刻</param>
        /// <param name="kbGoyomei">ご用命区分</param>
        /// <param name="cdStatus">ステータス</param>
        public void CreateGoyomeiList(decimal cdYoyaku, decimal cdRtuke, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue, string yoyakuDt, string yoteiTm, string kbGoyomei, string cdStatus)
        {
            string sql =
                "INSERT INTO TVWL021T( "
              + "       CD_HANBAITEN "
              + "     , CD_GYMELIST "
              + "     , CD_YOYAKU "
              + "     , CD_RTUKE "
              + "     , CD_KAISYA "
              + "     , CD_TENPO "
              + "     , CD_CSTMR "
              + "     , CD_VCL "
              + "     , CD_GOYOMEI "
              + "     , MJ_VALUE "
              + "     , CD_STATUS "
              + "     , DT_SAKUSEI "
              + "     , DT_KOSIN "
              + "     , CD_SKSISYA "
              + "     , CD_KSNSYA "
              + "     , CD_SKSIKINO "
              + "     , CD_KSNKINO "
              + "     , DT_YOYAKU "
              + "     , TM_YOTEI "
              + "     , KB_GOYOMEI "
              + ") "
              + "VALUES ( "
              + "       :CD_HANBAITEN "
              + "     , TVWL021S.NEXTVAL "
              + "     , :CD_YOYAKU "
              + "     , :CD_RTUKE "
              + "     , :CD_KAISYA "
              + "     , :CD_TENPO "
              + "     , :CD_CSTMR "
              + "     , :CD_VCL "
              + "     , :CD_GOYOMEI "
              + "     , :MJ_VALUE "
              + "     , :CD_STATUS "
              + "     , SYSDATE "
              + "     , SYSDATE "
              + "     , :CD_SKSISYA "
              + "     , :CD_KSNSYA "
              + "     , :CD_SKSIKINO "
              + "     , :CD_KSNKINO "
              + "     , :DT_YOYAKU "
              + "     , :TM_YOTEI "
              + "     , :KB_GOYOMEI "
              + ") ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN",this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku == 0 ? DBNull.Value : (object)cdYoyaku);
            command.Add(":CD_RTUKE", cdRtuke == 0 ? DBNull.Value : (object)cdRtuke);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_GOYOMEI", cdGoyomei ?? string.Empty);
            command.Add(":MJ_VALUE", mjValue);
            command.Add(":CD_STATUS", cdStatus);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":DT_YOYAKU", yoyakuDt);
            command.Add(":TM_YOTEI", yoteiTm);
            command.Add(":KB_GOYOMEI", kbGoyomei);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// ご用命リストを削除します
        /// </summary>
        /// <param name="cdGymelist">ご用命リストID</param>
        public void DeleteGoyomeiList(decimal cdGymelist)
        {
            string sql =
                "DELETE "
              + "  FROM TVWL021T "
              + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + " AND CD_GYMELIST = :CD_GYMELIST ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_GYMELIST", cdGymelist);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 指定された区分のご用命を更新します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtYoyaku">予約年月日 (YYYYMMDD)</param>
        /// <param name="tmYotei">予約時間 (HHMM)</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdGoyomei">ご用命コード</param>
        /// <param name="mjValue">内容</param>
        /// <param name="kbGoyomei">ご用命区分</param>
        public void MergeGoyomei(decimal cdYoyaku, string dtYoyaku, string tmYotei, string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string cdGoyomei, string mjValue, string kbGoyomei)
        {
            string sql =
                   " MERGE INTO TVWL021T "
                 + " USING (SELECT "
                 + "       :CD_HANBAITEN AS CD_HANBAITEN "
                 + "     , :CD_YOYAKU AS CD_YOYAKU "
                 + "     , :CD_KAISYA AS CD_KAISYA "
                 + "     , :CD_TENPO AS CD_TENPO "
                 + "     , :CD_CSTMR AS CD_CSTMR "
                 + "     , :CD_VCL AS CD_VCL "
                 + "     , :CD_GOYOMEI AS CD_GOYOMEI "
                 + "     , :MJ_VALUE AS MJ_VALUE "
                 + "     , :CD_STATUS AS CD_STATUS "
                 + "     , :CD_SKSISYA AS CD_SKSISYA "
                 + "     , :CD_KSNSYA AS CD_KSNSYA "
                 + "     , :CD_SKSIKINO AS CD_SKSIKINO "
                 + "     , :CD_KSNKINO AS CD_KSNKINO "
                 + "     , :DT_YOYAKU AS DT_YOYAKU "
                 + "     , :TM_YOTEI AS TM_YOTEI "
                 + "     , :KB_GOYOMEI AS KB_GOYOMEI " 
                 + "  FROM DUAL) SMB "
                 + "    ON (TVWL021T.CD_HANBAITEN = SMB.CD_HANBAITEN "
                 + "   AND TVWL021T.CD_YOYAKU = SMB.CD_YOYAKU "
                 + "   AND TRIM(TVWL021T.KB_GOYOMEI) = SMB.KB_GOYOMEI) "
                 + "  WHEN MATCHED THEN "
                 + "UPDATE SET "
                 + "       TVWL021T.MJ_VALUE = SMB.MJ_VALUE "
                 + "     , TVWL021T.DT_KOSIN = SYSDATE "
                 + "     , TVWL021T.CD_KSNSYA = SMB.CD_KSNSYA "
                 + "     , TVWL021T.CD_KSNKINO = SMB.CD_KSNKINO "
                 + "     , TVWL021T.DT_YOYAKU = SMB.DT_YOYAKU "
                 + "     , TVWL021T.TM_YOTEI = SMB.TM_YOTEI "
                 + "  WHEN NOT MATCHED THEN "
                 + "INSERT ( "
                 + "       CD_HANBAITEN "
                 + "     , CD_GYMELIST "
                 + "     , CD_YOYAKU "
                 + "     , CD_KAISYA "
                 + "     , CD_TENPO "
                 + "     , CD_CSTMR "
                 + "     , CD_VCL "
                 + "     , CD_GOYOMEI "
                 + "     , MJ_VALUE "
                 + "     , CD_STATUS "
                 + "     , DT_SAKUSEI "
                 + "     , DT_KOSIN "
                 + "     , CD_SKSISYA "
                 + "     , CD_KSNSYA "
                 + "     , CD_SKSIKINO "
                 + "     , CD_KSNKINO "
                 + "     , DT_YOYAKU "
                 + "     , TM_YOTEI "
                 + "     , KB_GOYOMEI) "
                 + "VALUES ( "
                 + "       SMB.CD_HANBAITEN "
                 + "     , TVWL021S.NEXTVAL "
                 + "     , SMB.CD_YOYAKU "
                 + "     , SMB.CD_KAISYA "
                 + "     , SMB.CD_TENPO "
                 + "     , SMB.CD_CSTMR "
                 + "     , SMB.CD_VCL "
                 + "     , SMB.CD_GOYOMEI "
                 + "     , SMB.MJ_VALUE "
                 + "     , SMB.CD_STATUS "
                 + "     , SYSDATE "
                 + "     , SYSDATE "
                 + "     , SMB.CD_SKSISYA "
                 + "     , SMB.CD_KSNSYA "
                 + "     , SMB.CD_SKSIKINO "
                 + "     , SMB.CD_KSNKINO "
                 + "     , SMB.DT_YOYAKU "
                 + "     , SMB.TM_YOTEI "
                 + "     , SMB.KB_GOYOMEI) ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_GOYOMEI", cdGoyomei ?? string.Empty);
            command.Add(":MJ_VALUE", mjValue);
            command.Add(":CD_STATUS", L0Constant.TVWL021TConst.CD_STATUS.Effectiveness);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":DT_YOYAKU", dtYoyaku);
            command.Add(":TM_YOTEI", tmYotei);
            command.Add(":KB_GOYOMEI", kbGoyomei);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// ご用命リストを更新します
        /// </summary>
        /// <param name="cdGymelist">ご用命リストID</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="yoteiTm">予約日時</param>
        public void UpdateGoyomeiList(decimal cdGymelist, string yoyakuDt, string yoteiTm)
        {
            int ret = 0;

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL021T T21 ");
                    sql.AppendLine("    SET T21.DT_YOYAKU = :DT_YOYAKU ");
                    sql.AppendLine("      , T21.TM_YOTEI = :TM_YOTEI ");
                    sql.AppendLine("      , T21.DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , T21.CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , T21.CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T21.CD_HANBAITEN = :CD_HANBAITEN "); 
                    sql.AppendLine("    AND T21.CD_GYMELIST = :CD_GYMELIST "); 

                    command.CommandText = sql.ToString();

                    // パラメータ構築;
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":DT_YOYAKU", yoyakuDt);
                    command.Add(":TM_YOTEI", yoteiTm);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_GYMELIST", cdGymelist);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL021T Update Error", ex);
            }
        }

        /// <summary>
        /// ご用命リストの来店受付IDを更新します
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtuke">来店受付ID</param>
        public void UpdateCdRtuke(decimal cdYoyaku, decimal cdRtuke)
        {
            int ret = 0;

            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL021T T21 ");
                    sql.AppendLine("    SET T21.CD_RTUKE = :CD_RTUKE ");
                    sql.AppendLine("      , T21.DT_KOSIN = SYSDATE ");
                    sql.AppendLine("      , T21.CD_KSNSYA = :CD_KSNSYA ");
                    sql.AppendLine("      , T21.CD_KSNKINO = :CD_KSNKINO ");
                    sql.AppendLine("  WHERE T21.CD_HANBAITEN = :CD_HANBAITEN "); 
                    sql.AppendLine("    AND T21.CD_YOYAKU = :CD_YOYAKU "); 

                    command.CommandText = sql.ToString();

                    // パラメータ構築;
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_YOYAKU", cdYoyaku);
                    command.Add(":CD_RTUKE", cdRtuke);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL021T Update Error", ex);
            }
        }

        /// <summary>
        /// 指定された区分のご用命を削除します(SMB)
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="kbGoyomei">ご用命区分</param>
        public void DeleteGoyomei(string cdKaisya, string cdTenpo, decimal cdYoyaku, string kbGoyomei)
        {
            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("DELETE FROM TVWL021T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("   AND CD_YOYAKU = :CD_YOYAKU");
            sql.AppendLine("   AND KB_GOYOMEI = :KB_GOYOMEI");

            // パラメータ構築
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_YOYAKU", cdYoyaku);
            command.Add(":KB_GOYOMEI", kbGoyomei);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 指定された顧客・車両・予約時間のご用命を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <returns>ご用命リスト</returns>
        public List<GoyomeiDTO> GetGoyomeiList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string dtYoyaku, string tmYotei)
        {
            //SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT CD_GYMELIST");
            sql.AppendLine("     , CD_KAISYA");
            sql.AppendLine("     , CD_TENPO");
            sql.AppendLine("     , CD_CSTMR");
            sql.AppendLine("     , CD_VCL");
            sql.AppendLine("     , CD_GOYOMEI");
            sql.AppendLine("     , MJ_VALUE");
            sql.AppendLine("     , DT_YOYAKU");
            sql.AppendLine("     , TM_YOTEI");
            sql.AppendLine("     , KB_GOYOMEI");
            sql.AppendLine("FROM TVWL021T");
            sql.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("  AND CD_CSTMR = :CD_CSTMR");
            sql.AppendLine("  AND CD_VCL = :CD_VCL");
            sql.AppendLine("  AND DT_YOYAKU = :DT_YOYAKU");
            sql.AppendLine("  AND TM_YOTEI = :TM_YOTEI");
            sql.AppendLine("  AND KB_DELRESERVE = :KB_DELRESERVE");
            sql.AppendLine("ORDER BY CD_GYMELIST");

            // パラメータ構築
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":DT_YOYAKU", dtYoyaku);
            command.Add(":TM_YOTEI", tmYotei);
            command.Add(":KB_DELRESERVE", L0Constant.TVWL021TConst.KB_DELRESERVE.Alive);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<GoyomeiDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 予約削除区分を更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="dtYoyaku">予約年月日</param>
        /// <param name="tmYotei">予約時間</param>
        /// <param name="deleteOrRestoreFlg">削除/復元フラグ(0:復元　1:削除)</param>
        public void UpdateKbDelReserve(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string dtYoyaku, string tmYotei, string deleteOrRestoreFlg)
        {
            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" UPDATE TVWL021T ");
            sql.AppendLine("    SET KB_DELRESERVE = :KB_DELRESERVE_AFTER ");
            sql.AppendLine("      , DT_KOSIN = SYSDATE ");
            sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA ");
            sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");
            sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("    AND CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("    AND CD_TENPO = :CD_TENPO");
            sql.AppendLine("    AND CD_CSTMR = :CD_CSTMR");
            sql.AppendLine("    AND CD_VCL = :CD_VCL");
            sql.AppendLine("    AND DT_YOYAKU = :DT_YOYAKU");
            sql.AppendLine("    AND TM_YOTEI = :TM_YOTEI");
            sql.AppendLine("    AND KB_DELRESERVE = :KB_DELRESERVE_BEFORE ");

            // パラメータ構築
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":DT_YOYAKU", dtYoyaku);
            command.Add(":TM_YOTEI", tmYotei);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);

            if (deleteOrRestoreFlg.Equals(L0Constant.TVWL021TConst.KB_DELRESERVE.Alive))
            {
                command.Add(":KB_DELRESERVE_AFTER", L0Constant.TVWL021TConst.KB_DELRESERVE.Alive);
                command.Add(":KB_DELRESERVE_BEFORE", L0Constant.TVWL021TConst.KB_DELRESERVE.Delete);
            }
            else if (deleteOrRestoreFlg.Equals(L0Constant.TVWL021TConst.KB_DELRESERVE.Delete))
            {
                command.Add(":KB_DELRESERVE_AFTER", L0Constant.TVWL021TConst.KB_DELRESERVE.Delete);
                command.Add(":KB_DELRESERVE_BEFORE", L0Constant.TVWL021TConst.KB_DELRESERVE.Alive);
            }

            this.ExecuteNonQuery(command);
        }
    }
}
