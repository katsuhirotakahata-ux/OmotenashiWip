using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細_JSON客データ
    /// </summary>
    public class SC9L00243KyakuData
    {
        /// <summary>
        /// 顔通知ID
        /// </summary>
        public decimal KaoTutiId;

        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal KokyakuId;

        /// <summary>
        /// 続柄区分
        /// </summary>
        public string ZokugaraKb;

        /// <summary>
        /// 続柄名称
        /// </summary>
        public string ZokugaraMj;

        /// <summary>
        /// 顔パス
        /// </summary>
        public string KaoPath;

        /// <summary>
        /// ドリンクコードリスト
        /// </summary>
        public string[] DrinkCdList;

        /// <summary>
        /// ドリンク名リスト
        /// </summary>
        public string[] DrinkNameList;

        /// <summary>
        /// 呈茶不要フラグ
        /// </summary>
        public string TFuyoFlag;
     }
}