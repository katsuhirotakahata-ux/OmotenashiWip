using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO.Matser
{
    /// <summary>
    /// お客様タブマスタDTO
    /// </summary>
    public class TabM_DTO : BaseDTO
    {
        public const string TABLE_ID = "TVWL315M";

        public TabM_DTO()
            : base(TABLE_ID, string.Empty, string.Empty)
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TabM_DTO(string funcId, string user)
            : base(TABLE_ID, funcId, user)
        {
        }

        [PrimaryKey]
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        [PrimaryKey]
        [Column("CD_Tenpo")]
        public string CdTenpo { get; set; }

        [PrimaryKey]
        [Column("CD_VTAB")]
        public string CdVtab { get; set; }

        [Column("MJ_VTAB")]
        public string MjVtab { get; set; }

        [Column("NO_DISPORDR")]
        public int NoDispOrdr { get; set; }

        [Column("MJ_VTABURL")]
        public string MjVtabUrl { get; set; }

        [Column("KB_BADGE")]
        public string KbBadge { get; set; }
    }
}
