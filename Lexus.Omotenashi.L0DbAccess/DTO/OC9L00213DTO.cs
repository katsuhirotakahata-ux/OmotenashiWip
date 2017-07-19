using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class OC9L00213DTO
    {
        /// <summary>
        /// 来店通知ID(CD_RTT)
        /// </summary>
        [Column("CD_RTT")]
        public decimal rttCd { get; set; }

        /// <summary>
        /// 顔通知ID(CD_KAOTUTI)
        /// </summary>
        [Column("CD_KAOTUTI")]
        public decimal kaotutiCd { get; set; }

        /// <summary>
        /// 顧客ID(CD_CSTMR)
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal cstmrCd { get; set; }

        /// <summary>
        /// お客様カナ姓(KN_OKYAKUSE)
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string okyakuseKn { get; set; }

        /// <summary>
        /// お客様カナ名(KN_OKYAKUME)
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string okyakumeKn { get; set; }

        /// <summary>
        /// お客さま名漢字(KJ_OKYAKUM)
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string okyakumKj { get; set; }

        /// <summary>
        /// 続柄区分(KB_ZOKUGARA)
        /// </summary>
        [Column("KB_ZOKUGARA")]
        public int zokugaraKb { get; set; }

        /// <summary>
        /// 顔画像(S)パス(MJ_SKAOIMG)
        /// </summary>
        [Column("MJ_SKAOIMG")]
        public string skaoimgMj { get; set; }

        /// <summary>
        /// 顔画像(L)パス(MJ_LKAOIMG)
        /// </summary>
        [Column("MJ_LKAOIMG")]
        public string lkaoimgMj { get; set; }

        /// <summary>
        /// 受付ステータス(CD_UKEST)
        /// </summary>
        [Column("CD_UKEST")]
        public int ukestCd { get; set; }

        /// <summary>
        /// 検知日時
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime kentiDt { get; set; }

        /// <summary>
        /// 顧客メモ
        /// </summary>
        [Column("MJ_RTMEMO")]
        public string kokyakuMemo { get; set; }

        /// <summary>
        /// グループID
        /// </summary>
        [Column("CD_GROUP")]
        public string GroupCd { get; set; }

    }
}
