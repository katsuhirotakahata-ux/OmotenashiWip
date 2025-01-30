using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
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
using System.Configuration;
using System.Reflection;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L1Biz.Service
{
    public class SC9L10101Service : BaseService<L1ServiceContext, L1DbAccessContext>, ISC9L10101Service
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L10101Service(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        /// <summary>
        /// 未来店のステータスコード
        /// </summary>
        private const string StatusCdNotVisit = "01";

        /// <summary>
        /// 来店中のステータスコード
        /// </summary>
        private const string StatusCdVisit = "02";

        /// <summary>
        /// 退店済のステータスコード
        /// </summary>
        private const string StatusCdLeave = "03";

        /// <summary>
        /// ステータス名称
        /// </summary>
        private Dictionary<string, string> StatusName = new Dictionary<string, string>()
        {
            {StatusCdNotVisit, "来店予定"},
            {StatusCdVisit, "来店中"},
            {StatusCdLeave, "退店済"},
        };

        /// <summary>
        /// サービスの来店目的分類コード
        /// </summary>
        private const string MokutekiService = "1";

        /// <summary>
        /// 洗車の来店目的分類コード
        /// </summary>
        private const string MokutekiSensya = "2";

        /// <summary>
        /// 商談の来店目的分類コード
        /// </summary>
        private const string MokutekiSyodan = "3";

        /// <summary>
        /// その他の来店目的分類コード
        /// </summary>
        private const string MokutekiSonota = "4";

        /// <summary>
        /// 来店予定(NoShow)のブロックコード
        /// </summary>
        private const string NoShowBlockCode = "L01";

        /// <summary>
        /// 来店予定(NoShow)の設定値コード
        /// </summary>
        private const string NoShowSettingCode = "0003";

        /// <summary>
        /// 時刻の最低時間
        /// </summary>
        public static readonly string MinTime = "00:00";

        /// <summary>
        /// 時刻の最高時間
        /// </summary>
        public static readonly string MaxTime = "23:59";

        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyskuDt">予約年月日</param>
        /// <param name="displayMode">画面表示モード 2：名前車番検索の場合, 1：以外の場合</param>
        /// <param name="searchFlag">検索用のフラグ 1：名前, 2：車番</param>
        /// <param name="searchText">検索内容</param>
        /// <returns></returns>
        public SC9L10101Model GetReservationData(string kaisyaCd, string tenpoCd, string yoyskuDt, string displayMode, string searchFlag, string searchText)
        {
            var model = new SC9L10101Model();
            model.CdKaisya = kaisyaCd;
            model.CdTenpo = tenpoCd;
            model.DtYoyaku = yoyskuDt;
            string searchTextKn = string.Empty;
            if (!string.IsNullOrEmpty(searchText))
            {
                searchTextKn = Microsoft.VisualBasic.Strings.StrConv(searchText, Microsoft.VisualBasic.VbStrConv.Katakana | Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
            }
            L0ServiceContext l0Context = new L0ServiceContext(this.ProgramId);
            L0DbAccess.L0DbAccessContext l0db = new L0DbAccess.L0DbAccessContext(this.ProgramId);
            model.reservationList = this.DbContext.SC9L10101Repository.GetReservationList(kaisyaCd, tenpoCd, yoyskuDt, SC9L10101Service.MinTime, yoyskuDt, SC9L10101Service.MaxTime, displayMode, searchFlag, searchText, searchTextKn, string.Empty);


            model.statusFilter = this.DbContext.SC9L10101Repository.GetStatusFilter(kaisyaCd, tenpoCd);
            model.mokutekiFilter = this.DbContext.SC9L10101Repository.GetMokutekiFilter(kaisyaCd, tenpoCd);
            model.katudoFilter = this.DbContext.SC9L10101Repository.GetKatudoFilter(kaisyaCd, tenpoCd);

            // SCの役職コード取得
            string scCode = GetSetteingMasterValue(kaisyaCd, tenpoCd, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.ScYakusyokuCode.CdSetting, "04");
            model.tantoFilter = this.DbContext.SC9L10101Repository.GetTantoFilter(kaisyaCd, tenpoCd, scCode);
            model.serviceFilter = this.DbContext.SC9L10101Repository.GetServiceFilter(kaisyaCd, tenpoCd);
            model.KbService = this.DbContext.SC9L10101Repository.GetServiceKb(kaisyaCd, tenpoCd);
            model.DtKosin = this.DbContext.SC9L10101Repository.GetLatestUpdateDate(kaisyaCd, tenpoCd, yoyskuDt);

            L0ServiceContext l0ServiceContext = new L0ServiceContext(ProgramId);
            model.ZyuyoFlg = GetSetteingMasterValue(kaisyaCd, tenpoCd, "L00", "0050", "0");
            var noShowSetting = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd,
                                                                                tenpoCd,
                                                                                NoShowBlockCode,
                                                                                NoShowSettingCode);

            if (noShowSetting != null)
            {
                model.noShowInterval = int.Parse(noShowSetting.SettingValue);
            }
            List<string> cdCstmrList=new List<string>();
            if (model.reservationList != null && model.reservationList.Any())
            {
                cdCstmrList = model.reservationList
                                          .Where(dto => !string.IsNullOrWhiteSpace(dto.CdCstmr))
                                          .Select(dto => dto.CdCstmr)
                                          .Distinct()
                                          .ToList();
            }
            List<TVWL010TDTO> cstmrList = new List<TVWL010TDTO>();
            var cstmrDict = new Dictionary<decimal?, string>();
            var zyuyoMemoDict = new Dictionary<decimal, string>();
            if (cdCstmrList != null && cdCstmrList.Any())
            {
                cstmrList = l0db.CustomerDetails.GetLtcFlag(cdCstmrList, kaisyaCd);
                if (cstmrList != null && cstmrList.Any())
                {
                    cstmrDict = cstmrList.ToDictionary(dto => dto.CdCstmr, dto => dto.KbLtc);
                }
                if (model.ZyuyoFlg.Equals("1") && cstmrList != null && cstmrList.Any())
                {
                    List<ZyuyoMemoModel> zyuyoMemoModels = l0ServiceContext.ZyuyoMemoService.GetZyuyoMemoNew(kaisyaCd, cstmrList);
                    if (zyuyoMemoModels != null && zyuyoMemoModels.Any())
                    {
                        zyuyoMemoDict = zyuyoMemoModels.ToDictionary(zyuyoMemoModel => zyuyoMemoModel.CdCstmr, zyuyoMemoModel => zyuyoMemoModel.MjZyuyoMem);
                    }    
                }
            }
            foreach (SC9L10101DTO dto in model.reservationList)
            {
                if (!String.IsNullOrEmpty(dto.CdCstmr)&& cstmrDict!=null && cstmrDict.Count>0)
                {
                    if (cstmrDict.TryGetValue(Convert.ToDecimal(dto.CdCstmr), out var matchingKbLtc))
                    {
                        dto.KbLtc = matchingKbLtc;
                    }
                    if (model.ZyuyoFlg.Equals("1")&& zyuyoMemoDict!=null&&zyuyoMemoDict.Count > 0)
                    {
                        if (zyuyoMemoDict.TryGetValue(Convert.ToDecimal(dto.CdCstmr), out var memo))
                        {
                            dto.ZyuyoMemo = memo;
                        }
                    }
                }
                // ステータスがnullの場合、未来店のステータスコードをセットする
                if (dto.CdStatus == null)
                {
                    dto.CdStatus = StatusCdNotVisit;
                }
                // 件数作成
                if (dto.CdStatus == StatusCdNotVisit)
                {
                    string[] KbMokutekis;
                    bool MokutekiServiceCounted = false;
                    bool MokutekiSyodanCounted = false;

                    if (string.IsNullOrEmpty(dto.KbMokutekis))
                    {
                        KbMokutekis = new string[1] { dto.KbMokuteki };
                    }
                    else
                    {
                        KbMokutekis = dto.KbMokutekis.Split('/');
                    }

                    foreach (var KbMokuteki in KbMokutekis)
                    {
                        switch (KbMokuteki)
                        {
                            case MokutekiService:
                                if (!MokutekiServiceCounted)
                                {
                                    model.totalService++;
                                    model.totalReservation++;
                                    MokutekiServiceCounted = true;
                                }
                                break;

                            case MokutekiSensya:
                                model.totalSensya++;
                                model.totalReservation++;
                                break;

                            case MokutekiSyodan:
                                if (!MokutekiSyodanCounted)
                                {
                                    model.totalSyoudan++;
                                    model.totalReservation++;
                                    MokutekiSyodanCounted = true;
                                }
                                break;

                            default:
                                model.totalSonota++;
                                model.totalReservation++;
                                break;
                        }
                    }
                }

                // 担当SCまたは担当店舗を設定する処理
                dto.KjTantoOrTenpo = GetTantoOrTenpo(dto, tenpoCd);
            }
            return model;
        }

        /// <summary>
        /// グラフの時間間隔(分)
        /// </summary>
        private const int GraphInterval = 15;

        /// <summary>
        /// グラフ開始時刻のデフォルト値
        /// </summary>
        private const int GraphBeginDefault = 9;

        /// <summary>
        /// グラフ開始時刻の設定キー名
        /// </summary>
        private const string GraphGeginKey = "YoyakuGraphBegin";

        /// <summary>
        /// グラフ終了時刻のデフォルト値
        /// </summary>
        private const int GraphEndDefault = 20;

        /// <summary>
        /// グラフ終了時刻の設定キー名
        /// </summary>
        private const string GraphEndKey = "YoyakuGraphEnd";

        /// <summary>
        /// グラフ用データを取得します。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="yoyskuDt"></param>
        /// <returns></returns>
        public GraphModel GetGraphData(string kaisyaCd, string tenpoCd, string yoyskuDt)
        {
            // 開始・終了時刻を設定
            int beginTime;
            if (!int.TryParse(ConfigurationManager.AppSettings[GraphGeginKey], out beginTime))
            {
                beginTime = GraphBeginDefault;
            }
            int endTime;
            if (!int.TryParse(ConfigurationManager.AppSettings[GraphEndKey], out endTime))
            {
                endTime = GraphEndDefault;
            }
            int minTime = beginTime * (60 / GraphInterval);
            int maxTime = endTime * (60 / GraphInterval);

            // 時間帯別の件数保持用
            List<GraphItemModel> graphList = new List<GraphItemModel>();
            for (int i = minTime; i <= maxTime; i++)
            {
                var graph = new GraphItemModel();
                graph.YoyakuTime = string.Format("{0}:{1:00}", i / (60 / GraphInterval), (i % (60 / GraphInterval)) * GraphInterval);
                graphList.Add(graph);
            }

            // 時間外の件数保持用
            GraphItemModel otherGraph = new GraphItemModel();
            graphList.Add(otherGraph);

            var list = this.DbContext.SC9L10101Repository.GetReservationListForGraph(kaisyaCd, tenpoCd, yoyskuDt);
            foreach (SC9L10101DTO dto in list)
            {
                int time = 0;
                int tm;
                if (int.TryParse(dto.TmYotei, out tm))
                {
                    time = (tm / 100) * (60 / GraphInterval) + (tm % 100) / GraphInterval;
                }

                GraphItemModel graph = otherGraph;
                if (time >= minTime && time <= maxTime)
                {
                    graph = graphList[time - minTime];
                }

                switch (dto.KbMokuteki)
                {
                    case MokutekiService:
                        graph.ServiceCount++;
                        break;

                    case MokutekiSensya:
                        graph.SensyaCount++;
                        break;

                    case MokutekiSyodan:
                        graph.SyodanCount++;
                        break;

                    default:
                        graph.SonotaCount++;
                        break;
                }
            }

            GraphModel model = new GraphModel();
            model.Items = graphList;
            return model;
        }

        /// <summary>
        /// 車名に数字がある場合、数字より前の文字列だけに短縮して返します。
        /// </summary>
        /// <param name="syamei">車名</param>
        /// <returns>短縮した車名</returns>
        private string ChangeSyamei(string syamei)
        {
            // 車名がnullの場合、そのまま返します。
            if (string.IsNullOrEmpty(syamei))
            {
                return syamei;
            }

            StringBuilder sb = new StringBuilder();
            // 車名を1文字ずつ取出し、数字があるまで変数に格納します。
            for (int i = 0; syamei.Length > i; i++)
            {
                string checkChar = syamei.Substring(i, 1);
                int result = 0;
                if (int.TryParse(checkChar, out result))
                {
                    break;
                }
                else
                {
                    sb.Append(checkChar);
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 担当SCまたは担当店を取得します。
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        private string GetTantoOrTenpo(SC9L10101DTO dto, string tenpoCd)
        {
            switch (dto.KbKyakuzokusei)
            {
                case "01":
                case "02":
                case "05":
                case "06":
                case "09":
                case "11":
                case "12":
                    if (string.IsNullOrEmpty(dto.KjTanto))
                    {
                        return string.Empty;
                    }
                    else
                    {
                        // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ST
                        //return dto.KjTanto + "SC";
                        return dto.KjTanto;
                        // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ED
                    }

                case "03":
                case "04":
                case "07":
                case "08":
                case "10":
                case "13":
                    return dto.KjTantenpo;

                case "14":
                    return "他社オーナー";

                case "15":
                case "16":
                    if (dto.CdTantenpo == tenpoCd)
                    {
                        if (string.IsNullOrEmpty(dto.KjTanto))
                        {
                            return string.Empty;
                        }
                        else
                        {
                            // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ST
                            //return dto.KjTanto + "SC";
                            return dto.KjTanto;
                            // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ED
                        }
                    }
                    else
                    {
                        return dto.KjTantenpo;
                    }

                case "17":
                case "18":
                case "19":
                    return string.Empty;
                // おもてなし-1242 2019/11/15 sh.ka START
                case "20":
                    return dto.KjTanto;
                // おもてなし-1242 2019/11/15 sh.ka END

                default:
                    if (!string.IsNullOrEmpty(dto.KjTanto))
                    {
                        // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ST
                        //return dto.KjTanto + "SC";
                        return dto.KjTanto + "SC";
                        // おもてなし-926 対応 役職名をSC固定ではなく役職マスタより取得 ED
                    }
                    else
                    {
                        return dto.KjTantenpo;
                    }
            }
        }

        /// <summary>
        /// CSV項目
        /// </summary>
        private class CsvItem
        {
            /// <summary>
            /// 列名
            /// </summary>
            public string Column { get; set; }

            /// <summary>
            /// 表示名
            /// </summary>
            public string Name { get; set; }

            /// <summary>
            /// プロパティ
            /// </summary>
            public PropertyInfo Property { get; set; }
        }

        /// <summary>
        /// CSV項目リスト
        /// </summary>
        List<CsvItem> CsvItemList = new List<CsvItem>()
        {
            new CsvItem(){Column = "DtYoyaku", Name="予約年月日"},
            new CsvItem(){Column = "TmYotei", Name="予約時間"},
            new CsvItem(){Column = "StatusName", Name="ステータス"},
            new CsvItem(){Column = "MeigiKnOkyakuse", Name="名義人カナ姓"},
            new CsvItem(){Column = "MeigiKnOkyakume", Name="名義人カナ名"},
            new CsvItem(){Column = "MeigiKjOkyakum", Name="名義人名漢字"},
            new CsvItem(){Column = "SiyosyaKnOkyakuse", Name="使用者カナ姓"},
            new CsvItem(){Column = "SiyosyaKnOkyakume", Name="使用者カナ名"},
            new CsvItem(){Column = "SiyosyaKjOkyakum", Name="使用者名漢字"},
            new CsvItem(){Column = "KjRikusim", Name="登録NO陸支名称"},
            new CsvItem(){Column = "KbNosyasyu", Name="登録NO車種区分"},
            new CsvItem(){Column = "CdNogyotaid", Name="登録NO業態コード"},
            new CsvItem(){Column = "NoNoseiri", Name="登録NO整理番号"},
            new CsvItem(){Column = "MjSyamei", Name="車名"},
            new CsvItem(){Column = "KjColor", Name="カラー"},
            new CsvItem(){Column = "MjMokup", Name="来店目的名称"},
            new CsvItem(){Column = "MjNyusyukko", Name="入出庫区分名称"},
            new CsvItem(){Column = "MjDaisyame", Name="代車車名"},
            new CsvItem(){Column = "KjHantenpo", Name="購入店舗"},
            new CsvItem(){Column = "KjTanto", Name="担当SC"},
            new CsvItem(){Column = "KjMeka", Name="担当サービス"},
            new CsvItem(){Column = "DdSyknmanr", Name="車検満了日"},
            new CsvItem(){Column = "DdSyodotor", Name="初度登録日"},
            new CsvItem(){Column = "NoTel", Name="電話番号"},
            new CsvItem(){Column = "DdHkyotei", Name="引渡年月日"},
            new CsvItem(){Column = "TmHkyotei", Name="引渡時間"},
            //来店予定リストCSV出力対応 Tsubaki 2018/11/22 START
            new CsvItem(){Column = "MjGyme", Name="ご用命"},
            new CsvItem(){Column = "MjTransfer", Name="メモ"},
            new CsvItem(){Column = "MjRyui", Name="留意事項"},
            //来店予定リストCSV出力対応 Tsubaki 2018/11/22 END
            // CSV項目追加 START
            new CsvItem(){Column = "DdSeinen", Name="誕生日"},
            new CsvItem(){Column = "MjZyuyomem", Name="重要メモ"},
            new CsvItem(){Column = "KjKyayobi1", Name="顧客/車両予備区分値1"},
            new CsvItem(){Column = "KjKyayobi2", Name="顧客/車両予備区分値2"},
            new CsvItem(){Column = "KjSyaryopoint", Name="車両位置"},
            new CsvItem(){Column = "KjBunrui", Name="顧客分類"},
            new CsvItem(){Column = "NuSoukoukm", Name="走行キロ"},
            new CsvItem(){Column = "DdSgyost", Name="作業開始年月日"},
            new CsvItem(){Column = "TmSgyost", Name="作業開始時間"},
            new CsvItem(){Column = "DdSgyoed", Name="作業終了年月日"},
            new CsvItem(){Column = "TmSgyoed", Name="作業終了時間"},
            new CsvItem(){Column = "CdDnorikusi", Name="代車_陸支コード"},
            new CsvItem(){Column = "KjDrikusim", Name="代車_陸支名称"},
            new CsvItem(){Column = "KbDnosyasyu", Name="代車_車種区分"},
            new CsvItem(){Column = "CdDnogyotai", Name="代車_業態コード"},
            new CsvItem(){Column = "NoDnoseiri", Name="代車_整理番号"},
            new CsvItem(){Column = "DtSyukoyt", Name="出庫予定日時"},
            new CsvItem(){Column = "KbSensha", Name="洗車区分"},
            new CsvItem(){Column = "KbSex", Name="性別"},
            new CsvItem(){Column = "KbLtc", Name="LTCフラグ"},
            new CsvItem(){Column = "KbSyryskbt", Name="車両識別区分"},
            // CSV項目追加 END
        };

        /// <summary>
        /// 来店予定リストをCSVで取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDtSt">予約年月日開始</param>
        /// <param name="yoyakuTmSt">予約時刻開始</param>
        /// <param name="yoyakuDtEd">予約年月日終了</param>
        /// <param name="yoyakuTmEd">予約時刻終了</param>
        /// <param name="displayMode">画面表示モード 2：名前車番検索の場合, 1：以外の場合</param>
        /// <param name="searchFlag">検索用のフラグ 1：名前, 2：車番</param>
        /// <param name="searchText">検索内容</param>
        /// <returns>CSV文字列</returns>
        public string GetCsv(string kaisyaCd, string tenpoCd, string yoyakuDtSt, string yoyakuTmSt,
            string yoyakuDtEd, string yoyakuTmEd, string displayMode, string searchFlag, string searchText)
        {
            // プロパティの設定
            IEnumerable<PropertyInfo> properties = ((new SC9L10101DTO()).GetType()).GetProperties(
                BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public);
            foreach (var item in CsvItemList)
            {
                item.Property = properties.Where(p => p.Name == item.Column).FirstOrDefault();
            }

            // ヘッダの設定
            StringBuilder csv = new StringBuilder();
            csv.AppendLine(string.Join(",", CsvItemList.Select(item =>$"\"{item.Name}\"")));

            // データの設定
            string searchTextKn = string.Empty;
            if (!string.IsNullOrEmpty(searchText))
            {
                searchTextKn = Microsoft.VisualBasic.Strings.StrConv(searchText, Microsoft.VisualBasic.VbStrConv.Katakana | Microsoft.VisualBasic.VbStrConv.Narrow, 0x411);
            }
            var list = this.DbContext.SC9L10101Repository.GetReservationList(kaisyaCd, tenpoCd, yoyakuDtSt, yoyakuTmSt, yoyakuDtEd, yoyakuTmEd, displayMode, searchFlag, searchText, searchTextKn, "1");
            foreach (var dto in list)
            {
                csv.AppendLine(string.Join(",", CsvItemList.Select(item => $"\"{GetCsvValue(item, dto, dto.DtYoyaku)}\"")));
            }

            return csv.ToString();
        }

        /// <summary>
        /// 指定された項目の値を取得します。
        /// </summary>
        /// <param name="item"></param>
        /// <param name="dto"></param>
        /// <param name="yoyskuDt"></param>
        /// <returns></returns>
        private string GetCsvValue(CsvItem item, SC9L10101DTO dto, string yoyskuDt)
        {

            //おもてなし-1021 Tsubaki 2018/11/26 START
            if (item.Property != null && item.Property.GetValue(dto) != null)
            {
                switch (item.Column)
                {
                    case "DtYoyaku":
                        return yoyskuDt;
                    case "MjGyme":
                        return dto.MjGyme.Replace(",", "/").Replace("\"", "”").Replace("&#44;", "，");
                    case "MjTransfer":
                        return dto.MjTransfer.Replace("\"", "”").Replace(",", "，");
                    case "MjRyui":
                        return dto.MjRyui.Replace("\"", "”").Replace(",", "，");
                    case "KbSensha":
                        if (dto.KbSensha == L1Constant.TVWL101TConst.KB_SENSHA.SenshaNasi)
                        {
                            return dto.KbSensha = "洗車なし";
                        }
                        else if (dto.KbSensha == L1Constant.TVWL101TConst.KB_SENSHA.SenshaAri)
                        {
                            return dto.KbSensha = "洗車あり";
                        }
                        else if (dto.KbSensha == L1Constant.TVWL101TConst.KB_SENSHA.EnjiniaSensha)
                        {
                            return dto.KbSensha = "エンジニア洗車";
                        }
                        else
                        {
                            return "";
                        }
                    case "KbSex":
                        if (dto.KbSex == L0Constant.TVWL010TConst.KB_SEX.Male)
                        {
                            return dto.KbSex = "男";
                        }
                        else if (dto.KbSex == L0Constant.TVWL010TConst.KB_SEX.Female)
                        {
                            return dto.KbSex = "女";
                        }
                        else if (dto.KbSex == L0Constant.TVWL010TConst.KB_SEX.OtherCorporation)
                        {
                            return dto.KbSex = "その他法人";
                        }
                        else if (dto.KbSex == L0Constant.TVWL010TConst.KB_SEX.NotSet)
                        {
                            return dto.KbSex = "未設定";
                        }
                        else
                        {
                            return "";
                        }
                    case "KbSyryskbt":
                        if (dto.KbSyryskbt == "1")
                        {
                            return dto.KbSyryskbt = "試乗車";
                        }
                        else if (dto.KbSyryskbt == "2")
                        {
                            return dto.KbSyryskbt = "社用車";
                        }
                        else if (dto.KbSyryskbt == "3")
                        {
                            return dto.KbSyryskbt = "サービス代車";
                        }
                        else if (dto.KbSyryskbt == "4")
                        {
                            return dto.KbSyryskbt = "TMC所有車";
                        }
                        else if (dto.KbSyryskbt == "5")
                        {
                            return dto.KbSyryskbt = "他社試験研究車";
                        }
                        else if (dto.KbSyryskbt == "6")
                        {
                            return dto.KbSyryskbt = "他社移管車";
                        }
                        else if (dto.KbSyryskbt == "7")
                        {
                            return dto.KbSyryskbt = "その他";
                        }
                        else
                        {
                            return "";
                        }
                    default:
                        return item.Property.GetValue(dto).ToString();
                }
            }
            if (item.Column == "StatusName")
            {
                return GetStatusName(dto.CdStatus);
            }
            return string.Empty;
            //おもてなし-1021 Tsubaki 2018/11/26 END
        }

        /// <summary>
        /// ステータス名称を取得する
        /// </summary>
        /// <param name="statusCd">ステータスコード</param>
        /// <returns>ステータス名称</returns>
        private string GetStatusName(string statusCd)
        {
            if (StatusName.ContainsKey(statusCd))
            {
                return StatusName[statusCd];
            }
            else
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 車両情報と顧客関連性情報と顧客情報を削除する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns></returns>
        public void DeleteVclAndCstmr(string kaisyaCd, decimal vclCd, decimal cstmrCd)
        {
            // 車両情報を削除
            int del011tCount = this.DbContext.SC9L10101Repository.DeleteTVWL011T(kaisyaCd, vclCd, cstmrCd);
            // 削除出来なかった場合はエラーを返します
            if (del011tCount == 0)
            {
                throw new ApplicationException(string.Format("DB Delete Error (SC9L10101 DeleteTVWL011T kaisyaCd:{0}, vclCd:{1}, cstmrCd:{2})", kaisyaCd, vclCd, cstmrCd));
            }
            // 顧客関連性情報を削除
            int del013tCount = this.DbContext.SC9L10101Repository.DeleteTVWL013T(vclCd, cstmrCd);
            // 削除出来なかった場合はエラーを返します
            if (del013tCount == 0)
            {
                throw new ApplicationException(string.Format("DB Delete Error (SC9L10101 DeleteTVWL013T vclCd:{0}, cstmrCd:{1})", vclCd, cstmrCd));
            }
            // 顧客情報を削除
            int del010tCount = this.DbContext.SC9L10101Repository.DeleteTVWL010T(kaisyaCd, cstmrCd);
            // 削除出来なかった場合はエラーを返します
            if (del010tCount == 0)
            {
                throw new ApplicationException(string.Format("DB Delete Error (SC9L10101 DeleteTVWL010T kaisyaCd:{0}, cstmrCd:{1})", kaisyaCd, cstmrCd));
            }
        }

        /// <summary>
        /// 来店予定リストを削除する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        public int DeleteReservation(string kaisyaCd, string tenpoCd, string yoyakuCd)
        {
            // 現在の予約情報を取得
            SC9L10101DTO dto = this.DbContext.SC9L10101Repository.GetReservationList(yoyakuCd);

            // 来店予定リストを削除
            int del101tCount =
                this.DbContext.SC9L10101Repository.UpdateReservStatus(
                    yoyakuCd
                  , L1Constant.TVWL101TConst.CD_STATUS.NonVisit
                  , L1Constant.TVWL101TConst.CD_STATUS.Delete);

            // 削除出来なかった場合はエラーを返します
            if (del101tCount == 0)
            {
                // 2018/08/24 おもてなし-920対応 ken.takeuchi START
                Log.Info(string.Format("削除済 削除不可 yoyakuCd:{0}", yoyakuCd));
                return -1;
                //throw new ApplicationException(string.Format("DB Delete Error (SC9L10101 DeleteTVWL101T yoyakuCd:{0})", yoyakuCd));
                // 2018/08/24 おもてなし-920対応 ken.takeuchi END
            }

            return 0;
        }

        /// <summary>
        /// 最新更新日時を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <returns>最新更新日時</returns>
        public string GetLatestUpdateDate(string kaisyaCd, string tenpoCd, string yoyakuDt)
        {
            return this.DbContext.SC9L10101Repository.GetLatestUpdateDate(kaisyaCd, tenpoCd, yoyakuDt);
        }

        /// <summary>
        /// 予約の復元処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        public int DeleteCancelReservation(string kaisyaCd, string tenpoCd, string yoyakuCd)
        {
            // 来店予定リストを復元
            int del101tCount =
                this.DbContext.SC9L10101Repository.UpdateReservStatus(
                    yoyakuCd
                  , L1Constant.TVWL101TConst.CD_STATUS.Delete
                  , L1Constant.TVWL101TConst.CD_STATUS.NonVisit);

            return del101tCount;
        }

        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string kaisyaCd, string tenpoCd, string cdGmBlock, string cdSetting, string defaultValue)
        {
            var l0SvcCon = new L0ServiceContext("SC9L10101");
            var settingData = l0SvcCon.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, cdGmBlock, cdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK={1}, CD_SETTING={2}]",
                    MethodBase.GetCurrentMethod().Name, cdGmBlock, cdSetting));

                return defaultValue;
            }

            return settingData.SettingValue.Trim();
        }

        /// <summary>
        /// 登録元区分を取得します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <returns>登録元区分</returns>
        public string GetKbTorokmot(string cdYoyaku)
        {
            return this.DbContext.SC9L10101Repository.GetKbTorokmot(cdYoyaku);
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
            try
            {
                this.DbContext.SC9L10101Repository.CreatCsvOutputLog(cdKaisya, cdTenpo, kbBunrui, ddSyuturyokuSt, ddSyuturyokuEd);
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
        }
    }
}
