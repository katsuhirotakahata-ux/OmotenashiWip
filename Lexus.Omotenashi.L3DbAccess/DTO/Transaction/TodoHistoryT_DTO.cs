using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO.Transaction
{
    public class TodoHistoryT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：作業遅延/定時終了予定報告応対対応</summary>
        public const string KB_YOTEI = "KB_YOTEI";

        /// <summary>カラム名：作業完了報告応対区分</summary>
        public const string KB_KANRYO = "KB_KANRYO";

        /// <summary>カラム名：作業完了報告応対区分</summary>
        public const string FL_WDELAYPH = "FL_WDELAYPH";

        /// <summary>カラム名：作業完了報告応対区分</summary>
        public const string FL_WCOMPPH = "FL_WCOMPPH";

        /// <summary>カラム名：販売店コード</summary>
        public const string CD_HANBAITEN = "CD_HANBAITEN";
        #endregion カラム名定義

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TodoHistoryT_DTO(string funcId, string user)
            : base("TVWL307T", funcId, user)
        {
        }

        #region 列プロパティ定義
        [PrimaryKey]
        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        [PrimaryKey]
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        [PrimaryKey]
        [Column(CD_RTT)]
        public decimal CdRtt { get; set; }

        [Column(KB_YOTEI)]
        public string KbYotei { get; set; }

        [Column(KB_KANRYO)]
        public string KbKanryo { get; set; }

        [Column(FL_WDELAYPH)]
        public string flWDelayPh { get; set; }

        [Column(FL_WCOMPPH)]
        public string flWCompPh { get; set; }

        [Column(CD_HANBAITEN)]
        public string cdHanbaiten { get; set; }

        #endregion 列プロパティ定義
    }
}
