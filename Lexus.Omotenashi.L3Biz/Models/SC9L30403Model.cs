using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 駐車不可台数設定モデル
    /// </summary>
    public class SC9L30403Model
    {
        /// <summary>
        /// 結果コード
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 駐車不可台数情報配列
        /// </summary>
        public L30403_PareaDisable[] PareaDisable { get; set; }
    }

    /// <summary>
    /// 駐車不可台数情報モデル
    /// </summary>
    public class L30403_PareaDisable
    {
        /// <summary>
        /// 駐車エリアコード
        /// </summary>
        [Column("CD_PAREA")]
        public string CdParea { get; set; }

        /// <summary>
        /// 駐車場名称
        /// </summary>
        [Column("MJ_PANAME")]
        public string MjPaname { get; set; }

        /// <summary>
        /// 最大駐車可能台数
        /// </summary>
        [Column("NU_CAPACITY")]
        public int NuCapacity { get; set; }

        /// <summary>
        /// 最大不可台数
        /// </summary>
        [Column("NU_DISABLE")]
        public int NuDisable { get; set; }
    }
}
