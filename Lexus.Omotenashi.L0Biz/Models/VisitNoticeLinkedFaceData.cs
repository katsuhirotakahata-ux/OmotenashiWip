using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店通知に紐づく顔画像データを保持するクラス
    /// </summary>
    public class VisitNoticeLinkedFaceData
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal CdRtt { get; set; }

        /// <summary>
        /// 顔認証情報リスト
        /// </summary>
        public List<LinkedFaceData> FaceChipList { get; set; }
    }
}
