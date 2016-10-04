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
            if (string.IsNullOrWhiteSpace(colorCode))
            {
                throw new AggregateException("colorCode");
            }
            //先頭の文字を取り出す
            char firstCode = colorCode[0];
            string colorName = null;

            if (ColorDictionary.ContainsKey(firstCode))
            {
                //マップから色の和名を取り出す
                colorName = ColorDictionary[firstCode];
            }
            else
            {
                throw new AggregateException("firstCode");
            }

            return colorName;
        }

        /// <summary>
        /// 渡された文字列に法人名がある場合、略称に置換して返します。
        /// </summary>
        /// <param name="companyName">法人名が含まれる文字列</param>
        /// <returns>法人名を略称に置換した文字列</returns>
        static public string ChangecompanyName(string companyName)
        {
            if (string.IsNullOrEmpty(companyName))
            {
                return companyName;
            }
            string abbreviatedName = companyName;
            //会社系
            abbreviatedName = abbreviatedName.Replace("　株式会社", "(株)");
            abbreviatedName = abbreviatedName.Replace(" 株式会社", "(株)");
            abbreviatedName = abbreviatedName.Replace("株式会社", "(株)");
            abbreviatedName = abbreviatedName.Replace("　有限会社", "(有)");
            abbreviatedName = abbreviatedName.Replace(" 有限会社", "(有)");
            abbreviatedName = abbreviatedName.Replace("有限会社", "(有)");
            abbreviatedName = abbreviatedName.Replace("合資会社", "(合)");
            abbreviatedName = abbreviatedName.Replace("相互会社", "");
            //法人系
            abbreviatedName = abbreviatedName.Replace("社会保険労務士法人", "");
            abbreviatedName = abbreviatedName.Replace("特定非営利活動法人", "NPO");
            abbreviatedName = abbreviatedName.Replace("司法書士法人", "");
            abbreviatedName = abbreviatedName.Replace("行政書士法人", "");
            abbreviatedName = abbreviatedName.Replace("特許業務法人", "");
            abbreviatedName = abbreviatedName.Replace("一般社団法人", "");
            abbreviatedName = abbreviatedName.Replace("一般財団法人", "");
            abbreviatedName = abbreviatedName.Replace("公益財団法人", "");
            abbreviatedName = abbreviatedName.Replace("社会医療法人", "");
            abbreviatedName = abbreviatedName.Replace("社旗福祉法人", "");
            abbreviatedName = abbreviatedName.Replace("社会福祉法人", "");
            abbreviatedName = abbreviatedName.Replace("国立大学法人", "");
            abbreviatedName = abbreviatedName.Replace("税理士法人", "");
            abbreviatedName = abbreviatedName.Replace("NPO法人", "NPO");
            abbreviatedName = abbreviatedName.Replace("医療法人", "(医)");
            abbreviatedName = abbreviatedName.Replace("監査法人", "");
            abbreviatedName = abbreviatedName.Replace("社団法人", "");
            abbreviatedName = abbreviatedName.Replace("財団法人", "");
            abbreviatedName = abbreviatedName.Replace("学校法人", "");
            abbreviatedName = abbreviatedName.Replace("宗教法人", "");
            //組合系
            abbreviatedName = abbreviatedName.Replace("厚生農業協同組合", "");
            abbreviatedName = abbreviatedName.Replace("生活協同組合", "生協");
            abbreviatedName = abbreviatedName.Replace("農業協同組合", "農協");
            abbreviatedName = abbreviatedName.Replace("企業組合", "");
            abbreviatedName = abbreviatedName.Replace("協同組合", "");
            abbreviatedName = abbreviatedName.Replace("労働組合", "労組");
            //信用金庫
            abbreviatedName = abbreviatedName.Replace("信用金庫", "信金");

            return abbreviatedName;
        }
    }
}
