using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Diagnostics;
using System.Globalization;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1Biz.Service.Interface;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L1Biz.Service
{
    /// <summary>
    /// SC9L10108 来店グラフ画面のサービスクラス
    /// </summary>
    public class SC9L10108Service : BaseService<L1ServiceContext, L1DbAccessContext>, ISC9L10108Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L10108Service(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 定数

        /// <summary>
        /// ダブルクォート
        /// </summary>
        public static readonly string CsvDoubleQuote = "\"";

        /// <summary>
        /// ダブルクォート(出力用)
        /// </summary>
        public static readonly string CsvDoubleQuoteDisp = "\"\"";

        /// <summary>
        /// ご用命・メモ・留意事項選択
        /// </summary>
        public static readonly string SelectedMark = "○";

        /// <summary>
        /// 最終行番号
        /// </summary>
        public static readonly string LastRowIndex = "XX";

        /// <summary>
        /// 新中区分:2 U-Car
        /// </summary>
        public static readonly string KbSincyuUCar = "2";

        /// <summary>
        /// CPO
        /// </summary>
        public static readonly string Cpo = "CPO";

        /// <summary>
        /// 非CPO
        /// </summary>
        public static readonly string NonCpo = "非CPO";

        /// <summary>
        /// CPO区分フラグON
        /// </summary>
        public static readonly string KbCpoFlgOn = "1";

        /// <summary>
        /// カンマの変換値
        /// </summary>
        public static readonly string CommaReplace = "&#44;";

        /// <summary>
        /// 来店実績CSVヘッダー
        /// </summary>
        public static readonly string[] ActualCsvHeaderColumns
            = new string[] { "連番", "来店時間", "退店時間", "名義人", "名義人カナ姓名", "使用者", "使用者カナ姓名",
                "来店者数", "新車来店組数", "新規来店組数", "再来店組数", "車種", "陸支", "車種", "業態", "No",
                "購入店鋪", "担当スタッフ店鋪", "移管元販売店コード", "移管先販売店コード", "移管先店鋪コード",
                "新中区分", "CPO区分", "来店目的", "担当ＳＣ", "担当ＴＳ", "ご用命マスタ", "フリーメモ",
                "メモマスタ", "フリーメモ", "留意事項マスタ", "フリーメモ", "呈茶(時間)", "特記事項",
                "代車", "代車陸支", "代車車種", "代車業態", "代車No", "陸支コード", "お客様コード", 
                "来店日", "予約ID", "誕生日", "重要メモ", "受付ステータス", "車種区分", "初度登録日", "お出迎え応答日時",
                "お出迎えスタッフコード", "お出迎えスタッフ名称", "作業終了年月日", "作業終了時間", "前回来店日時",
                "外出戻り日時", "未来来店予定日", "未来来店予定時間", "未来来店予定目的", "性別", "LTCフラグ", "車両識別区分"};

        /// <summary>
        /// 呈茶実績フォーマット(SQL取得時)
        /// </summary>
        public static readonly string TeicyaSqlFormat = "yyyy/MM/dd HH:mm ";

        #endregion

        #region 公開関数

        /// <summary>
        /// 表示対象時間を取得
        /// </summary>
        /// <returns></returns>
        /// <param name="model">モデル</param>
        public void SetTmDisplayData(SC9L10108Model model)
        {
            model.TmDisplay = new List<string>();

            var now = DateTime.Now;
            DateTime stDt = new DateTime(now.Year, now.Month, now.Day, model.TmDisplayStartTime, 0, 0);
            DateTime edDt = new DateTime(now.Year, now.Month, now.Day, model.TmDisplayEndTime, 0, 0);

            while (stDt <= edDt)
            {
                model.TmDisplay.Add(stDt.ToString("HH:mm"));
                stDt = stDt.AddMinutes(model.TmDisplayIntervalTime);
            }
        }

        /// <summary>
        /// グラフのラベル情報を設定
        /// </summary>
        /// <returns></returns>
        /// <param name="model">モデル</param>
        public void SetGraphLabelData(SC9L10108Model model)
        {
            model.GraphData.Labels = new List<string>();

            var now = DateTime.Now;
            DateTime stDt = new DateTime(now.Year, now.Month, now.Day, model.GraphData.GraphStartTime, 0, 0);
            DateTime edDt = new DateTime(now.Year, now.Month, now.Day, model.GraphData.GraphEndTime, 0, 0);

            model.GraphData.Labels.Add("時間外");

            while (stDt <= edDt)
            {
                model.GraphData.Labels.Add(stDt.ToString("%H:mm"));
                stDt = stDt.AddMinutes(model.GraphData.GraphIntervalTime);
            }

            model.GraphData.Labels.Add("時間外");
        }

        /// <summary>
        /// グラフ用来店予定情報を取得
        /// </summary>
        /// <param name="model">モデル</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="stDate">取得対象開始日時</param>
        /// <param name="edDate">取得対象終了日時</param>
        public void GetPlanDataForGraph(SC9L10108Model model, string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));

            // 来店予約データを取得
            DataTable dt = this.DbContext.SC9L10108Repository.GetPlanDataForGraph(cdKaisya, cdTenpo, stDate, edDate);

            var andonDataList = new List<SC9L10108AndonDataPln>();
            CommonUtil.SetDTOListValueFromDataTable(andonDataList, dt);

            var andonData = new SC9L10108AndonData();
            var graphData = new SC9L10108GraphData();

            // データ設定
            SetGraphAndAndonData(andonDataList, model, andonData, graphData);

            model.AndonData.Plan = andonData;
            model.GraphData.Plan = graphData;

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
        }

        /// <summary>
        /// グラフ用来店実績情報を取得
        /// </summary>
        /// <param name="model">モデル</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="stDate">取得対象開始日時</param>
        /// <param name="edDate">取得対象終了日時</param>
        public void GetActualDataForGraph(SC9L10108Model model, string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));

            // 来店実績データを取得
            DataTable dt = this.DbContext.SC9L10108Repository.GetActualDataForGraph(cdKaisya, cdTenpo, stDate, edDate);
            var andonDataList = new List<SC9L10108AndonDataAct>();
            CommonUtil.SetDTOListValueFromDataTable(andonDataList, dt);

            var andonData = new SC9L10108AndonData();
            var graphData = new SC9L10108GraphData();

            // データ設定
            SetGraphAndAndonData(andonDataList, model, andonData, graphData);

            model.AndonData.Actual = andonData;
            model.GraphData.Actual = graphData;

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
        }


        /// <summary>
        /// 来店予定CSVデータを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="stDate">取得対象開始日時</param>
        /// <param name="edDate">取得対象終了日時</param>
        /// <returns>来店予定CSVデータ（文字列）</returns>
        public string GetPlanCsvData(string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate)
        {
            return this.ServiceContext.SC9L10101Service.GetCsv(cdKaisya, cdTenpo,
                stDate.ToString("yyyy/MM/dd"), edDate.ToString("yyyy/MM/dd"),
                "1", string.Empty, string.Empty);
        }

        /// <summary>
        /// 来店実績CSVデータを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="stDate">取得対象開始日付</param>
        /// <param name="edDate">取得対象終了日付</param>
        /// <returns>来店実績CSVデータ（文字列）</returns>
        public string GetActualCsvData(string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate)
        {
            // L0ServiceContext
            L0ServiceContext l0Context = new L0ServiceContext("SC9L10108", this.ServiceContext);

            // CSVデータ
            var actualCsvData = this.DbContext.SC9L10108Repository.GetActualCsvData(cdKaisya, cdTenpo, stDate, edDate);

            var csvDataList = new List<SC9L10108CsvDataAct>();
            CommonUtil.SetDTOListValueFromDataTable(csvDataList, actualCsvData);

            // SMBの単位を取得
            string smbUnit = this.DbContext.SC9L10108Repository.GetSmbUnit(cdKaisya, cdTenpo);
            bool isTsView = false;
            if ("1".Equals(smbUnit))
            {
                // エンジニア単位の場合、担当ＴＳを表示
                isTsView = true;
            }

            // ヘッダー情報
            // ご用命
            var goyomeiList = l0Context.GoyomeiService.GetMasterList(cdKaisya, cdTenpo);
            // メモ
            var memoList = l0Context.TransferOfService.GetMasterList(cdKaisya, cdTenpo);
            // 留意事項
            var ryuiList = l0Context.CautionService.GetMasterList(cdKaisya, cdTenpo);
            // 特記事項
            var tokkiList = this.DbContext.SC9L10108Repository.GetTokkiJikoNameList(cdKaisya, cdTenpo);

            // ヘッダー作成
            StringBuilder csv = new StringBuilder();

            foreach (string column in ActualCsvHeaderColumns)
            {
                string val = column;
                if ("ご用命マスタ".Equals(column))
                {
                    foreach (var dto in goyomeiList)
                    {
                        SetCsvColumn(csv, dto.MjValue);
                    }
                }
                else if ("メモマスタ".Equals(column))
                {
                    foreach (var dto in memoList)
                    {
                        SetCsvColumn(csv, dto.MjValue);
                    }
                }
                else if ("留意事項マスタ".Equals(column))
                {
                    foreach (var dto in ryuiList)
                    {
                        SetCsvColumn(csv, dto.MjValue);
                    }
                }
                else if ("特記事項".Equals(column))
                {
                    foreach (string tokki in tokkiList)
                    {
                        SetCsvColumn(csv, tokki);
                    }
                }
                else if ("担当ＴＳ".Equals(column))
                {
                    if (isTsView)
                    {
                        SetCsvColumn(csv, val);
                    }
                }
                else
                {
                    SetCsvColumn(csv, val);
                }
            }

            SetCsvLine(csv);

            // 連番
            int index = 0;
            // 合計来店者数
            int sumCntCstmr = 0;
            // 合計新車来店組数（目的に商談を含んだ来店数）
            int sumCntNegotiation = 0;
            // 合計新規来店組数（今月初めて目的に商談を含んだ来店数）
            int sumCntFirstNegotiation = 0;
            // 再来店組数
            int sumCntRestore = 0;

            foreach (var dto in csvDataList)
            {

                // 連番
                SetCsvColumn(csv, ++index);
                // 来店時間
                SetCsvColumn(csv, dto.DtKenti.ToString("HH:mm"));
                // 退店時間
                if (dto.DtTaiten.HasValue)
                {
                    SetCsvColumn(csv, dto.DtTaiten.Value.ToString("HH:mm"));
                }
                else
                {
                    SetCsvColumn(csv, string.Empty);
                }
                // 名義人
                SetCsvColumn(csv, dto.KjOkyakum);
                // 名義人カナ姓名
                SetCsvColumn(csv, dto.KnMeigi);
                // 使用者
                SetCsvColumn(csv, dto.KjSiyom);
                // 使用者カナ姓名
                SetCsvColumn(csv, dto.KnSiyo);
                // 来店者数
                SetCsvColumn(csv, dto.CntCstmr);
                sumCntCstmr += dto.CntCstmr;
                // 新車来店組数（目的に商談を含んだ来店数）
                if (dto.CntNegotiation > 0)
                {
                    SetCsvColumn(csv, dto.CntNegotiation);
                    sumCntNegotiation += dto.CntNegotiation;
                }
                else
                {
                    SetCsvColumn(csv, string.Empty);
                }
                // 新規来店組数（今月初めて目的に商談を含んだ来店数）
                if (dto.CntFirstNegotiation > 0 && dto.CntNegotiation > 0)
                {
                    // 今回の来店が商談を含む場合のみ出力
                    SetCsvColumn(csv, dto.CntFirstNegotiation);
                    sumCntFirstNegotiation += dto.CntFirstNegotiation;
                }
                else
                {
                    SetCsvColumn(csv, string.Empty);
                }
                // 再来店組数
                int cntRestore = dto.CntNegotiation - dto.CntFirstNegotiation;
                if (cntRestore > 0)
                {
                    SetCsvColumn(csv, cntRestore);
                    sumCntRestore += cntRestore;
                }
                else
                {
                    SetCsvColumn(csv, string.Empty);
                }
                // 車種
                SetCsvColumn(csv, dto.MjSyasyu);
                // 陸支
                SetCsvColumn(csv, dto.KjRikusim);
                // 車種
                SetCsvColumn(csv, dto.KbNosyasyu);
                // 業態
                SetCsvColumn(csv, ConvertHankakuKana(dto.CdNogyotai));
                // NO
                SetCsvColumn(csv, dto.NoNoseiri);
                // 購入店鋪
                SetCsvColumn(csv, dto.MjKonyutenpo);
                // 担当スタッフ店鋪
                SetCsvColumn(csv, dto.KjTentanms);
                // 移管元販売店コード
                SetCsvColumn(csv, dto.CdIkanmhan);
                // 移管先販売店コード
                SetCsvColumn(csv, dto.CdIkanshan);
                // 移管先店鋪コード
                SetCsvColumn(csv, dto.CdIkansten);
                // 新中区分
                SetCsvColumn(csv, dto.KbSincyu);
                // CPO区分
                if (KbSincyuUCar.Equals(dto.KbSincyu))
                {
                    // 新中区分が 2:U-Car(中古車)の場合のみ
                    if (KbCpoFlgOn.Equals(dto.KbCpo))
                    {
                        SetCsvColumn(csv, Cpo);
                    }
                    else
                    {
                        SetCsvColumn(csv, NonCpo);
                    }
                }
                else
                {
                    SetCsvColumn(csv, string.Empty);
                }
                // 来店目的
                SetCsvColumn(csv, dto.MjMokup);
                // 担当ＳＣ
                SetCsvColumn(csv, dto.KjTanscmei);
                // 担当ＴＳ
                if (isTsView)
                {
                    SetCsvColumn(csv, dto.KjMeka);
                }
                // ご用命選択
                foreach (var master in goyomeiList)
                {
                    SetCsvColumn(csv, dto.GoyomeiSelect, master.CdGoyomei);
                }
                // フリーメモ(ご用命)
                StringBuilder freeMemoGoyomei = new StringBuilder();
                string tmpStr = dto.GoyomeiFree ?? string.Empty;
                string[] freeMemoGoyomeiArray = tmpStr.Split(',');
                if (freeMemoGoyomeiArray.Length > 1) // 2行以上の場合
                {
                    // フリーメモの最後の行は改行を行わない
                    int length = freeMemoGoyomeiArray.Length;
                    for (int i = 0; i < length - 1; i++)
                    {
                        freeMemoGoyomei.AppendLine(freeMemoGoyomeiArray[i].Replace(CommaReplace, ","));
                    }
                    freeMemoGoyomei.Append(freeMemoGoyomeiArray[length - 1].Replace(CommaReplace, ","));
                }
                else
                {
                    freeMemoGoyomei.Append(freeMemoGoyomeiArray[0].Replace(CommaReplace, ","));
                }
                SetCsvColumn(csv, freeMemoGoyomei.ToString());
                // メモ選択
                foreach (var master in memoList)
                {
                    SetCsvColumn(csv, dto.MemoSelect, master.CdMousi);
                }
                // フリーメモ(メモ)
                StringBuilder freeMemoMemo = new StringBuilder();
                tmpStr = dto.MemoFree ?? string.Empty;
                string[] freeMemoMemoArray = tmpStr.Split(',');
                if (freeMemoMemoArray.Length > 1) // 2行以上の場合
                {
                    // フリーメモの最後の行は改行を行わない
                    int length = freeMemoMemoArray.Length;
                    for (int i = 0; i < length - 1; i++)
                    {
                        freeMemoMemo.AppendLine(freeMemoMemoArray[i].Replace(CommaReplace, ","));
                    }
                    freeMemoMemo.Append(freeMemoMemoArray[length - 1].Replace(CommaReplace, ","));
                }
                else
                {
                    freeMemoMemo.Append(freeMemoMemoArray[0].Replace(CommaReplace, ","));
                }
                SetCsvColumn(csv, freeMemoMemo.ToString());
                // 留意事項選択
                foreach (var master in ryuiList)
                {
                    SetCsvColumn(csv, dto.RyuiSelect, master.CdRyuui);
                }
                // フリーメモ(留意事項)
                StringBuilder freeMemoRyui = new StringBuilder();
                tmpStr = dto.RyuiFree ?? string.Empty;
                string[] freeMemoRyuiArray = tmpStr.Split(',');
                if (freeMemoRyuiArray.Length > 1) // 2行以上の場合
                {
                    // フリーメモの最後の行は改行を行わない
                    int length = freeMemoRyuiArray.Length;
                    for (int i = 0; i < length - 1; i++)
                    {
                        freeMemoRyui.AppendLine(freeMemoRyuiArray[i].Replace(CommaReplace, ","));
                    }
                    freeMemoRyui.Append(freeMemoRyuiArray[length - 1].Replace(CommaReplace, ","));
                }
                else
                {
                    freeMemoRyui.Append(freeMemoRyuiArray[0].Replace(CommaReplace, ","));
                }
                SetCsvColumn(csv, freeMemoRyui.ToString());
                // 呈茶
                StringBuilder teicya = new StringBuilder();
                tmpStr = dto.MjDrinkact ?? string.Empty;
                string[] teicyaArray = tmpStr.Split(',');
                if (teicyaArray.Length > 1) // 2行以上の場合
                {
                    // 最後の行は改行を行わない
                    int length = teicyaArray.Length;
                    for (int i = 0; i < length - 1; i++)
                    {
                        teicya.AppendLine(ConvertTeicyaStr(teicyaArray[i]));
                    }
                    teicya.Append(ConvertTeicyaStr(teicyaArray[length - 1]));
                }
                else
                {
                    teicya.Append(ConvertTeicyaStr(teicyaArray[0]));
                }
                SetCsvColumn(csv, teicya.ToString());

                // 特記事項
                if (tokkiList.Count == 1)
                {
                    // 1つのみ設定
                    SetCsvColumn(csv, dto.KjKyayobi1);
                }
                else if (tokkiList.Count == 2)
                {
                    // 2つとも設定
                    SetCsvColumn(csv, dto.KjKyayobi1);
                    SetCsvColumn(csv, dto.KjKyayobi2);
                }
                // 代車
                SetCsvColumn(csv, dto.MjDaisyame);
                // 代車陸支
                SetCsvColumn(csv, dto.KjDrikusim);
                // 代車車種
                SetCsvColumn(csv, dto.KbDnosyasyu);
                // 代車業態
                SetCsvColumn(csv, ConvertHankakuKana(dto.CdDnogyotaid));
                // 代車No
                SetCsvColumn(csv, dto.NoDnoseiri);
                // 陸支コード
                SetCsvColumn(csv, dto.CdNorikusi);
                // お客様コード 
                SetCsvColumn(csv, dto.CdDcstmr);
                // 来店日
                SetCsvColumn(csv, dto.DtKenti.ToString("yyyy/MM/dd"));
                // 予約ID
                SetCsvColumn(csv, dto.CdYoyaku);
                // 誕生日
                SetCsvColumn(csv, dto.DdSeinen);
                // 重要メモ
                SetCsvColumn(csv, dto.MjZyuyomem);
                // 受付ステータス
                var cdUkestMap = new Dictionary<string, string>
                {
                    { "30", "受付完了" },
                    { "60", "退店" },
                };

                if (cdUkestMap.TryGetValue(dto.CdUkest, out var cdUkest))
                {
                    SetCsvColumn(csv, cdUkest);
                }

                // 車種区分
                var kbSyasyuMap = new Dictionary<string, string>
                {
                    { "1", "自家用" },
                    { "2", "事業用" },
                };

                
                if (!string.IsNullOrEmpty(dto.KbSyasyu) && kbSyasyuMap.TryGetValue(dto.KbSyasyu, out var kbSyasyu))
                {
                    SetCsvColumn(csv, kbSyasyu);
                }
                else
                {
                    SetCsvColumn(csv, string.Empty);
                }

                // 初度登録日
                SetCsvColumn(csv, dto.DtShodo.ToString("yyyy/MM/dd"));
                // お出迎え応答日時
                SetCsvColumn(csv, dto.DtWel.ToString("yyyy/MM/dd HH:mm"));
                // お出迎えスタッフコード
                SetCsvColumn(csv, dto.CdWelst);
                // お出迎えスタッフ名称
                SetCsvColumn(csv, dto.MjWelst);
                // 作業終了年月日
                SetCsvColumn(csv, dto.DdSgyoed);
                // 作業終了時間
                SetCsvColumn(csv, dto.TmSgyoed);
                // 前回来店日時
                SetCsvColumn(csv, dto.DtZraiten.ToString("yyyy/MM/dd HH:mm"));
                // 外出戻り日時
                SetCsvColumn(csv, dto.DtGmodori.ToString("yyyy/MM/dd HH:mm"));
                // 未来来店予定日
                SetCsvColumn(csv, dto.DdMiraiyotei);
                // 未来来店予定時間
                SetCsvColumn(csv, dto.TmMiraiyotei);
                // 未来来店予定目的
                SetCsvColumn(csv, dto.MjMiraiyotei);
                // 性別
                var kbSexMap = new Dictionary<string, string>
                {
                    { "1", "男" },
                    { "2", "女" },
                    { "3", "その他法人" },
                    { "9", "未設定" },
                };

                if (!string.IsNullOrEmpty(dto.KbSex) && kbSexMap.TryGetValue(dto.KbSex, out var kbSex))
                {
                    SetCsvColumn(csv, kbSex);
                }
                else
                {
                    SetCsvColumn(csv, string.Empty);
                }
                // LTCフラグ
                SetCsvColumn(csv, dto.KbLtc);
                // 車両識別区分
                var kbSyryskbtMap = new Dictionary<string, string>
                {
                    { "1", "試乗車" },
                    { "2", "社用車" },
                    { "3", "サービス代車" },
                    { "4", "TMC所有車" },
                    { "5", "他社試験研究車" },
                    { "6", "他社移管車" },
                    { "7", "その他" },
                };

                if (!string.IsNullOrEmpty(dto.KbSyryskbt) && kbSyryskbtMap.TryGetValue(dto.KbSyryskbt, out var KbSyryskbt))
                {
                    SetCsvColumn(csv, KbSyryskbt);
                }
                else
                {
                    SetCsvColumn(csv, string.Empty);
                }

                SetCsvLine(csv);
            }

            // 最終行付与
            AddLastRowActualCsv(csv, sumCntCstmr, sumCntNegotiation, sumCntFirstNegotiation, sumCntRestore, goyomeiList.Count, memoList.Count, ryuiList.Count, tokkiList.Count, isTsView);

            return csv.ToString();
        }

        /// <summary>
        /// CSV出力ログを作成する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbBunrui">分類</param>
        /// <param name="ddSyuturyokuSt">出力期間開始</param>
        /// <param name="ddSyuturyokuEd">出力期間終了</param>
        public void CreatCsvOutputLog(string cdKaisya, string cdTenpo, string kbBunrui, string ddSyuturyokuSt, string ddSyuturyokuEd)
        {
            this.DbContext.SC9L10108Repository.CreatCsvOutputLog(cdKaisya, cdTenpo, kbBunrui, ddSyuturyokuSt, ddSyuturyokuEd);
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// グラフ及びアンドン情報を設定します。
        /// </summary>
        /// <typeparam name="T">SC9L10108AndonDataBase</typeparam>
        /// <param name="list">データリスト</param>
        /// <param name="model">モデル</param>
        private void SetGraphAndAndonData<T>(List<T> list, SC9L10108Model model,
            SC9L10108AndonData andonData, SC9L10108GraphData graphData) where T : SC9L10108AndonDataBase
        {
            // グラフ用最少時間、最大時間
            int minTime = model.GraphData.GraphStartTime * (60 / model.GraphData.GraphIntervalTime);
            int maxTime = model.GraphData.GraphEndTime * (60 / model.GraphData.GraphIntervalTime);

            // 時間分各グラフ用リストを初期化
            for (int i = minTime; i <= maxTime + 2; i++)
            {
                graphData.CarWash.Add(0);
                graphData.Service.Add(0);
                graphData.Opportunity.Add(0);
                graphData.Other.Add(0);
            }

            foreach (var item in list)
            {
                // アンドン情報生成
                andonData.CarWashCount = andonData.CarWashCount + item.NoCntCw;
                andonData.ServiceCount = andonData.ServiceCount + item.NoCntSvc;
                andonData.OpportunityCount = andonData.OpportunityCount + item.NoCntNew;
                andonData.OtherCount = andonData.OtherCount + item.NoCntOth;

                // グラフデータ生成
                string tagetTime = item.GetTargetTime();

                int time = 0;
                int tm;
                if (int.TryParse(tagetTime, out tm))
                {
                    time = (tm / 100) * (60 / model.GraphData.GraphIntervalTime) + (tm % 100) / model.GraphData.GraphIntervalTime;
                }

                int index = time - minTime;

                if (index < 0)
                {
                    index = 0;
                }
                else if (index >= (maxTime - minTime) + 2)
                {
                    // 前後に対象外の要素があるため2加算
                    index = (maxTime - minTime) + 2;
                }
                else
                {
                    // 先頭に対象外の要素があるため1加算
                    index++;
                }

                graphData.CarWash[index] = graphData.CarWash[index] + item.NoCntCw;
                graphData.Service[index] = graphData.Service[index] + item.NoCntSvc;
                graphData.Opportunity[index] = graphData.Opportunity[index] + item.NoCntNew;
                graphData.Other[index] = graphData.Other[index] + item.NoCntOth;
            }

            // 来店数
            andonData.VisitCount = andonData.CarWashCount + andonData.ServiceCount + andonData.OpportunityCount + andonData.OtherCount;
        }

        /// <summary>
        /// CSV形式の単体項目の設定を行う
        /// </summary>
        /// <param name="val">値</param>
        /// <returns>ダブルクォートで挟まれた値</returns>
        private string SetCsvColumn(string val)
        {
            StringBuilder sb = new StringBuilder();
            return sb.Append(CsvDoubleQuote).Append(ConvertDispValue(val)).Append(CsvDoubleQuote).Append(",").ToString();
        }

        /// <summary>
        /// CSV形式の単体項目の設定を行う
        /// </summary>
        /// <param name="sb">値を付与するStringBuilder</param>
        /// <param name="val">値</param>
        private void SetCsvColumn(StringBuilder sb, string val)
        {
            sb.Append(SetCsvColumn(val));
        }

        /// <summary>
        /// CSV形式の単体項目の設定を行う
        /// </summary>
        /// <param name="sb">値を付与するStringBuilder</param>
        /// <param name="val">値</param>
        private void SetCsvColumn(StringBuilder sb, int val)
        {
            sb.Append(SetCsvColumn(val.ToString()));
        }

        /// <summary>
        /// CSV形式の単体項目の設定を行う
        /// ご用命・メモ・留意事項のマスタ選択用
        /// </summary>
        /// <param name="sb">値を付与するStringBuilder</param>
        /// <param name="selectVal">選択されたコードのカンマ区切り文字列</param>
        /// <param name="targetCd">対象となるコード</param>
        private void SetCsvColumn(StringBuilder sb, string selectVal, string targetCd)
        {
            if (!string.IsNullOrEmpty(selectVal) && selectVal.Contains("," + targetCd.Trim() + ","))
            {
                SetCsvColumn(sb, SelectedMark);
            }
            else
            {
                SetCsvColumn(sb, string.Empty);
            }
        }

        /// <summary>
        /// 行末改行処理（終端のカンマを削ったうえで、改行処理を行う）
        /// </summary>
        /// <param name="val">値</param>
        /// <returns>ダブルクォートで挟まれた値</returns>
        private void SetCsvLine(StringBuilder sb)
        {
            sb.Remove(sb.Length - 1, 1).AppendLine();
        }

        /// <summary>
        /// 値をCSVに出力する値に変換する
        /// </summary>
        /// <param name="val">変換される値</param>
        /// <returns>CSVに出力する値</returns>
        private string ConvertDispValue(string val)
        {
            if (string.IsNullOrEmpty(val))
            {
                return string.Empty;
            }

            return val.Replace(CsvDoubleQuote, CsvDoubleQuoteDisp);
        }

        /// <summary>
        /// 来店実績CSVの最終行を追加する
        /// </summary>
        /// <param name="csv">StringBuilder</param>
        /// <param name="sumCntCstmr">合計来店者数</param>
        /// <param name="sumCntNegotiation">合計新車来店組数</param>
        /// <param name="sumCntFirstNegotiation">合計新規来店組数</param>
        /// <param name="sumCntRestore">合計再来店組数</param>
        /// <param name="cntGoyomei">ご用命マスタの件数</param>
        /// <param name="cntMemo">メモ（申し送り）マスタの件数</param>
        /// <param name="cntRyui">留意事項マスタの件数</param>
        /// <param name="cntTokki">特記事項の件数</param>
        /// <param name="isTsView">担当TS表示フラグ</param>
        private void AddLastRowActualCsv(StringBuilder csv, int sumCntCstmr, int sumCntNegotiation, int sumCntFirstNegotiation, int sumCntRestore,
            int cntGoyomei, int cntMemo, int cntRyui, int cntTokki, bool isTsView)
        {
            foreach (string column in ActualCsvHeaderColumns)
            {
                if ("連番".Equals(column))
                {
                    SetCsvColumn(csv, LastRowIndex);
                }
                else if ("来店者数".Equals(column))
                {
                    SetCsvColumn(csv, sumCntCstmr);
                }
                else if ("新車来店組数".Equals(column))
                {
                    SetCsvColumn(csv, sumCntNegotiation);
                }
                else if ("新規来店組数".Equals(column))
                {
                    SetCsvColumn(csv, sumCntFirstNegotiation);
                }
                else if ("再来店組数".Equals(column))
                {
                    SetCsvColumn(csv, sumCntRestore);
                }
                else if ("ご用命マスタ".Equals(column))
                {
                    for (int i = 0; i < cntGoyomei; i++)
                    {
                        SetCsvColumn(csv, string.Empty);
                    }
                }
                else if ("メモマスタ".Equals(column))
                {
                    for (int i = 0; i < cntMemo; i++)
                    {
                        SetCsvColumn(csv, string.Empty);
                    }
                }
                else if ("留意事項マスタ".Equals(column))
                {
                    for (int i = 0; i < cntRyui; i++)
                    {
                        SetCsvColumn(csv, string.Empty);
                    }
                }
                else if ("特記事項".Equals(column))
                {
                    for (int i = 0; i < cntTokki; i++)
                    {
                        SetCsvColumn(csv, string.Empty);
                    }
                }
                else if ("担当ＴＳ".Equals(column))
                {
                    if (isTsView)
                    {
                        SetCsvColumn(csv, string.Empty);
                    }
                }
                else
                {
                    SetCsvColumn(csv, string.Empty);
                }
            }

            // 行末処理
            SetCsvLine(csv);
        }

        /// <summary>
        /// 文字列を半角カナに変換する
        /// </summary>
        /// <param name="val">値</param>
        /// <returns>半角カナに変換された値</returns>
        private string ConvertHankakuKana(string val)
        {
            return Microsoft.VisualBasic.Strings.StrConv(val != null ? val.Trim() : string.Empty,
                    Microsoft.VisualBasic.VbStrConv.Katakana |
                    Microsoft.VisualBasic.VbStrConv.Narrow,
                    0x411);
        }

        /// <summary>
        /// 取得した呈茶実績の個々の項目をCSV出力用に変換する
        /// </summary>
        /// <param name="val">値</param>
        /// <returns>変換した値</returns>
        private string ConvertTeicyaStr(string val)
        {
            if (string.IsNullOrWhiteSpace(val) || val.Length < TeicyaSqlFormat.Length)
            {
                return string.Empty;
            }

            // 時間部分
            string timeStr = val.Substring(0, TeicyaSqlFormat.Length);
            // 茶名部分
            string tea = val.Substring(TeicyaSqlFormat.Length).Replace(CommaReplace, ",").Trim();

            // 日付部分取得
            DateTime dtTeicya;
            DateTime.TryParse(timeStr, out dtTeicya);

            StringBuilder sb = new StringBuilder();
            sb.Append(tea).Append("(").Append(dtTeicya.ToString("HH:mm")).Append(")");

            return sb.ToString();
        }

        #endregion
    }
}
