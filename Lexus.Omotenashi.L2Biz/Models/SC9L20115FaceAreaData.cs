using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public List<SC9L20115FaceChipData> FaceChipList { get; set; }
    }
}
