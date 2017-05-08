using System;
using System.Collections.Generic;
using System.Globalization;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L3Biz.Models.ScStaff
{
    /// <summary>
    /// 
    /// </summary>
    public class ScStaffModel
    {
    }

    /// <summary>
    /// 登録するSCのリスト
    /// </summary>
    public class SetScInfo
    {
        /// <summary>
        /// 社員コード
        /// </summary>
        public string cdSyain { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SetScInfo(string aSyainCd) 
        {
            this.cdSyain = aSyainCd;
        }
    }

}
