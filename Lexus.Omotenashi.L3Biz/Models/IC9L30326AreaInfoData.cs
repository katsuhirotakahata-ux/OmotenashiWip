using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 店内エリア情報を保持するデータクラス
    /// </summary>
    public class IC9L30326AreaInfoData
    {
/*
        /// <summary>
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GCAMERA")]
        public string CdGcamera { get; set; }

        /// <summary>
        /// ゲートカメラ名称
        /// </summary>
        [Column("MJ_GCAMERANM")]
        public string MjGcameranm { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public decimal NoDispodr { get; set; }

        /// <summary>
        /// 駐車場エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdParea { get; set; }
*/

        /// <summary>
        /// エリアコード
        /// </summary>
        [Column("CD_TAREA")]
        public string CdTarea { get; set; }

        /// <summary>
        /// 店内エリア名称
        /// </summary>
        [Column("MJ_TANAME")]
        public string MjTAName { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public decimal NoDispodr { get; set; }
    
    }
}
