using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    public class IC9L30919WaitWashListDTO
    {
        /// <summary>
        /// 洗車計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string DdWashplan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public int NoWash { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        [Column("CD_VCL")]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal? CdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal? CdRtt { get; set; }

        /// <summary>
        /// 予約区分
        /// </summary>
        [Column("KB_RESERV")]
        public string KbReserv { get; set; }

        /// <summary>
        /// 連携区分
        /// </summary>
        [Column("KB_LINK")]
        public string KbLink { get; set; }

        /// <summary>
        /// 作業完了予定時間
        /// </summary>
        [Column("DT_WORKCOMP")]
        public DateTime DtWorkComp { get; set; }

        /// <summary>
        /// セルフ洗車紐づけ日時
        /// </summary>
        [Column("DT_RFIDLINK")]
        public string DtRfidLink { get; set; }

        /// <summary>
        /// 洗車RFタグ情報
        /// </summary>
        [Column("MJ_TAGINFO")]
        public string MjTagInfo { get; set; }

        /// <summary>
        /// 入出庫区分名称
        /// </summary>
        [Column("MJ_NYUSYUKKO")]
        public string mjNyusyukko { get; set; }

        /// <summary>
        /// チップタイトル
        /// </summary>
        [Column("TAGNAME")]
        public string TagName { get; set; }

        /// <summary>
        /// 作業完了時間（計測値）
        /// </summary>
        [Column("DT_CALC_WORKCOMP")]
        public DateTime DtCalcWorkComp { get; set; }
    }

    public class IC9L30919StartedWashInfoDTO
    {
        /// <summary>
        /// 洗車開始実績日時
        /// </summary>
        [Column("DT_WASHST")]
        public DateTime DtWashSt { get; set; }
    }

    public class IC9L30919GetHourSpecDTO
    {
        /// <summary>
        /// 1時間当たりの洗車作業可能台数
        /// </summary>
        [Column("NO_HOURSPEC")]
        public int noHourSpec { get; set; }
    }

}
