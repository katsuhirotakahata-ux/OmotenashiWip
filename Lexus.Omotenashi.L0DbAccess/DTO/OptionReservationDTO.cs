using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class OptionReservationDTO:IComparable<OptionReservationDTO>
    {
        //予約候補ポップアップの表示に必要な情報

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal CdYoyaku { get; set; }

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
        /// お客様コード
        /// </summary>
        [Column("CD_OKYAKU")]
        public string CdOkyaku { get; set; }

        /// <summary>
        /// 予約年月日
        /// </summary>
        [Column("DT_YOYAKU")]
        public string DtYoyaku { get; set; }
        
        /// <summary>
        /// 予約時間
        /// </summary>
        [Column("TM_YOTEI")]
        public string TmYotei { get; set; }

        /// <summary>
        /// お客様カナ姓
        /// </summary>
        [Column("KN_OKYAKUSE")]
        public string KnOkyakuse { get; set; }

        /// <summary>
        /// お客様カナ名
        /// </summary>
        [Column("KN_OKYAKUME")]
        public string KnOkyakume { get; set; }

        /// <summary>
        /// 通知用来店目的名称(PCモニタ)
        /// </summary>
        [Column("MJ_MOKUP")]
        public string MjMokup { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public string CdVcl { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// お客さま名漢字
        /// </summary>
        [Column("KJ_OKYAKUM")]
        public string KjOkyakum { get; set; }

        /// <summary>
        /// 来店通知来店目的名称
        /// </summary>
        [Column("MJ_RTMOKUTEKI")]
        public string MjRtmokuteki { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        [Column("CD_MOKUTEKI")]
        public string CdMokuteki { get; set; }

        /// <summary>
        /// ステータスコード
        /// </summary>
        [Column("CD_STATUS")]
        public string CdStatus { get; set; }

        /// <summary>
        /// 来店通知チップの画像パス
        /// </summary>
        public string CstmrImg { get; set; }

        public int CompareTo(OptionReservationDTO other)
        {
            if (this.CdMokuteki.CompareTo(other.CdMokuteki) > 0)
            {
                return 1;
            }
            else if (this.CdMokuteki.CompareTo(other.CdMokuteki) < 0)
            {
                return -1;
            }
            else
            {
                if (this.CdYoyaku > other.CdYoyaku)
                {
                    return 1;
                }
                else if (this.CdYoyaku < other.CdYoyaku)
                {
                    return -1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}