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
    /// <summary>
    /// 来店者/同伴者ステータステーブル
    /// </summary>
    public class VisitorStatusT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：来店日</summary>
        public const string DD_RAITEN = "DD_RAITEN";

        /// <summary>カラム名：顧客ID/// </summary>
        public const string CD_CSTMR = "CD_CSTMR";

        /// <summary>カラム名：呈茶不要区分</summary>
        public const string KB_THUYO = "KB_THUYO";

        /// <summary>カラム名：前回呈茶実績</summary>
        public const string DT_TEICYA_JISSEKI = "DT_TJISSEKI";

        /// <summary>カラム名：前回呈茶ドリンクID</summary>
        public const string CD_DRINK = "CD_DRINK";

        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VisitorStatusT_DTO(string funcId, string user)
            : base("TVWL301T", funcId, user)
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
        /// 来店日
        /// </summary>
        [PrimaryKey]
        [Column(DD_RAITEN)]
        public string DdRaiten { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [PrimaryKey]
        [Column(CD_CSTMR)]
        public decimal CdCustomer { get; set; }

        /// <summary>
        /// 呈茶不要区分
        /// </summary>
        [Column(KB_THUYO)]
        public string KbThuyou { get; set; }

        /// <summary>
        /// 前回呈茶実績日時
        /// </summary>
        [Column(DT_TEICYA_JISSEKI)]
        public DateTime? DtTeicyaJisseki { get; set; }

        /// <summary>
        /// 前回呈茶ドリンクID
        /// </summary>
        [Column(CD_DRINK)]
        public string CdDrink { get; set; }

        #endregion
    }
}
