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
    /// 来店者_店内情報テーブル
    /// </summary>
    public class VisitorTenpoInfoT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：チップNo</summary>
        public const string NO_RAITEN_CHIP = "NO_RCHIP";

        /// <summary>カラム名：顧客ID</summary>
        public const string CD_CSTMR = "CD_CSTMR";

        /// <summary>カラム名：チップ区分/// </summary>
        public const string KB_RAITEN_CHIP = "KB_RCHIP";

        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TENPO_AREA = "CD_TAREA";

        /// <summary>カラム名：テーブルNo</summary>
        public const string CD_TABLE_NO = "CD_TABLENO";

        /// <summary>カラム名：呈茶指示フラグ</summary>
        public const string KB_TEICYA_SIJI = "KB_TSIJI";

        /// <summary>カラム名：初回呈茶予定日時</summary>
        //public const string DT_FIRST_TEICYA = "DT_FTEICYA";  //del 2018-02-14

        /// <summary>カラム名：初回呈茶指示フラグ</summary>
        public const string FL_FIRST_TEICYA = "FL_FTEICYA";

        /// <summary>カラム名：呈茶/再呈茶アラート表示フラグ</summary
        public const string FL_TEICYA_AREA = "FL_NTEICYA";

        /// <summary>カラム名：次回呈茶予定日時</summary>
        public const string DT_NEXT_TEICYA = "DT_NTEICYA";

        /// <summary>カラム名：削除フラグ</summary>
        public const string KB_DELETE = "KB_DELETE";

        #endregion

        public VisitorTenpoInfoT_DTO()
            : base("TVWL310T", string.Empty, string.Empty)
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VisitorTenpoInfoT_DTO(string funcId, string user)
            : base("TVWL310T", funcId, user)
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
        /// 来店通知ID
        /// </summary>
        [PrimaryKey]
        [Column(CD_RTT)]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// チップNo
        /// </summary>
        [PrimaryKey]
        [Column(NO_RAITEN_CHIP)]
        public int NoRaitenChip { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column(CD_CSTMR)]
        public decimal CdCustomer { get; set; }

        /// <summary>
        /// チップ区分
        /// </summary>
        [Column(KB_RAITEN_CHIP)]
        public int KbRaitenChip { get; set; }

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        [Column(CD_TENPO_AREA)]
        public string CdTenpoArea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column(CD_TABLE_NO)]
        public string NoTable { get; set; }

        /// <summary>
        /// 呈茶指示フラグ
        /// </summary>
        [Column(KB_TEICYA_SIJI)]
        public string KbTeicyaSiji { get; set; }

        /// <summary>
        /// 呈茶/再呈茶アラート表示フラグ
        /// </summary>
        [Column(FL_TEICYA_AREA)]
        public string FlTeicyaArea { get; set; }

        /// <summary>
        /// 初回呈茶指示フラグ
        /// </summary>
        [Column(FL_FIRST_TEICYA)]
        public string FlfTeicya { get; set; }


        /// <summary>
        /// 次回呈茶予定日時
        /// </summary>
        [Column(DT_NEXT_TEICYA)]
        public DateTime? DtNextTeicya { get; set; }

        /// <summary>
        /// 削除フラグ
        /// </summary>
        [Column(KB_DELETE)]
        public string KbDelete { get; set; }
        #endregion
    }
}
