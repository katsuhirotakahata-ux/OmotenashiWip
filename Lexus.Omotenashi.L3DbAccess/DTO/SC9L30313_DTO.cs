using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313
{
    /// <summary>
    /// お客様詳細画面用のDTO
    /// </summary>
    public class SC9L30313_DTO
    {
        /// <summary>
        /// ドリンクID
        /// </summary>
        [Column("CD_DRINK")]
        public string cdDrink { get; set; }

        /// <summary>
        /// ドリンク名称
        /// </summary>
        [Column("MJ_DNAME")]
        public string drinkName { get; set; }

        /// <summary>
        /// ドリンク名称(アップルウォッチ用)
        /// </summary>
        [Column("MJ_DNAMEA")]
        public string drinkNameAW { get; set; }

        /// <summary>
        /// 表示順番
        /// </summary>
        [Column("NU_DISPORDR")]
        public string dispOrder { get; set; }

        /// <summary>
        /// 表示区分(1:表示、0:非表示)
        /// </summary>
        [Column("KB_DISP")]
        public string kbDisp { get; set; }

        /// <summary>
        /// 削除区分(1:削除、0:使用)
        /// </summary>
        [Column("KB_DELETE")]
        public string isDelete { get; set; }
    }
}
