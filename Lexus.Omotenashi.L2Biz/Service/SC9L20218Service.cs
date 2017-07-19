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
            AddCsvItem(csv, "No");
            AddCsvItem(csv, "ゲートカメラ検知時間");
            AddCsvItem(csv, "受付日時");
            AddCsvItem(csv, "受付時来店目的名称");
            AddCsvItem(csv, "陸支");
            AddCsvItem(csv, "車種");
            AddCsvItem(csv, "業態");
            AddCsvItem(csv, "登録NO");
            AddCsvItem(csv, "洗車NO");
            AddCsvItem(csv, "作業完了予定時間");
            AddCsvItem(csv, "作業実績NO");

            AddCsvItem(csv, "整備開始実績日時");
            AddCsvItem(csv, "整備終了実績日時");
            AddCsvItem(csv, "洗車開始実績日時");
            AddCsvItem(csv, "洗車終了実績日時");
            AddCsvItem(csv, "拭き上げ開始実績日時");
            AddCsvItem(csv, "拭き上げ終了実績日時", true);

            foreach (var dt in list)
            {
                // データ行追加
                AddCsvItem(csv, dt.rowNum.ToString());
                AddCsvItem(csv, dt.kentiTime);
                AddCsvItem(csv, dt.uketsukeTime);
                AddCsvItem(csv, dt.mjMokuteki);
                AddCsvItem(csv, dt.riksim);
                AddCsvItem(csv, dt.kbsyasyu);
                AddCsvItem(csv, dt.gyotai);
                AddCsvItem(csv, dt.addNumber);
                AddCsvItem(csv, dt.noWash);
                AddCsvItem(csv, dt.workEndTime);
                AddCsvItem(csv, dt.noWorkAct);

                AddCsvItem(csv, dt.maintStartTime);
                AddCsvItem(csv, dt.maintEndTime);
                AddCsvItem(csv, dt.washStartTime);
                AddCsvItem(csv, dt.washEndTime);
                AddCsvItem(csv, dt.wipeStartTime);
                AddCsvItem(csv, dt.wipeEndTime, true);
            }

            return csv.ToString();
        }

        /// <summary>
        /// CSV項目を追加します。
        /// </summary>
        /// <param name="csv"></param>
        /// <param name="date"></param>
        /// <param name="end"></param>
        private void AddCsvItem(StringBuilder csv, DateTime? date, bool end = false)
        {
            if (date.HasValue)
            {
                AddCsvItem(csv, date.Value.ToString("yyyy/MM/dd HH:mm:ss"), end);
            }
            else
            {
                AddCsvItem(csv, string.Empty, end);
            }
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
