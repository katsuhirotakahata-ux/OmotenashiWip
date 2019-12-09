using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// トランザクションデータ削除データアクセスクラス
    /// </summary>
    public class BC9L09907Repository : BaseRepository, IBC9L09907Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public BC9L09907Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// SQLを実施
        /// </summary>
        /// <param name="sqlStr">SQL文</param>
        /// <returns>更新件数</returns>
        public int SQLImplement(string sqlStr)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {

                    command.CommandText = sqlStr;

                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("SQLImplement Error", ex);
            }

            return ret;

        }
    }
}
