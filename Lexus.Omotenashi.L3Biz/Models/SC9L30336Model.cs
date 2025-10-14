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
        /// タブID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// タブに表示するラベル
        /// </summary>
        public string Label { get; set; }
        
        /// <summary>
        /// 遷移先アドレス
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 選択中フラグ
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// バッジ表示する内容
        /// </summary>
        public string Badge { get; set; }

        /// <summary>
        /// 検索表示
        /// </summary>
        public string Search { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="l"></param>
        /// <param name="t"></param>
        /// <param name="a"></param>
        public TabItem(string id, string l, string a)
        {
            Id = id;
            Label = l;
            Address = a;
        }
    }

    /// <summary>
    /// タブ部分ビュー用モデル
    /// </summary>
    public class SC9L30336Model
    {
        /// <summary>
        /// 
        /// </summary>
        public string DefaultTab { get; set; }

        /// <summary>
        /// タブリスト
        /// </summary>
        public IList<TabItem> Tabs { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30336Model()
        {
            Tabs = new List<TabItem>();
        }
    }

    public static class SC9L30336Ex
    {
        /// <summary>
        /// 新規要素を作成し追加
        /// </summary>
        /// <param name="list"></param>
        /// <param name="id"></param>
        /// <param name="l"></param>
        /// <param name="t"></param>
        /// <param name="a"></param>
        public static void AddNew(this IList<TabItem> list, string id, string l, string a)
        {
            list.Add(new TabItem(id, l, a));
        }
    }
}
