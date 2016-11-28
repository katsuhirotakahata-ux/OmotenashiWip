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
    public class SC9L20125Model : BaseModel
    {
        #region 公開プロパティ
        /// <summary>
        /// 非通知種別情報リスト
        /// </summary>
        public List<NonNotifyTypeData> NonNotifyTypeList { get; set; }

        /// <summary>
        /// 非通知車両情報リスト
        /// </summary>
        public List<SC9L20125ChipData> NonNotifyVclList { get; set; }

        #endregion

        #region 公開関数

        /// <summary>
        /// 車両登録番号を取得
        /// </summary>
        /// <returns>車両登録番号</returns>
        public string GetRegNumber(SC9L20125ChipData item)
        {
            return item.KjRikusim + " " + item.KbNosyasyu;
        }

        /// <summary>
        /// 車両登録番号を取得
        /// </summary>
        /// <returns>車両登録番号</returns>
        public string GetRegNumber2(SC9L20125ChipData item)
        {
            return item.CdNogyotai + " " + item.NoNoseiri;
        }

        #endregion
    }
}
