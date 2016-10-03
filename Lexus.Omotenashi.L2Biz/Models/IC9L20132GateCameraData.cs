using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// ゲートカメラ情報を保持するデータクラス
    /// </summary>
    public class IC9L20132GateCameraData
    {
        /// <summary>
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GKAMERA")]
        public string CdGkamera { get; set; }

        /// <summary>
        /// ゲートカメラ名称
        /// </summary>
        [Column("MJ_GKAMERANM")]
        public string MjGkameranm { get; set; }

        /// <summary>
        /// 表示順
        /// </summary>
        [Column("NO_DISPODR")]
        public decimal NoDispodr { get; set; }

        /// <summary>
        /// 駐車場エリアコード
        /// </summary>
        [Column("CD_CHUSHAJO")]
        public string CdChushajo { get; set; }
    }
}
