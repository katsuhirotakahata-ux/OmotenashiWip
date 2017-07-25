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
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("\"予約年月日\",\"予約時間\",\"ステータス\",\"名義人カナ姓\",\"名義人カナ名\",\"名義人名漢字\",\"使用者カナ姓\",\"使用者カナ名\",\"使用者名漢字\",\"登録NO陸支名称\",\"登録NO車種区分\",\"登録NO業態コード\",\"登録NO整理番号\",\"車名\",\"カラー\",\"来店目的名称\",\"入出庫区分名称\",\"代車車名\",\"購入店舗\",\"担当SC\",\"担当サービス\",\"車検満了日\",\"初度登録日\",\"電話番号\",\"引渡年月日\",\"引渡時間\"");
            sb.AppendLine("\"20170725\",\"0745\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"0800\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"0830\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"0900\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"0930\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1000\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1030\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1100\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1130\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1200\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1230\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1300\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1330\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1400\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1430\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1500\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1530\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1600\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1630\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1700\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1730\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1800\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1830\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1900\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"1930\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"2000\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"2030\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");
            sb.AppendLine("\"20170725\",\"2100\",\"来店予定\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"ｱﾗｷ\",\"ﾏｻﾋﾛ\",\"荒木 雅博\",\"名古屋\",\"515\",\"も    \",\"1008\",\"LC500h\",\"赤\",\"P利用\",\"\",\"\",\"Ｌ高岳\",\"安江\",\"\",\"\",\"\",\"000-000-0000\",\"20170724\",\"1615\"");

            return sb.ToString();
        }

        /// <summary>
        /// 来店実績CSVデータを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="stDate">取得対象開始日時</param>
        /// <param name="edDate">取得対象終了日時</param>
        /// <returns>来店実績CSVデータ（文字列）</returns>
        public string GetActualCsvData(string cdKaisya, string cdTenpo, DateTime stDate, DateTime edDate)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("\"来店時間\"");
            sb.Append(",").Append("\"退店時間\"");
            sb.Append(",").Append("\"名義人\"");
            sb.Append(",").Append("\"名義人カナ姓名\"");
            sb.Append(",").Append("\"使用者\"");
            sb.Append(",").Append("\"使用者カナ姓名\"");
            sb.Append(",").Append("\"来店者数\"");
            sb.Append(",").Append("\"新車来店組数\"");
            sb.Append(",").Append("\"新規来店組数\"");
            sb.Append(",").Append("\"再来店組数\"");
            sb.Append(",").Append("\"車種\"");
            sb.Append(",").Append("\"陸支\"");
            sb.Append(",").Append("\"車種\"");
            sb.Append(",").Append("\"業態\"");
            sb.Append(",").Append("\"No\"");
            sb.Append(",").Append("\"購入店鋪\"");
            sb.Append(",").Append("\"担当スタッフ店鋪\"");
            sb.Append(",").Append("\"移管元販売店コード\"");
            sb.Append(",").Append("\"移管先販売店コード\"");
            sb.Append(",").Append("\"移管先店鋪コード\"");
            sb.Append(",").Append("\"新中区分\"");
            sb.Append(",").Append("\"CPO区分\"");
            sb.Append(",").Append("\"来店目的\"");
            sb.Append(",").Append("\"担当ＳＣ\"");
            sb.Append(",").Append("\"担当ＴＳ\"");
            sb.Append(",").Append("\"空気圧\"");
            sb.Append(",").Append("\"タッチペン\"");
            sb.Append(",").Append("\"虫取り\"");
            sb.Append(",").Append("\"タイヤWAX\"");
            sb.Append(",").Append("\"磨き\"");
            sb.Append(",").Append("\"トランク内清掃禁止\"");
            sb.Append(",").Append("\"フリーメモ\"");
            sb.Append(",").Append("\"ス\"");
            sb.Append(",").Append("\"ス○\"");
            sb.Append(",").Append("\"５分前連絡済\"");
            sb.Append(",").Append("\"鍵渡し済\"");
            sb.Append(",").Append("\"エアチェック\"");
            sb.Append(",").Append("\"磨き\"");
            sb.Append(",").Append("\"フリーメモ\"");
            sb.Append(",").Append("\"名前禁止\"");
            sb.Append(",").Append("\"ドア触れない\"");
            sb.Append(",").Append("\"法人名禁止\"");
            sb.Append(",").Append("\"土足禁止\"");
            sb.Append(",").Append("\"家族ネタNG\"");
            sb.Append(",").Append("\"洗車NG\"");
            sb.Append(",").Append("\"フリーメモ\"");
            sb.Append(",").Append("\"呈茶(時間)\"");
            sb.Append(",").Append("\"繋がり度\"");
            sb.Append(",").Append("\"重要度\"");
            sb.Append(",").Append("\"代車\"");
            sb.Append(",").Append("\"代車陸支\"");
            sb.Append(",").Append("\"代車車種\"");
            sb.Append(",").Append("\"代車業態\"");
            sb.Append(",").Append("\"代車No\"");
            sb.Append(",").Append("\"陸支コード\"");
            sb.Append(",").Append("\"お客様コード\"");
            sb.AppendLine();

            sb.Append("\"11:00\"");
            sb.Append(",").Append("\"12:00\"");
            sb.Append(",").Append("\"豊田　太郎\"");
            sb.Append(",").Append("\"トヨタ　タロウ\"");
            sb.Append(",").Append("\"豊田　太郎\"");
            sb.Append(",").Append("\"トヨタ　タロウ\"");
            sb.Append(",").Append("\"2\"");
            sb.Append(",").Append("\"1\"");
            sb.Append(",").Append("\"1\"");
            sb.Append(",").Append("\"0\"");
            sb.Append(",").Append("\"ＬＸ\"");
            sb.Append(",").Append("\"名古屋\"");
            sb.Append(",").Append("\"330\"");
            sb.Append(",").Append("\"サ\"");
            sb.Append(",").Append("\"1111\"");
            sb.Append(",").Append("\"高岳\"");
            sb.Append(",").Append("\"高岳\"");
            sb.Append(",").Append("\"24765\"");
            sb.Append(",").Append("\"24756\"");
            sb.Append(",").Append("\"108\"");
            sb.Append(",").Append("\"1\"");
            sb.Append(",").Append("\"CPO\"");
            sb.Append(",").Append("\"Ｌケア\"");
            sb.Append(",").Append("\"田中\"");
            sb.Append(",").Append("\"山田\"");
            sb.Append(",").Append("\"○\"");
            sb.Append(",").Append("\"\"");
            sb.Append(",").Append("\"○\"");
            sb.Append(",").Append("\"○\"");
            sb.Append(",").Append("\"\"");
            sb.Append(",").Append("\"\"");
            sb.Append(",").Append("\"カタログ渡し").AppendLine().Append("プレゼント渡し\"");
            sb.Append(",").Append("\"○\"");
            sb.Append(",").Append("\"\"");
            sb.Append(",").Append("\"○\"");
            sb.Append(",").Append("\"○\"");
            sb.Append(",").Append("\"\"");
            sb.Append(",").Append("\"\"");
            sb.Append(",").Append("\"カタログ渡し").AppendLine().Append("プレゼント渡し\"");
            sb.Append(",").Append("\"○\"");
            sb.Append(",").Append("\"\"");
            sb.Append(",").Append("\"○\"");
            sb.Append(",").Append("\"○\"");
            sb.Append(",").Append("\"\"");
            sb.Append(",").Append("\"\"");
            sb.Append(",").Append("\"カタログ渡し").AppendLine().Append("プレゼント渡し\"");
            sb.Append(",").Append("\"アイスコーヒー(10:00)").AppendLine().Append("ホットコーヒー(10:30)\"");
            sb.Append(",").Append("\"◎\"");
            sb.Append(",").Append("\"VIP\"");
            sb.Append(",").Append("\"RC\"");
            sb.Append(",").Append("\"名古屋\"");
            sb.Append(",").Append("\"330\"");
            sb.Append(",").Append("\"サ\"");
            sb.Append(",").Append("\"1111\"");
            sb.Append(",").Append("\"5411\"");
            sb.Append(",").Append("\"5411\"");
            sb.Append(",").Append("\"\"");
            sb.AppendLine();

            return sb.ToString();
        }

        #endregion
    }
}
