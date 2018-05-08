using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface;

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
        /// RFID重複チェック
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="njTagInfo"></param>
        /// <returns>重複レコード数※0:重複なし 0以外:重複あり</returns>
        public int CheckDuplicationRFID(string cdKaisya, string cdTenpo, string mjTagInfo)
        {

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" -- RFID重複チェック(SC9L30918) --   ");
            sql.AppendLine("SELECT                               ");
            sql.AppendLine("  COUNT(1) AS DATACNT                ");
            sql.AppendLine("FROM                                 ");
            sql.AppendLine("  TVWL315T L315T                     ");
            sql.AppendLine("LEFT JOIN                            ");
            sql.AppendLine("  TVWL313T L313T                     ");
            sql.AppendLine("ON                                   ");
            sql.AppendLine("  L313T.cd_kaisya = L315T.cd_kaisya  ");
            sql.AppendLine("  AND L313T.cd_vcl = L315T.cd_vcl    ");
            sql.AppendLine("WHERE                                ");
            sql.AppendLine("  L315T.cd_kaisya = :CD_KAISYA       ");
            sql.AppendLine("  AND L315T.cd_tenpo = :CD_TENPO     ");
            sql.AppendLine("  AND L315T.MJ_TAGINFO = :MJ_TAGINFO ");
            sql.AppendLine("  AND (L313T.cd_washstat = '01'      ");
            sql.AppendLine("       OR L313T.cd_washstat = '10')  ");
            
            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":MJ_TAGINFO", mjTagInfo);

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
            sql.AppendLine("  tvwl315T L315T                     ");
            sql.AppendLine("SET L315T.DT_RFIDLINK = :DT_RFIDLINK ");
            sql.AppendLine("    ,L315T.MJ_TAGINFO = :MJ_TAGINFO  ");
            sql.AppendLine("WHERE                                ");
            sql.AppendLine("  L315T.cd_kaisya = :CD_KAISYA       ");
            sql.AppendLine("  AND L315T.cd_tenpo = :CD_TENPO     ");
            sql.AppendLine("  AND L315T.cd_rtt = :CD_RTT         ");

            using (DbCommand cmd = Connection.CreateCommand())
            {
                cmd.CommandText = sql.ToString();
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_RTT", cdRtt);

                if (string.IsNullOrEmpty(mjTagInfo))
                {
                    //RFIDタグがNULLの場合は削除
                    cmd.Add(":DT_RFIDLINK", "NULL");
                    cmd.Add(":MJ_TAGINFO", "NULL");
                }
                else 
                {
                    //上記以外の場合は更新

                    //セルフ洗車紐付け日時は現在日時で更新する
                    cmd.Add(":DT_RFIDLINK", DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")));
                    cmd.Add(":MJ_TAGINFO", mjTagInfo);
                }
                
                return ExecuteNonQuery(cmd);
            }

        }

    }


    
}
