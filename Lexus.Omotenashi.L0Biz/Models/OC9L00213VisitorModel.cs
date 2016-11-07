using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店者情報モデル
    /// </summary>
    public class OC9L00213VisitorModel
    {
        /// <summary>
        /// 来店通知ID(CD_RTT)
        /// </summary>
        string rttCd { get; set; }

        /// <summary>
        /// 顔通知ID(CD_KAOTUTI)
        /// </summary>
        string kaotutiCd { get; set; }

        /// <summary>
        /// 顧客ID(CD_CSTMR)
        /// </summary>
        string cstmrCd { get; set; }

        /// <summary>
        /// お客様カナ姓(KN_OKYAKUSE)
        /// </summary>
        string okyakuseKn { get; set; }

        /// <summary>
        /// お客様カナ名(KN_OKYAKUME)
        /// </summary>
        string okyakumeKn { get; set; }

        /// <summary>
        /// お客様漢字姓(KJ_OKYAKUSE)
        /// </summary>
        string okyakuseKj { get; set; }

        /// <summary>
        /// お客様漢字名(KJ_OKYAKUME)
        /// </summary>
        string okyakumeKj { get; set; }

        /// <summary>
        /// 続柄区分(KB_ZOKUGARA)
        /// </summary>
        int zokugaraKb { get; set; }
    }
}
