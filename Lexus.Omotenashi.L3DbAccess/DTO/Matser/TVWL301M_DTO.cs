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
    /// 店内エリアマスタ
    /// </summary>
    public class TVWL301M_DTO : BaseDTO
    {
        #region カラム名定義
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
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL301M_DTO(string funcId, string user)
            : base("TVWL301M", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 店内エリアID
        /// </summary>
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
        #endregion
    }
}
