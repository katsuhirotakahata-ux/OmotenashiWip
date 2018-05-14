using Lexus.Omotenashi.Common.DbUtil.Attribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess.DTO
{
    /// <summary>
    /// 共通店舗DTO
    /// </summary>
    public class TBV0201MDTO
    {
        /// <summary>
        /// レクサス販売店コード
        /// </summary>
        [Column("CD_LEXHAN")]
        public string CdLexhan { get; set; }

        /// <summary>
        /// ＤＵＯレクサス店舗区分
        /// </summary>
        [Column("KB_DUOTENPO")]
        public string KbDuoTenpo { get; set; }
    }
}
