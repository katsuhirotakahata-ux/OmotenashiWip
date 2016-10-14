using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Data;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 回送指示履歴テーブルDTO(TVWL308T)
    /// </summary>
    public class TVWL308T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：回送SEQ_NO</summary>
        public const string NO_KSSEQ = "NO_KSSEQ";

        /// <summary>カラム名：回送指示区分</summary>
        public const string KB_KSSIJI = "KB_KSSIJI";

        /// <summary>カラム名：回送元駐車エリアCD</summary>
        public const string CD_KSMOTOPA = "CD_KSMOTOPA";

        /// <summary>カラム名：回送先駐車エリアCD</summary>
        public const string CD_KSSAKIPA = "CD_KSSAKIPA";

        /// <summary>カラム名：回送指示日時</summary>
        public const string DT_KSSIJI = "DT_KSSIJI";

        /// <summary>カラム名：回送応対社員CD</summary>
        public const string CD_KSOSYAIN = "CD_KSOSYAIN";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL308T_DTO(string funcId, string user)
            : base("TVWL308T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [PrimaryKey]
        [Column(CD_RTT)]
        public int CdRtt { get; set; }

        /// <summary>
        /// 回送SEQ_NO
        /// </summary>
        [PrimaryKey]
        [Column(NO_KSSEQ)]
        public int NoKaisoSeq { get; set; }

        /// <summary>
        /// 回送指示区分
        /// </summary>
        [Column(KB_KSSIJI)]
        public string KbKaisoSiji { get; set; }

        /// <summary>
        /// 回送元駐車エリアCD
        /// </summary>
        [Column(CD_KSMOTOPA)]
        public string CdKaisomotoPa { get; set; }

        /// <summary>
        /// 回送先駐車エリアCD
        /// </summary>
        [Column(CD_KSSAKIPA)]
        public string CdKaisosakiPa { get; set; }

        /// <summary>
        /// 回送指示日時
        /// </summary>
        [Column(DT_KSSIJI)]
        public DateTime DtKaisoSiji { get; set; }

        /// <summary>
        /// 回送応対社員CD
        /// </summary>
        [Column(CD_KSOSYAIN)]
        public string CdSyainKsoutai { get; set; }
        #endregion
    }
}