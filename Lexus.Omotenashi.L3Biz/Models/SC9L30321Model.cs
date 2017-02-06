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
            public string Display { get; set; }
            public string Code { get; set; }

            public WorkCategory(string display, string code)
            {
                Display = display;
                Code = code;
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
