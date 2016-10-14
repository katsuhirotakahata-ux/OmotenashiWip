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
    /// 来店者ステータステーブル
    /// </summary>
    public class TVWL310T_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：来店通知ID</summary>
        public const string CD_RTT = "CD_RTT";

        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TAREA = "CD_TAREA";

        /// <summary>カラム名：テーブルNo</summary>
        public const string NO_TABLE = "NO_TABLE";

        /// <summary>カラム名：応対SC社員コード</summary>
        public const string CD_OUTAISC = "CD_OUTAISC";

        /// <summary>カラム名：来店者在店区分</summary>
        public const string KB_ZAITEN = "KB_ZAITEN";

        /// <summary>カラム名：退店時店内エリアID</summary>
        public const string CD_TAITEN = "CD_TAITEN";

        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL310T_DTO(string funcId, string user)
            : base("TVWL310T", funcId, user)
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
        /// 店内エリアCD
        /// </summary>
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNo
        /// </summary>
        [Column(NO_TABLE)]
        public int? NoTable { get; set; }

        /// <summary>
        /// 応対SC社員コード
        /// </summary>
        [Column(CD_OUTAISC)]
        public string CdOutaisc { get; set; }

        /// <summary>
        /// 在店区分
        /// </summary>
        [Column(KB_ZAITEN)]
        public string KbZaiten { get; set; }

        /// <summary>
        /// 退店時店内エリアID
        /// </summary>
        [Column(CD_TAITEN)]
        public string CdTaiten { get; set; }

        #endregion
    }
}
