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
    /// 呈茶実績テーブル
    /// </summary>
    public class TVWL303T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：連番</summary>
        public const string NU_SEQ = "NU_SEQ";

        /// <summary>カラム名：実績SEQ_NO</summary>
        public const string NO_JISSEQ = "NO_JISSEQ";

        /// <summary>カラム名：呈茶ドリンクID</summary>
        public const string CD_DRINK = "CD_DRINK";

        /// <summary>カラム名：呈茶日時</summary>
        public const string DT_TEICYA = "DT_TEICYA";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL303T_DTO(string funcId, string user)
            : base("TVWL303T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column(CD_RTT)]
        public int CdRtt { get; set; }

        /// <summary>
        /// 連番
        /// </summary>
        [Column(NU_SEQ)]
        public int NuSeq { get; set; }

        /// <summary>
        /// 実績SEQ_NO
        /// </summary>
        [Column(NO_JISSEQ)]
        public int NoJisseq { get; set; }

        /// <summary>
        /// 呈茶ドリンクID
        /// </summary>
        [Column(CD_DRINK)]
        public string CdDrink { get; set; }
        
        /// <summary>
        /// 呈茶日時
        /// </summary>
        [Column(DT_TEICYA)]
        public DateTime DtTeicya { get; set; }
        #endregion
    }
}
