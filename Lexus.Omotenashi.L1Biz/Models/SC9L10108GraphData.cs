using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1Biz.Models
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のグラフ情報を保持するモデルクラス
    /// </summary>
    public class SC9L10108GraphData
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L10108GraphData() 
        { 
            Service = new List<int>();
            CarWash = new List<int>();
            Opportunity = new List<int>();
            Other = new List<int>();
        }

        /// <summary>
        /// サービス
        /// </summary>
        public List<int> Service { get; set; }

        /// <summary>
        /// 洗車
        /// </summary>
        public List<int> CarWash { get; set; }

        /// <summary>
        /// 商談
        /// </summary>
        public List<int> Opportunity { get; set; }

        /// <summary>
        /// その他
        /// </summary>
        public List<int> Other { get; set; }
    }
}
