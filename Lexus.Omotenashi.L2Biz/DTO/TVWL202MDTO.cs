using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2Biz.DTO
{
    /// <summary> 
    /// 来店通知_非通知種別マスタDTO
    /// </summary> 
    public class TVWL202MDTO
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
        /// 非通知種別コード
        /// </summary>
        [Column("CD_HTSYUBETU")]
        public string CdHtsyubetu { get; set; }

        /// <summary>
        /// 非通知種別名称
        /// </summary>
        [Column("MJ_HTNM")]
        public string MjHtnm { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column("DT_KOSIN")]
        public DateTime DtKosin { get; set; }


    }
}

