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
    public class LayoutM_DTO : BaseDTO
    {
        public LayoutM_DTO()
            : base("TVWL312M", string.Empty, string.Empty)
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public LayoutM_DTO(string funcId, string user)
            : base("TVWL312M", funcId, user)
        {
        }

        /// <summary>
        /// 会社コード
        /// </summary>
        [PrimaryKey]
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [PrimaryKey]
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [PrimaryKey]
        [Column("CD_TFLOOR")]
        public string CdTFloor { get; set; }

        /// <summary>
        /// レイアウトID
        /// </summary>
        [PrimaryKey]
        [Column("CD_VLAYOUT")]
        public string CdVLayout { get; set; }

        /// <summary>
        /// 表示区画No
        /// </summary>
        [PrimaryKey]
        [Column("NO_DISPAREA")]
        public int NoDispArea { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTArea { get; set; }
    }
}
