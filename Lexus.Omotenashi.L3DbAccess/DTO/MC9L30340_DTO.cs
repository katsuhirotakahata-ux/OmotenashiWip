using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// MC9L30901DTO
    /// </summary>
    public class MC9L30340DTO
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
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? CdRtt { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 使用者姓（ｶﾅ）
        /// </summary>
        [Column("KN_SIYOSEI")]
        public string KnSiyoSei { get; set; }

        /// <summary>
        /// 使用者姓（ﾒｲ）
        /// </summary>
        [Column("KN_SIYOMEI")]
        public string KnSiyoMei { get; set; }

        /// <summary>
        /// 使用者名（漢字）
        /// </summary>
        [Column("KJ_SIYOM")]
        public string KjSiyoM { get; set; }

        /// <summary>
        /// 車種
        /// </summary>
        [Column("MJ_SYASYU")]
        public string MjSyasyu { get; set; }

        /// <summary>
        /// 整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoSeiri { get; set; }

        /// <summary>
        /// 来店目的名称
        /// </summary>
        [Column("MJ_UMOKUTEKI")]
        public string MjUMokuteki { get; set; }

        /// <summary>
        /// 担当SC名
        /// </summary>
        [Column("KJ_TANSCMEI")]
        public string KjTanSCMei { get; set; }

        /// <summary>
        /// 作業完了年月日
        /// </summary>
        [Column("DD_SGYOED")]
        public string DdSagyoEnd { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string TmSagyoEnd { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTArea { get; set; }

        /// <summary>
        /// 店内エリア名称（AppleWatch）
        /// </summary>
        [Column("MJ_TANAMEA")]
        public string MjTANameAW { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }
    }


}
