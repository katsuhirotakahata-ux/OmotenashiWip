using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L3Biz.Service.Views;

namespace Lexus.Omotenashi.L3Biz.Models.SC9L30303
{
    /// <summary>
    /// お客様詳細画面モデル
    /// </summary>
    public class SC9L30303Model
    {
        /// <summary>
        /// お客様情報
        /// </summary>
        public CustomerInfo Customer { get; set; }

        /// <summary>
        /// エリア情報
        /// </summary>
        public AreaData[] Area { get; set; }

        /// <summary>
        /// 来店者情報
        /// </summary>
        public VisitorData[] Visitor { get; set; }

        /// <summary>
        /// 作業状況
        /// </summary>
        public WorkStatusInfo WorkStatus { get; set; }

        /// <summary>
        /// ToDo
        /// </summary>
        public ToDoData[] ToDo { get; set; }

        /// <summary>
        /// 飲み物データ
        /// </summary>
        public TeicyaData[] Teicya { get; set; }

    }

    /// <summary>
    /// お客様情報
    /// </summary>
    public class CustomerInfo
    {
        /// <summary>
        /// お客様名(カナ)
        /// </summary>
        public string CustomerNameKana;

        /// <summary>
        /// お客様名(漢字)
        /// </summary>
        public string CustomerNameKanji;

        /// <summary>
        /// 使用者名
        /// </summary>
        public string UsedName;

        /// <summary>
        /// 顧客区分
        /// </summary>
        public string DivCustomer;

        /// <summary>
        /// VIP
        /// </summary>
        public string FlgVip;

        /// <summary>
        /// VIP詳細
        /// </summary>
        public string VIPDetail;

        /// <summary>
        /// 家族情報
        /// </summary>
        public Family[] FamilyList;

        /// <summary>
        /// 記念日
        /// </summary>
        public Memory[] MemoryList;
    }

    /// <summary>
    /// 家族情報
    /// </summary>
    public class Family
    {
        /// <summary>
        /// 氏名
        /// </summary>
        public string Name;

        /// <summary>
        /// 続柄
        /// </summary>
        public string Relation;

        /// <summary>
        /// 生年月日
        /// </summary>
        public string BirthDay;

        /// <summary>
        /// 年齢
        /// </summary>
        public string Age;

    }

    /// <summary>
    /// 記念日
    /// </summary>
    public class Memory
    {
        /// <summary>
        /// 記念日区分
        /// </summary>
        public string Name;

        /// <summary>
        /// 記念日
        /// </summary>
        public string Dt;

    }

    /// <summary>
    /// エリアデータ
    /// </summary>
    public class AreaData
    {
        /// <summary>
        /// エリア
        /// </summary>
        public string CdArea;

        /// <summary>
        /// エリア名
        /// </summary>
        public string AreaName;

        /// <summary>
        /// テーブル番号
        /// </summary>
        public int[] tableNo;
    }

    /// <summary>
    /// 来店者データ
    /// </summary>
    public class VisitorData
    {
        /// <summary>
        /// 来店者番号
        /// </summary>
        public int NuSeq;

        /// <summary>
        /// 来店者アイコン
        /// </summary>
        public string PhotoPash;

        /// <summary>
        /// お名前（カナ）
        /// </summary>
        public string NameKana;

        /// <summary>
        /// お名前（漢字）
        /// </summary>
        public string NameKanji;

        /// <summary>
        /// お客様との関係
        /// </summary>
        public string Relation;

        /// <summary>
        /// 呈茶時注意事項
        /// </summary>
        public string TeicyaNotes;

        /// <summary>
        /// お好み飲み物
        /// </summary>
        public string LikeDrink;

        /// <summary>
        /// 前回呈茶
        /// </summary>
        public string BeforeDrink;

        /// <summary>
        /// 汎用メモ
        /// </summary>
        public string Memo;

    }

    /// <summary>
    /// 作業状況情報
    /// </summary>
    public class WorkStatusInfo
    {
        /// <summary>
        /// 目的
        /// </summary>
        public string Mokuteki;

        /// <summary>
        /// ご用命
        /// </summary>
        public string Order;

        /// <summary>
        /// 車名
        /// </summary>
        public string VehicleName;

        /// <summary>
        /// 登録No.
        /// </summary>
        public string RegistNo;

        /// <summary>
        /// 車両位置
        /// </summary>
        public string VehiclePosi;

        /// <summary>
        /// 車両ステータス
        /// </summary>
        public string VehicleStatus;

        /// <summary>
        /// 担当SC
        /// </summary>
        public string ResSC;

        /// <summary>
        /// 応対SC
        /// </summary>
        public string AnsSC;
    }

    /// <summary>
    /// ToDoデータ
    /// </summary>
    public class ToDoData
    {
        /// <summary>
        /// ToDo
        /// </summary>
        public string ToDo;

        /// <summary>
        /// ToDo区分
        /// </summary>
        public int DivToDo;

        /// <summary>
        /// 予定
        /// </summary>
        public string Plan;

        /// <summary>
        /// 実績
        /// </summary>
        public string Actiual;
    }

    /// <summary>
    /// 飲み物データ
    /// </summary>
    public class TeicyaData
    {
        /// <summary>
        /// ドリンクID
        /// </summary>
        public string IdDrink;

        /// <summary>
        /// ドリンク名
        /// </summary>
        public string DrinkName;

        /// <summary>
        /// 表示区分(お好みのリスト対象にも表示するか)
        /// </summary>
        public string DispLike;

    }
}
