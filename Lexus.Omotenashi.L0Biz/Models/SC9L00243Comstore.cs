using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店詳細_来店者情報情報モデル
    /// </summary>
    public class SC9L00243Comstore : BaseModel
    {
        /// <summary>
        /// 同伴者動作モード（1:参照、2:編集）
        /// </summary>
        public string ModeD { get; set; }

        /// <summary>
        /// 顔情報リスト
        /// </summary>
        public List<FaceChipData> FaceList;
     }
}