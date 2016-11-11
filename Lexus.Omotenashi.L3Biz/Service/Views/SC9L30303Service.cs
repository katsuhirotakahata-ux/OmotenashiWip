using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.IO;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Models.SC9L30303;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3DbAccess;


namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext
    {
        private ISC9L30303Service _SC9L30303 = null;

        public ISC9L30303Service SC9L30303
        {
            get { return _SC9L30303 ?? (_SC9L30303 = new SC9L30303Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// お客様詳細画面のサービス
    /// </summary>
    public class SC9L30303Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30303Service
    {

        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L30303";
        #endregion

        #region 変数
        /// <summary>
        /// 呈茶ドリンクリスト対象
        /// </summary>
        public static class TEICYA
        {
            /// <summary>
            /// 対象外
            /// </summary>
            public const string OFF = "0";
            /// <summary>
            /// 対象
            /// </summary>
            public const string ON = "1";
        }

        /// <summary>
        /// 呈茶ドリンクリスト対象
        /// </summary>
        public enum KB_TODO :int
        {
            None,        /* 非表示 */
            Actual,      /* 実績表示 */
            Input        /* 入力 */
        }

        #endregion

        #region コンストラクタ/初期設定
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public SC9L30303Service(L3ServiceContext serviceContext) : base(serviceContext)
        {
        }
        #endregion

        #region 共通処理

        /// <summary>
        /// お客様詳細画面のデータ全て取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public SC9L30303Model GetDispDataInfo(CommonKey ck, int rttId) 
        {
            return get();
        }

        /// <summary>
        /// お客様情報表示エリア取得
        /// </summary>
        /// <param name="rttId"></param>
        public CustomerInfo GetCustomerInfo(CommonKey ck, int rttId)
        {
            return null;
        }

        /// <summary>
        /// 所在地リスト取得
        /// </summary>
        /// <param name="rttId"></param>
        public AreaData[] GetAreaTableInfo(CommonKey ck)
        {
            return null;
        }

        /// <summary>
        /// 来店者リスト情報取得
        /// </summary>
        /// <param name="rttId"></param>
        public VisitorData[] GetVisitorGroupInfo(CommonKey ck, int rttId) 
        {
            return null;
        }

        /// <summary>
        /// 来店者情報表示エリア取得(1人)
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="noSeq"></param>
        public VisitorData GetVisitorInfo(CommonKey ck, int rttId, int noSeq)
        {
            // ToDo
            VisitorData vi1 = new VisitorData();
            vi1.NuSeq = noSeq;
            switch (noSeq)
            {
                case 0:
                    vi1.NameKana = "トヨタ ジロウ";
                    vi1.NameKanji = "豊田次郎";
                    vi1.Relation = "本人";
                    vi1.TeicyaNotes = "絶対にお待たせしない";
                    vi1.LikeDrink = "1";
                    vi1.BeforeDrink = "10:05 アイスコーヒー";
                    vi1.Memo = "酸素バーN0.２１７\r\nお茶はぬるい渋めのお茶";
                    break;
                case 1:
                    vi1.NameKana = "トヨタ ハナコ";
                    vi1.NameKanji = "豊田花子";
                    vi1.Relation = "友人";
                    vi1.TeicyaNotes = "熱いのが苦手";
                    vi1.LikeDrink = "2";
                    vi1.BeforeDrink = "10:01 アイスコーヒー";
                    vi1.Memo = "";
                    break;
                case 2:
                    vi1.NameKana = "トヨタジロウ";
                    vi1.NameKanji = "豊田次郎";
                    vi1.Relation = "本人";
                    vi1.TeicyaNotes = "あついのがにがて";
                    vi1.LikeDrink = "2";
                    vi1.BeforeDrink = "10:02 アイスコーヒー";
                    vi1.Memo = "テストデータ3";
                    break;
                case 3:
                    vi1.NameKana = "トヨタジロウ";
                    vi1.NameKanji = "豊田次郎";
                    vi1.Relation = "本人";
                    vi1.TeicyaNotes = "あついのがにがて";
                    vi1.LikeDrink = "2";
                    vi1.BeforeDrink = "10:03 アイスコーヒー";
                    vi1.Memo = "テストデータ4";
                    break;
                case 4:
                    vi1.NameKana = "トヨタジロウ";
                    vi1.NameKanji = "豊田次郎";
                    vi1.Relation = "本人";
                    vi1.TeicyaNotes = "あついのがにがて";
                    vi1.LikeDrink = "2";
                    vi1.BeforeDrink = "10:04 アイスコーヒー";
                    vi1.Memo = "テストデータ5";
                    break;
                case 5:
                    vi1.NameKana = "トヨタジロウ";
                    vi1.NameKanji = "豊田次郎";
                    vi1.Relation = "本人";
                    vi1.TeicyaNotes = "あついのがにがて";
                    vi1.LikeDrink = "2";
                    vi1.BeforeDrink = "10:05 アイスコーヒー";
                    vi1.Memo = "テストデータ6";
                    break;
            }
            return vi1;
        }

        /// <summary>
        /// 飲み物リスト取得
        /// </summary>
        public TeicyaData[] GetTeicyaListInfo(CommonKey ck)
        {
            return null;
        }

        /// <summary>
        /// 作行状況
        /// </summary>
        /// <param name="rttId"></param>
        public WorkStatusInfo GetWorkStatusInfo(CommonKey ck, int rttId)
        {
            return null;
        }

        /// <summary>
        /// ToDo取得
        /// </summary>
        /// <param name="rttId"></param>
        public ToDoData[] GetToDoInfo(CommonKey ck, int rttId)
        {
            return null;
        }


        private SC9L30303Model get()
        {
            SC9L30303Model a = new SC9L30303Model();

            a.Customer = new CustomerInfo();
            a.Customer.CustomerNameKana = "トヨタメディアサービス（カ";
            a.Customer.CustomerNameKanji = "豊田メディアサービス㈱";
            a.Customer.DivCustomer = "新";
            a.Customer.FlgVip = "1";
            a.Customer.VIPDetail = "Y家繋がり";
            a.Customer.UsedName = "豊田　次郎";

            Family Fi1 = new Family();
            Fi1.Name = "豊田 次郎"; Fi1.Relation = "本人"; Fi1.BirthDay = "1970/10/10";
            Family Fi2 = new Family();
            Fi2.Name = "豊田 富有"; Fi2.Relation = "妻"; Fi2.BirthDay = "1972/4/5";
            Family Fi3 = new Family();
            Fi3.Name = "豊田 早秋"; Fi3.Relation = "長女"; Fi3.BirthDay = "2000/10/13";
            Family Fi4 = new Family();
            Fi4.Name = "豊田 早秋"; Fi4.Relation = "長女"; Fi4.BirthDay = "2000/10/13";
            Family Fi5 = new Family();
            Fi5.Name = "豊田 早秋"; Fi5.Relation = "長女  "; Fi5.BirthDay = "2000/10/13";
            Family Fi6 = new Family();
            Fi6.Name = "豊田 早秋"; Fi6.Relation = "長女  "; Fi6.BirthDay = "2000/10/12";
            Family Fi7 = new Family();
            Fi7.Name = "豊田 早秋"; Fi7.Relation = "長女  "; Fi7.BirthDay = "2000/10/13";
            Memory A1 = new Memory();
            A1.Name = "結婚記念日"; A1.Dt = "１１月２２日";
            Memory A2 = new Memory();
            A2.Name = "卒業式"; A2.Dt = "３月９日";
            Memory A3 = new Memory();
            A3.Name = "婚約"; A3.Dt = "１１月９日";
            Memory A4 = new Memory();
            A4.Name = "就職祝い"; A4.Dt = "３月４日";
            a.Customer.FamilyList = new Family[] { Fi1, Fi2, Fi3 };
            //Customer.FamilyList = new Family[] { Fi1, Fi2, Fi3, Fi4, Fi5, Fi6, Fi7 };
            a.Customer.MemoryList = new Memory[] { A1 };
            //Customer.MemoryList = new Memory[] { A1, A2, A3, A4 };

            // ToDo
            VisitorData vi1 = new VisitorData();
            vi1.NuSeq = 0;
            vi1.PhotoPash = "/Image/SC9L30303/man.png";
            vi1.NameKana = "トヨタジロウ";
            vi1.NameKanji = "豊田次郎";
            vi1.Relation = "本人";
            vi1.TeicyaNotes = "絶対にお待たせしない";
            vi1.LikeDrink = "1";
            vi1.BeforeDrink = "10:05 アイスコーヒー";
            vi1.Memo = "酸素バーN0.２１７<br>お茶はぬるい渋めのお茶";


            VisitorData vi2 = new VisitorData();
            vi2.NuSeq = 1;
            vi2.PhotoPash = "/Image/SC9L30303/Woman.png";
            vi2.NameKana = "トヨタ";
            vi2.NameKanji = "豊田";
            vi2.Relation = "本";
            vi2.TeicyaNotes = "がにがて";
            vi2.LikeDrink = "2";
            vi2.BeforeDrink = "10:25 アコーヒー";
            vi2.Memo = "テスト";


            VisitorData vi3 = new VisitorData();
            vi3.NuSeq = 2;
            vi3.PhotoPash = "/Image/SC9L30303/gmother.png";
            vi3.NameKana = "トヨタ";
            vi3.NameKanji = "豊田";
            vi3.Relation = "本";
            vi3.TeicyaNotes = "がにがて";
            vi3.LikeDrink = "3";
            vi3.BeforeDrink = "10:25 アコーヒー";
            vi3.Memo = "テスト";


            VisitorData vi4 = new VisitorData();
            vi4.NuSeq = 3;
            vi4.PhotoPash = "/Image/SC9L30303/children.png";
            vi4.NameKana = "トヨタ";
            vi4.NameKanji = "豊田";
            vi4.Relation = "本";
            vi4.TeicyaNotes = "がにがて";
            vi4.LikeDrink = "4";
            vi4.BeforeDrink = "10:25 アコーヒー";
            vi4.Memo = "テスト";


            //VisitorData vi5 = new VisitorData();
            //vi5.NuSeq = 4;
            //vi5.PhotoPash = "/Image/SC9L30303/VIP1.png";
            //vi5.NameKana = "トヨタ";
            //vi5.NameKanji = "豊田";
            //vi5.Relation = "本";
            //vi5.TeicyaNotes = "がにがて";
            //vi5.LikeDrink = "5";
            //vi5.BeforeDrink = "10:25 アコーヒー";
            //vi5.Memo = "テスト";


            //VisitorData vi6 = new VisitorData();
            //vi6.NuSeq = 5;
            //vi6.PhotoPash = "/Image/SC9L30303/Cake1.png";
            //vi6.NameKana = "トヨタ";
            //vi6.NameKanji = "豊田";
            //vi6.Relation = "本";
            //vi6.TeicyaNotes = "がにがて";
            //vi6.LikeDrink = "3";
            //vi6.BeforeDrink = "10:25 アコーヒー";
            //vi6.Memo = "テスト";
            a.Visitor = new VisitorData[] { vi1, vi2, vi3 };
            a.Visitor = new VisitorData[] { vi1, vi2, vi3, vi4 };
            //a.Visitor = new VisitorData[] { vi1, vi2, vi3, vi4, vi5, vi6 };

            // ToDo
            AreaData Ar1 = new AreaData();
            Ar1.CdArea = "1"; Ar1.AreaName = "１Fラウンジ"; Ar1.tableNo = new int[] { 1, 2, 3 };
            AreaData Ar2 = new AreaData();
            Ar2.CdArea = "2"; Ar2.AreaName = "２Fラウンジ"; Ar2.tableNo = new int[] { 1, 3 };
            AreaData Ar3 = new AreaData();
            Ar3.CdArea = "3"; Ar3.AreaName = "商談ブース"; Ar3.tableNo = new int[] { 2, 3 };
            AreaData Ar4 = new AreaData();
            Ar4.CdArea = "4"; Ar4.AreaName = "Ｌラウンジ"; Ar4.tableNo = new int[] { 1, 2, 3, 5 };
            AreaData Ar5 = new AreaData();
            Ar5.CdArea = "5"; Ar5.AreaName = "サービス受付"; Ar5.tableNo = new int[] { 1, 2, 3, 4 };
            a.Area = new AreaData[] { Ar1, Ar2, Ar3, Ar4, Ar5 };

            // ToDo
            TeicyaData Te1 = new TeicyaData();
            Te1.IdDrink = "1"; Te1.DrinkName = "ホットコーヒー"; Te1.DispLike = SC9L30303Service.TEICYA.ON;
            TeicyaData Te2 = new TeicyaData();
            Te2.IdDrink = "2"; Te2.DrinkName = "アイスコーヒー"; Te2.DispLike = SC9L30303Service.TEICYA.OFF;
            TeicyaData Te3 = new TeicyaData();
            Te3.IdDrink = "3"; Te3.DrinkName = "紅茶"; Te3.DispLike = SC9L30303Service.TEICYA.ON;
            TeicyaData Te4 = new TeicyaData();
            Te4.IdDrink = "4"; Te4.DrinkName = "緑茶"; Te4.DispLike = SC9L30303Service.TEICYA.OFF;
            TeicyaData Te5 = new TeicyaData();
            Te5.IdDrink = "5"; Te5.DrinkName = "コーラ"; Te5.DispLike = SC9L30303Service.TEICYA.ON;
            a.Teicya = new TeicyaData[] { Te1, Te2, Te3, Te4, Te5 };


            // ToDo
            a.WorkStatus = new WorkStatusInfo();
            a.WorkStatus.Mokuteki = "１２ヶ月点検";
            a.WorkStatus.Order = "エアチェック";
            a.WorkStatus.VehicleName = "LS(黒)";
            a.WorkStatus.RegistNo = "尾張小牧300ふ1234";
            a.WorkStatus.VehiclePosi = "洗車場";
            a.WorkStatus.VehicleStatus = "作業中";
            a.WorkStatus.ResSC = "百島";
            a.WorkStatus.AnsSC = "村上";

            // ToDo
            ToDoData td1 = new ToDoData();
            td1.ToDo = "来店（お出迎）";td1.Plan = "10:00";
            td1.DivToDo = (int)KB_TODO.Input;

            ToDoData td2 = new ToDoData();
            td2.ToDo = "受付";td2.Plan = "10:00";td2.Actiual = "9:57";
            td2.DivToDo = (int)KB_TODO.Actual;

            ToDoData td3 = new ToDoData();
            td3.ToDo = "初回呈茶";td3.Plan = "10:05";td3.Actiual = "10:05";
            td3.DivToDo = (int)KB_TODO.Actual;

            ToDoData td4 = new ToDoData();
            td4.ToDo = "GM挨拶";td4.Plan = "-";
            td4.DivToDo = (int)KB_TODO.Input;

            ToDoData td5 = new ToDoData();
            td5.ToDo = "SC挨拶";td5.Plan = "-";
            td5.DivToDo = (int)KB_TODO.Input;

            ToDoData td6 = new ToDoData();
            td6.ToDo = "プレゼント贈呈";td6.Plan = "-";
            td6.DivToDo = (int)KB_TODO.Input;

            ToDoData td7 = new ToDoData();
            td7.ToDo = "作業開始"; td7.Plan = "10:15"; td7.Actiual = "10:15";
            td7.DivToDo = (int)KB_TODO.Actual;

            ToDoData td8 = new ToDoData();
            td8.ToDo = "２回目呈茶"; 
            td8.Plan = "10:35";
            td8.DivToDo = (int)KB_TODO.None;

            ToDoData td9 = new ToDoData();
            td9.ToDo = "遅延報告";
            td9.Plan = "11:25";
            td9.DivToDo = (int)KB_TODO.Input;

            ToDoData td10 = new ToDoData();
            td10.ToDo = "作業終了";
            td10.Plan = "11:30";
            td10.DivToDo = (int)KB_TODO.None;

            ToDoData td11 = new ToDoData();
            td11.ToDo = "完了終了";
            td11.Plan = "11:30";
            td11.DivToDo = (int)KB_TODO.Input;

            ToDoData td12 = new ToDoData();
            td12.ToDo = "退店（お見送）";
            td12.Plan = "11:35";
            td12.DivToDo = (int)KB_TODO.Input;

            a.ToDo = new ToDoData[] { td1, td2, td3, td4, td5, td6, td7, td8, td9, td10, td11, td12 };

            return a;
        }

        #endregion

    }
}
