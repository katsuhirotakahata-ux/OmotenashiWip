using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 
    /// </summary>
    public class OC9L00212DTO
    {
        // 会社コード(CD_KAISYA)
        [Column("CD_KAISYA")]
        public string kaisyaCd { get; set; }
        // 店舗コード(CD_TENPO)
        [Column("CD_TENPO")]
        public string tenpoCd { get; set; }
        // 来店通知ID(CD_RTT)
        [Column("CD_RTT")]
        public decimal rttCd { get; set; }
        // 来店予定リスト．来店目的コード(CD_UMOKUTEKI)
        [Column("CD_MOKUTEKI")]
        public string mokutekiCd { get; set; }
        // 来店予定リスト．来店目的名称(MJ_UMOKUTEKI)
        [Column("MJ_UMOKUTEKI")]
        public string mokutekiMj { get; set; }
        // 受付時待ち預かり区分(KB_UMATIGAISYUTU)
        [Column("KB_UMATIGAISYUTU")]
        public string matiazukariKb { get; set; }
        // 受付時戻り予定日(DD_UMODORI)
        [Column("DD_UMODORI")]
        public string modoriDd { get; set; }
        // 受付時戻り予定時間(TM_UMODORI)
        [Column("TM_UMODORI")]
        public string modoriTm { get; set; }
        // 受付時その他ご用命(MJ_SNTAGYME)
        [Column("MJ_USNTAGYME")]
        public string sntagymeMj { get; set; }

        //来店通知．受付ステータス
        [Column("CD_UKEST")]
        public string cdUkest { get; set; }
        //来店通知．来店予定有フラグ
        [Column("FG_YOTEI")]
        public string fgYotei { get; set; }
        //来店予定リスト．引渡年月日
        [Column("DD_HKYOTEI")]
        public string ddHkyotei { get; set; }
        //来店予定リスト．引渡時間
        [Column("TM_HKYOTEI")]
        public string tmHkyotei { get; set; }
        //来店予定リスト．SMBその他ご用命
        [Column("MJ_SNTAGYME")]
        public string mjSntagyme { get; set; }

        //来店通知．顧客ID
        [Column("CD_CSTMR")]
        public string cstmrCd { get; set; }
        //来店通知．車両ID
        [Column("CD_VCL")]
        public string vclCd { get; set; }
    }
}
