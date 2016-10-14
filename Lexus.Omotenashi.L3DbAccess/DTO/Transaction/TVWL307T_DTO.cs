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
    /// 車両移動履歴テーブル
    /// </summary>
    public class TVWL307T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：移動SEQ_NO</summary>
        public const string NO_IDOUSEQ = "NO_IDOUSEQ";

        /// <summary>カラム名：駐車エリアCD</summary>
        public const string CD_PAREA = "CD_PAREA";

        /// <summary>カラム名：入場日時</summary>
        public const string DT_NYUJYO = "DT_NYUJYO";

        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL307T_DTO(string funcId, string user)
            : base("TVWL307T", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column(CD_RTT)]
        public int CdRtt { get; set; }

        /// <summary>
        /// 移動SEQ_NO
        /// </summary>
        [Column(NO_IDOUSEQ)]
        public int NoIdouSeq { get; set; }

        /// <summary>
        /// 駐車エリアCD
        /// </summary>
        [Column(CD_PAREA)]
        public string CdParkingArea { get; set; }

        /// <summary>
        /// 入場日時
        /// </summary>
        [Column(DT_NYUJYO)]
        public DateTime DtNyujyo { get; set; }
        #endregion
    }
}
