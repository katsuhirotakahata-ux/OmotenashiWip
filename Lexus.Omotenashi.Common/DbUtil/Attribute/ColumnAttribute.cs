using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.Common.DbUtil.Attribute
{
    public class ColumnAttribute : System.Attribute
    {
        #region コンストラクタ
        /// <summary>
        /// ColumnAttributeを初期化する
        /// </summary>
        /// <param name="columnName">DB列名</param>
        public ColumnAttribute(string columnName)
        {
            this.ColumnName = columnName;
        }
        #endregion

        #region プロパティ

        /// <summary>
        /// DB列名
        /// </summary>
        public string ColumnName { get; set; }
        #endregion
    }
}
