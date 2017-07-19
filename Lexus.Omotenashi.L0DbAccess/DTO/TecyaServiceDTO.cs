using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
     /// <summary>
   /// 呈茶実績履歴登録DTO
   /// </summary>
    public class TeicyaAreaDTO
    {
        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column("CD_TABLENO")]
        public string CdTableNo { get; set; }
    }

    /// <summary>
    /// 来店者リスト
    /// </summary>
    public class TeicyaServiceCustomerDTO
    {
        /// <summary>会社コード</summary>
        [Column("CD_KAISYA")]
        public string CdKaisya { get; set; }

        /// <summary>店舗コード</summary>
        [Column("CD_TENPO")]
        public string CdTenpo { get; set; }

        /// <summary>来店通知ID</summary>
        [Column("CD_RTT")]
        public decimal? CdRtt { get; set; }

        /// <summary>顧客ID</summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>続柄</summary>
        [Column("KB_ZOKUGARA")]
        public string CdZokugara { get; set; }

    }


    /// <summary>
    /// 呈茶実績取得
    /// </summary>
    public class TeicyaServiceJissekiDTO
    {
        /// <summary>SEQ</summary>
        [Column("NO_SEQ")]
        public decimal CdSeq { get; set; }

        /// <summary>顧客ID</summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>ドリンクID</summary>
        [Column("CD_DRINK")]
        public string CdDrink { get; set; }

        /// <summary>ドリンク名称</summary>
        [Column("MJ_DNAMEA")]
        public string MjDnameA { get; set; }

        /// <summary>ドリンク名称2(呈茶2個目)</summary>
        [Column("MJ_DNAMEA2")]
        public string MjDnameA2 { get; set; }

        /// <summary>呈茶実績日</summary>
        [Column("DT_TEICYA")]
        public DateTime DtTeicya { get; set; }

        /// <summary>続柄</summary>
        [Column("KB_ZOKUGARA")]
        public string CdZokugara { get; set; }

        /// <summary>
        /// 削除区分(1:削除、0:使用)
        /// </summary>
        [Column("KB_DELETE")]
        public string KbDelete { get; set; }

    }

    /// <summary>
    /// 呈茶実績削除
    /// </summary>
    public class TeicyaJissekiDeleteDTO
    {
        /// <summary>SEQ</summary>
        [Column("NO_SEQ")]
        public decimal CdSeq { get; set; }

        /// <summary>顧客ID</summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>呈茶実績日</summary>
        [Column("DT_NTEICYA")]
        public DateTime? DtNTeicya { get; set; }

        /// <summary>ドリンクID1</summary>
        [Column("CD_DRINK")]
        public string CdDrink { get; set; }

        /// <summary>ドリンクID2</summary>
        [Column("CD_DRINK2")]
        public string CdDrink2 { get; set; }

        /// <summary>呈茶実績日</summary>
        [Column("DT_TEICYA")]
        public DateTime DtTeicya { get; set; }

        /// <summary>
        /// 削除区分(1:削除、0:使用)
        /// </summary>
        [Column("KB_DELETE")]
        public string KbDelete { get; set; }

    }
}
