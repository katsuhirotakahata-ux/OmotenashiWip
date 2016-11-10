using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class OC9L00212Repository : BaseRepository, IOC9L00212Repository
    {
        #region コンストラクタ
        public OC9L00212Repository(string programId, string userId, DbConnection connection)
            : base(programId,userId,connection)
        {
        }
        #endregion


        #region メソッド

        /// <summary>
        /// ご用命入力補助マスタ データ取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="mokutekiCd"></param>
        /// <returns></returns>
        public List<SettingMasterDTO> GetInputAssistanceList(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd)
        {

            List<SettingMasterDTO> list = new List<SettingMasterDTO>();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_KAISYA");
                sb.AppendLine("  , CD_TENPO");
                sb.AppendLine("  , CD_GOYOMEI AS CD_SETTING");
                sb.AppendLine("  , MJ_TEXT AS MJ_SETTING");
                sb.AppendLine("  , MJ_VALUE AS MJ_SETVALUE");
                sb.AppendLine("  , CD_SORT");
                sb.AppendLine("  , MJ_SIYOU");
                sb.AppendLine("  , DT_SAKUSEI");
                sb.AppendLine("  , DT_KOSIN");
                sb.AppendLine("  , CD_SKSISYA");
                sb.AppendLine("  , CD_KSNSYA");
                sb.AppendLine("  , CD_SKSIKINO");
                sb.AppendLine("  , CD_KSNKINO");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL220M");
                sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND CD_TENPO = :CD_TENPO");
                sb.AppendLine("  AND MJ_SIYOU = '1'/*１：使用中*/");
                sb.AppendLine("  ORDER BY CD_SORT");

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                //command.Add(":CD_RTT", rttCd);
                //command.Add(":CD_MOKUTEKI", mokutekiCd);

                DataTable dt = new DataTable();
                // TODO
                this.Fill(dt, command);

                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="mokutekiCd"></param>
        /// <returns></returns>
        public OC9L00212DTO GetOC9L00212(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd)
        {
           
            OC9L00212DTO dto = new OC9L00212DTO();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  T2.DT_YOYAKU");
                sb.AppendLine("  , T1.DT_UKETSIKE");
                sb.AppendLine("  , T1.DT_KENTI");
                sb.AppendLine("  , T1.CD_TENPO");
                sb.AppendLine("  , T1.CD_KAISYA");
                sb.AppendLine("  , T1.KB_RTT");
                sb.AppendLine("  , T1.CD_UKEST");
                sb.AppendLine("  , T1.FG_YOTEI");
                sb.AppendLine("  , T2.TM_YOTEI");
                sb.AppendLine("  , T2.CD_MOKUTEKI");
                sb.AppendLine("  , T2.KJ_MOKUTEKI");
                sb.AppendLine("  , TO_CHAR(TO_DATE(T2.DD_HKYOTEI,'YYYYMMDD'),'MM/DD') AS DD_HKYOTEI");
                sb.AppendLine("  , TO_CHAR(TO_DATE(T2.TM_HKYOTEI,'HH24MI'),'HH24:MI') AS TM_HKYOTEI");
                sb.AppendLine("  , T2.MJ_SMBMEM");
                sb.AppendLine("  , T1.KB_MATIAZUKARI");
                sb.AppendLine("  , TO_CHAR(TO_DATE(T1.DD_MODORI,'YYYYMMDD'),'MM/DD') AS DD_MODORI");
                sb.AppendLine("  , TO_CHAR(TO_DATE(T1.TM_MODORI,'HH24MI'),'HH24:MI') AS TM_MODORI");
                sb.AppendLine("  , T1.MJ_SNTAGYME");
                sb.AppendLine("FROM");
                sb.AppendLine("  TVWL225T T1");
                sb.AppendLine("  LEFT JOIN TVWL101T T2");
                sb.AppendLine("    ON T1.CD_KAISYA = T2.CD_KAISYA");
                sb.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO");
                sb.AppendLine("    AND T2.CD_YOYAKU = T1.CD_YOYAKU");
                sb.AppendLine("    AND TRUNC(TO_DATE(T2.DT_YOYAKU,'YYYYMMDD')) = :TODAY");
                sb.AppendLine("WHERE");
                sb.AppendLine("  T1.CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
                sb.AppendLine("  AND T1.CD_RTT = :CD_RTT");
                sb.AppendLine("ORDER BY");
                sb.AppendLine("  T1.CD_RTT");

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", rttCd);
                command.Add(":TODAY", DateTime.Today);
                //command.Add(":CD_MOKUTEKI", mokutekiCd);
 
                DataTable dt = new DataTable();
                // TODO
                this.Fill(dt, command);
  
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
            }

            return dto;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttCd"></param>
        /// <param name="mokutekiCd"></param>
        /// <param name="mokutekiMj"></param>
        /// <param name="matiazukariKb"></param>
        /// <param name="modoriDd"></param>
        /// <param name="modoriTm"></param>
        /// <param name="sntagymeMj"></param>
        /// <returns></returns>
        public int UpdateOC9L00212(string kaisyaCd, string tenpoCd, decimal rttCd, decimal mokutekiCd, string mokutekiMj, string matiazukariKb, string modoriDd, string modoriTm,  string sntagymeMj)
        {
           int ret = 0;
           try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        using (DbCommand command = this.Connection.CreateCommand())
                        {
                            command.Transaction = tx;

                            // SQL構築
                            StringBuilder sql = new StringBuilder();

                            sql.AppendLine("UPDATE TVWL225T");
                            sql.AppendLine("SET");
                            sql.AppendLine("  CD_MOKUTEKI = :CD_MOKUTEKI");
                            sql.AppendLine("  , MJ_MOKUTEKI = ");
                            sql.AppendLine("      (SELECT");
                            sql.AppendLine("        MJ_MOKUTEKI");
                            sql.AppendLine("      FROM");
                            sql.AppendLine("        TVWL221M");
                            sql.AppendLine("      WHERE");
                            sql.AppendLine("        CD_KAISYA = :CD_KAISYA");
                            sql.AppendLine("        and CD_TENPO = :CD_TENPO");
                            sql.AppendLine("        and CD_MOKUTEKI = :CD_MOKUTEKI)");
                            sql.AppendLine("  , KB_MATIAZUKARI = :KB_MATIAZUKARI");
                            sql.AppendLine("  , DD_MODORI = :DD_MODORI");
                            sql.AppendLine("  , TM_MODORI = :TM_MODORI");
                            sql.AppendLine("  , MJ_SNTAGYME = :MJ_SNTAGYME");
                            sql.AppendLine("  , DT_KOSIN = :DT_KOSIN");
                            sql.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
                            sql.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
                            sql.AppendLine("WHERE");
                            sql.AppendLine("  CD_KAISYA = :CD_KAISYA");
                            sql.AppendLine("  AND CD_TENPO = :CD_TENPO");
                            sql.AppendLine("  AND CD_RTT = :CD_RTT");

                            command.CommandText = sql.ToString();

                            // パラメータ構築
                            command.Add(":CD_KAISYA", kaisyaCd);
                            command.Add(":CD_TENPO", tenpoCd);
                            command.Add(":CD_RTT", rttCd);
                            command.Add(":CD_MOKUTEKI", mokutekiCd);
                            //command.Add(":MJ_MOKUTEKI", mokutekiMj);
                            command.Add(":KB_MATIAZUKARI", matiazukariKb);
                            command.Add(":DD_MODORI", modoriDd);
                            command.Add(":TM_MODORI", modoriTm);
                            command.Add(":MJ_SNTAGYME", sntagymeMj);
                            command.Add(":CD_KSNSYA", this.UserId);
                            command.Add(":CD_KSNKINO", this.ProgramId);
                            command.Add(":DT_KOSIN", DateTime.Now);

                             ret = this.ExecuteNonQuery(command);
                        }
                        // コミット
                        tx.Commit();
                    }
                    catch (Exception)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }

            return ret;
        }

        #endregion
    }
}
