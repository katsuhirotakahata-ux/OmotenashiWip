using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.Common.DbUtil;
using System.Data;


namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class StaffActionMasterDTO : CommonDTO
    {
        
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StaffActionMasterDTO(string funcId, string user)
            : base("TVWL313M", funcId, user)
        {
        }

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
        /// 行動区分
        /// </summary>
        [Column("KB_ACTION")]
        public string KbAction { get; set; }

        /// <summary>
        /// 行動名称
        /// </summary>
        [Column("MJ_ACTION")]
        public string MjAction { get; set; }

        /// <summary>
        /// 色区分
        /// </summary>
        [Column("KB_COLOR")]
        public string KbColor { get; set; }

        /// <summary>
        /// 使用区分
        /// </summary>
        [Column("KB_USED")]
        public string KbUsed { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_ORDER")]
        public int NoOrder { get; set; }

        /// <summary>
        /// 詳細項目1
        /// </summary>
        [Column("KB_DETAIL1")]
        public string KbDetail1 { get; set; }

        /// <summary>
        /// 詳細項目2 - 時間設定不可区分
        /// </summary>
        [Column("KB_DETAIL2")]
        public string KbDetail2 { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        [Column("CD_HANBAITEN")]
        public string hanbaitenCd { get; set; }

    }
}
