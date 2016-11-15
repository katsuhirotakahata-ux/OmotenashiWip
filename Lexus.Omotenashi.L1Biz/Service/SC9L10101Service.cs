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
            model.DtYoyaku = yoyskuDt.Substring(4, 2) + "月" + yoyskuDt.Substring(6, 2) + "日";
            StringBuilder sb = new StringBuilder();
            sb.Append("予約時間");
            sb.Append(",");
            sb.Append("名義人カナ姓");
            sb.Append(",");
            sb.Append("名義人カナ名");
            sb.Append(",");
            sb.Append("名義人名漢字");
            sb.Append(",");
            sb.Append("使用者カナ姓");
            sb.Append(",");
            sb.Append("使用者カナ名");
            sb.Append(",");
            sb.Append("使用者名漢字");
            sb.Append(",");
            sb.Append("登録ＮＯ陸支名称");
            sb.Append(",");
            sb.Append("登録ＮＯ車種区分");
            sb.Append(",");
            sb.Append("登録ＮＯ業態コード");
            sb.Append(",");
            sb.Append("登録ＮＯ整理番号");
            sb.Append(",");
            sb.Append("車名");
            sb.Append(",");
            sb.Append("カラー");
            sb.Append(",");
            sb.Append("来店目的名称");
            sb.Append(",");
            sb.Append("活動名称");
            sb.Append(",");
            sb.Append("代車車名");
            sb.Append(",");
            sb.Append("代車登録ＮＯ陸支名称");
            sb.Append(",");
            sb.Append("代車登録ＮＯ車種区分");
            sb.Append(",");
            sb.Append("代車登録ＮＯ業態コード");
            sb.Append(",");
            sb.Append("代車登録ＮＯ整理番号");
            sb.Append(",");
            sb.Append("購入店舗");
            sb.Append(",");
            sb.Append("担当SC");
            sb.Append(",");
            sb.Append("当日メカ");
            sb.Append(",");
            sb.Append("車検満了日");
            sb.Append(",");
            sb.Append("初度登録日");
            sb.Append(",");
            sb.Append("電話番号");
            sb.Append(",");
            sb.Append("引渡年月日");
            sb.Append(",");
            sb.AppendLine("引渡時間");
            List<GraphModel> graphList = new List<GraphModel>();
            GraphModel graphData = new GraphModel();
            int graphTime = 0;
            foreach (SC9L10101DTO dto in list)
            {
                while (int.Parse(dto.TmYotei) > graphTime){
                    if (graphTime > 0)
                    {
                        graphData.yoyakuTime = graphTime;
                        graphList.Add(graphData);
                        graphData = new GraphModel();
                        graphTime += 15;
                    }
                    else
                    {
                        graphTime = (int.Parse(dto.TmYotei) / 100) * 100;
                    }
                    if ((graphTime + 40) % 100 == 0)
                    {
                        graphTime += 40;
                    }
                }
                // 件数作成
                model.totalReservation++;
                if (dto.CdMokuteki == "10")
                {
                    if (dto.CdStatus == "01")
                    {
                        model.totalService++;
                    }
                    graphData.serviceCount++;
                }
                else if (dto.CdMokuteki == "20")
                {
                    if (dto.CdStatus == "01")
                    {
                        model.totalSensya++;
                    }
                    graphData.sensyaCount++;
                }
                else if (dto.CdMokuteki == "30")
                {
                    if (dto.CdStatus == "01")
                    {
                        model.totalSyoudan++;
                    }
                    graphData.syodanCount++;
                }
                else if (dto.CdMokuteki == "99")
                {
                    if (dto.CdStatus == "01")
                    {
                        model.totalSonota++;
                    }
                    graphData.sonotaCount++;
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
                sb.Append(dto.KjMokuteki);
                sb.Append(",");
                sb.Append(dto.MjNyusyukko);
                sb.Append(",");
                sb.Append(dto.MjDaisyame);
                sb.Append(",");
                sb.Append(dto.KjDrikusim);
                sb.Append(",");
                sb.Append(dto.KbDnosyasyu);
                sb.Append(",");
                sb.Append(dto.CdDnogyotai);
                sb.Append(",");
                sb.Append(dto.NoDnoseiri);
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
            graphList.Add(graphData);
            model.reservationList = list;
            model.statusFilter = statusList;
            model.mokutekiFilter = mokuteList;
            model.katudoFilter = katudoList;
            model.tantoFilter = tantoList;
            model.serviceFilter = serviceList;
            model.csvName = yoyskuDt + "_来店実績.csv";
            model.csvData = sb.ToString();
            int[][] graph = new int[45][];
            for (int i = 0; i < 45; i++)
            {
                if (graphList.Count > i)
                {
                    int[] baf = {graphList[i].syodanCount,
                               graphList[i].serviceCount,
                               graphList[i].sensyaCount,
                               graphList[i].sonotaCount};
                    graph[i] = baf;
                }
                else
                {
                    int[] baf = {0, 0, 0, 0};
                    graph[i] = baf;
                }
            }
            model.graph = graph;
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
