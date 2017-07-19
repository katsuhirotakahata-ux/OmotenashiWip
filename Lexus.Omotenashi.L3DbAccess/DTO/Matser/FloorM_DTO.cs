using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess.DTO.Matser
{
    public class FloorM_DTO : BaseDTO
    {
        #region カラム名
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：フロアコード</summary>
        public const string CD_TFLOOR = "CD_TFLOOR";

        /// <summary>カラム名：フロア区分</summary>
        public const string KB_TFLOOR = "KB_TFLOOR";

        /// <summary>カラム名：フロア名称(PC)</summary>
        public const string MJ_TFLOORP = "MJ_TFLOORP";

        /// <summary>カラム名：フロア名称(Apple Watch)</summary>
        public const string MJ_TFLOORA = "MJ_TFLOORA";

        /// <summary>カラム名：フロア管理区分</summary>
        public const string KB_MGRTFLR = "KB_MGRTFLR";

        /// <summary>カラム名：移動先店内エリアコード</summary>
        public const string CD_MVTFAREA = "CD_MVTFAREA";

        /// <summary>カラム名：退店ボタンフラグ</summary>
        public const string FL_TAITEN = "FL_TAITEN";

        /// <summary>カラム名：表示順</summary>
        public const string NO_DISPORDR = "NO_DISPORDR";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public FloorM_DTO()
            : base("TVWL316M", string.Empty, string.Empty)
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public FloorM_DTO(string funcId, string user)
            : base("TVWL316M", funcId, user)
        {
        }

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
        /// フロアコード
        /// </summary>
        [Column(CD_TFLOOR)]
        public string CdTFloor { get; set; }

        /// <summary>
        /// フロア区分
        /// </summary>
        [Column(KB_TFLOOR)]
        public string KbTFloor { get; set; }

        /// <summary>
        /// フロア名称(PC)
        /// </summary>
        [Column(MJ_TFLOORP)]
        public string MjTFloorPC { get; set; }

        /// <summary>
        /// フロア名称(Apple Watch)
        /// </summary>
        [Column(MJ_TFLOORA)]
        public string MjTFloorAW { get; set; }

        /// <summary>
        /// フロア管理区分
        /// </summary>
        [Column(KB_MGRTFLR)]
        public string KbManageTFloor { get; set; }

        /// <summary>
        /// 移動先店内エリアコード
        /// </summary>
        [Column(CD_MVTFAREA)]
        public string CdMVTFArea { get; set; }

        /// <summary>
        /// 退店ボタン表示フラグ
        /// </summary>
        [Column(FL_TAITEN)]
        public string FlTaiten{ get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column(NO_DISPORDR)]
        public string NoDisOrder { get; set; }    
    }
}
