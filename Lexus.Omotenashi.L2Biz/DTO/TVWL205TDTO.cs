using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2Biz.DTO
{
    /// <summary>
    /// 来店通知_eケア
    /// </summary>
    public class TVWL205TDTO
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// eケア情報連番
        /// </summary>
        [Column("CD_ECARE")]
        public decimal CdEcare { get; set; }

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
        /// ウォーニング名称
        /// </summary>
        [Column("MJ_MEISYO")]
        public string MjMeisyo { get; set; }

        /// <summary>
        /// 顧客連絡済みフラグ
        /// </summary>
        [Column("MJ_CSTREN")]
        public string MjCstren { get; set; }

        /// <summary>
        /// データ作成日時
        /// </summary>
        [Column("DT_SAKUSEI")]
        public DateTime DtSakusei { get; set; }

    }
}

