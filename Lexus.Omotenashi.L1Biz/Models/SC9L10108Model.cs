using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のモデルクラス
    /// </summary>
    public class SC9L10108Model
    {
        /// <summary>
        /// 表示対象日
        /// </summary>
        public string DtDisplay { get; set; }

        /// <summary>
        /// 表示対象時間
        /// </summary>
        public List<string> TmDisplay { get; set; }
        
        /// <summary>
        /// 表示対象時間-開始時間
        /// </summary>
        public int TmDisplayStartTime { get; set; }

        /// <summary>
        /// 表示対象時間-終了時間
        /// </summary>
        public int TmDisplayEndTime { get; set; }

        /// <summary>
        /// 表示対象時間-間隔
        /// </summary>
        public int TmDisplayIntervalTime { get; set; }

        /// <summary>
        /// アンドン情報
        /// </summary>
        public SC9L10108Andon AndonData { get; set; }

        /// <summary>
        /// グラフ情報
        /// </summary>
        public SC9L10108Graph GraphData { get; set; }

        /// <summary>
        /// CSV最大出力期間
        /// </summary>
        public int CsvMaxOutputDate { get; set; }

        /// <summary>
        /// 逆転メッセージ
        /// </summary>
        public string GyakutenMessage { get; set; }

        /// <summary>
        /// 最大出力期間メッセージ
        /// </summary>
        public string MaxDateOverMessage { get; set; }

        ///<summary>
        /// カレンダー過去日付選択不可期間
        /// </summary>
        public string CalendarNotSelectDate { get; set; }
    }
}
