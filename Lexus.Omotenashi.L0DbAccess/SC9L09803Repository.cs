using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class SC9L09803Repository : CommonRepository, ISC9L09803Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public SC9L09803Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        
        /// <summary>
        /// スタッフ行動マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public List<SC9L09803DTO> GetActionMaster(string cdKaisya, string cdTenpo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"
                        -- スタッフ行動マスタ取得(SC9L09803-GetActionMaster)
                        SELECT
                            KB_ACTION,
                            MJ_ACTION,
                            KB_COLOR,
                            NO_ORDER,
                            KB_DETAIL2
                        FROM
                            TVWL313M
                        WHERE
                                CD_HANBAITEN = :CD_HANBAITEN
                            AND CD_KAISYA = :CD_KAISYA
                            AND CD_TENPO  = :CD_TENPO
                        ORDER BY
                            NO_ORDER
                    ";

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                List<SC9L09803DTO> list = new List<SC9L09803DTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                return list;
            }
        }

        /// <summary>
        /// 特定の行動を行っているSCスタッフの行動を「01: 出勤」に変更する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public int CancelScStaffAction(string cdKaisya, string cdTenpo, List<string> infoc)
        {
            DbCommand cmd = this.Connection.CreateCommand();

            
            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("--スタッフ設定設定(SC9L09803-CancelScStaffAction)");
            sql.AppendLine("UPDATE");
            sql.AppendLine("    TVWL317T");
            sql.AppendLine("SET");
            sql.AppendLine("    KB_ACTION = :DEFAULT_KB_ACTION,");
            sql.AppendLine("    KB_SCMODORI = :KB_SCMODORI,");
            sql.AppendLine("    DT_SCMODORI = :DT_SCMODORI,");
            sql.AppendLine("    DT_KOSIN = :DT_KOSIN,");
            sql.AppendLine("    CD_KSNSYA = :CD_KSNSYA,");
            sql.AppendLine("    CD_KSNKINO = :CD_KSNKINO");
            sql.AppendLine("WHERE");
            sql.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND CD_TENPO  = :CD_TENPO");
            sql.AppendLine("  AND KB_ACTION IN");
            sql.AppendLine("      (");
            for (int i = 0; i < infoc.Count; i++)
            {
                if (i == 0)
                {
                    sql.AppendLine(":KB_ACTION_" + infoc[i]);
                }
                else
                {
                    sql.AppendLine(", :KB_ACTION_" + infoc[i]);
                }

                cmd.Add(":KB_ACTION_" + infoc[i], infoc[i]);
            }
            sql.AppendLine("      )");

            cmd.CommandText = sql.ToString();

            // パラメータ設定
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);
            cmd.Add(":DEFAULT_KB_ACTION", L3Constant.DB.KB_ACTION.OFFICE_IN);
            cmd.Add(":KB_SCMODORI", String.Empty);
            cmd.Add(":DT_SCMODORI", String.Empty);
            cmd.Add(":DT_KOSIN", DateTime.Now);
            cmd.Add(":CD_KSNSYA", UserId);
            cmd.Add(":CD_KSNKINO", ProgramId);

            return ExecuteNonQuery(cmd);
            
        }

        /// <summary>
        /// スタッフ設定マスタ削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public int DeleteActionMaster(string cdKaisya, string cdTenpo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--スタッフ設定設定(SC9L09803-DeleteActionMaster) 
                DELETE
                FROM
                  TVWL313M
                WHERE
                      CD_HANBAITEN = :CD_HANBAITEN
                  AND CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO";

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                return ExecuteNonQuery(cmd);
            }
        }


    }
}
