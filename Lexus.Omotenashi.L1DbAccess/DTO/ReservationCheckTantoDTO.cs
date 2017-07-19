using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess.DTO
{
    public class ReservationCheckTantoDTO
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

        ///<summary>
        /// お客コード	
        ///</summary>
        [Column("CD_OKYAKU")]
        public string CdOkyaku { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public string CdCstmr { get; set; }

        /// <summary>
        /// 更新日
        /// </summary>
        [Column("DT_KOSIN")]
        public string DtKosin { get; set; }


        /// <summary>
        /// スタッフコード
        /// </summary>
        [Column("CD_STAFF_NEW")]
        public string CD_STAFF_NEW { get; set; }


        /// <summary>
        /// スタッフ店舗コード
        /// </summary>
        [Column("CD_STAFFTEN_NEW")]
        public string CD_STAFFTEN_NEW { get; set; }

        /// <summary>
        /// スタッフ店舗コード
        /// </summary>
        [Column("KJ_SYAINMEI_NEW")]
        public string KJ_SYAINMEI_NEW { get; set; }


        /// <summary>
        /// 更新日
        /// </summary>
        [Column("DT_KOSIN_SMB")]
        public string DT_KOSIN_SMB { get; set; }
    }
}
