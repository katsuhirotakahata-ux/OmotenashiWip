using System;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;


namespace Lexus.Omotenashi.L3DbAccess.DTO
{
    /// <summary>
    /// 車両位置情報取得
    /// </summary>
    public class VehiclePosiInfoT_DTO
    {
        #region カラム名定義

        /// <summary>
        /// カラム名：駐車場名称(PC表示名称)
        /// </summary>
        public const string MJ_PANAMEP = "MJ_PANAMEP";


        /// <summary>
        /// カラム名：駐車場名称(AppkeWatch表示名称)
        /// </summary>
        public const string MJ_PANAMEA = "MJ_PANAMEA";


        /// <summary>
        /// カラム名：駐車エリアコード
        /// </summary>
        public const string CD_PAREA = "CD_PAREA";

        /// <summary>
        /// カラム名：車両ID
        /// </summary>
        public const string CD_VCL = "CD_VCL";

        /// <summary>
        /// カラム名：会社コード
        /// </summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>
        /// カラム名：店舗コード
        /// </summary>
        public const string CD_TENPO = "CD_TENPO";

        #endregion

        #region 列プロパティ定義

        ///// <summary>
        ///// 駐車場名称(PC表示名称)
        ///// </summary>
        //[Column(MJ_PANAMEP)]
        //public string MjPanameF { get; set; }

        ///// <summary>
        ///// 駐車場名称(AppkeWatch表示名称)
        ///// </summary>
        //[Column(MJ_PANAMEA)]
        //public string MjPanameA { get; set; }


        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column(CD_PAREA)]
        public string CdPArea { get; set; }
        
        /// <summary>
        /// 車両ID
        /// </summary>
        [Column(CD_VCL)]
        public decimal CdVcl { get; set; }

        #endregion
    }
}
