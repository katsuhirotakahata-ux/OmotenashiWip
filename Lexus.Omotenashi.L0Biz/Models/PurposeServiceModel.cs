using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
    /// <summary>
    /// 来店目的：サービスのデータを扱うクラス
    /// </summary>
    public class PurposeServiceModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PurposeServiceModel()
        {
        }

        /// <summary>
        /// 当日メカ（サービス、TS）
        /// </summary>
        public string KjMeka { get; set; }

        /// <summary>
        /// 引渡年月日
        /// </summary>
        public string DdHkyotei { get; set; }

        /// <summary>
        /// 引渡時間
        /// </summary>
        public string TmHkyotei { get; set; }

        /// <summary>
        /// 代車車名
        /// </summary>
        public string MjDaisyame { get; set; }
    }

    /// <summary>
    /// 洗車区分判定モデル
    /// </summary>
    public class SenshaKbModel
    {

        /// <summary>
        /// 洗車区分判定結果
        /// TRUE：洗車処理を呼び出してもよい(洗車有無の判断不要もしくは洗車あり)
        /// FALSE：洗車処理を呼び出してはいけない(洗車なし)
        /// </summary>
        public bool Result { get; set; }

        /// <summary>
        /// 洗車区分
        /// </summary>
        public string KbSensha { get; set; }
    
    }
}
