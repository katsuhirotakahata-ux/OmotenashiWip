using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    public interface IL3BaseRepository
    {
        /// <summary>
        /// Insert（１件）
        /// </summary>
        /// <param name="row">登録DataRow</param>
        /// <returns>登録行数</returns>
        int InsertRow(DataRow row);

        /// <summary>
        /// Insert（複数件）
        /// </summary>
        /// <param name="rows">登録DataRow</param>
        /// <returns>登録行数</returns>
        int InsertRows(List<DataRow> rows);

        /// <summary>
        /// PKによるUPDATE（１件）
        /// </summary>
        /// <param name="row">更新DataRow</param>
        /// <returns>更新行数</returns>
        int UpdateRow(DataRow row);

        /// <summary>
        /// PKによるUPDATE（複数件）
        /// </summary>
        /// <param name="rows">更新DataRow</param>
        /// <returns>更新行数</returns>
        int UpdateRows(List<DataRow> rows);

        /// <summary>
        /// PKによるDELETE（１件）
        /// </summary>
        /// <param name="row">削除DataRow</param>
        /// <returns>削除行数</returns>
        int DeleteRow(DataRow row);

        /// <summary>
        /// PKによるDELETE（複数件）
        /// </summary>
        /// <param name="rows">削除DataRow</param>
        /// <returns>削除行数</returns>
        int DeleteRows(List<DataRow> rows);
    }
}
