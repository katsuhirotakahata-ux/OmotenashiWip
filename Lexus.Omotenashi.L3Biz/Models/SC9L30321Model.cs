using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// スタッフ在店設定 モデル
    /// </summary>
    public class SC9L30321Model
    {
        public class WorkCategory
        {
            /// <summary>
            /// 名称
            /// </summary>
            public string Display { get; set; }
            /// <summary>
            /// 区分値
            /// </summary>
            public string Code { get; set; }
            /// <summary>
            /// 色
            /// </summary>
            public string Color { get; set; }
            /// <summary>
            /// 詳細項目1有効フラグ
            /// </summary>
            public string Detail1 { get; set; }
            /// <summary>
            /// 詳細項目2有効フラグ
            /// </summary>
            public string Detail2 { get; set; }
            /// <summary>
            /// 並び順
            /// </summary>
            public int Order { get; set; }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="display"></param>
            /// <param name="code"></param>
            /// <param name="color"></param>
            public WorkCategory(string display, string code, string color, string detail1, string detail2, int order)
            {
                Display = display.Trim();
                Code = code.Trim();
                Color = color.Trim();
                Detail1 = detail1;
                Detail2 = detail2;
                Order = order;
            }
        }

        /// <summary>
        /// 社員コード
        /// </summary>
        public string StaffId { get; set; }

        /// <summary>
        /// スタッフ名
        /// </summary>
        public string StaffName { get; set; }

        /// <summary>
        /// 行き先
        /// </summary>
        public string Destination { get; set; }

        /// <summary>
        /// 出退勤状況選択
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        public string ReturnTime { get; set; }

        /// <summary>
        /// 戻り時間の入力間隔
        /// </summary>
        public int ReturnTimeInterval { get; set; }

        /// <summary>
        /// 出退勤状況リスト
        /// </summary>
        public IList<WorkCategory> WorkCategoryList { get; set; }
    }
}
