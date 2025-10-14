using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Models
{
    public class SC9L00225Model : BaseModel
    {
        /// <summary>
        /// ナンバー
        /// </summary>
        public string number { get; set; }

        /// <summary>
        /// 漢字氏名
        /// </summary>
        public string kjName { get; set; }
        
        /// <summary>
        /// カナ氏名
        /// </summary>
        public string knName { get; set; }

        /// <summary>
        /// 電話番号
        /// </summary>
        public string tel { get; set; }

        /// <summary>
        /// 画面表示モード
        /// </summary>
        public string displayMode { get; set; }

        /// <summary>
        /// 担当SCリスト
        /// </summary>
        public List<SC9L00225SelectItems> ScList { get; set; }

        /// <summary>
        /// 陸支名称リスト
        /// </summary>
        public List<SC9L00225SelectItems> RikusiList { get; set; }

        /// <summary>
        /// 車種リスト
        /// </summary>
        public List<SC9L00225SelectItems> SyasyuList { get; set; }

        /// <summary>
        /// 明細部
        /// </summary>
        public List<SC9L00225Detail> Detail { get; set; }

        public string MSG20123013 { get; set; }
        public string MSG20123014 { get; set; }

    }
}
