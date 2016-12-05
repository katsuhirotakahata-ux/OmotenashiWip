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
    public class StaffScheduleT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";
        
        /// <summary>カラム名：社員コード</summary>
        public const string CD_SYAIN = "CD_SYAIN";

        /// <summary>カラム名：予定日</summary>
        public const string DT_SCHEDULE = "DT_SCHEDULE";
        
        /// <summary>カラム名：シーケンス番号</summary>
        public const string NO_SEQ = "NO_SEQ";

        /// <summary>カラム名：スケジュール区分</summary>
        public const string KB_SCHEDULE = "KB_SCHEDULE";

        /// <summary>カラム名：スケジュール詳細</summary>
        public const string MJ_SCHEDULE = "MJ_SCHEDULE";
        
        /// <summary>カラム名：開始予定日時</summary>
        public const string DT_SCHEDULE_START = "DT_SCHESTAT";

        /// <summary>カラム名：終了予定日時</summary>
        public const string DT_SCHEDULE_END = "DT_SCHEEND";

        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public StaffScheduleT_DTO(string funcId, string user)
            : base("TVWL311T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 会社コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 社員コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_SYAIN)]
        public string CdSyain { get; set; }

        /// <summary>
        /// 予定日
        /// </summary>
        [PrimaryKey]
        [Column(DT_SCHEDULE)]
        public DateTime DtSchedule { get; set; }

        /// <summary>
        /// シーケンス番号
        /// </summary>
        [PrimaryKey]
        [Column(NO_SEQ)]
        public int NoSeq { get; set; }

        /// <summary>
        /// スケジュール区分
        /// </summary>
        [Column(KB_SCHEDULE)]
        public string KbSchedule { get; set; }

        /// <summary>
        /// スケジュール詳細
        /// </summary>
        [Column(MJ_SCHEDULE)]
        public string MjSchedule { get; set; }

        /// <summary>
        /// 開始予定日時
        /// </summary>
        [Column(DT_SCHEDULE_START)]
        public DateTime? DtScheduleStart { get; set; }

        /// <summary>
        /// 終了予定日時
        /// </summary>
        [Column(DT_SCHEDULE_END)]
        public DateTime? DtScheduleEnd { get; set; }

        #endregion
    }
}
