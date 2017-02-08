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

}

