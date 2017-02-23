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
        public int rttCd { get; set; }

        [Column("CD_KAOTUTI")]
        public int kaotutiCd { get; set; }

        [Column("CD_CSTMR")]
        public int cstmrCd { get; set; }

        [Column("KB_ZOKUGARA")]
        public string zokugaraKb { get; set; }

        [Column("DT_SAKUSEI")]
        public DateTime? sakuseiDt { get; set; }
    }

    public class VisitorRaitenInfoDTO
    {
        [Column("CD_UKEST")]
        public string cdUketukeStatus { get; set; }

        [Column("KB_UMATIGAISYUTU")]
        public string kbMatiGaisyutu { get; set; }

        [Column("CD_UMOKUTEKI")]
        public string cdUmokuteki { get; set; }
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
    /// 日跨ぎチェック
    /// </summary>
    public class RaitenHimatagiInfoDTO
    {
        /// <summary>
        /// 計画日
        /// </summary>
        [Column("DT_KENTI")]
        public DateTime dtKenti { get; set; }

        /// <summary>
        /// 作業完了日
        /// </summary>
        [Column("DD_SGYOED")]
        public string ddSagyoEd { get; set; }

        /// <summary>
        /// 作業完了時間
        /// </summary>
        [Column("TM_SGYOED")]
        public string tmSagyoEd { get; set; }
    }

}

