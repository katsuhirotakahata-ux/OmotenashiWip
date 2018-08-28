using System;
using System.Collections.Generic;
using System.Globalization;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.BC9L09903Biz.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class BC9L09903Model
    {
        /// <summary>
        /// プリンターリスト
        /// </summary>
        public List<BC9L09903Printer> printerList { get; set; }

        public BC9L09903Model()
        {
            printerList = new List<BC9L09903Printer>();
        }
    }

    public class BC9L09903Printer 
    {
        /// <summary>
        /// ゲートコード
        /// </summary>
        public string cdGeto { get; set; }

        /// <summary>
        /// 鍵タグ出力先
        /// </summary>
        public string mjPrinter { get; set; }
    }

}
