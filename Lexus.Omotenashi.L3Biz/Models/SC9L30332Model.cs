using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Models.SC9L30332;
using Lexus.Omotenashi.L3Biz.Models.ScStaff;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;

namespace Lexus.Omotenashi.L3Biz.Models
{
    /// <summary>
    /// 統合画面モデル
    /// </summary>
    public class SC9L30332Model
    {
        /// <summary>
        /// 販売店コード
        /// </summary>
        public string hanbaitenCd { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string cdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string cdTenpo { get; set; }

        /// <summary>
        /// 外出エリアがあるかどうか
        /// </summary>
        public string IsOutArea { get; set; }

        /// <summary>
        /// 外出エリア情報
        /// </summary>
        public TAREA OutArea { get; set; }

        /// <summary>
        /// 選択タブ用モデル
        /// </summary>
        public SC9L30336Model Tab { get; set; }

        /// <summary>
        /// 画面設定
        /// </summary>
        public List<LAYOUT> Layout { get; set; }

        /// <summary>
        /// フロア情報
        /// </summary>
        public List<TFLOOR> tFloor { get; set; }

        /// <summary>
        /// エリア情報
        /// </summary>
        public List<TAREA> tArea { get; set; }

        /// <summary>
        /// エリア情報(統合管理保持分)
        /// </summary>
        public Dictionary<string, string> tAreaSelect { get; set; }

        /// <summary>
        /// 洗車管理有無区分
        /// </summary>
        public string WashManage { get; set; }

        /// <summary>
        /// 共通通知基板サーバ
        /// </summary>
        public string commonSvName { get; set; }


        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30332Model()
        {
            Layout = new List<LAYOUT>();
            tFloor = new List<TFLOOR>();
            tArea = new List<TAREA>();
            tAreaSelect = new Dictionary<string, string>();
        }

        /// <summary>
        /// レイアウト設定を登録する
        /// </summary>
        public void setLayoutInfo(LAYOUT_DTO aData)
        {
            Layout.Add(new LAYOUT(aData));
        }

        /// <summary>
        /// フロア情報を登録する
        /// </summary>
        public void setTFloorInfo(TFLOOR_DTO aData)
        {
            tFloor.Add(new TFLOOR(aData));
        }

        /// <summary>
        /// エリア情報を登録する
        /// </summary>
        public void setTAreaInfo(TAREA_DTO aData)
        {
            tArea.Add(new TAREA(aData));
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Models.SC9L30332
{

    /// <summary>
    /// 画面レイアウトパラメータ
    /// </summary>
    public class LAYOUT
    {
        /// <summary>
        /// 設定No
        /// </summary>
        public int setNo { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        public string cdTFloor { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        public string kbTFloor { get; set; }

        /// <summary>
        /// パラメータ設定
        /// </summary>
        /// <param name="setNo"></param>
        /// <param name="cdTFloor"></param>
        public LAYOUT(LAYOUT_DTO aData)
        {
            this.setNo = aData.setNo;
            this.cdTFloor = aData.cdTFloor;
            this.kbTFloor = aData.kbTFloor;
        }
    }

    /// <summary>
    /// 店内フロア情報
    /// </summary>
    public class TFLOOR
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        public string cdTFloor { get; set; }

        /// <summary>
        /// フロア名称
        /// </summary>
        public string mjTFloor { get; set; }

        /// <summary>
        /// フロア区分
        /// </summary>
        public string kbTFloor { get; set; }

        /// <summary>
        /// フロア管理区分
        /// </summary>
        public string kbMgrTFloor { get; set; }

        /// <summary>
        /// 移動先店内エリアコード
        /// </summary>
        public string cdTArea { get; set; }

        /// <summary>
        /// パラメータ設定
        /// </summary>
        /// <param name="setNo"></param>
        /// <param name="cdTFloor"></param>
        public TFLOOR(TFLOOR_DTO aData)
        {
            this.cdTFloor = aData.cdTFloor;
            this.mjTFloor = aData.mjTFloor;
            this.kbTFloor = aData.kbTFloor;
            this.kbMgrTFloor = aData.kbMgrTFloor;
            this.cdTArea = aData.cdTArea;
        }
    }

    /// <summary>
    /// 店内エリア情報
    /// </summary>
    public class TAREA
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        public string cdTFloor { get; set; }

        /// <summary>
        /// エリア名称
        /// </summary>
        public string cdTArea { get; set; }

        /// <summary>
        /// エリア名称区分
        /// </summary>
        public string kbTArea { get; set; }

        /// <summary>
        /// パラメータ設定
        /// </summary>
        /// <param name="setNo"></param>
        /// <param name="cdTFloor"></param>
        public TAREA(TAREA_DTO aData)
        {
            this.cdTFloor = aData.cdTFloor;
            this.cdTArea = aData.cdTArea;
            this.kbTArea = aData.kbTArea;
        }
    }


    /// <summary>
    /// スタッフ社員情報
    /// </summary>
    /// <remarks>
    /// JavaScript側のオブジェクトにそのまま変換するために
    /// プロパティの先頭文字を小文字にしています。
    /// </remarks>
    public class STAFF
    {
        /// <summary>
        /// 社員コード
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 社員名
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 社員グループ
        /// </summary>
        public string groupId { get; set; }
        /// <summary>
        /// 区分
        /// </summary>
        public string category { get; set; }
        /// <summary>
        /// 行動名称
        /// </summary>
        public string categoryName { get; set; }
        /// <summary>
        /// 背景色
        /// </summary>
        public string backGroundColor { get; set; }
        /// <summary>
        /// 詳細
        /// </summary>
        public string detail { get; set; }
        /// <summary>
        /// 終了予定時刻
        /// </summary>
        public string end { get; set; }
    }

    /// <summary>
    /// 統合画面フロア毎のお客様モデル
    /// </summary>
    public class PartialFloorList
    {
        /// <summary>
        /// フロア情報
        /// </summary>
        public List<PartialFloor> tFloor { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PartialFloorList()
        {
            tFloor = new List<PartialFloor>();
        }
    }

    /// <summary>
    /// 統合画面フロア毎のお客様モデル
    /// </summary>
    public class PartialFloor
    {
        /// <summary>
        /// フロアコード
        /// </summary>
        public string cdTFloor { get; set; }

        /// <summary>
        /// お客様情報(データobject)
        /// </summary>
        public List<SC9L30337Model> chip { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public PartialFloor()
        {
            chip = new List<SC9L30337Model>();
        }
    }

    /// <summary>
    /// お客様移動モデル
    /// </summary>
    public class SC9L30332MoveVisitor
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public string rttid { get; set; }

        /// <summary>
        /// チップ番号
        /// </summary>
        public string chipNo { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        public string chipType { get; set; }

        /// <summary>
        /// 移動前フロアコード
        /// </summary>
        public string orgTFloor { get; set; }

        /// <summary>
        /// 移動前フロア区分
        /// </summary>
        public string orgTFloorKb { get; set; }

        /// <summary>
        /// 移動前エリアコード
        /// </summary>
        public string orgTArea { get; set; }

        /// <summary>
        /// 移動前エリア区分
        /// </summary>
        public string orgTAreaKb { get; set; }

        /// <summary>
        /// 移動後フロアコード
        /// </summary>
        public string dstTFloor { get; set; }

        /// <summary>
        /// 移動後フロア区分
        /// </summary>
        public string dstTFloorKb { get; set; }

        /// <summary>
        /// 移動後エリアコード
        /// </summary>
        public string dstTArea { get; set; }

        /// <summary>
        /// 移動後エリア区分
        /// </summary>
        public string dstTAreaKb { get; set; }

        /// <summary>
        /// 外出フラグ
        /// </summary>
        public string flgGaisyutu { get; set; }

        /// <summary>
        /// 戻り日時
        /// </summary>
        public string dtOutTime { get; set; }

        /// <summary>
        /// 戻り時間
        /// </summary>
        public string tmOutTime { get; set; }

    }

    /// <summary>
    /// 来店者チップの最終移動情報取得
    /// </summary>
    public class SC9L30332LastMove
    {
        /// <summary>
        /// フロア区分
        /// </summary>
        public string KbTfloor { get; set; }

        /// <summary>
        /// フロアコード
        /// </summary>
        public string CdTfloor { get; set; }

        /// <summary>
        /// 店内エリアコード
        /// </summary>
        public string CdTarea { get; set; }

        /// <summary>
        /// テーブルNO
        /// </summary>
        public string CdTableNo { get; set; }

        /// <summary>
        /// 最終座席情報の有無
        /// </summary>
        public Boolean IsMoveInfo { get; set; }
    }
}
