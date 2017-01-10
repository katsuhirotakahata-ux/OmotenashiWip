using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// スタッフ連絡先管理画面明細部を保持するデータクラス
    /// </summary>
    public class SC9L20138Detail
    {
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
        /// 社員コード
        /// </summary>
        [Column("CD_SYAIN")]
        public string CD_SYAIN { get; set; }

        /// <summary>
        /// 社員名
        /// </summary>
        [Column("KJ_SYAINMEI")]
        public string KJ_SYAINMEI { get; set; }

        /// <summary>
        /// 役職区分
        /// </summary>
        [Column("CD_YAKUSYOKU")]
        public string CD_YAKUSYOKU { get; set; }

        /// <summary>
        /// メールアドレス
        /// </summary>
        [Column("MJ_MAIL")]
        public string MJ_MAIL { get; set; }

        /// <summary>
        /// SCペア社員コード
        /// </summary>
        [Column("CD_PEASYAIN")]
        public string CD_PEASYAIN { get; set; }

        /// <summary>
        /// 休日メール送信有無区分
        /// </summary>
        [Column("KB_KMAILUMU")]
        public string KB_KMAILUMU { get; set; }

        /// <summary>
        /// 作成システム区分
        /// </summary>
        [Column("KB_SAKUSEISYS")]
        public string KB_SAKUSEISYS { get; set; }

    }
}
