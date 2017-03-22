using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)モデル
    /// </summary>
    public class SC9L30333Model
    {
        /// <summary>
        /// 選択タブ用モデル
        /// </summary>
        public SC9L30336Model Tab { get; set; }

        /// <summary>
        /// エリアリスト
        /// </summary>
        public IEnumerable<Area> Areas { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Model()
        {
            Tab = new SC9L30336Model();
        }
    }

    namespace SC9L30333
    {
        /// <summary>
        /// テーブルデータ
        /// </summary>
        public class Table
        {
            public string Id { get; set; }
            public IEnumerable<SC9L30337Model> Chips { get; set; }

            public Table()
            {
                Chips = new List<SC9L30337Model>();
            }
        }

        /// <summary>
        /// エリアデータ
        /// </summary>
        public class Area
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public IEnumerable<Table> Tables { get; set; }

            public Area()
            {
                Tables = new List<Table>();
            }
        }

        /// <summary>
        /// レイアウトデータ
        /// </summary>
        public class Layout
        {
        }
    }
}