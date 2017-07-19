using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class ReservationCheckMekaDTO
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
        /// 予約年月日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public string CdYoyaku { get; set; }

        /// <summary>
        /// SMB予約ID
        /// </summary>
        [Column("CD_SMBYOYAKU")]
        public string CdSmbyoyaku { get; set; }

        /// <summary>
        /// 更新日
        /// </summary>
        [Column("DT_KOSIN")]
        public string DtKosin { get; set; }


        /// <summary>
        /// エンジニア計画ＤＢ.ストール社員コード
        /// </summary>
        [Column("STALL_SYAIN_NEW")]
        public string STALL_SYAIN_NEW { get; set; }

        /// <summary>
        /// エンジニア計画ＤＢ.ストール社員名
        /// </summary>
        [Column("STALL_SYAINM_NEW")]
        public string STALL_SYAINM_NEW { get; set; }

        /// <summary>
        /// 採用優先度
        /// </summary>
        [Column("NO_PRIO")]
        public int NO_PRIO { get; set; }

        /// <summary>
        /// 更新日
        /// </summary>
        [Column("DT_KOSIN_SMB")]
        public string DT_KOSIN_SMB { get; set; }
    }
}
