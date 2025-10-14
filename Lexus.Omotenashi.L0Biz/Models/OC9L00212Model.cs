using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 受付情報共通部品モデル
    /// </summary>
    public class OC9L00212Model
    {
        // 会社コード(CD_KAISYA)
        public string kaisyaCd { get; set; }
        // 店舗コード(CD_TENPO)
        public string tenpoCd { get; set; }
        // 来店通知ID(CD_RTT)
        public decimal rttCd { get; set; }
        // 受付時来店目的コード(CD_UMOKUTEKI)
        public decimal mokutekiCd { get; set; }
        // 受付時来店目的名称(MJ_UMOKUTEKI)
        public string mokutekiMj { get; set; }
        // 受付時待ち預かり区分(KB_UMATIGAISYUTU)
        public string matiazukariKb { get; set; }
        // 受付時戻り予定日(DD_UMODORI)
        public string modoriDd { get; set; }
        // 受付時戻り予定時間(TM_UMODORI)
        public string modoriTm { get; set; }
        // 受付時その他ご用命(MJ_SNTAGYME)
        public string sntagymeMj { get; set; }

        /// <summary>
        /// ご用命入力補助
        /// </summary>
        public List<SettingMasterDTO> InputAssistanceList { get; set; }

        /// <summary>
        /// 戻り予定時間の表示間隔
        /// </summary>
        public string ModoriTimeInterval { get; set; }

        /// <summary>
        /// 来店予定有フラグ
        /// </summary>
        public string fgYotei { get; set; }
        /// <summary>
        /// 顧客ID
        /// </summary>
        public string cstmrCd { get; set; }
        /// <summary>
        /// 車両ID
        /// </summary>
        public string vclCd { get; set; }
    }
}
