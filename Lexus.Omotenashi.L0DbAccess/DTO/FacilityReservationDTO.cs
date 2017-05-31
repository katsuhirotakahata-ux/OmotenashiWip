using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 施設予約情報
    /// </summary>
    public class FacilityReservationDTO
    {
        /// <summary>
        /// 施設コード
        /// </summary>
        [Column("CD_SISETU")]
        public decimal FacilityId { get; set; }

        /// <summary>
        /// 施設名称
        /// </summary>
        [Column("MJ_SISETU")]
        public string FacilityName { get; set; }

        /// <summary>
        /// 施設備考１
        /// </summary>
        [Column("MJ_BIKO1")]
        public string FacilitySub1 { get; set; }

        /// <summary>
        /// 施設備考２
        /// </summary>
        [Column("MJ_BIKO2")]
        public string FacilitySub2 { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal YoyakuId { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        [Column("NO_SEQ")]
        public int SeqNo { get; set; }

        /// <summary>
        /// 利用開始日
        /// </summary>
        [Column("DD_KAISI")]
        public string DdKaisi { get; set; }

        /// <summary>
        /// 利用開始時刻
        /// </summary>
        [Column("DT_KAISI")]
        public string TmKaisi { get; set; }

        /// <summary>
        /// 利用終了日
        /// </summary>
        [Column("DD_SYURYO")]
        public string DdSyuryo { get; set; }

        /// <summary>
        /// 利用終了時刻
        /// </summary>
        [Column("DT_SYURYO")]
        public string TmSyuryo { get; set; }
    }
}
