using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L2Biz.Service;
using System;
using System.Configuration;
using System.Globalization;
using System.Text;
using System.Web.Mvc;
using System.Web.Services;
using System.Xml;

namespace Lexus.Omotenashi.L2Web.WebService
{
    /// <summary>
    /// ナンバー通知API
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [System.Web.Script.Services.ScriptService]
    public class WebServices : System.Web.Services.WebService
    {
        #region 定数
        /// <summary>
        /// 終了コード(正常終了)
        /// </summary>
        private const string NO_ERROR_CODE = "0";
        /// <summary>
        /// 終了コード(モジュール固有エラー)
        /// </summary>
        private const string MODULE_ERROR = "5";
        /// <summary>
        /// 終了コード(データ存在エラー)
        /// </summary>
        private const string DATA_PRESENCE_ERROR = "1101";
        /// <summary>
        /// 終了コード(データ更新エラー)
        /// </summary>
        private const string DATA_UPDATE_ERROR = "90";
        /// <summary>
        /// 終了コード(データ重複エラー)
        /// </summary>
        private const string DATA_OVERLAP_ERROR = "91";
        /// <summary>
        /// 終了コード(シーケンスチェックエラー)
        /// </summary>
        private const string SEQUENCE_ERROR = "93";
        /// <summary>
        /// 終了コード(送信日時)
        /// </summary>
        private const string TRANSMISSION_DATE = "001";
        /// <summary>
        /// 終了コード(検知日時)
        /// </summary>
        private const string DD_KENCHI = "002";
        /// <summary>
        /// 終了コード(会社コード)
        /// </summary>
        private const string CD_KAISYA = "003";
        /// <summary>
        /// 終了コード(店舗コード)
        /// </summary>
        private const string CD_TENPO = "004";
        /// <summary>
        /// 終了コード(販売店コード)
        /// </summary>
        private const string CD_HANBAITN = "005";
        /// <summary>
        /// 終了コード(カメラコード)
        /// </summary>
        private const string CD_KAMERA = "006";
        /// <summary>
        /// 終了コード(車番エンジン認識陸支名称)
        /// </summary>
        private const string NO_RIKUSH = "007";
        /// <summary>
        /// 終了コード(車番エンジン認識車種区分)
        /// </summary>
        private const string NO_SYASYU = "008";
        /// <summary>
        /// 終了コード(車番エンジン認識業態コード)
        /// </summary>
        private const string NO_GYOTAI = "009";
        /// <summary>
        /// 終了コード(車番エンジン認識整理番号)
        /// </summary>
        private const string NO_SEIRI = "010";
        /// <summary>
        /// 終了コード(車種区分)
        /// </summary>
        private const string KB_SYASYU = "011";
        /// <summary>
        /// 終了コード(入出区分)
        /// </summary>
        private const string KB_INOUT = "012";
        /// <summary>
        /// 終了コード(来店通知登録)
        /// </summary>
        private const string NOTIFICATON_INSERT = "01";
        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNCTION_ID = "IC9L20101";
        #endregion

        #region プロパティ
        /// <summary>
        /// 日付のフォーマット
        /// </summary>
        private string FMT_DT
        {
            get { return "yyyy/MM/dd HH:mm:ss"; }
        }
        /// <summary>
        /// サービスコンテキスト
        /// </summary>
        private L2ServiceContext serviceContext;
        #endregion

        #region メソッド
        /// <summary>
        /// ナンバー通知のレスポンス
        /// </summary>
        /// <param name="paraXml">パラメータXml</param>
        /// <returns>実行結果Xml</returns>
        [WebMethod]
        [ValidateInput(false)]
        public string IC9L20101(string paraXml)
        {
            // 終了コード
            string resultCode = NO_ERROR_CODE;

            // 結果Xmlストリングビルダ
            StringBuilder sb = new StringBuilder();

            Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] ナンバー通知処理 開始");

            // 開始時間
            DateTime startDt = DateTime.Now;
            string message = null;

            // エビデンスファイル名(共通箇所)
            string evidenceFileName = 
                ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.FileLog.Path"]
                + "\\evidence\\IC9L20101\\" + startDt.ToString("yyyyMMddHHmmss");

