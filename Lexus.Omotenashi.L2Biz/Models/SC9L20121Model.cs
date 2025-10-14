using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20121_来店通知履歴のモデルクラス
    /// </summary>
    public class SC9L20121Model : BaseModel
    {
        /// <summary>
        /// 通知日					
        /// </summary>
        public string selectedDate { get; set; }

        /// <summary>
        /// 通知日					
        /// </summary>
        public string formatDate { get; set; }

        /// <summary>
        /// 来店通知情報リスト
        /// </summary>
        public List<RaitenTsuchiInfoDTO> raitenInfoList { get; set; }

        /// <summary>
        /// 来店目的マスタリスト
        /// </summary>
        public List<TVWL206MDTO> raitenmokutekiList { get; set; }
    }
}
