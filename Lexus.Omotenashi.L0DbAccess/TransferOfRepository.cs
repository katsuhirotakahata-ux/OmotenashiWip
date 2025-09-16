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
    public class TransferOfRepository : BaseRepository, ITransferOfRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public TransferOfRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 申し送りリストを取得します
        /// </summary>
        /// <param name="ddTutied">通知終了日</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdRtuke">完了来店受付ID</param>
        /// <returns>申し送りリスト</returns>
        public List<TransferOfDTO> GetTransferOfList(string ddTutied, decimal cdYoyaku, decimal cdRtt, decimal cdRtuke = 0)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand command = this.Connection.CreateCommand();

            sql.AppendLine("SELECT CD_MSOKLIST");
            sql.AppendLine("     , MJ_VALUE");
            sql.AppendLine("     , KB_TUTI");
            sql.AppendLine("     , DD_TUTIED");
            sql.AppendLine("     , CD_STATUS");
            sql.AppendLine("     , DT_SAKUSEI");
            sql.AppendLine("     , DT_KOSIN");
            sql.AppendLine("     , CD_RTUKE");
            sql.AppendLine("     , CD_MOUSI");
            sql.AppendLine("  FROM TVWL022T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            if (cdRtt != 0)
            {
                // 来店通知IDが存在する場合、来店通知IDを検索条件とする
                sql.AppendLine("   AND CD_RTT = :CD_RTT");
                command.Add(":CD_RTT", cdRtt);
            }
            else
            {
                // 来店通知IDが存在しない場合、予約IDを検索条件とする
                sql.AppendLine("   AND CD_YOYAKU = :CD_YOYAKU");
                command.Add(":CD_YOYAKU", cdYoyaku);
            }

            sql.AppendLine("   AND ( CD_STATUS = :CD_STATUS1 OR CD_STATUS = :CD_STATUS2 )");
            sql.AppendLine("   AND (");
            sql.AppendLine("          ((KB_TUTI = :KB_THIS_TIME OR KB_TUTI = :KB_EVERY_TIME) AND CD_STATUS = :CD_STATUS)");
            sql.AppendLine("       OR (KB_TUTI = :KB_PERIOD_DESIGNATION AND (DD_TUTIED IS NULL OR DD_TUTIED >= :DD_TUTIED))");

            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_STATUS1", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);
            command.Add(":CD_STATUS2", L0Constant.TVWL022TConst.CD_STATUS.Complete);
            command.Add(":KB_THIS_TIME", L0Constant.TVWL022TConst.KB_TUTI.OnlyThisTime);
            command.Add(":KB_EVERY_TIME", L0Constant.TVWL022TConst.KB_TUTI.EveryTime);
            command.Add(":CD_STATUS", L0Constant.TVWL022TConst.CD_STATUS.Effectiveness);
            command.Add(":KB_PERIOD_DESIGNATION", L0Constant.TVWL022TConst.KB_TUTI.PeriodDesignation);
            command.Add(":DD_TUTIED", ddTutied);

            if (cdRtuke != 0)
            {
                sql.AppendLine("       OR CD_RTUKE = :CD_RTUKE");
                command.Add(":CD_RTUKE", cdRtuke);
            }

            sql.AppendLine(")");
            sql.AppendLine(" ORDER BY CD_MSOKLIST");

            command.CommandText = sql.ToString();
            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<TransferOfDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 申し送りリストを作成します
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="mjValue">内容</param>
        /// <param name="kbTuti">通知区分</param>
        /// <param name="ddTutied">通知終了日</param>
        /// <param name="cdMousi">申し送り事項コード</param>
        /// <param name="cdRtuke">完了来店受付ID</param>
        /// <param name="cdStatus">ステータス</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="dtSakusei">作成日時</param>
        /// <param name="dtKosin">更新日時</param>
        public void CreateTransferOfList(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, string mjValue, string kbTuti, string ddTutied, string cdMousi, decimal cdRtuke, string cdStatus, decimal cdYoyaku, decimal cdRtt, string dtSakusei, string dtKosin)
        {
            string sql =
                "INSERT INTO TVWL022T( "
              + "       CD_HANBAITEN "
              + "     , CD_MSOKLIST "
              + "     , CD_KAISYA "
              + "     , CD_TENPO "
              + "     , CD_CSTMR "
              + "     , CD_VCL "
              + "     , MJ_VALUE "
              + "     , KB_TUTI "
              + "     , DD_TUTIED "
              + "     , CD_STATUS "
              + "     , CD_RTUKE "
              + "     , DT_SAKUSEI "
              + "     , DT_KOSIN "
              + "     , CD_SKSISYA "
              + "     , CD_KSNSYA "
              + "     , CD_SKSIKINO "
              + "     , CD_KSNKINO "
              + "     , CD_MOUSI "
              + "     , CD_YOYAKU "
              + "     , CD_RTT "
              + ") "
              + "VALUES ( "
              + "       :CD_HANBAITEN "
              + "     , TVWL022S.NEXTVAL "
              + "     , :CD_KAISYA "
              + "     , :CD_TENPO "
              + "     , :CD_CSTMR "
              + "     , :CD_VCL "
              + "     , :MJ_VALUE "
              + "     , :KB_TUTI "
              + "     , :DD_TUTIED "
              + "     , :CD_STATUS "
              + "     , :CD_RTUKE "
              + "     , :DT_SAKUSEI "
              + "     , :DT_KOSIN "
              + "     , :CD_SKSISYA "
              + "     , :CD_KSNSYA "
              + "     , :CD_SKSIKINO "
              + "     , :CD_KSNKINO ";
            if (string.IsNullOrEmpty(cdMousi))
            {
                sql = sql + " , null ";
            }
            else
            {
                sql = sql + " , :CD_MOUSI ";
            }

            sql = sql + "     , :CD_YOYAKU "
            + "     , :CD_RTT) ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":MJ_VALUE", mjValue);
            command.Add(":KB_TUTI", kbTuti);
            command.Add(":DD_TUTIED", ddTutied ?? string.Empty);
            command.Add(":CD_STATUS", cdStatus);
            command.Add(":CD_RTUKE", cdRtuke == 0 ? DBNull.Value : (object)cdRtuke);
            command.Add(":DT_SAKUSEI", dtSakusei);
            command.Add(":DT_KOSIN", dtKosin);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_YOYAKU", cdYoyaku == 0 ? DBNull.Value : (object)cdYoyaku);
            command.Add(":CD_RTT", cdRtt == 0 ? DBNull.Value : (object)cdRtt);
            if (!string.IsNullOrEmpty(cdMousi))
            {
                command.Add(":CD_MOUSI", cdMousi);
            }

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 申し送りリストを更新します
        /// </summary>
        /// <param name="kbTuti">通知区分</param>
        /// <param name="ddTutied">通知終了日</param>
        /// <param name="cdRtuke">完了来店受付ID</param>
        /// <param name="cdMsoklist">申し送りリストID</param>
        /// <param name="mjValue">内容</param>
        /// <param name="dtKosin">更新日時</param>
        public void UpdateTransferOfList(string kbTuti, string ddTutied, decimal cdRtuke, decimal cdMsoklist, string mjValue, string dtKosin)
        {
            string sql =
                "UPDATE TVWL022T "
              + "   SET KB_TUTI = :KB_TUTI "
              + "     , DD_TUTIED = :DD_TUTIED "
              + "     , CD_RTUKE = :CD_RTUKE "
              + "     , DT_KOSIN = :DT_KOSIN "
              + "     , CD_KSNSYA = :CD_KSNSYA "
              + "     , CD_KSNKINO = :CD_KSNKINO "
              + "     , MJ_VALUE = :MJ_VALUE "
              + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "   AND CD_MSOKLIST = :CD_MSOKLIST ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":KB_TUTI", kbTuti);
            command.Add(":DD_TUTIED", ddTutied ?? string.Empty);
            command.Add(":MJ_VALUE", mjValue);
            if (cdRtuke == 0)
            {
                command.Add(":CD_RTUKE", string.Empty);
            }
            else
            {
                command.Add(":CD_RTUKE", cdRtuke);
            }
            command.Add(":DT_KOSIN", dtKosin);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_MSOKLIST", cdMsoklist);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 申し送りリストを削除します
        /// </summary>
        /// <param name="cdMsoklist">申し送りリストID</param>
        public void DeleteTransferOfList(decimal cdMsoklist)
        {
            string sql =
                "DELETE "
              + "  FROM TVWL022T "
              + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "   AND CD_MSOKLIST = :CD_MSOKLIST ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_MSOKLIST", cdMsoklist);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 退店日時を取得します
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>退店日時</returns>
        public DateTime GetLeaveDate(decimal cdRtt)
        {
            String sql =
                "SELECT DT_TAITEN "
              + "FROM TVWL225T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "AND CD_RTT = :CD_RTT "
              + "AND DT_TAITEN IS NOT NULL ";

            DbCommand command = this.Connection.CreateCommand();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);

            command.CommandText = sql;

            var dt = new DataTable();
            this.Fill(dt, command);

            DateTime date = DateTime.MinValue;
            if (dt.Rows.Count == 1)
            {
                DateTime.TryParse(dt.Rows[0][0].ToString(), out date);
            }
            return date;
        }

        /// <summary>
        /// 申し送りリストIDを取得します
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        public DataTable GetCdMSOKList(decimal cdYoyaku)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                var sql = @"
                            SELECT
                                CD_MSOKLIST 
                            FROM
                                TVWL022T 
                            WHERE
                                CD_HANBAITEN = :CD_HANBAITEN
                                AND CD_YOYAKU = :CD_YOYAKU
                            ";

                command.CommandText = sql;
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_YOYAKU", cdYoyaku);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 来店通知IDを更新します
        /// </summary>
        /// <param name="cdRtt">代表予約ID</param>
        /// <param name="CdMSOKLists">予約IDリスト(予約IDのカンマ区切りリスト)</param>
        public void UpdateCdRtt(decimal cdRtt, List<decimal> CdMSOKLists)
        {
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    var sql = @"
                                UPDATE TVWL022T 
                                SET
                                    CD_RTT = :CD_RTT
                                    , DT_KOSIN = SYSDATE
                                    , CD_KSNSYA = :CD_KSNSYA
                                    , CD_KSNKINO = :CD_KSNKINO 
                                WHERE
                                    CD_HANBAITEN = :CD_HANBAITEN 
                                AND CD_MSOKLIST IN (
                                ";

                    StringBuilder sb = new StringBuilder();

                    for (var i = 0; i < CdMSOKLists.Count(); i++)
                    {
                        var param = ":CD_MSOKLIST" + i.ToString();
                        sb.AppendLine(param);
                        if (i < CdMSOKLists.Count() - 1)
                        {
                            sb.AppendLine(",");
                        }
                        command.Add(param, CdMSOKLists[i]);
                    }

                    sql = sql + sb.ToString() + ")";

                    command.CommandText = sql;

                    // パラメータ構築
                    command.Add(":CD_RTT", cdRtt);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);

                    this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL022T Update Error", ex);
            }
        }

        /// <summary>
        /// 予約IDの更新をします
        /// </summary>
        /// <param name="cdYoyakuOld">旧代表予約ID</param>
        /// <param name="cdYoyakuNew">新代表予約ID</param>
        public void UpdateCdYoyaku(decimal cdYoyakuOld, decimal cdYoyakuNew)
        {
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    var sql = @"
                                UPDATE TVWL022T 
                                SET
                                    CD_YOYAKU = :CD_YOYAKU_NEW
                                    , DT_KOSIN = SYSDATE
                                    , CD_KSNSYA = :CD_KSNSYA
                                    , CD_KSNKINO = :CD_KSNKINO 
                                WHERE
                                    CD_HANBAITEN = :CD_HANBAITEN
                                AND CD_YOYAKU = :CD_YOYAKU_OLD
                                ";

                    command.CommandText = sql;

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_YOYAKU_OLD", cdYoyakuOld);
                    command.Add(":CD_YOYAKU_NEW", cdYoyakuNew);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);

                    this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL022T Update Error", ex);
            }
        }

        /// <summary>
        /// 申し送り情報を複製します
        /// </summary>
        /// <param name="cdYoyakuSource">コピー元予約ID</param>
        /// <param name="cdYoyakuTarget">コピー先予約ID</param>
        public void CopyTransferOfList(decimal cdYoyakuSource, string cdYoyakuTarget)
        {
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    var sql = @"
                                INSERT 
                                INTO TVWL022T( 
                                      CD_HANBAITEN
                                    , CD_MSOKLIST
                                    , CD_KAISYA
                                    , CD_TENPO
                                    , CD_CSTMR
                                    , CD_VCL
                                    , MJ_VALUE
                                    , KB_TUTI
                                    , DD_TUTIED
                                    , CD_STATUS
                                    , CD_RTUKE
                                    , DT_SAKUSEI
                                    , DT_KOSIN
                                    , CD_SKSISYA
                                    , CD_KSNSYA
                                    , CD_SKSIKINO
                                    , CD_KSNKINO
                                    , CD_MOUSI
                                    , CD_YOYAKU
                                    , CD_RTT
                                ) 
                                SELECT
                                      CD_HANBAITEN
                                    , TVWL022S.NEXTVAL
                                    , CD_KAISYA
                                    , CD_TENPO
                                    , CD_CSTMR
                                    , CD_VCL
                                    , MJ_VALUE
                                    , KB_TUTI
                                    , DD_TUTIED
                                    , CD_STATUS
                                    , CD_RTUKE
                                    , SYSDATE
                                    , SYSDATE
                                    , :CD_SKSISYA
                                    , :CD_KSNSYA
                                    , :CD_SKSIKINO
                                    , :CD_KSNKINO
                                    , CD_MOUSI
                                    , :CD_YOYAKU_TARGET
                                    , CD_RTT 
                                FROM
                                    TVWL022T 
                                WHERE
                                    CD_HANBAITEN = :CD_HANBAITEN
                                AND CD_YOYAKU = :CD_YOYAKU_SOURCE
                                ";

                    command.CommandText = sql;

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_YOYAKU_TARGET", cdYoyakuTarget);
                    command.Add(":CD_YOYAKU_SOURCE", cdYoyakuSource);

                    this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL022T Insert Error", ex);
            }
        }

        /// <summary>
        /// 重複している申し送り情報を取得します
        /// </summary>
        /// <param name="cdYoyaku"></param>
        public DataTable GetOverlappingTransferOfList(decimal cdYoyaku)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                var sql = @"
                            SELECT
                                CD_MSOKLIST
                                , MJ_VALUE
                                , CD_MOUSI 
                            FROM
                                TVWL022T 
                            WHERE
                                CD_HANBAITEN = :CD_HANBAITEN
                                AND CD_YOYAKU = :CD_YOYAKU 
                            ORDER BY
                                CD_MOUSI
                                , MJ_VALUE
                                , CD_MSOKLIST
                            ";
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.CommandText = sql;
                command.Add(":CD_YOYAKU", cdYoyaku);

                this.Fill(dt, command);
            }

            return dt;
        }

        /// <summary>
        /// 重複申し送りの削除をします
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        public void DeleteOverlappingTransferOfList(List<decimal> deleteList)
        {
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    var sql = @"
                                DELETE 
                                FROM
                                    TVWL022T 
                                WHERE
                                    CD_HANBAITEN = :CD_HANBAITEN
                                AND CD_MSOKLIST IN (
                                ";

                    for (var i = 0; i < deleteList.Count; i++)
                    {
                        if (i < deleteList.Count - 1)
                        {
                            sql += ":CdMSOKList" + i.ToString() + ",";
                        }
                        else
                        {
                            sql += ":CdMSOKList" + i.ToString() + ")";
                        }

                        // パラメータ構築
                        command.Add(":CdMSOKList" + i.ToString(), deleteList[i]);
                    }

                    command.CommandText = sql;
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);

                    this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL022T Delete Error", ex);
            }
        }


    }
}
