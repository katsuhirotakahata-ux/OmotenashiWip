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

        public const string CD_TFLOOR = "CD_TFLOOR";
        public const string KB_TFLOOR = "KB_TFLOOR";
        public const string MJ_TFLOORP = "MJ_TFLOORP";
        public const string MJ_TFLOORA = "MJ_TFLOORA";
        public const string KB_MGRTFLR = "KB_MGRTFLR";
        public const string CD_MVTFAREA = "CD_MVTFAREA";
        public const string FL_TAITEN = "FL_TAITEN";
        public const string NO_DISPORDR = "NO_DISPORDR";
        public const string DT_SAKUSEI = "DT_SAKUSEI";
        public const string DT_KOSIN = "DT_KOSIN";
        public const string CD_SKSISYA = "CD_SKSISYA";
        public const string CD_KSNSYA = "CD_KSNSYA";
        public const string CD_SKSIKINO = "CD_SKSIKINO";
        public const string CD_KSNKINO = "CD_KSNKINO";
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
