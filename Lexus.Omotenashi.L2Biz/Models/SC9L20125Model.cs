using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20125_非通知設定管理画面のモデルクラス
    /// </summary>
    public class SC9L20125Model
    {
        /// <summary>
        /// 非通知種別情報リスト
        /// </summary>
        public List<NonNotifyTypeData> NonNotifyTypeList { get; set; }

        /// <summary>
        /// 非通知車両情報リスト
        /// </summary>
        public List<SC9L20125ChipData> NonNotifyVclList { get; set; }
    }
}
