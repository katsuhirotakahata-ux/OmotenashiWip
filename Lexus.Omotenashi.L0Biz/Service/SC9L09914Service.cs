using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class SC9L09914Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09914Service
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09914Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #endregion

        #region 定数

        /// <summary>
        /// お出迎えの通知ID
        /// </summary>
        private const string  WELCOME_INSERT= "2090";

        /// <summary>
        /// 作業完了前通知ID
        /// </summary>
        private const string BEFORE_COMPLETE_NOTIFY = "4410";

        /// <summary>
        /// 作業通知ID
        /// </summary>
        private const string WORK_INSERT = "4310";

        /// <summary>
        /// 店内移動通知ID
        /// </summary>
        private const string CUSTOMER_UPDATE = "4260";

        /// <summary>
        /// お見送り通知ID
        /// </summary>
        private const string SENDOFF_INSERT = "3200";

        /// <summary>
        /// 作業報告区分(作業完了)
        /// </summary>
        private const string COMPLETE = "1";

        /// <summary>
        /// 作業報告区分(作業遅延)
        /// </summary>
        private const string DELAYED = "2";

        /// <summary>
        /// 作業報告区分(再呈茶)
        /// </summary>
        private const string PRESENTING_TEA = "3";

        #endregion

        #region 公開関数

        /// <summary>
        /// 通知履歴のデータを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>通知履歴</returns>
        public List<SC9L09914NotificationHistory> GetNotificationHistoryMaster(string cdKaisya, string cdTenpo)
        {
            var historyMasterXml = this.DbContext.SC9L09914.GetNotificationHistoryMaster(cdKaisya, cdTenpo);

            // 通知履歴が取得できない場合
            if (historyMasterXml == null || historyMasterXml.Count == 0)
            {
                return null;
            }

            List<SC9L09914NotificationHistory> infoList = new List<SC9L09914NotificationHistory>();

            // DBから取得した通知履歴をXML形式の通知履歴に変換する
            foreach (SC9L09914DTO tutiXml in historyMasterXml)
            {
                XDocument historyXml = XDocument.Parse(tutiXml.MjTuti);

                // 通知IDを取得
                string tutiId = WebServiceUtil.Track(historyXml, "Request", "Destination", "TutiID").Value;

                // 送信時間のフォーマットを変換(HH:MM AMまたはPM)
                string time = GetFormatTime(tutiXml.TmTuti);

                // itemタグを取得
                IEnumerable<XElement> nodeList = WebServiceUtil.TrackList(historyXml, "Request", "Parameters", "item");

                // 漢字名を取得
                string kanjiMei = GetKeyValue(nodeList, "KANJIMEI");

                // カナ名を取得
                string kanaMei = GetKeyValue(nodeList, "KANAMEI");

                // 来店通知IDを取得
                string cdRtt = GetKeyValue(nodeList, "TUTI");

                // 顧客ID
                string cdCstmer = GetKeyValue(nodeList, "CUSTOMERID");

                var carInfo = new CarInfoDTO();

                // お見送り通知の場合
                if (SENDOFF_INSERT.Equals(tutiId))
                {
                    carInfo = this.DbContext.SC9L09914.GetSendCarInfo(cdKaisya, cdTenpo, cdCstmer);
                }
                // お見送り通知以外の場合
                else
                {
                    // 車両情報を取得
                    carInfo = this.DbContext.SC9L09914.GetCarInfo(cdRtt);
                }

                // 来店目的を取得
                var mjMokuteki = GetKeyValue(nodeList, "MOKUTEKI");

                if (string.IsNullOrEmpty(mjMokuteki))
                {
                    mjMokuteki = "予約なし";
                }

                // 留意事項を取得
                var mjRyuui = GetKeyValue(nodeList, "RYUI");

                // 車種を取得
                var syasyu = GetKeyValue(nodeList, "SYASYU");

                // 色を取得
                var iro = GetKeyValue(nodeList, "IRO");

                // 担当SCを取得
                var tantoSc = GetKeyValue(nodeList, "TANTO");

                // 車番を取得
                var shaban = GetKeyValue(nodeList, "SYABAN");

                string otaiKbn = string.Empty;
                string dtWipeed = string.Empty;
                string ttTjisseki = string.Empty;
                string jissekiTeaName = string.Empty;
                string dtWorkComp = string.Empty;
                string areaName = string.Empty;
                string tableName = string.Empty;
                TimeSpan teaTime = new TimeSpan();

                // 作業通知の場合
                if (tutiId == WORK_INSERT)
                {
                    // 作業報告区分を取得
                    otaiKbn = GetKeyValue(nodeList, "OTAIKBN");

                    switch (otaiKbn)
                    {
                        case COMPLETE:
                            // 作業完了時刻を取得
                            dtWipeed = GetKeyValue(nodeList, "KANRYO");
                            break;
                        case DELAYED:
                            // 作業完了予定時刻を取得
                            dtWorkComp = GetKeyValue(nodeList, "KANRYO");
                            break;
                        case PRESENTING_TEA:
                            // 先回呈茶時刻を取得
                            ttTjisseki = GetKeyValue(nodeList, "TEADATE");
                            // 呈茶名を取得
                            jissekiTeaName = GetKeyValue(nodeList, "TEANAME");

                            // 先回呈茶時刻から経過時刻を計算
                            TimeSpan teicyaTime = new TimeSpan(int.Parse(ttTjisseki.Substring(8, 2)), int.Parse(ttTjisseki.Substring(10, 2)), 0);
                            TimeSpan tmTuti = new TimeSpan(int.Parse(tutiXml.TmTuti.Substring(0, 2)), int.Parse(tutiXml.TmTuti.Substring(2, 2)), 0);
                            teaTime = tmTuti - teicyaTime;
                            break;
                    }
                }

                // 通知IDを元に通知タイトルを作成
                string tutiTitle = GetTutiTitle(tutiId, otaiKbn);

                // お出迎え通知とお見送り通知以外の場合、エリア名と留意事項を取得
                if (tutiId != WELCOME_INSERT && tutiId != SENDOFF_INSERT)
                {
                    // エリアコードを取得
                    var areaCode = GetKeyValue(nodeList, "AREA");

                    // エリア名称と店内エリア区分を取得
                    SC9L09914AreaDataDTO getAreaData = this.DbContext.SC9L09914.GetAreaData(cdKaisya, cdTenpo, areaCode);

                    // エリアが外出の場合表示しない
                    if (getAreaData.KbTarea == L3Constant.DB.KB_TAREA.TENPO_OUT)
                    {
                        continue;
                    }

                    areaName = getAreaData.MjTanamea;

                    // テーブルコードを取得
                    var tableCode = GetKeyValue(nodeList, "TABLE");

                    // テーブルコードが取得できた場合、テーブル名称を取得
                    if (!string.IsNullOrEmpty(tableCode))
                    {
                        tableName = this.DbContext.SC9L09914.GetTableName(cdKaisya, cdTenpo, areaCode, tableCode);
                    }

                    // 留意事項を取得
                    mjRyuui = this.DbContext.SC9L09914.GetRyuui(cdRtt);
                }

                // 通知IDが店内移動通知の場合、車種と色と整理番号と来店目的と担当SCを取得
                if (tutiId == CUSTOMER_UPDATE)
                {
                    // 移動前エリアを取得
                    var fromArea = GetKeyValue(nodeList, "FROMAREA");

                    // 移動後エリアを取得
                    var area = GetKeyValue(nodeList, "AREA");

                    // エリアが違えば処理を行う
                    if (fromArea == area)
                    {
                        continue;
                    }

                    // // 退店に移動(Toが空文字)の場合処理しない。
                    if (string.IsNullOrEmpty(area))
                    {
                        continue;
                    }

                    // 顧客情報を取得
                    var customerInfo = this.DbContext.SC9L09914.GetCustomerInfo(cdRtt);

                    syasyu = customerInfo.mjSyasyu ?? string.Empty; // 車種
                    iro = customerInfo.mjColor ?? string.Empty; // 色
                    shaban = customerInfo.noNoseiri ?? string.Empty; // 整理番号
                    mjMokuteki = customerInfo.mjMokUp ?? "予約なし"; // 来店目的
                    tantoSc = customerInfo.MjWtanto ?? string.Empty; // 担当SC
                }

                // 通知IDが作業完了前通知の場合、// 作業完了予定時刻を取得
                if (tutiId == BEFORE_COMPLETE_NOTIFY)
                {
                    dtWorkComp = GetKeyValue(nodeList, "HIKIWATASHI");
                }

                // 各通知の情報を格納
                SC9L09914NotificationHistory info = new SC9L09914NotificationHistory
                {
                    TutiId = tutiId, // 通知ID
                    OtaiKbn = otaiKbn, // 作業報告区分
                    TutiTitle = tutiTitle,  // 通知タイトル
                    TutiTime = time, // 通知時刻
                    Name = kanjiMei + "　" + "／" + "　" + kanaMei, // 名前
                    Syasyu = syasyu, // 車種
                    CarInfo = carInfo.KjRikusim + carInfo.KbNosyasyu + "　" + carInfo.CdNogyotai + "　" + shaban, // 車両情報
                    Iro = iro == string.Empty ? string.Empty : "(" + iro + ")", // 色
                    MjMokuteki = mjMokuteki, // 来店目的
                    MjTanto = tantoSc, // 担当SC
                    MjRyuui = mjRyuui, // 留意事項
                    DtWorkComp = dtWorkComp == string.Empty ? string.Empty : "完了予定：" + dtWorkComp.Substring(8, 2) + ":" + dtWorkComp.Substring(10, 2), // 完了予定時刻
                    Shozai = areaName + tableName, // 所在
                    DtWipeed = dtWipeed == string.Empty ? string.Empty : "完了時刻：" + dtWipeed.Substring(8, 2) + ":" + dtWipeed.Substring(10, 2), // 作業完了時刻
                    DtTjisseki = ttTjisseki == string.Empty ? string.Empty : "先回呈茶：" + ttTjisseki.Substring(8, 2) + ":" + ttTjisseki.Substring(10, 2), // 先回呈茶時刻
                    JissekiTeaName = jissekiTeaName, // 先回呈茶名
                    DtTimeTea = ttTjisseki == string.Empty ? string.Empty : "経過時間："+ Math.Floor(teaTime.TotalMinutes).ToString()  + "分" // 経過時間
                };

                infoList.Add(info);
            }
            return infoList;
        }

        #endregion

        #region 非公開関数

        /// <summary>
        /// 通知IDを元に通知タイトルを作成
        /// </summary>
        /// <param name="tutiId">通知ID</param>
        /// <param name="otaiKbn">作業報告区分</param>
        /// <returns></returns>
        private string GetTutiTitle(string tutiId, string otaiKbn)
        {
            switch(tutiId)
            {
                case WELCOME_INSERT:
                    return "お出迎え";
                case WORK_INSERT:
                    switch (otaiKbn)
                    {
                        case COMPLETE:
                            return "作業完了";
                        case DELAYED:
                            return "作業遅延";
                        case PRESENTING_TEA:
                            return "再呈茶";
                        default:
                            return string.Empty;
                    }
                case BEFORE_COMPLETE_NOTIFY:
                    return "作業完了前";
                case CUSTOMER_UPDATE:
                    return "店内移動";
                case SENDOFF_INSERT:
                    return "お見送り";
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        ///  送信時間計算の結果
        /// </summary>
        /// <param name="mtTuti">通知送信時間</param>
        /// <returns>送信時間</returns>
        private string GetFormatTime(string mtTuti)
        {
            string time = mtTuti.Substring(0, 2) + ":" + mtTuti.Substring(2, 2) + " " + (int.Parse(mtTuti.Substring(0, 2)) < 12 ? "AM" : "PM");
            return time;
        }

        /// <summary>
        ///  特定のkeyを元にvalueを取得する
        /// </summary>
        /// <param name="nodeList">ノードリスト</param>
        ///<param name="targetKey">取得key</param>
        /// <returns></returns>
        private string GetKeyValue(IEnumerable<XElement>  nodeList, string targetKey)
        {
            var keyValue = nodeList?.FirstOrDefault(x => x.Element("key")?.Value == targetKey)?.Element("value")?.Value ?? string.Empty;

            return keyValue;
        }

        #endregion
    }
};