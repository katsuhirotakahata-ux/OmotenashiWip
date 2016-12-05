using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 店内利用状況詳細 モデル
    /// </summary>
    public class SC9L30328Model
    {
        #region 変数

        /// <summary>
        /// 処理結果
        /// </summary>
        public int Result { get; set; }

        public UsedTableAreaData[] TableData { get; set; }

        #endregion
    }

    public class UsedTableAreaData
    {
        public int Seat { get; set; }
    }
}
