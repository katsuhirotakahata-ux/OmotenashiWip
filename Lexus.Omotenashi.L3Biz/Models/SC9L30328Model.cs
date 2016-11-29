using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 店内利用状況詳細 モデル
    /// </summary>
    public class SC9L30328Model
    {
        public class AreaCategory
        {
            public string Display { get; set; }
            public string Code { get; set; }

            public AreaCategory(string display, string code)
            {
                Display = display;
                Code = code;
            }
        }

    }
}
