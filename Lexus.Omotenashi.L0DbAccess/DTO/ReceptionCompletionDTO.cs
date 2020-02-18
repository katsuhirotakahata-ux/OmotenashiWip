using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 受付完了処理DTO
    /// </summary>
    public class ReceptionCompletionDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string KaisyaCd { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string TenpoCd { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal RaitenTutiId { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal SyaryoId { get; set; }

        /// <summary>
        /// 顧客ID(名義人)
        /// </summary>
        public decimal MeiKokyakuId { get; set; }

        /// <summary>
        /// 顧客ID(使用者)
        /// </summary>
        public decimal UseKokyakuId { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string RaitenMokutekiCd { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string RaitenMokutekiName { get; set; }

        /// <summary>
        /// 待ち預り区分
        /// </summary>
        public string MatiazukariKbn { get; set; }

        /// <summary>
        /// 休憩外出フラグ（0:休憩外出でない、1:休憩外出である）
        /// </summary>
        public string KyukeiGaisyutuFlg { get; set; }

        /// <summary>
        /// 引渡し希望日
        /// </summary>
        public string ModoriDate { get; set; }

        /// <summary>
        /// 引渡し希望時
        /// </summary>
        public string ModoriTime { get; set; }

        /// <summary>
        /// 受付ユーザーID
        /// </summary>
        public string UketukeId { get; set; }

        /// <summary>
        /// 作業終了年月日
        /// </summary>
        public string WorkEndDate { get; set; }

        /// <summary>
        /// 作業終了時間
        /// </summary>
        public string WorkEndTime { get; set; }
    }
}
