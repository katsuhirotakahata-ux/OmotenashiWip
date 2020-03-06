using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    public class VisitorCustomerInfoDTO
    {
        [Column("CD_RTT")]
        public decimal rttCd { get; set; }

        [Column("CD_KAOTUTI")]
        public decimal kaotutiCd { get; set; }

        [Column("CD_CSTMR")]
        public decimal cstmrCd { get; set; }

        [Column("KB_ZOKUGARA")]
        public string zokugaraKb { get; set; }

        [Column("DT_SAKUSEI")]
        public DateTime? sakuseiDt { get; set; }
    }

    public class VisitorRaitenInfoDTO
    {
        /// <summary>
        /// 受付ステータス
        /// </summary>
        [Column("CD_UKEST")]
        public string cdUketukeStatus { get; set; }

        /// <summary>
        /// 受付時待ち外出区分
        /// </summary>
        [Column("KB_UMATIGAISYUTU")]
        public string kbMatiGaisyutu { get; set; }

        /// <summary>
        /// 受付目的
        /// </summary>
        [Column("CD_UMOKUTEKI")]
        public string cdUmokuteki { get; set; }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        [Column("CD_NYUSYUKKO")]
        public string cdNyusyukko { get; set; }
    }

    /// <summary>
    /// 洗車予約情報DTO
    /// </summary>
    public class VehicleWashReservationDTO
    {
        /// <summary>
        /// 作業実績Ｎｏ
        /// </summary>
        [Column("NO_WORKACT")]
        public int noWorkact { get; set; }
        
        /// <summary>
        /// 計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string ddWashplan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public int noWash { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public string cdYoyaku { get; set; }
    }

    /// <summary>
    /// 洗車予約情報DTO
    /// </summary>
    public class VehicleWashReservDTO
    {
        /// <summary>
        /// 計画日
        /// </summary>
        [Column("DD_WASHPLAN")]
        public string ddWashplan { get; set; }

        /// <summary>
        /// 洗車No
        /// </summary>
        [Column("NO_WASH")]
        public int noWash { get; set; }

        /// <summary>
        /// 予約ID
        /// </summary>
        [Column("CD_YOYAKU")]
        public decimal? cdYoyaku { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal rttId { get; set; }
    }

    /// <summary>
    /// 店内エリアマスタDTO
    /// </summary>
    public class TAreaDTO
    {
        /// <summary>
        /// 会社エリア
        /// </summary>
        [Column("CD_KAISYA")]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column("CD_TENPO")]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string cdTArea { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column("KB_TAREA")]
        public string kbTArea { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        [Column("CD_TFLOOR")]
        public string cdTFloor { get; set; }
    }

    // おもてなし-1278 add start
    /// <summary>
    /// 戻り時間取得DTO
    /// </summary>
    public class VisitorReturnDateDTO
    {
        /// <summary>
        /// 受付時戻り予定日
        /// </summary>
        [Column("DD_UMODORI")]
        public string ddUmodori { get; set; }

        /// <summary>
        /// 受付時戻り予定時間
        /// </summary>
        [Column("TM_UMODORI")]
        public string tmUmodori { get; set; }

    }
    // おもてなし-1278 add end
}

