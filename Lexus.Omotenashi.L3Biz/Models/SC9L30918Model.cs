using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.Common;

namespace Lexus.Omotenashi.L3Biz.Models
{
    #region RFID紐づけ
    /// <summary>
    /// RFIDタグ検索結果リスト
    /// </summary>
    public class SC9L30918Model
    {
        /// <summary>
        /// RFIDタグ情報リスト
        /// </summary>
        public List<RFIDInfo> RFIDTagInfo { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30918Model()
        {
            RFIDTagInfo = new List<RFIDInfo>();  
        }

    }

    /// <summary>
    /// RFIDタグ情報
    /// </summary>
    public class RFIDInfo 
    {
        /// <summary>
        /// 洗車RFIDタグ情報
        /// </summary>
        public string tagInfo{ get; set;}
    }

    #endregion
}
