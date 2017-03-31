using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115の顔認証エリア情報を保持するクラス
    /// </summary>
    public class SC9L20115FaceAreaData
    {
        /// <summary>
        /// 顔認証情報リスト
        /// </summary>
        public List<FaceChipData> FaceChipList { get; set; }

        /// <summary>
        /// 続柄区分より続柄名称を取得します。
        /// </summary>
        /// <param name="KbZokugara">続柄区分</param>
        /// <returns></returns>
        public string GetZokugaraName(string KbZokugara)
        {
            string name = "";
            switch (KbZokugara)
            {
                case "0":
                    name = "ご本人";
                    break;
                case "1":
                    name = "配偶者";
                    break;
                case "2":
                    name = "お子様";
                    break;
                case "3":
                    name = "ご両親";
                    break;
                case "4":
                    name = "ご友人";
                    break;
                case "9":
                    name = "その他";
                    break;
                default:
                    break;
            }

            return name;
        }


    }
}
