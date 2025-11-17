using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models.SC9L30333;
using Lexus.Omotenashi.L3Biz.Models.ScStaff;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)モデル
    /// </summary>
    public class SC9L30333Model
    {
        public string HanbaitenCd { get; set; }
        public string CdKaisya { get; set; }
        public string CdTenpo { get; set; }
        public string FloorCd { get; set; }
        public int AutoRefreshInterval { get; set; }
        public int TeaWarning { get; set; }
        public int DelayWarning { get; set; }
        public int CompleteWarning { get; set; }

        /// <summary>
        /// 洗車管理機能有無区分
        /// </summary>
        public string WashManage { get; set; }

        /// <summary>
        /// SCスタッフ表示区分
        /// </summary>
        public string KbShowSC { get; set; }

        /// <summary>
        /// 選択タブ用モデル
        /// </summary>
        public SC9L30336Model Tab { get; set; }

        /// <summary>
        /// エリアリスト
        /// </summary>
        public IList<Area> Areas { get; set; }

        /// <summary>
        /// ボタンリスト
        /// </summary>
        public IEnumerable<Button> Buttons { get; set; }

        /// <summary>
        /// レイアウト情報
        /// </summary>
        public Layout Layout { get; set; }

        /// <summary>
        /// 退店ボタン表示フラグ
        /// </summary>
        public bool ShowOutButton { get; set; }

        /// <summary>
        /// 共通通知基板サーバ
        /// </summary>
        public string commonSvName { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Model()
        {
            Tab = new SC9L30336Model();
            Areas = new List<Area>();
            Buttons = new List<Button>();
            Layout = new Layout();
        }
    }

    namespace SC9L30333
    {
        /// <summary>
        /// フロアデータ
        /// </summary>
        public class Floor
        {
            public string FloorCd { get; set; }
            public bool ShowOutButton { get; set; }
        }

        /// <summary>
        /// チップリスト
        /// </summary>
        public class Chips
        {
            public List<SC9L30337Model> List { get; set; }
        }

        /// <summary>
        /// テーブルデータ
        /// </summary>
        public class Table
        {
            /// <summary>
            /// テーブルID
            /// </summary>
            public string Id { get; set; }
            /// <summary>
            /// テーブル名称
            /// </summary>
            public string Name { get; set; }
            /// <summary>
            /// 親エリアID
            /// </summary>
            public string Area { get; set; }
            /// <summary>
            /// 表示順
            /// </summary>
            public decimal DispOrder { get; set; }

            /// <summary>
            /// 所属チップリスト
            /// </summary>
            public IList<SC9L30337Model> Chips { get; set; }

            /// <summary>
            /// テーブル使用回数
            /// </summary>
            public string SitCount { get; set; }

            /// <summary>
            /// コンストラクタ
            /// </summary>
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

            //呈茶アラート表示区分  0:アラート無し　1：アラート有り
            public string KbTeicyaAlert { get; set; }

            //呈茶同一エリア区分  
            public string KbTeicyaArea { get; set; }

            /// <summary>
            /// 表示区画情報
            /// </summary>
            public DispArea DispArea { get; set; }

            /// <summary>
            /// 最大収容可能人数表示区分
            /// </summary>
            public string DispCapaMode { get; set; }

            public IList<Table> Tables { get; set; }

            /// <summary>
            /// 移動回数
            /// </summary>
            public string MoveCount { get; set; }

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
            public int Id { get; set; }
            /// <summary>
            /// ラベル
            /// </summary>
            public string Label { get; set; }
            /// <summary>
            /// フロアコード
            /// </summary>
            public string FloorCd { get; set; }
            /// <summary>
            /// 移動先店内エリアコード
            /// </summary>
            public string AreaCd { get; set; }
            /// <summary>
            /// 区分
            /// </summary>
            public string Category { get; set; }
            /// <summary>
            /// 画像パス
            /// </summary>
            public string ImagePath { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="id"></param>
            /// <param name="label"></param>
            /// <param name="area"></param>
            /// <param name="cate"></param>
            public Button(int id, string label, string floor, string area, string cate, string img)
            {
                Id = id;
                Label = label;
                FloorCd = floor;
                AreaCd = area;
                Category = cate;
                ImagePath = img;
            }
        }

        /// <summary>
        /// 表示区画
        /// </summary>
        public class DispArea
        {
            #region 位置
            /// <summary>
            /// 基準となる区画No
            /// </summary>
            public int DispAreaNo { get; set; }
            public int Width { get; set; }
            public int Height { get; set; }
            #endregion

            /// <summary>
            /// 店内エリアコード
            /// </summary>
            public string AreaCd { get; set; }
        }

        /// <summary>
        /// レイアウトデータ
        /// </summary>
        public class Layout
        {
            public int Width { get; set; }
            public int Height { get; set; }
            public IList<DispArea> DispAreas { get; set; }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="no"></param>
            /// <param name="area"></param>
            public Layout()
            {
                DispAreas = new List<DispArea>();
            }
        }

        public class LayoutRaw
        {
            public string CdTFloor { get; set; }
            public int NoDispArea { get; set; }
            public string CdVLayout { get; set; }
            public string CdTArea { get; set; }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="f"></param>
            /// <param name="no"></param>
            /// <param name="layoutId"></param>
            /// <param name="areaCd"></param>
            public LayoutRaw(string f, int no, string layoutId, string areaCd)
            {
                CdTFloor = f;
                NoDispArea = no;
                CdVLayout = layoutId;
                CdTArea = areaCd;
            }
        }

        public class SeatList
        {
            /// <summary>
            /// 移動時間
            /// </summary>
            public string DtMove { get; set; }

            /// <summary>
            /// お客様名漢字
            /// </summary>
            public string KjOkyakum { get; set; }

            /// <summary>
            /// 担当SC社員名
            /// </summary>
            public string KjTanscmei { get; set; }

            /// <summary>
            /// 車種
            /// </summary>
            public string MjSyasyu { get; set; }

            /// <summary>
            /// 登録番号
            /// </summary>
            public string MjNoToroku { get; set; }

            /// <summary>
            /// 来店目的
            /// </summary>
            public string MjRtmokuteki { get; set; }

            /// <summary>
            /// 受付ステータス
            /// </summary>
            public string CdUkest { get; set; }
        }

        public class CountList
        {
            /// <summary>
            /// エリアコード
            /// </summary>
            public string AreaCd { get; set; }

            /// <summary>
            /// テーブルID
            /// </summary>
            public string TableId { get; set; }

            /// <summary>
            /// 移動回数
            /// </summary>
            public string Count { get; set; }
        }

        #region 個室予約情報
        /// <summary>
        /// 個室予約情報
        /// </summary>
        public class PrivateRoomReservInfo
        {
            /// <summary>
            /// 施設コード
            /// </summary>
            public decimal SisetuCd { get; set; }

            /// <summary>
            /// 予約ID
            /// </summary>
            public decimal YoyakuCd { get; set; }

            /// <summary>
            /// 連番
            /// </summary>
            public int SeqNo { get; set; }

            /// <summary>
            /// 名前
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// 店内エリアコード
            /// </summary>
            public string TAreaCd { get; set; }

            /// <summary>
            /// テーブルNo
            /// </summary>
            public string TableNo { get; set; }

            /// <summary>
            /// 予約開始時間
            /// </summary>
            public string StartDate { get; set; }

            /// <summary>
            /// 予約終了時間
            /// </summary>
            public string EndDate { get; set; }

        }
        #endregion


    }
}