using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 店内エリアテーブルマスタ
    /// </summary>
    public class TVWL302M_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TAREA = "CD_TAREA";

        /// <summary>カラム名：テーブルNO</summary>
        public const string NO_TABLE = "NO_TABLE";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL302M_DTO(string funcId, string user)
            : base("TVWL302M", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 店内エリアID
        /// </summary>
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        [Column(NO_TABLE)]
        public int NoTable { get; set; }
        #endregion
    }
}