            try
            {
                // 受信データをエビデンスフォルダに出力
                System.IO.StreamWriter evidence = new System.IO.StreamWriter(evidenceFileName + "_IN.txt");
                evidence.Write(paraXml);
                evidence.Close();

                // パラメータXMLをロードする
                XmlDocument xml = new XmlDocument();
                xml.LoadXml(paraXml);

                // サービスコンテキスト
                serviceContext = new L2ServiceContext("IC9L20101");

                // 入力チェック
                Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 入力チェック 開始");
                resultCode = serviceContext.C9L20101Srvice.CheckInputData(xml);
                if (resultCode != NO_ERROR_CODE)
                {
                    // 処理を終了
                    Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 入力チェック 失敗");
                    return null;
                }

                // 非通知設定のチェック
                Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 非通知設定チェック 開始");

                bool checkInfo = serviceContext.C9L20101Srvice.CheckNonNotificationVehicleInfo(
                    xml.GetElementsByTagName("CdKaisya")[0].InnerText,
                    xml.GetElementsByTagName("CdTenpo")[0].InnerText,
                    xml.GetElementsByTagName("NoRikush")[0].InnerText,
                    xml.GetElementsByTagName("NoSyasyu")[0].InnerText,
                    xml.GetElementsByTagName("NoGyotai")[0].InnerText,
                    xml.GetElementsByTagName("NoSeiri")[0].InnerText);
                if (checkInfo)
                {
                    // 来店通知テーブルに登録する
                    int insert = serviceContext.C9L20101Srvice.CreateNonNotificationVehicleInfo(
                        xml.GetElementsByTagName("CdKaisya")[0].InnerText,
                        xml.GetElementsByTagName("CdTenpo")[0].InnerText,
                        "0", 
                        DateTime.ParseExact(xml.GetElementsByTagName("DdKenchi")[0].InnerText, FMT_DT, 
                            DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None),
                        new DateTime(0),
                        xml.GetElementsByTagName("NoRikush")[0].InnerText,
                        xml.GetElementsByTagName("NoSyasyu")[0].InnerText,
                        xml.GetElementsByTagName("NoGyotai")[0].InnerText,
                        xml.GetElementsByTagName("NoSeiri")[0].InnerText,
                        xml.GetElementsByTagName("CdKamera")[0].InnerText,
                        xml.GetElementsByTagName("KbSyasyu")[0].InnerText, 
                        "1",
                        "9",
                        null,
                        FUNCTION_ID,
                        FUNCTION_ID,
                        FUNCTION_ID,
                        FUNCTION_ID); 

                    // 登録に失敗
                    if(insert < 1)
                    {
                        resultCode = DATA_UPDATE_ERROR + NOTIFICATON_INSERT;
                        Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 非通知設定チェック 失敗");
                    }
                    // 処理を終了
                    return null;
                }

                // 来店中の車両のチェック
                Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 来店中の車両のチェック 開始");

                checkInfo = serviceContext.C9L20101Srvice.CheckVisitVehicleInfo(
                    xml.GetElementsByTagName("CdKaisya")[0].InnerText,
                    xml.GetElementsByTagName("CdTenpo")[0].InnerText,
                    "通知ID");//TODO 通知IDどうするか
                if (checkInfo)
                {
                    // 来店通知テーブルに登録する
                    int insert = serviceContext.C9L20101Srvice.CreateNonNotificationVehicleInfo(
                        xml.GetElementsByTagName("CdKaisya")[0].InnerText,
                        xml.GetElementsByTagName("CdTenpo")[0].InnerText,
                        "0",
                        DateTime.ParseExact(xml.GetElementsByTagName("DdKenchi")[0].InnerText, FMT_DT,
                            DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None),
                        new DateTime(0),
                        xml.GetElementsByTagName("NoRikush")[0].InnerText,
                        xml.GetElementsByTagName("NoSyasyu")[0].InnerText,
                        xml.GetElementsByTagName("NoGyotai")[0].InnerText,
                        xml.GetElementsByTagName("NoSeiri")[0].InnerText,
                        xml.GetElementsByTagName("CdKamera")[0].InnerText,
                        xml.GetElementsByTagName("KbSyasyu")[0].InnerText,
                        "2",
                        "9",
                        null,
                        FUNCTION_ID,
                        FUNCTION_ID,
                        FUNCTION_ID,
                        FUNCTION_ID);

                    // 登録に失敗
                    if (insert < 1)
                    {
                        resultCode = DATA_UPDATE_ERROR + NOTIFICATON_INSERT;
                        Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 来店中の車両のチェック 失敗");
                    }
                    // 処理を終了
                    return null;
                }
                // 来店予定情報を取得
                //Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 来店予定情報取得 開始");
                // 車両情報を取得
                //Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 車両情報取得 開始");
                // 顧客情報を取得
                //Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 顧客情報取得 開始");
                // eケアウォーニング情報を取得
                //Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] eケアウォーニング情報取得 開始");
                // 「来店通知」APIを用いて情報登録と各種通知
                //Log.Info("[" + DateTime.Now.ToString(FMT_DT) + "] 情報登録及び各種通知 開始");
            }
            catch (Exception e)
            {
                message = e.Message;
                Log.Error(e.Message);
            }
            finally
            {
                // 結果Xmlストリングビルダ
                sb.AppendLine("<Response>");
                sb.AppendLine("<Head>");
                sb.AppendLine(string.Format("<ReceivedDate>{0}</ReceivedDate>", 
                    startDt.ToString(FMT_DT)));
                sb.AppendLine(string.Format("<TransmissionDate>{0}</TransmissionDate>",
                    DateTime.Now.ToString(FMT_DT)));
                sb.AppendLine("</Head>");
                sb.AppendLine("<Detail>");
                sb.AppendLine(string.Format("<ResultCode>{0}</ResultCode>", resultCode));
                if (!string.IsNullOrEmpty(message))
                {
                    sb.AppendLine(string.Format("<Message>{0}</Message>", message));
                }
                sb.AppendLine("</Detail>");
                sb.AppendLine("</Response>");

                Log.Info("[" + DateTime.Now.ToString() + "] " + sb.ToString());
                Log.Info("[" + DateTime.Now.ToString() + "] ナンバー通知処理 終了");

                // 結果XMLをエビデンスフォルダに出力
                System.IO.StreamWriter evidence = new System.IO.StreamWriter(evidenceFileName + "_OUT.txt");
                evidence.Write(sb.ToString());
                evidence.Close();
            }
            return sb.ToString();
        }
        #endregion
    }
}
