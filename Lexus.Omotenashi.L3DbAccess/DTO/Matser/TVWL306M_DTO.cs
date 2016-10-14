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
    /// 駐車場エリアマスタ
    /// </summary>
    public class TVWL306M_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：駐車エリアCD</summary>
        public const string CD_PARKING_AREA = "CD_PAREA";

        /// <summary>カラム名：駐車場区分</summary>
        public const string KB_PARKING_AREA = "KB_PAREA";

        /// <summary>カラム名：駐車場名称</summary>
        public const string MJ_PANAME = "MJ_PANAME";

        /// <summary>カラム名：最大駐車可能台数有無区分</summary>
        public const string KB_DISP_CAPACITY = "KB_DISPCAPA";

        /// <summary>カラム名：最大駐車可能台数</summary>
        public const string NU_CAPACITY = "NU_CAPACITY";

        /// <summary>カラム名：駐車不可台数</summary>
        public const string NU_DISABLE = "NU_DISABLE";

        /// <summary>カラム名：固定駐車エリアCD1</summary>
        public const string CD_PA_FIXED1 = "CD_PAFIXED1";

        /// <summary>カラム名：固定駐車エリアCD2</summary>
        public const string CD_PA_FIXED2 = "CD_PAFIXED2";

        public const string CD_PARFID = "CD_PARFID";

        public const string NU_PAREAORD = "NU_PAREAORD";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public TVWL306M_DTO(string funcId, string user)
            : base("TVWL306M", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 駐車エリアCD
        /// </summary>
        [Column(CD_PARKING_AREA)]
        public string CdParkingArea { get; set; }

        /// <summary>
        /// 駐車場区分
        /// </summary>
        [Column(KB_PARKING_AREA)]
        public string KbParkingArea { get; set; }

        /// <summary>
        /// 駐車場名称
        /// </summary>
        [Column(MJ_PANAME)]
        public string MjPaname { get; set; }

        /// <summary>
        /// 最大駐車可能台数有無区分
        /// </summary>
        [Column(KB_DISP_CAPACITY)]
        public string KbDispCapacity { get; set; }

        /// <summary>
        /// 最大駐車可能台数
        /// </summary>
        [Column(NU_CAPACITY)]
        public int NuCapacity { get; set; }

        /// <summary>
        /// 駐車不可台数
        /// </summary>
        [Column(NU_DISABLE)]
        public int NuDisable { get; set; }

        /// <summary>
        /// 固定駐車エリアCD1
        /// </summary>
        [Column(CD_PA_FIXED1)]
        public string CdPaFixed1 { get; set; }

        /// <summary>
        /// 固定駐車エリアCD2
        /// </summary>
        [Column(CD_PA_FIXED2)]
        public string CdPaFixed2 { get; set; }
        #endregion
    }
}
