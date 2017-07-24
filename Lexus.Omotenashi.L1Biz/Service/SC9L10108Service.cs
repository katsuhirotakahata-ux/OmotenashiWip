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

            model.GraphData.Labels.Add("対象外");

            while (stDt <= edDt)
            {
                model.GraphData.Labels.Add(stDt.ToString("%H:mm"));
                stDt = stDt.AddMinutes(model.GraphData.GraphIntervalTime);
            }

            model.GraphData.Labels.Add("対象外");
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
                andonData.VisitCount++;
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
        }

        #endregion
    }
}
