using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115のゲートカメラ情報を保持するクラス
    /// </summary>
    public class SC9L20115GateCameraData
    {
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
        /// ゲートカメラ選択中か否か
        /// </summary>
        public bool IsSelect { get; set; }
    }
}
