using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Reflection;
using Lexus.Omotenashi.L3Biz.DTO;
using System.Data.OracleClient;

namespace Lexus.Omotenashi.L3DbAccess
{
    public abstract class L3BaseRepository : BaseRepository, IL3BaseRepository
    {
        #region コンストラクタ
        public L3BaseRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// null判定付データ取得
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        protected object GetNullOrValue(object param)
        {
            if (param == null)
            {
                return DBNull.Value;
            }
            else
            {
                return param;
            }
        }

        /// <summary>
        /// Insert（１件）
        /// </summary>
        /// <param name="row">登録DataRow</param>
        /// <returns>登録行数</returns>
        public int InsertRow(DataRow row)
        {
            int count = 0;

            DbCommand cmd = MakeCommandForInsertRow(row);
            count += ExecuteNonQuery(cmd);

            return count;
        }

        /// <summary>
        /// Insert（複数件）
        /// </summary>
        /// <param name="rows">登録DataRow</param>
        /// <returns>登録行数</returns>
        public int InsertRows(List<DataRow> rows)
        {
            int count = 0;

            foreach (var row in rows)
            {
                DbCommand cmd = MakeCommandForInsertRow(row);
                count += ExecuteNonQuery(cmd);
            }

            return count;
        }

        /// <summary>
        /// PKによるUPDATE（１件）
        /// </summary>
        /// <param name="row">更新DataRow</param>
        /// <returns>更新行数</returns>
        public int UpdateRow(DataRow row)
        {
            int count = 0;

            DbCommand cmd = MakeCommandForUpdateRow(row);
            count += ExecuteNonQuery(cmd);

            return count;
        }

        /// <summary>
        /// PKによるUPDATE（複数件）
        /// </summary>
        /// <param name="rows">更新DataRow</param>
        /// <returns>更新行数</returns>
        public int UpdateRows(List<DataRow> rows)
        {
            int count = 0;

            foreach (var row in rows)
            {
                DbCommand cmd = MakeCommandForUpdateRow(row);
                count += ExecuteNonQuery(cmd);
            }

            return count;
        }

        /// <summary>
        /// PKによるDELETE（１件）
        /// </summary>
        /// <param name="row">削除DataRow</param>
        /// <returns>削除行数</returns>
        public int DeleteRow(DataRow row)
        {
            int count = 0;

            DbCommand cmd = MakeCommandForDeleteRow(row);
            count += ExecuteNonQuery(cmd);

            return count;
        }

        /// <summary>
        /// PKによるDELETE（複数件）
        /// </summary>
        /// <param name="rows">削除DataRow</param>
        /// <returns>削除行数</returns>
        public int DeleteRows(List<DataRow> rows)
        {
            int count = 0;

            foreach (var row in rows)
            {
                DbCommand cmd = MakeCommandForDeleteRow(row);
                count += ExecuteNonQuery(cmd);
            }

            return count;
        }

        /// <summary>
        /// 指定した列に値があるか判定する
        /// </summary>
        /// <param name="row">DataRow</param>
        /// <param name="colName">カラム名</param>
        /// <returns>指定した列がNullではない場合：true／それ以外：false</returns>
        protected bool HasValue(DataRow row, string colName)
        {
            return !row.IsNull(colName);
        }

        /// <summary>
        /// コマンドパラメータを設定する
        /// </summary>
        /// <param name="cmd">コマンド</param>
        /// <param name="row">DataRow</param>
        /// <param name="colName">カラム名</param>
        protected void SetCmdParam(ref DbCommand cmd, DataRow row, string colName)
        {
            cmd.Add(":" + colName, row[colName]);
        }
    }
}
