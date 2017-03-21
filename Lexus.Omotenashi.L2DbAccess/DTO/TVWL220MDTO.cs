using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2DbAccess.DTO
{
    /// <summary> 
    /// ご用命入力補助マスタDTO
    /// </summary> 
    public class TVWL220MDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        [Column("CD_GOYOMEI")]
        public string CdGoyomei { get; set; }

        /// <summary>
        /// ボタン名称
        /// </summary>
        [Column("MJ_TEXT")]
        public string MjText { get; set; }

        /// <summary>
        /// 登録文字列
        /// </summary>
        [Column("MJ_VALUE")]
        public string MjValue { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("CD_SORT")]
        public decimal CdSort { get; set; }

        /// <summary>
        /// 使用フラグ
        /// </summary>
        [Column("MJ_SIYOU")]
        public string MjSiyou { get; set; }
    }
}

