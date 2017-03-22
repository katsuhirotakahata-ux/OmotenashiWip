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
        /// ボタンリスト
        /// </summary>
        public IEnumerable<Button> Buttons { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Model()
        {
            Tab = new SC9L30336Model();
            Areas = new List<Area>();
            Buttons = new List<Button>();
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
            public string Category { get; set; }
            public IEnumerable<Table> Tables { get; set; }

            public Area()
            {
                Tables = new List<Table>();
            }
        }

        /// <summary>
        /// 移動ボタンデータ
        /// </summary>
        public class Button
        {
            /// <summary>
            /// ボタンID
            /// </summary>
            public string Id { get; set; }
            /// <summary>
            /// ラベル
            /// </summary>
            public string Label { get; set; }
            /// <summary>
            /// 移動先店内エリアコード
            /// </summary>
            public string AreaCd { get; set; }
            /// <summary>
            /// 区分
            /// </summary>
            public string Category { get; set; }
        }

        /// <summary>
        /// レイアウトデータ
        /// </summary>
        public class Layout
        {
        }
    }
}