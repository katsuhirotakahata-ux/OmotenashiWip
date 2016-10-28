using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2DbAccess.DTO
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
        /// 来訪リストID
        /// </summary>
        public decimal RaihoId { get; set; }

        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal SyaryoId { get; set; }

        /// <summary>
        /// 顧客ID(使用者)
        /// </summary>
        public decimal UseKokyakuId { get; set; }

        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string RaitenMokutekiCd { get; set; }

        /// <summary>
        /// 待ち預り区分
        /// </summary>
        public string MatiazukariKbn { get; set; }

        /// <summary>
        /// 引渡し希望日時
        /// </summary>
        public DateTime ModoriDate { get; set; }

        /// <summary>
        /// 受付ユーザーID
        /// </summary>
        public string UketukeId { get; set; }
    }
}
