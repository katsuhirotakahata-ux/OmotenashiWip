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
    public class OC9L00213Repository : BaseRepository, IOC9L00213Repository
    {
        #region コンストラクタ
        public OC9L00213Repository(string programId, string userId, DbConnection connection)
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
        /// <returns></returns>
        public List<OC9L00213DTO> GetOC9L00213(string kaisyaCd, string tenpoCd, decimal rttCd)
        {

            List<OC9L00213DTO> list = new List<OC9L00213DTO>();
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                command.CommandText = sb.ToString();
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", rttCd);
 
                DataTable dt = new DataTable();
                // TODO
                // this.Fill(dt, command);

                CommonUtil.SetDTOListValueFromDataTable<OC9L00213DTO>(list, dt);
            }

            return list;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public int UpdateOC9L00213(List<OC9L00213DTO> list)
        {
           int ret = 0;
           try
            {
                this.Connection.Open();
                using (DbTransaction tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        foreach (OC9L00213DTO dto in list)
                        {
                            using (DbCommand command = this.Connection.CreateCommand())
                            {
                                command.Transaction = tx;

                                // SQL構築
                                StringBuilder sql = new StringBuilder();

                                command.CommandText = sql.ToString();

                                // 来店_客リスト 作成
                                // 来店_客リスト 更新


                                // パラメータ構築
                                command.Add(":CD_RTT", dto.rttCd);
                                command.Add(":CD_KAOTUTI", dto.kaotutiCd);
                                command.Add(":CD_CSTMR", dto.cstmrCd);
                                command.Add(":KN_OKYAKUSE", dto.okyakuseKn);
                                command.Add(":KN_OKYAKUME", dto.okyakumeKn);
                                command.Add(":KJ_OKYAKUSE", dto.okyakuseKj);
                                command.Add(":KJ_OKYAKUME", dto.okyakumeKj);
                                command.Add(":KB_ZOKUGARA", dto.zokugaraKb);
                                command.Add(":CD_SKSISYA", this.UserId);
                                command.Add(":CD_KSNSYA", this.UserId);
                                command.Add(":CD_SKSIKINO", this.ProgramId);
                                command.Add(":CD_KSNKINO", this.ProgramId);

                                ret = this.ExecuteNonQuery(command);
                            }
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
