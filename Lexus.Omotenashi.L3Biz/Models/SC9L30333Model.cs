using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;

namespace Lexus.Omotenashi.L3Biz.Models
{
    public class Chip
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal Id { get; set; }
        /// <summary>
        /// チップNo
        /// </summary>
        public decimal ChipNo { get; set; }
        public string ImagePath { get; set; }
        public string Sei { get; set; }
        public string Mei { get; set; }
        public string Vehicle { get; set; }
        public string Number { get; set; }
        public string Note { get; set; }
        public string Purpose { get; set; }
        public DateTime InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public IEnumerable<string> CompanionImages { get; set; }

        public Chip()
        {
            CompanionImages = new List<string>();
        }
    }

    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)モデル
    /// </summary>
    public class SC9L30333Model
    {
        /// <summary>
        /// 選択タブ用モデル
        /// </summary>
        public SC9L30336Model Tab { get; set; }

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
        public class Table
        {
            public string Id { get; set; }
            public IEnumerable<Chip> Chips { get; set; }

            public Table()
            {
                Chips = new List<Chip>();
            }
        }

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

        public class Layout
        {
        }
    }
}