using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    public class TVWL301T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：連番/// </summary>
        public const string NU_SEQ = "NU_SEQ";

        /// <summary>カラム名：呈茶指示フラグ</summary>
        public const string KB_TSIJI = "KB_TSIJI";

        /// <summary>カラム名：呈茶不要区分</summary>
        public const string KB_THUYO = "KB_THUYO";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL301T_DTO(string funcId, string user)
            : base("TVWL301T", funcId, user)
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
        /// 連番
        /// </summary>
        [PrimaryKey]
        [Column(NU_SEQ)]
        public int NuSeq { get; set; }

        /// <summary>
        /// 呈茶指示フラグ
        /// </summary>
        [Column(KB_TSIJI)]
        public string KbTsiji { get; set; }

        /// <summary>
        /// 呈茶不要区分
        /// </summary>
        [Column(KB_THUYO)]
        public string KbThuyou { get; set; }
        #endregion
    }
}
