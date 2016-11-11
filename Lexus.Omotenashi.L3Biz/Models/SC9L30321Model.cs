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
        }

        public IList<WorkCategory> WorkCategoryList { get; set; }
    }
}
