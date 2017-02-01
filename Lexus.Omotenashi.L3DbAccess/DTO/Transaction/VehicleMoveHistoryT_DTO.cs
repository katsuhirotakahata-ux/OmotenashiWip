using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;

namespace Lexus.Omotenashi.L3DbAccess.DTO.Transaction
{
    /// <summary>
    /// 車両移動履歴テーブル(TVWL312T)
    /// </summary>
    public class VehicleMoveHistoryT_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：移動SEQ_NO</summary>
        public const string NO_SEQ = "NO_SEQ";

        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：車両</summary>
        public const string CD_VCL = "CD_VCL";

        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：駐車エリアコード</summary>
        public const string CD_PAREA = "CD_PAREA";

        /// <summary>カラム名：入場日時</summary>
        public const string DT_NYUJYO = "DT_NYUJYO";
        #endregion

        #region コンストラクタ
        public VehicleMoveHistoryT_DTO(string funcId, string user)
            : base("TVWL312T", funcId, user)
        { 
        }
        #endregion

        #region 列プロパティ定義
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
        /// 車両ID
        /// </summary>
        [Column(CD_VCL)]
        public decimal CdVcl { get; set; }

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column(CD_RTT)]
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column(CD_PAREA)]
        public string CdPArea { get; set; }

        /// <summary>
        /// 入場日時
        /// </summary>
        [Column(DT_NYUJYO)]
        public DateTime DtNyujyo { get; set; }
        #endregion
    }
}
