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
    public class TabM_DTO : BaseDTO
    {
        public TabM_DTO()
            : base("TVWL315M", string.Empty, string.Empty)
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TabM_DTO(string funcId, string user)
            : base("TVWL315M", funcId, user)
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
    }
}
