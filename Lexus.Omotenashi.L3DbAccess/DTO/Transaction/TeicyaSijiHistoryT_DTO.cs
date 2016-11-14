using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 呈茶指示履歴テーブル
    /// </summary>
    public class TeicyaSijiHistoryT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：シーケンス番号</summary>
        public const string NO_SEQ = "NO_SEQ";

        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：チップNo/summary>
        public const string NO_RAITEN_CHIP = "NO_RCHIP";

                /// <summary>カラム名：呈茶指示区分</summary>
        public const string KB_TEICYA_SIJI = "KB_TSIJIOPR";

        /// <summary>カラム名：指示日時</summary>
        public const string DT_TEICYA_SIJI = "DT_TSIJI";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TeicyaSijiHistoryT_DTO(string funcId, string user)
            : base("TVWL302T", funcId, user)
        {
        }

        #region 列プロパティ定義


        /// <summary>
        /// シーケンス番号
        /// </summary>
        [PrimaryKey]
        [Column(NO_SEQ)]
        [Sequence("TVWL302T_SEQ")]
        public int NoSeq { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column(CD_RTT)]
        public int CdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        [Column(NO_RAITEN_CHIP)]
        public int NoRaitenChip { get; set; }

        /// <summary>
        /// 呈茶指示区分
        /// </summary>
        [Column(KB_TEICYA_SIJI)]
        public string KbTeicyaSiji { get; set; }

        /// <summary>
        /// 指示日時
        /// </summary>
        [Column(DT_TEICYA_SIJI)]
        public DateTime DtTeicyaSiji { get; set; }

        #endregion
    }
}
