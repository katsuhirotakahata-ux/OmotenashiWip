using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class CopyBatchTargetTenpoDTO
    {
        /// <summary>
        /// 複製元会社コード
        /// </summary>
        [Column("CD_FROMKAISYA")]
        public string cdFromKaisya { get; set; }

        /// <summary>
        /// 複製先会社コード
        /// </summary>
        [Column("CD_TOKAISYA")]
        public string cdToKaisya { get; set; }

        /// <summary>
        /// 複製元店舗コード
        /// </summary>
        [Column("CD_FROMTENPO")]
        public string cdFromTenpo { get; set; }

        /// <summary>
        /// 複製先店舗コード
        /// </summary>
        [Column("CD_TOTENPO")]
        public string cdToTenpo { get; set; }

        /// <summary>
        /// 来店目的プレフィックス
        /// </summary>
        [Column("MJ_MOKUPREFIX")]
        public string mjMokuPrefix { get; set; }

        /// <summary>
        /// 前回起動日時
        /// </summary>
        [Column("DT_LASTUPDATE")]
        public DateTime dtLastUpdate { get; set; }

        /// <summary>
        /// 有効フラグ
        /// </summary>
        [Column("KB_ENABLE")]
        public string kbEnable { get; set; }
    }

    public class CopyBatchStartDatetime
    {
        /// <summary>
        /// SYSDATE
        /// </summary>
        [Column("SYSDATE")]
        public DateTime sysDate { get; set; }

    }
}
