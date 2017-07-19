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

        #region 公開関数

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

            model.GraphData.Labels.Add("対象外");

            while (stDt <= edDt)
            {
                model.GraphData.Labels.Add(stDt.ToString("%H:mm"));
                stDt = stDt.AddMinutes(model.GraphData.GraphIntervalTime);
            }

            model.GraphData.Labels.Add("対象外");
        }

        /// <summary>
        /// 来店予定情報を取得
        /// </summary>
        /// <param name="model">モデル</param>
        /// <param name="displayDate">取得対象日</param>
        /// <param name="displayTime">取得対象時間</param>
        public void GetPlanData(SC9L10108Model model, string cdKaisya, string cdTenpo, string displayDate, string displayTime) 
        {
            // TODO:仮実装
            model.AndonData.Plan = new SC9L10108AndonData()
            {
                VisitCount = 0,
                ServiceCount = 1,
                CarWashCount = 5,
                OpportunityCount = 10,
                OtherCount = 100
            };

            model.GraphData.Plan = new SC9L10108GraphData()
            {
                Service = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 },
                CarWash = new List<int>() { 1, 2, 1, 2, 1, 2, 1, 2, 1 },
                Opportunity = new List<int>() { 3, 2, 3, 4, 5, 3, 2, 1, 4 },
                Other = new List<int>() { 5, 2, 3, 4, 1, 1, 7, 1, 9 }
            };
        }

        /// <summary>
        /// 来店実績情報を取得
        /// </summary>
        /// <param name="model">モデル</param>
        /// <param name="stDate">取得対象開始日時</param>
        /// <param name="edDate">取得対象終了日時</param>
        public void GetActualData(SC9L10108Model model, string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate)
        {
            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin. ", MethodBase.GetCurrentMethod().Name));

            // 来店実績データを取得
            DataTable dt = this.DbContext.SC9L10108Repository.GetActualData(cdKaisya, cdTenpo, stDate, edDate);

            var andonDataList = new List<SC9L10108AndonDataAct>();
            CommonUtil.SetDTOListValueFromDataTable(andonDataList, dt);

            var andonData = new SC9L10108AndonData();
            var graphData = new SC9L10108GraphData();

            // グラフ用最少時間、最大時間
            int minTime = model.GraphData.GraphStartTime * (60 / model.GraphData.GraphIntervalTime);
            int maxTime = model.GraphData.GraphEndTime * (60 / model.GraphData.GraphIntervalTime);

            // 時間分各グラフ用リストを初期化
            for (int i = minTime; i < maxTime + 2; i++)
            {
                var graph = new GraphItemModel();
                graphData.CarWash.Add(0);
                graphData.Service.Add(0);
                graphData.Opportunity.Add(0);
                graphData.Other.Add(0);
            }

            foreach (var item in andonDataList)
            {
                // アンドン情報生成
                andonData.VisitCount++;
                andonData.CarWashCount = andonData.CarWashCount + item.NoCntCw;
                andonData.ServiceCount = andonData.ServiceCount + item.NoCntSvc;
                andonData.OpportunityCount = andonData.OpportunityCount + item.NoCntNew;
                andonData.OtherCount = andonData.OtherCount + item.NoCntOth;

                // グラフデータ生成
                string tagetTime = item.DtUketsike.ToString("%Hmm");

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
                else if (index >= maxTime + 2)
                {
                    // 前後に対象外の要素があるため2加算
                    index = maxTime + 2;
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

            model.AndonData.Actual = andonData;
            model.GraphData.Actual = graphData;

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
        }
        
        #endregion

        #region 非公開関数

        #endregion
    }
}
