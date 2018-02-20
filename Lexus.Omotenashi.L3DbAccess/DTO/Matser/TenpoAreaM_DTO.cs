using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System.Data;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// 店内エリアマスタ
    /// </summary>
    public class TenpoAreaM_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TAREA = "CD_TAREA";

        /// <summary>カラム名：店内エリア名</summary>
        public const string MJ_TANAME = "MJ_TANAME";

        /// <summary>カラム名：店内エリア区分</summary>
        public const string KB_TAREA = "KB_TAREA";

        /// <summary>カラム名：最大収容組数表示区分</summary>
        public const string KB_DISPCAPA = "KB_DISPCAPA";

        /// <summary>カラム名：最大収容組数</summary>
        public const string NU_CAPACITY = "NU_CAPACITY";

        /// <summary>カラム名：満席フラグ</summary>
        public const string KB_MANSEKI = "KB_MANSEKI";

        /// <summary>カラム名：呈茶アラート表示区分</summary>
        public const string KB_TEICYAALERT = "KB_TEICYAALERT";

        /// <summary>カラム名：呈茶同一エリア区分</summary>
        public const string KB_TEICYAAREA = "KB_TEICYAAREA";

        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TenpoAreaM_DTO()
            : base("TVWL301M", string.Empty, string.Empty)
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TenpoAreaM_DTO(string funcId, string user)
            : base("TVWL301M", funcId, user)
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
        /// 店内エリアID
        /// </summary>
        [PrimaryKey]
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア名
        /// </summary>
        [Column(MJ_TANAME)]
        public string MjTaname { get; set; }

        /// <summary>
        /// 店内エリア区分
        /// </summary>
        [Column(KB_TAREA)]
        public string KbTarea { get; set; }

        /// <summary>
        /// 最大収容組数有無区分
        /// </summary>
        [Column(KB_DISPCAPA)]
        public string KbDispCapacity { get; set; }

        /// <summary>
        /// 最大収容組数
        /// </summary>
        [Column(NU_CAPACITY)]
        public int NuCapacity { get; set; }

        /// <summary>
        /// 満席フラグ
        /// </summary>
        [Column(KB_MANSEKI)]
        public string KbManseki { get; set; }

        /// <summary>
        /// 呈茶アラート表示区分
        /// </summary>
        [Column(KB_TEICYAALERT)]
        public string KbTeicyaAlert { get; set; }


        /// <summary>
        /// 呈茶同一エリア区分
        /// </summary>
        [Column(KB_TEICYAAREA)]
        public string KbTeicyaArea { get; set; }


        #endregion
    }
}
