using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Reflection;
using Lexus.Omotenashi.BC9L09914Common.Util;
using Lexus.Omotenashi.BC9L09914Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.BC9L09914Biz.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class BC9L09914Model
    {
        /// <summary>
        /// バッチPG名
        /// </summary>
        public string BatchName { get; set; }

        /// <summary>
        /// バッチPGの相対パス
        /// </summary>
        public string BatchRelativePath { get; set; }

        /// <summary>
        /// バッチPGの絶対パス
        /// </summary>
        public string BatchAbsolutePath { get; set; }

        /// <summary>
        /// ログ用の文字列出力
        /// </summary>
        /// <returns></returns>
        public string ToString()
        {
            // クラス内の変数を全て取得
            IEnumerable<PropertyInfo> properties
                = this.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public);

            StringBuilder sb = new StringBuilder();
            sb.Append("parameters:");
            foreach (PropertyInfo p in properties)
            {
                sb.Append(string.Format("[{0}:{1}]", p.Name, Util.objectToLogFormat(p.GetValue(this))));
            }
            return sb.ToString();
        }
    }
}
