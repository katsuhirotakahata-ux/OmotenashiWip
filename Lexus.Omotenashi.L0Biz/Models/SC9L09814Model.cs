using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models.SC9L09814;

namespace Lexus.Omotenashi.L0Biz.Models
{

    /// <summary>
    /// フロアレイアウトマスメンモデル
    /// </summary>
    public class SC9L09814Model : BaseModel
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L09814Model()
        {
            Tabs = new List<TabItem>();
            Areas = new List<Area>();
            Layout = new Layout();
            NoPeoples = new List<String>();
        }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        public string CdFloor { get; set; }

        /// <summary>
        /// レイアウトコード
        /// </summary>
        public string CdLayout { get; set; }

        /// <summary>
        /// タブリスト
        /// </summary>
        public IList<TabItem> Tabs { get; set; }

        /// <summary>
        /// エリアリスト
        /// </summary>
        public IList<Area> Areas { get; set; }

        /// <summary>
        /// レイアウト情報
        /// </summary>
        public Layout Layout { get; set; }

        /// <summary>
        /// 席数表示
        /// </summary>
        public IList<String> NoPeoples { get; set; }

        /// <summary>
        /// TVWL302Mの最終更新日時
        /// </summary>
        public string L302M_DtKosin { get; set; }

        /// <summary>
        /// TVWL312Mの最終更新日時
        /// </summary>
        public string L312M_DtKosin { get; set; }

        /// <summary>
        /// 退店ボタン表示フラグ
        /// </summary>
        public bool ShowOutButton { get; set; }
    }

    namespace SC9L09814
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
            /// フロアコード
            /// </summary>
            public string CdFloor { get; set; }

            /// <summary>
            /// レイアウトコード
            /// </summary>
            public string CdLayout { get; set; }

            /// <summary>
            /// 選択中フラグ
            /// </summary>
            public bool IsActive { get; set; }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="id">タブID</param>
            /// <param name="lbl">タブラベル</param>
            /// <param name="floor">フロアコード</param>
            /// <param name="layout">レイアウトコード</param>
            public TabItem(string id, string lbl, string floor, string layout)
            {
                Id = id;
                Label = lbl;
                CdFloor = floor;
                CdLayout = layout;
            }
        }

        /// <summary>
        /// エリアデータ
        /// </summary>
        public class Area
        {
            /// <summary>
            /// エリアコード
            /// </summary>
            public string Id { get; set; }

            /// <summary>
            /// エリア名
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// 最大収容可能人数表示区分
            /// </summary>
            public string DispCapaMode { get; set; }

            public Area()
            {
            }
        }

        /// <summary>
        /// エリアテーブルデータ
        /// </summary>
        public class AreaTable
        {
            /// <summary>
            /// エリアコード
            /// </summary>
            public string AreaCd { get; set; }

            /// <summary>
            /// テーブルNo
            /// </summary>
            public string TableNo { get; set; }

            /// <summary>
            /// テーブル名
            /// </summary>
            public string TableName { get; set; }

            /// <summary>
            /// テーブル人数
            /// </summary>
            public int PeopleNo { get; set; }

            /// <summary>
            /// レイアウト表示順
            /// </summary>
            public int DispOrderNo { get; set; }

            public AreaTable()
            {
            }
        }

        /// <summary>
        /// 表示区画
        /// </summary>
        public class DispArea
        {
            /// <summary>
            /// 基準となる区画No
            /// </summary>
            public int DispAreaNo { get; set; }

            /// <summary>
            /// 店内エリアコード
            /// </summary>
            public string AreaCd { get; set; }

            /// <summary>
            /// テーブルモード
            /// </summary>
            public string TableMode { get; set; }

            /// <summary>
            /// 残席表示区分
            /// </summary>
            public string DispCapaMode { get; set; }

            /// <summary>
            /// テーブル名
            /// </summary>
            public string TableName { get; set; }

            /// <summary>
            /// テーブル人数
            /// </summary>
            public int TableNumbers { get; set; }

            public DispArea()
            {
                TableMode = null;
                TableName = "";
                TableNumbers = 0;
            }

            /// <summary>
            /// コンストラクタ
            /// </summary>
            /// <param name="dispAreaNo"></param>
            /// <param name="areaCd"></param>
            /// <param name="tableMode"></param>
            /// <param name="tableName"></param>
            /// <param name="tableNumbers"></param>
            public DispArea(int dispAreaNo, string areaCd, string tableMode, string tableName, int tableNumbers)
            {
                DispAreaNo = dispAreaNo;
                AreaCd = areaCd;
                TableMode = tableMode;
                TableName = tableName;
                TableNumbers = tableNumbers;
            }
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
    }
}
