using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.DTO;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20124_非通知追加確認画面のモデルクラス
    /// </summary>
    public class SC9L20124ViewModel
    {
        #region 公開プロパティ

        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal RttCd { get; set; }

        /// <summary>
        /// 来店通知DTO
        /// </summary>
        public TVWL201TDTO NotifyVisitInfo { get; set; }

        /// <summary>
        /// 非通知種別情報リスト
        /// </summary>
        public List<TVWL202MDTO> NonNotificationTypeList { get; set; }

        #endregion

        #region 公開関数

        /// <summary>
        /// 車両登録番号を取得
        /// </summary>
        /// <returns>車両登録番号</returns>
        public string GetRegNumber() {
            return NotifyVisitInfo.KjRikusim + " " + NotifyVisitInfo.KbNosyasyu + " " + NotifyVisitInfo.CdNogyotai + " " + NotifyVisitInfo.NoNoseiri;
        
        }

        #endregion
    }
}
