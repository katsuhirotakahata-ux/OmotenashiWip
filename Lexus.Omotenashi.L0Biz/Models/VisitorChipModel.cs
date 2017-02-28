using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models.VisitorChip
{
    /// <summary>
    /// 予約登録情報
    /// </summary>
    public class CopyChipResult
    {
        /// <summary>
        /// 結果コード
        /// 0:OK、1:NG
        /// </summary>
        public int Result { get; set; }

        #region コピーチップ用
        /// <summary>
        /// 作成したチップNo
        /// </summary>
        public decimal CopyChipNo { get; set; }
        #endregion

        #region チップ統合用
        /// <summary>
        /// 統合したチップNo 
        /// </summary>
        public decimal MargeChipNo { get; set; }
        #endregion
    }



}
