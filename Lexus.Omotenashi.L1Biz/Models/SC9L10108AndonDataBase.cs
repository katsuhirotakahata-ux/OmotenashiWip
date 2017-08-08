using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;

namespace Lexus.Omotenashi.L1Biz.Models
{
    public abstract class SC9L10108AndonDataBase
    {
        /// <summary>
        /// グラフ振り分け用の基準時間を取得
        /// </summary>
        /// <returns>グラフ振り分け用の基準時間</returns>
        public abstract string GetTargetTime();

        /// <summary>
        /// 来店目的数：サービス
        /// </summary>
        [Column("NO_CNTSVC")]
        public int NoCntSvc { get; set; }

        /// <summary>
        /// 来店目的数：洗車
        /// </summary>
        [Column("NO_CNTCW")]
        public int NoCntCw { get; set; }

        /// <summary>
        /// 来店目的数：商談
        /// </summary>
        [Column("NO_CNTNEW")]
        public int NoCntNew { get; set; }

        /// <summary>
        /// 来店目的数：その他
        /// </summary>
        [Column("NO_CNTOTH")]
        public int NoCntOth { get; set; }
    }
}
