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
    /// 呈茶実績履歴テーブル
    /// </summary>
    public class TeicyaActualHistoryT_DTO : BaseDTO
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

        /// <summary>カラム名：顧客ID/// </summary>
        public const string CD_CSTMR = "CD_CSTMR";

        /// <summary>カラム名：呈茶ドリンクID</summary>
        public const string CD_DRINK = "CD_DRINK";

        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TENPO_AREA = "CD_TAREA";

        /// <summary>カラム名：テーブルNo</summary>
        public const string CD_TABLE_NO = "CD_TABLE_NO";

        /// <summary>カラム名：呈茶実績日時</summary>
        public const string DT_TEICYA = "DT_TEICYA";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TeicyaActualHistoryT_DTO(string funcId, string user)
            : base("TVWL303T", funcId, user)
        {
        }

        #region 列プロパティ定義

        /// <summary>
        /// シーケンス番号
        /// </summary>
        [PrimaryKey]
        [Column(NO_SEQ)]
        public int NuSeq { get; set; }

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
        /// 顧客ID
        /// </summary>
        [Column(CD_CSTMR)]
        public int CdCustomer { get; set; }

        /// <summary>
        /// 呈茶ドリンクID
        /// </summary>
        [Column(CD_DRINK)]
        public string CdDrink { get; set; }

        /// <summary>
        /// 店内エリアCD
        /// </summary>
        [Column(CD_TENPO_AREA)]
        public string CdTArea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column(CD_TABLE_NO)]
        public string NoTable { get; set; }

        /// <summary>
        /// 呈茶日時
        /// </summary>
        [Column(DT_TEICYA)]
        public DateTime DtTeicya { get; set; }
        #endregion
    }
}
