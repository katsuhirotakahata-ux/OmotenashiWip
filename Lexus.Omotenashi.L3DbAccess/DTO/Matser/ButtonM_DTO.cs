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
    /// <summary>
    /// 顧客ボタンマスタDTO
    /// </summary>
    public class ButtonM_DTO : BaseDTO
    {
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：ボタンイメージパス</summary>
        public const string MJ_IMGBTN = "MJ_IMGBTN";

        /// <summary>カラム名：移動先フロアコード</summary>
        public const string CD_MOVE_TO_FLOOR = "CD_MOVE_TO_FLOOR";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ButtonM_DTO()
            : base("TVWL318M", string.Empty, string.Empty)
        {
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public ButtonM_DTO(string funcId, string user)
            : base("TVWL318M", funcId, user)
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
        [PrimaryKey]
        [Column("CD_TFLOOR")]
        public string CdTFloor { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Column("CD_MVBTN")]
        public int CdMVBtn { get; set; }

        /// <summary>
        /// ボタン名称
        /// </summary>
        [Column("MJ_MVBTN")]
        public string MjMVBtn { get; set; }

        /// <summary>
        /// ボタン区分
        /// </summary>
        [Column("KB_MVBTN")]
        public string KbMVBtn { get; set; }

        /// <summary>
        /// 移動先店内フロアコード
        /// </summary>
        [Column(CD_MOVE_TO_FLOOR)]
        public string CdMoveToFloor { get; set; }

        /// <summary>
        /// 移動先店内エリアコード
        /// </summary>
        [Column("CD_MVTFAREA")]
        public string CdMVTFArea { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPORDR")]
        public int NoDispOrdr { get; set; }

        /// <summary>
        /// ボタンイメージパス
        /// </summary>
        [Column(MJ_IMGBTN)]
        public string MjImgBtn { get; set; }
    }
}
