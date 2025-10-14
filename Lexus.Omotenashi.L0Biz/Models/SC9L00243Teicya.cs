using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細_呈茶情報モデル
    /// </summary>
    public class SC9L00243Teicya : BaseModel
    {
        /// <summary>
        /// お好み
        /// </summary>
        public string Okonomi;

        /// <summary>
        /// 呈茶削除フラグ
        /// </summary>
        public string TeicyaDelFlg;

        /// <summary>
        /// 呈茶実績動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeC { get; set; }

        /// <summary>
        /// 呈茶実績リスト
        /// </summary>
        public List<TeicyaActual> TeicyaList;
     }
}