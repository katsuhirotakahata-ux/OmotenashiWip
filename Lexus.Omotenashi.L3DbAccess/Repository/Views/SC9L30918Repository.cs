using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    /// <summary>
    /// セルフ洗車番号登録
    /// </summary>
    public class SC9L30918Repository : L3BaseRepository, ISC9L30918Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30918Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// 未使用RFIDタグリストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public List<SC9L30918_DTO> GetRFIDList(string cdKaisya, string cdTenpo)
        {
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("--未使用RFIDリスト取得                               ");
            sql.AppendLine("SELECT                                               ");
            sql.AppendLine("  M323M.MJ_TAGINFO                                   ");
            sql.AppendLine("FROM                                                 ");
            sql.AppendLine("  TVWL323M M323M                                     ");
            sql.AppendLine("LEFT JOIN                                            ");
            sql.AppendLine("  (                                                  ");
            sql.AppendLine("    --除外する(使用中)RFIDリストを取得               ");
            sql.AppendLine("    SELECT                                           ");
            sql.AppendLine("      L315T.CD_HANBAITEN AS CD_HANBAITEN             ");
            sql.AppendLine("     ,L315T.CD_KAISYA AS CD_KAISYA                   ");
            sql.AppendLine("     ,L315T.CD_TENPO AS CD_TENPO                     ");
            sql.AppendLine("     ,L315T.MJ_TAGINFO AS MJ_TAGINFO                 ");
            sql.AppendLine("    FROM                                             ");
            sql.AppendLine("      TVWL315T L315T                                 ");
            //sql.AppendLine("    LEFT JOIN                                        "); 
            //sql.AppendLine("      TVWL313T L313T                                 ");
            //sql.AppendLine("    ON                                               ");
            //sql.AppendLine("      L313T.CD_KAISYA = L315T.CD_KAISYA              ");
            //sql.AppendLine("      AND L313T.CD_TENPO = L315T.CD_TENPO            ");
            //sql.AppendLine("      AND L313T.DD_WASHPLAN = L315T.DD_WASHPLAN      ");
            //sql.AppendLine("      AND L313T.NO_WASH = L315T.NO_WASH              ");
            sql.AppendLine("    WHERE                                            ");
            sql.AppendLine("      L315T.CD_HANBAITEN = :CD_HANBAITEN             ");
            sql.AppendLine("      AND L315T.CD_KAISYA = :CD_KAISYA               ");
            sql.AppendLine("      AND L315T.CD_TENPO = :CD_TENPO                 ");
            sql.AppendLine("      AND L315T.DD_WASHPLAN = :DT_TODAY              ");
            sql.AppendLine("      AND L315T.KB_DELETE = :KB_DELETE               ");
            //sql.AppendLine("      AND L313T.CD_WIPESTAT <> :CD_WIPESTAT_COMPLETE ");
            sql.AppendLine("      AND L315T.MJ_TAGINFO IS NOT NULL               ");
            sql.AppendLine("  ) T1                                               ");
            sql.AppendLine("ON                                                   ");
            sql.AppendLine("  T1.CD_HANBAITEN = M323M.CD_HANBAITEN               ");
            sql.AppendLine("  AND T1.CD_KAISYA = M323M.CD_KAISYA                 ");
            sql.AppendLine("  AND T1.CD_TENPO = M323M.CD_TENPO                   ");
            sql.AppendLine("  AND T1.MJ_TAGINFO = M323M.MJ_TAGINFO               ");
            sql.AppendLine("WHERE M323M.CD_HANBAITEN = :CD_HANBAITEN             ");
            sql.AppendLine("  AND M323M.CD_KAISYA = :CD_KAISYA                   ");
            sql.AppendLine("  AND M323M.CD_TENPO = :CD_TENPO                     ");
            sql.AppendLine("  AND M323M.KB_ENABLE = :KB_RFID_ENABLE              ");
            sql.AppendLine("  AND T1.MJ_TAGINFO IS NULL                          ");
            sql.AppendLine("ORDER BY M323M.MJ_TAGINFO                            ");


            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":DT_TODAY", DateTime.Now.ToString("yyyyMMdd"));
                //cmd.Add(":CD_WIPESTAT_COMPLETE", L3Constant.DB.CD_WIPESTAT.COMPLETE);
                cmd.Add(":KB_RFID_ENABLE", L3Constant.DB.KB_RFID_ENABLE.ENABLE);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                List<SC9L30918_DTO> result = new List<SC9L30918_DTO>();

                CommonUtil.SetDTOListValueFromDataTable(result, dt);

                return result;
            }

        }

    }
}
