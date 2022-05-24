using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class ReservationDeleteCheckDTO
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
        /// 予約ID
        /// </summary>
        [Column("NO_YOYAKUID")]
        public string CdYoyaku { get; set; }

        /// <summary>
        /// 更新日
        /// </summary>
        [Column("DT_KOSIN")]
        public string DtKosin { get; set; }

        /// <summary>
        /// 予約日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }

        /// <summary>
        /// ストール予約DBからの来店予定日リスト
        /// </summary>
        [Column("DT_SIYOST_LIST")]
        public string DtSiyostlist { get; set; }

        /// <summary>
        /// 来店予定DBからの来店予定日リスト
        /// </summary>
        [Column("DT_YOYAKU_LIST")]
        public string DtYoyakuList { get; set; }
    }
}
