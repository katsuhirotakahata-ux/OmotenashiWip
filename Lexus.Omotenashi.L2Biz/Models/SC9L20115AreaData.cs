using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115のチップ情報を保持するクラス
    /// </summary>
    public class SC9L20115AreaData : BaseModel
    {
        /// <summary>
        /// 表示エリアタイプ
        /// </summary>
        public string dispAreaType { get; set; }

        /// <summary>
        /// 来店通知情報リスト
        /// </summary>
        public List<SC9L20115VisitChipData> VisitChipList { get; set; }

        /// <summary>
        /// 来店目的マスタリスト
        /// </summary>
        public List<TVWL206MDTO> RaitenMokutekiList { get; set; }
    }
}
