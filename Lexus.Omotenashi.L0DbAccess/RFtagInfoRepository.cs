using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class RFtagInfoRepository : BaseRepository, IRFtagInfoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public RFtagInfoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// RFID重複チェック
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="njTagInfo"></param>
        /// <returns>重複レコード数※0:重複なし 0以外:重複あり</returns>
        public int CheckDuplicationRFID(string cdKaisya, string cdTenpo, string mjTagInfo)
        {

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" -- RFID重複チェック(SC9L30918) --                    ");
            sql.AppendLine("SELECT                                                ");
            sql.AppendLine("  COUNT(*) AS COUNT                                   ");
            sql.AppendLine("FROM                                                  ");
            sql.AppendLine("  TVWL315T L315T                                      ");
            sql.AppendLine("LEFT JOIN                                             ");
            sql.AppendLine("  TVWL313T L313T                                      ");
            sql.AppendLine("ON                                                    ");
            sql.AppendLine("  L313T.CD_HANBAITEN = L315T.CD_HANBAITEN             ");
            sql.AppendLine("  AND L313T.CD_KAISYA = L315T.CD_KAISYA               ");
            sql.AppendLine("  AND L313T.CD_TENPO = L315T.CD_TENPO                 ");
            sql.AppendLine("  AND L313T.DD_WASHPLAN = L315T.DD_WASHPLAN           ");
            sql.AppendLine("  AND L313T.NO_WASH = L315T.NO_WASH                   ");
            sql.AppendLine("WHERE                                                 ");
            sql.AppendLine("  L315T.CD_HANBAITEN = :CD_HANBAITEN                  ");
            sql.AppendLine("  AND L315T.CD_KAISYA = :CD_KAISYA                    ");
            sql.AppendLine("  AND L315T.CD_TENPO = :CD_TENPO                      ");
            sql.AppendLine("  AND L315T.MJ_TAGINFO = :MJ_TAGINFO                  ");
            sql.AppendLine("  AND (L313T.CD_WASHSTAT = :CD_WASHSTAT_WAIT          ");
            sql.AppendLine("       OR L313T.CD_WASHSTAT = :CD_WASHSTAT_WORKING )  ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":MJ_TAGINFO", mjTagInfo.PadRight(12, ' '));
                cmd.Add(":CD_WASHSTAT_WAIT", L3Constant.DB.CD_WASHSTAT.WAIT);
                cmd.Add(":CD_WASHSTAT_WORKING", L3Constant.DB.CD_WASHSTAT.WORKING);

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                int RecordCount = int.Parse(dt.Rows[0][0].ToString());

                return RecordCount;
            }

        }

        /// <summary>
        /// RFID登録情報更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="mjTagInfo">RFIDタグ情報</param>
        /// <returns></returns>
        public int UpdateRFID(string cdKaisya, string cdTenpo, decimal cdRtt, string mjTagInfo)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" -- RFID登録情報更新(SC9L30918) --   ");
            sql.AppendLine("UPDATE                               ");
            sql.AppendLine("  TVWL315T L315T                     ");
            sql.AppendLine("SET L315T.DT_RFIDLINK = :DT_RFIDLINK ");
            sql.AppendLine("    ,L315T.MJ_TAGINFO = :MJ_TAGINFO  ");
            sql.AppendLine("      , DT_KOSIN     =  SYSTIMESTAMP ");
            sql.AppendLine("      , CD_KSNSYA    = :CD_KSNSYA    ");
            sql.AppendLine("      , CD_KSNKINO   = :CD_KSNKINO   ");
            sql.AppendLine("WHERE                                ");
            sql.AppendLine("  L315T.CD_HANBAITEN = :CD_HANBAITEN       ");
            sql.AppendLine("  AND L315T.CD_KAISYA = :CD_KAISYA       ");
            sql.AppendLine("  AND L315T.CD_TENPO = :CD_TENPO     ");
            sql.AppendLine("  AND L315T.CD_RTT = :CD_RTT         ");
            sql.AppendLine("  AND L315T.KB_DELETE = :KB_DELETE   ");


            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_RTT", cdRtt);

                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                if (string.IsNullOrEmpty(mjTagInfo))
                {
                    //RFIDタグがNULLの場合は削除
                    cmd.Add(":DT_RFIDLINK", DBNull.Value);
                    cmd.Add(":MJ_TAGINFO", DBNull.Value);
                }
                else
                {
                    //上記以外の場合は更新

                    //セルフ洗車紐付け日時は現在日時で更新する
                    cmd.Add(":DT_RFIDLINK", DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")));
                    cmd.Add(":MJ_TAGINFO", mjTagInfo.PadRight(12, ' '));
                }

                return ExecuteNonQuery(cmd);
            }
        }
    }
}
