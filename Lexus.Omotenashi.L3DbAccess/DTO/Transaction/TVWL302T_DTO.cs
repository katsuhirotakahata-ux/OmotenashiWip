using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 呈茶指示テーブル
    /// </summary>
    public class TVWL302T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：連番</summary>
        public const string NU_SEQ = "NU_SEQ";

        /// <summary>カラム名：指示SEQ_NO</summary>
        public const string NO_TSIJISEQ = "NO_TSIJISEQ";

        /// <summary>カラム名：指示日時</summary>
        public const string DT_TSIJI = "DT_TSIJI";

        /// <summary>カラム名：呈茶指示区分</summary>
        public const string KB_TSIJIOPR = "KB_TSIJIOPR";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL302T_DTO(string funcId, string user)
            : base("TVWL302T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column(CD_RTT)]
        public int CdRtt { get; set; }


        [Column(NU_SEQ)]
        public int NuSeq { get; set; }

        /// <summary>
        /// 指示SEQ_NO
        /// </summary>
        [Column(NO_TSIJISEQ)]
        public int NoTsijiSeq { get; set; }

        /// <summary>
        /// 指示日時
        /// </summary>
        [Column(DT_TSIJI)]
        public DateTime DtTsiji { get; set; }

        /// <summary>
        /// 呈茶指示区分
        /// </summary>
        [Column(KB_TSIJIOPR)]
        public string KbTsiji { get; set; }
        #endregion
    }
}
