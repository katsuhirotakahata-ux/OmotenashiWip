using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// スタッフスケジュールテーブル
    /// </summary>
    public class StaffSchedule2T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";
        
        /// <summary>カラム名：社員コード</summary>
        public const string CD_SYAIN = "CD_SYAIN";

        /// <summary>カラム名：行動区分</summary>
        public const string KB_ACTION = "KB_ACTION";

        /// <summary>カラム名：戻り区分</summary>
        public const string KB_SCMODORI = "KB_SCMODORI";

        /// <summary>カラム名：戻り時間</summary>
        public const string DT_SCMODORI = "DT_SCMODORI";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StaffSchedule2T_DTO(string funcId, string user)
            : base("TVWL317T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 取得件数
        /// </summary>
        public int count { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_KAISYA)]
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_TENPO)]
        public string cdTenpo { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_SYAIN)]
        public string cdSyain { get; set; }

        /// <summary>
        /// 行動区分
        /// </summary>
        [Column(KB_ACTION)]
        public string kbAction { get; set; }

        /// <summary>
        /// 戻り区分
        /// </summary>
        [Column(KB_SCMODORI)]
        public string kbScModori { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        [Column(DT_SCMODORI)]
        public DateTime? dtScModori { get; set; }
        #endregion
    }
}
