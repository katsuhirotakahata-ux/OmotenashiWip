using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// インフォメーションマーク表示有無情報
    /// </summary>
    public class InformationMarkDisplayResultInfo
    {
        // 初期化処理
        public InformationMarkDisplayResultInfo()
        {
            Key = string.Empty;
            Result = false;
        }
        
        /// <summary>
        /// キー項目
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// インフォメーションマーク表示フラグ
        /// </summary>
        public bool Result { get; set; }
    }

    /// <summary>
    /// インフォメーションマーク表示判断情報
    /// </summary>
    public class InformationMarkDisplayJudgeInfo
    {
        // 初期化処理
        public InformationMarkDisplayJudgeInfo()
        {
            Key = string.Empty;
            Memo = string.Empty;
            Goyomei = string.Empty;
            Ryuui = string.Empty;
            CarYobiKbn = string.Empty;
            CustomersYobiKbn = string.Empty;
            ECare = string.Empty;
            Birthday = string.Empty;
            Daisya = string.Empty;
            Okonomi = string.Empty;
            Recall = string.Empty;
        }

        /// <summary>
        /// キー項目
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// メモ
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// ご用命
        /// </summary>
        public string Goyomei { get; set; }

        /// <summary>
        /// 留意事項
        /// </summary>
        public string Ryuui { get; set; }

        /// <summary>
        /// 車両予備区分
        /// </summary>
        public string CarYobiKbn { get; set; }

        /// <summary>
        /// 顧客予備区分
        /// </summary>
        public string CustomersYobiKbn { get; set; }

        /// <summary>
        /// eケア検知
        /// </summary>
        public string ECare { get; set; }

        /// <summary>
        /// 誕生日
        /// </summary>
        public string Birthday { get; set; }

        /// <summary>
        /// 代車
        /// </summary>
        public string Daisya { get; set; }

        /// <summary>
        /// お好み
        /// </summary>
        public string Okonomi { get; set; }

        /// <summary>
        /// リコール
        /// </summary>
        public string Recall { get; set; }
    }
}
