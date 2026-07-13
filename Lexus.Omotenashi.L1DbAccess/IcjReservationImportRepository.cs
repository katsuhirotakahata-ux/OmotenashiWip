using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L1DbAccess.Interface;
using System;
using System.Data.Common;

namespace Lexus.Omotenashi.L1DbAccess
{
    /// <summary>
    /// 現行i-CROP-J予約腹持ちインポートリポジトリ
    /// </summary>
    class IcjReservationImportRepository : BaseRepository, IIcjReservationImportRepository
    {
        #region コンストラクタ
        public IcjReservationImportRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 指定されたMERGE SQLをおもてなしDBに対して実行する。
        /// </summary>
        /// <param name="sql">MERGE SQL文字列（パラメータ値埋め込み済み）</param>
        public void MergeTable(string sql)
        {
            try
            {
                this.Connection.Open();
                using (var tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand command = this.Connection.CreateCommand();
                        command.Transaction = tx;
                        command.CommandText = sql;
                        this.ExecuteNonQuery(command);
                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        Log.Error(string.Format("IcjReservationImport MergeTable エラー: {0}", ex.Message));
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
