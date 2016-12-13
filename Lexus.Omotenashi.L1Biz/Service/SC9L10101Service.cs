using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1Biz.Service.Interface;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using System.Configuration;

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
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyskuDt">予約年月日</param>
        /// <returns></returns>
        public SC9L10101Model GetReservationData(string kaisyaCd, string tenpoCd, string yoyskuDt)
        {
            DataTable dtList = this.DbContext.SC9L10101Repository.GetReservationList(kaisyaCd, tenpoCd, yoyskuDt);
            DataTable statusFilter = this.DbContext.SC9L10101Repository.GetStatusFilter(kaisyaCd, tenpoCd);
            DataTable mokutekiFilter = this.DbContext.SC9L10101Repository.GetMokutekiFilter(kaisyaCd, tenpoCd);
            DataTable katudoFilter = this.DbContext.SC9L10101Repository.GetKatudoFilter(kaisyaCd, tenpoCd);
            DataTable tantoFilter = this.DbContext.SC9L10101Repository.GetTantoFilter(kaisyaCd, tenpoCd);
            DataTable serviceFilter = this.DbContext.SC9L10101Repository.GetServiceFilter(kaisyaCd, tenpoCd);
            var list = new List<SC9L10101DTO>();
            var statusList = new List<FilterDTO>();
            var mokuteList = new List<FilterDTO>();
            var katudoList = new List<FilterDTO>();
            var tantoList = new List<FilterDTO>();
            var serviceList = new List<FilterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dtList);
            CommonUtil.SetDTOListValueFromDataTable(statusList, statusFilter);
            CommonUtil.SetDTOListValueFromDataTable(mokuteList, mokutekiFilter);
            CommonUtil.SetDTOListValueFromDataTable(katudoList, katudoFilter);
            CommonUtil.SetDTOListValueFromDataTable(tantoList, tantoFilter);
            CommonUtil.SetDTOListValueFromDataTable(serviceList, serviceFilter);
            
            var model = new SC9L10101Model();
            model.CdKaisya = kaisyaCd;
            model.CdTenpo = tenpoCd;
            model.DtYoyaku = yoyskuDt;
            StringBuilder sb = new StringBuilder();
            foreach (SC9L10101DTO dto in list)
            {
                // ステータスがnullの場合、01をセットする
                if (dto.CdStatus == null)
                {
                    dto.CdStatus = "01";
                }

                // 件数作成
                if (dto.CdStatus == "01")
                {
                    model.totalReservation++;
                }
                if (dto.KbMokuteki == "1")
                {
                    if (dto.CdStatus == "01")
                    {
                        model.totalService++;
                    }
                }
                else if (dto.KbMokuteki == "2")
                {
                    if (dto.CdStatus == "01")
                    {
                        model.totalSensya++;
                    }
                }
                else if (dto.KbMokuteki == "3")
                {
                    if (dto.CdStatus == "01")
                    {
                        model.totalSyoudan++;
                    }
                }
                else if (dto.KbMokuteki == "4")
                {
                    if (dto.CdStatus == "01")
                    {
                        model.totalSonota++;
                    }
                }

                // CSV作成
                sb.Append(dto.TmYotei);
                sb.Append(",");
                sb.Append(dto.MeigiKnOkyakuse);
                sb.Append(",");
                sb.Append(dto.MeigiKnOkyakume);
                sb.Append(",");
                sb.Append(dto.MeigiKjOkyakum);
                sb.Append(",");
                sb.Append(dto.SiyosyaKnOkyakuse);
                sb.Append(",");
                sb.Append(dto.SiyosyaKnOkyakume);
                sb.Append(",");
                sb.Append(dto.SiyosyaKjOkyakum);
                sb.Append(",");
                sb.Append(dto.KjRikusim);
                sb.Append(",");
                sb.Append(dto.KbNosyasyu);
                sb.Append(",");
                sb.Append(dto.CdNogyotai);
                sb.Append(",");
                sb.Append(dto.NoNoseiri);
                sb.Append(",");
                sb.Append(dto.MjSyamei);
                sb.Append(",");
                sb.Append(dto.KjColor);
                sb.Append(",");
                sb.Append(dto.MjMokup);
                sb.Append(",");
                sb.Append(dto.MjNyusyukko);
                sb.Append(",");
                sb.Append(dto.MjDaisyame);
                sb.Append(",");
                sb.Append(dto.KjHantenpo);
                sb.Append(",");
                sb.Append(dto.KjTanto);
                sb.Append(",");
                sb.Append(dto.KjMeka);
                sb.Append(",");
                sb.Append(dto.DdSyknmanr);
                sb.Append(",");
                sb.Append(dto.DdSyodotor);
                sb.Append(",");
                sb.Append(dto.NoTel);
                sb.Append(",");
                sb.Append(dto.DdHkyotei);
                sb.Append(",");
                sb.AppendLine(dto.TmHkyotei);

                // 車名を短縮する処理
                dto.MjSyamei = ChangeSyamei(dto.MjSyamei);
            }
            model.reservationList = list;
            model.statusFilter = statusList;
            model.mokutekiFilter = mokuteList;
            model.katudoFilter = katudoList;
            model.tantoFilter = tantoList;
            model.serviceFilter = serviceList;
            model.csvName = yoyskuDt.Replace("/", "") + "_来店実績.csv";
            model.csvData = sb.ToString();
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

            DataTable dtList = this.DbContext.SC9L10101Repository.GetReservationList(kaisyaCd, tenpoCd, yoyskuDt);
            var list = new List<SC9L10101DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dtList);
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
                    case "1":
                        graph.ServiceCount++;
                        break;

                    case "2":
                        graph.SensyaCount++;
                        break;

                    case "3":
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
    }
}
