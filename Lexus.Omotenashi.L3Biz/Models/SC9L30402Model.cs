using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3Biz.Models
{
    public class SC9L30402Model
    {
        /// <summary>
        /// 駐車場エリア情報
        /// </summary>
        public class AreaInfo
        {
            /// <summary>
            /// エリア名
            /// </summary>
            public string areaName { get; set; }
            /// <summary>
            /// エリアコード
            /// </summary>
            public string areaCd { get; set; }
            /// <summary>
            /// エリア区分
            /// </summary>
            public string areaKb { get; set; }
            /// <summary>
            /// 空き台数
            /// </summary>
            public int rest { get; set; }
            /// <summary>
            /// 表示順
            /// </summary>
            public int order { get; set; }
            /// <summary>
            /// キャパシティ表示区分
            /// </summary>
            public string dispCapa { get; set; }
            /// <summary>
            /// 空き台数区分
            /// </summary>
            public string vacant { get; set; }
            /// <summary>
            /// 車両IDリスト
            /// </summary>
            public IList<string> carList { get; set; }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="name"></param>
            /// <param name="code"></param>
            /// <param name="rest"></param>
            public AreaInfo(string name, string code, int rest)
            {
                areaName = name;
                areaCd = code;
                this.rest = rest;

                carList = new List<string>();
            }
        };

        /// <summary>
        /// 車両情報
        /// </summary>
        public class CarInfo {
            /// <summary>
            /// 車両ID
            /// </summary>
            public decimal carId { get; set; }
            /// <summary>
            /// 駐車場エリアコード
            /// </summary>
            public string parea { get; set; }
            /// <summary>
            /// 来店通知ID
            /// </summary>
            public decimal rttId { get; set; }
            /// <summary>
            /// 車名
            /// </summary>
            public string carModel { get; set; }
            /// <summary>
            /// 車色
            /// </summary>
            public string carColor { get; set; }
            /// <summary>
            /// 整理番号
            /// </summary>
            public string carNo { get; set; }
            /// <summary>
            /// 使用者名同一フラグ
            /// </summary>
            public string isSameCustomer { get; set; }
            /// <summary>
            /// お客様名
            /// </summary>
            public string firstName { get; set; }
            /// <summary>
            /// お客様姓
            /// </summary>
            public string lastName { get; set; }
            /// <summary>
            /// 使用者名
            /// </summary>
            public string userFirstName { get; set; }
            /// <summary>
            /// 使用者姓
            /// </summary>
            public string userLastName { get; set; }
            /// <summary>
            /// 引渡予定日時
            /// </summary>
            public DateTime? returnDate { get; set; }
            /// <summary>
            /// 目的
            /// </summary>
            public string purpose { get; set; }
            /// <summary>
            /// 作業状態
            /// </summary>
            public string status { get; set; }
            /// <summary>
            /// 作業状態コード
            /// </summary>
            public string workStatusCode { get; set; }
            /// <summary>
            /// 回送指示日
            /// </summary>
            public string orderDate { get; set; }
            /// <summary>
            /// 回送指示時間
            /// </summary>
            public string orderTime { get; set; }
            /// <summary>
            /// 回送者
            /// </summary>
            public string staffName  { get; set; }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            public CarInfo() {
            }
        };

        /// <summary>
        /// 回送情報
        /// </summary>
        public class RedirectInfo {
            /// <summary>
            /// 車両ID
            /// </summary>
            public decimal carId { get; set; }
            /// <summary>
            /// 車名
            /// </summary>
            public string carModel { get; set; }
            /// <summary>
            /// 車色
            /// </summary>
            public string carColor { get; set; }
            /// <summary>
            /// 整理番号
            /// </summary>
            public string carNo { get; set; }
            /// <summary>
            /// お客様名
            /// </summary>
            public string firstName { get; set; }
            /// <summary>
            /// お客様姓
            /// </summary>
            public string lastName { get; set; }
            /// <summary>
            /// 目的
            /// </summary>
            public string purpose { get; set; }
            /// <summary>
            /// 作業状態
            /// </summary>
            public string status { get; set; }
            /// <summary>
            /// 作業状態コード
            /// </summary>
            public string workStatusCode { get; set; }
            /// <summary>
            /// 引渡予定時間
            /// </summary>
            public DateTime? returnDate { get; set; }
            /// <summary>
            /// 回送指示日
            /// </summary>
            public string orderDate { get; set; }
            /// <summary>
            /// 回送指示時間
            /// </summary>
            public string orderTime { get; set; }
            /// <summary>
            /// 回送指示日時
            /// </summary>
            public DateTime orderDateTime { get; set; }
            /// <summary>
            /// 回送者
            /// </summary>
            public string staffName { get; set; }
        };

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 固定エリア駐車場エリアコード
        /// </summary>
        public string FixedAreaCode { get; set; }

        /// <summary>
        /// 外出エリアの店内エリアコード
        /// </summary>
        public string OutSideAreaCd { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30402Model()
        {
        }
    }
}
