using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class ChangeUtility
    {
        /// <summary>
        /// 色の名称を判別する為のマップ
        /// </summary>
        static private readonly System.Collections.ObjectModel.ReadOnlyDictionary<char, string>
            ColorDictionary = new System.Collections.ObjectModel.ReadOnlyDictionary<char, string>(new Dictionary<char, string>() 
            {
                {'0', "白"},
                {'1', "銀"},
                {'2', "黒"},
                {'3', "赤"},
                {'4', "橙"},
                {'5', "黄"},
                {'6', "緑"},
                {'7', "水色"},
                {'8', "青"},
                {'9', "紫"}
            });

        /// <summary>
        /// 渡されたカラーコードを色の和名に変えて返します。
        /// </summary>
        /// <param name="colorCode">カラーコード</param>
        /// <returns>色の和名</returns>
        static public string ChangeColorName(string colorCode)
        {
            //先頭の文字を取り出す
            char firstCode = colorCode[0];
            //マップから色の和名を取り出す
            string colorName = ColorDictionary[firstCode];

            return colorName;
        }
    }
}
