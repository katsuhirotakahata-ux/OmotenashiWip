using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// SC9L20218_洗車一覧ボードサービス
    /// </summary>
    public class SC9L20218Service : BaseService<L2ServiceContext, L2DbAccessContext>, ISC9L20218Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L20218Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 洗車一覧を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="knOkyakuseum">お客様名</param>
        /// <param name="noSeiriNo">車番</param>
        /// <returns></returns>
        public List<SC9L20218Detail> GetWashCarList(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo)
        {
            L0ServiceContext l0SvcCon = new L0ServiceContext("SC9L20218", this.ServiceContext);
            var list = l0SvcCon.VehicleWash.GetVehicleWashAllList(kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo);
            return list.Select(dt => new SC9L20218Detail(dt)).ToList();
        }

        /// <summary>
        /// 洗車一覧をCSVデータで取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="knOkyakuseum">お客様名</param>
        /// <param name="noSeiriNo">車番</param>
        /// <returns></returns>
        public string GetWashCarCsv(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo)
        {
            var list = GetWashCarList(kaisyaCd, tenpoCd, knOkyakuseum, noSeiriNo);
            StringBuilder csv = new StringBuilder();

            // ヘッダ行追加
            AddCsvItem(csv, "ステータス");
            AddCsvItem(csv, "お客様名");
            AddCsvItem(csv, "車種");
            AddCsvItem(csv, "陸支名称");
            AddCsvItem(csv, "車両区分");
            AddCsvItem(csv, "業態コード");
            AddCsvItem(csv, "登録NO");
            AddCsvItem(csv, "来店目的");
            AddCsvItem(csv, "区分");
            AddCsvItem(csv, "引渡し時間");
            AddCsvItem(csv, "留意事項");
            AddCsvItem(csv, "ご用命");
            AddCsvItem(csv, "洗車開始予定時間");
            AddCsvItem(csv, "洗車開始実績時間");
            AddCsvItem(csv, "洗車完了予定時間");
            AddCsvItem(csv, "洗車完了実績時間", true);

            foreach (var dt in list)
            {
                // データ行追加
                AddCsvItem(csv, dt.CdStatus);
                AddCsvItem(csv, dt.user);
                AddCsvItem(csv, dt.model);
                AddCsvItem(csv, dt.riksim);
                AddCsvItem(csv, dt.kbsyasyu);
                AddCsvItem(csv, dt.gyotai);
                AddCsvItem(csv, dt.addNumber);
                AddCsvItem(csv, dt.mjMokuteki);
                AddCsvItem(csv, dt.mjMatigaisyutsu);
                AddCsvItem(csv, dt.HikiwatasiText);
                AddCsvItem(csv, dt.ryui);
                AddCsvItem(csv, dt.Sntagyme);
                AddCsvItem(csv, dt.GetTimeText(dt.workStartTime));
                AddCsvItem(csv, dt.GetTimeText(dt.workActStartTime));
                AddCsvItem(csv, dt.GetTimeText(dt.workEndTime));
                AddCsvItem(csv, dt.GetTimeText(dt.workActEndTime), true);
            }

            return csv.ToString();
        }

        /// <summary>
        /// CSV項目を追加します。
        /// </summary>
        /// <param name="csv"></param>
        /// <param name="item"></param>
        /// <param name="end"></param>
        private void AddCsvItem(StringBuilder csv, string item, bool end = false)
        {
            if (!string.IsNullOrEmpty(item))
            {
                if (item.IndexOf(',') != -1)
                {
                    item.Replace("\"", "\"\"");
                    item = "\"" + item + "\"";
                }
                csv.Append(item);
            }

            if (!end)
            {
                csv.Append(",");
            }
            else
            {
                csv.AppendLine();
            }
        }
    }
}
