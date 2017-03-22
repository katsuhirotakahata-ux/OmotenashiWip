using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    public class TabItem
    {
        /// <summary>
        /// タブに表示するラベル
        /// </summary>
        public string Label { get; set; }
        
        /// <summary>
        /// ページタイトルに含める名称
        /// </summary>
        public string Title { get; set; }
        
        /// <summary>
        /// 遷移先アドレス
        /// </summary>
        public string Address { get; set; }

        public bool IsActive { get; set; }

        public TabItem(string l, string t, string a)
        {
            Label = l;
            Title = t;
            Address = a;
        }
    }

    /// <summary>
    /// タブ部分ビュー用モデル
    /// </summary>
    public class SC9L30336Model
    {
        /// <summary>
        /// タブリスト
        /// </summary>
        public IList<TabItem> Tabs { get; set; }

        /// <summary>
        /// 選択中タブ
        /// </summary>
        public TabItem ActiveTab { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30336Model()
        {
            Tabs = new List<TabItem>();
        }
    }
}
