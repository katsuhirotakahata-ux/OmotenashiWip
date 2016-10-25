using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L1DbAccess
{
    class UpdLastestUpdateRepository : BaseRepository, IUpdLastestUpdateRepository
    {
        #region コンストラクタ
        public UpdLastestUpdateRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// おもてなしDBに更新されたSMBの更新日時を最新更新日マスタへ反映します
        /// </summary>
        /// <param name="dto">最新更新日マスタのモデル</param>
        public void UpdLastestUpdate(LastestUpdateDTO dto)
        {
            //
            int ret;

            try
            {
                //
                this.Connection.Open();
                using (var tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand command = this.Connection.CreateCommand();
                        command.Transaction = tx;

                        StringBuilder sb = new StringBuilder();
                        DateTime strNow = DateTime.Now;
                        string strProgramID = "AC9L10102";

                        // 最新更新日を更新する、
                        sb.AppendLine("UPDATE TVWL101M");
                        sb.AppendLine(" SET DT_LASTUPDATE_FROM = :DT_LASTUPDATE_FROM ");
                        sb.AppendLine(",DT_KOSIN = :DT_KOSIN ");
                        sb.AppendLine(",CD_KSNAPP = :CD_KSNAPP ");
                        sb.AppendLine(" WHERE");
                        sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
                        sb.AppendLine(" AND CD_TENPO = :CD_TENPO");

                        command.CommandText = sb.ToString();

                        // パラメータ構築
                        command.Add(":CD_KAISYA", dto.CdKaisya);
                        command.Add(":CD_TENPO", dto.CdTenpo);
                        command.Add(":DT_LASTUPDATE_FROM", dto.DtLastUpdatefrom);
                        command.Add(":DT_KOSIN", strNow);
                        command.Add(":CD_KSNAPP", strProgramID);

                        // SQL発行
                        ret = this.ExecuteNonQuery(command);
                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();

                        // 例外処理のメッセージをログ出力
                        Log.Error(string.Format("LastUpdateOracleErr. message{0}", ex.Message));

                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }
        #endregion
    }
}
