using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20124_非通知追加確認画面のモデルクラス
    /// </summary>
    public class SC9L20124Model
    {
        #region 公開プロパティ

        /// <summary>
        /// 来店通知ID
        /// </summary>
        [Column("CD_RTT")]
        public decimal RttCd { get; set; }

        /// <summary>
        /// 登録ＮＯ陸支名称
        /// </summary>
        [Column("KJ_RIKUSIM")]
        public string KjRikusim { get; set; }

        /// <summary>
        /// 登録ＮＯ車種区分
        /// </summary>
        [Column("KB_NOSYASYU")]
        public string KbNosyasyu { get; set; }

        /// <summary>
        /// 登録ＮＯ業態コード
        /// </summary>
        [Column("CD_NOGYOTAI")]
        public string CdNogyotai { get; set; }

        /// <summary>
        /// 登録ＮＯ整理番号
        /// </summary>
        [Column("NO_NOSEIRI")]
        public string NoNoseiri { get; set; }

        /// <summary>
        /// ゲートカメラコード
        /// </summary>
        [Column("CD_GCAMERA")]
        public string CdGkamera { get; set; }

        /// <summary>
        /// 顧客ID
        /// </summary>
        [Column("CD_CSTMR")]
        public decimal CdCstmr { get; set; }

        /// <summary>
        /// 非通知種別情報リスト
        /// </summary>
        public List<NonNotifyTypeData> NonNotificationTypeList { get; set; }
        
        #endregion

        #region 公開関数

        /// <summary>
        /// 車両登録番号を取得
        /// </summary>
        /// <returns>車両登録番号</returns>
        public string GetRegNumber() {
            return KjRikusim + " " + KbNosyasyu + " " + CdNogyotai + " " + NoNoseiri;
        }

        #endregion
    }
}
