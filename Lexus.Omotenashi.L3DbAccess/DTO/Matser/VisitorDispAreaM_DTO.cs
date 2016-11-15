using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;

namespace Lexus.Omotenashi.L3DbAccess.DTO.Matser
{
    /// <summary>
    /// お客様行先管理画面表示区分テーブル
    /// </summary>
    public class VisitorDispAreaM_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：表示区画番号</summary>
        public const string NO_DISPAREA = "NO_DISPAREA";

        /// <summary>カラム名：店内エリアコード</summary>
        public const string CD_TAREA = "CD_TAREA";

        /// <summary>カラム名：表示高</summary>
        public const string NU_HEIGHT = "NU_HEIGHT";

        /// <summary>カラム名：表示幅</summary>
        public const string NU_WIDTH = "NU_WIDTH";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VisitorDispAreaM_DTO(string funcId, string user)
            : base("TVWL312M", funcId, user)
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
        /// 表示区画番号
        /// </summary>
        [PrimaryKey]
        [Column(NO_DISPAREA)]
        public int CdClass { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// 高さ
        /// </summary>
        [Column(NU_HEIGHT)]
        public int NuHeight { get; set; }

        /// <summary>
        /// 幅
        /// </summary>
        [Column(NU_WIDTH)]
        public int NuWidth { get; set; }
        #endregion
    }
}
