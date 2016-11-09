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

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", rttCd);
                command.Add(":CD_MOKUTEKI", mokutekiCd);
 
                DataTable dt = new DataTable();
                // TODO
                // this.Fill(dt, command);
  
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
                            command.CommandText = sql.ToString();

                            // パラメータ構築
                            command.Add(":CD_KAISYA", kaisyaCd);
                            command.Add(":CD_TENPO", tenpoCd);
                            command.Add(":CD_RTT", rttCd);
                            command.Add(":CD_MOKUTEKI", mokutekiCd);
                            command.Add(":MJ_MOKUTEKI", mokutekiMj);
                            command.Add(":KB_MATIAZUKARI", matiazukariKb);
                            command.Add(":DD_MODORI", modoriDd);
                            command.Add(":TM_MODORI", modoriTm);
                            command.Add(":MJ_SNTAGYME", sntagymeMj);
                            command.Add(":CD_KSNSYA", this.UserId);
                            command.Add(":CD_KSNKINO", this.ProgramId);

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
