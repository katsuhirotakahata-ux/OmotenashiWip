using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Lexus.Omotenashi.Common.Util;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using System.Runtime.CompilerServices;
using System.Configuration;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20130_顔認識受信IF
    /// </summary>
    class IC9L20130Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20130Service
    {
        #region コンストラクタ

        public IC9L20130Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
            l0ServiceContent = new L0ServiceContext("IC9L20130", this.ServiceContext);
        }

        #endregion

        #region プロパティ

        /// <summary>
        /// L0サービスコンテキスト
        /// </summary>
        private L0ServiceContext l0ServiceContent = null;

        /// <summary>
        /// 来店通知Entity
        /// </summary>
        private L0DbAccess.DTO.TVWL225TDTO notifyEntity;

        /// <summary>
        /// 車両基本Entity
        /// </summary>
        private TVWL011TDTO carEntity;

        /// <summary>
        /// 顧客基本Entity
        /// </summary>
        private L0DbAccess.DTO.TVWL010TDTO customerEntity;

        /// <summary>
        /// 来店予定EntityList
        /// </summary>
        private List<L0DbAccess.DTO.TVWL101TDTO> reservationEntityList;
        #endregion

        #region 公開定数

        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            public static readonly string TransmissionDate = "001";

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly string KaisyaCode = "002";

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string TenpoCode = "003";

            /// <summary>
            /// 顔登録ID
            /// </summary>
            public static readonly string IdKaoTouroku = "004";

            /// <summary>
            /// 顔画像ファイルベース名
            /// </summary>
            public static readonly string MjKaoImageBaseName = "005";

            /// <summary>
            /// 顔画像ファイル拡張子
            /// </summary>
            public static readonly string MjKaoImageExt = "006";

            /// <summary>
            /// カメラコード
            /// </summary>
            public static readonly string CameraCode = "007";

            /// <summary>
            /// グループID
            /// </summary>
            public static readonly string GroupId = "008";

            /// <summary>
            /// 照合スコア  2024/04/25 顔認証対応 ADD
            /// </summary>
            public static readonly string VerifyScore = "009";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "010";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            public static readonly int TransmissionDate = 19;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 顔登録ID
            /// </summary>
            public static readonly int IdKaoTouroku = 10;

            /// <summary>
            /// 顔画像ファイルベース名
            /// </summary>
            public static readonly int MjKaoImageBaseName = 128;

            /// <summary>
            /// 顔画像ファイル拡張子
            /// </summary>
            public static readonly int MjKaoImageExt = 5;

            /// <summary>
            /// カメラコード
            /// </summary>
            public static readonly int CameraCode = 10;

            /// <summary>
            /// グループID
            /// </summary>
            public static readonly int GroupId = 12;

            /// <summary>
            /// 照合スコア  2024/04/25 顔認証対応 ADD
            /// </summary>
            public static readonly int VerifyScore = 10;

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;
        }

        /// <summary>
        /// 処理結果の項目を識別するID
        /// </summary>
        public static class ResultId
        {
            /// <summary>
            /// 終了コード
            /// </summary>
            public static readonly int ResultCode = 0;

            /// <summary>
            /// メッセージ
            /// </summary>
            public static readonly int Message = 1;
        }

        /// <summary>
        /// DB更新内容
        /// </summary>
        public static class ItemUpdate
        {
            /// <summary>
            /// 状態区分：新規(比較用)
            /// </summary>
            public static readonly int numSinkiZyotaiKb = 0;

            /// <summary>
            /// 状態区分：登録済み(比較用)
            /// </summary>
            public static readonly int numTourokuZyotaiKb = 4;

            /// <summary>
            /// 状態区分：新規(更新用)
            /// </summary>
            public static readonly string mjSinkiZyotaiKb = "0";

            /// <summary>
            /// 状態区分：登録済み(更新用)
            /// </summary>
            public static readonly string mjTourokuZyotaiKb = "4";

            /// <summary>
            /// 状態区分：5:紐付け済(同一グループID)
            /// </summary>
            public static readonly string mjHimotsukezumiZyotaiKb = "5";

            /// <summary>
            /// 状態区分：8:非通知(更新用)
            /// </summary>
            public static readonly string mjHttZyotaiKb = "8";
        }

        /// <summary>
        /// DBの検索結果の取得箇所指定
        /// </summary>
        public static class ItemSelect
        {
            /// <summary>
            /// 検索結果の最初の行を指定
            /// </summary>
            public static readonly int numLineIndex = 0;
        }

        /// <summary>
        /// Push通知の内容
        /// </summary>
        public static class ItemPush
        {
            //新規/既存紐付無
            public static readonly string sinkiOrNolinkTutiId = "2220";

            //既存紐付有
            public static readonly string linkingTutiId = "2230";
        }

        /// <summary>
        /// エラー発生時の処理終了コード
        /// </summary>
        public static class ItemError
        {
            /// <summary>
            /// おもてなし_顧客基本のデータ存在エラー
            /// </summary>
            public static readonly string kokyakukihonError = "1101";

            /// <summary>
            /// 顧客関連性のデータ存在エラー
            /// </summary>
            public static readonly string kokyakukanrenError = "1102";

            /// <summary>
            /// 顔通知履歴のデータ登録エラー
            /// </summary>
            public static readonly string saveKaotutiError = "9001";

            /// <summary>
            /// おもてなし_顧客基本のデータ更新エラー
            /// </summary>
            public static readonly string updateKokyakukihonError = "9002";

            /// <summary>
            /// 来店_客リストのデータ登録エラー
            /// </summary>
            public static readonly string saveRaitenKyakulistError = "9003";

            /// <summary>
            /// 来店通知のデータ登録エラー
            /// </summary>
            public static readonly string saveRaitenTutiError = "9004";
        }

        /// <summary>
        /// エラー発生時の処理終了メッセージ
        /// </summary>
        public static class ItemErrorMessage
        {
            /// <summary>
            /// おもてなし_顧客基本のデータ存在エラー
            /// </summary>
            public static readonly string msgKokyakukihonError = "おもてなし_顧客基本_" + WebServiceUtil.ErrorTypeMessage.Existence;

            /// <summary>
            /// 顧客関連性のデータ存在エラー
            /// </summary>
            public static readonly string msgKokyakukanrenError = "顧客関連性_" + WebServiceUtil.ErrorTypeMessage.Existence;

            /// <summary>
            /// 顔通知履歴のデータ登録エラー
            /// </summary>
            public static readonly string msgSaveKaotutiError = "顔通知履歴_登録エラー";

            /// <summary>
            /// おもてなし_顧客基本のデータ更新エラー
            /// </summary>
            public static readonly string msgUpdateKokyakukihonError = "おもてなし_顧客基本_" + WebServiceUtil.ErrorTypeMessage.Update;

            /// <summary>
            /// 来店_客リストのデータ登録エラー
            /// </summary>
            public static readonly string msgSaveRaitenKyakulistError = "来店_客リスト_登録エラー";

            /// <summary>
            /// 来店通知のデータ登録エラー
            /// </summary>
            public static readonly string msgSaveRaitenTutiError = "来店通知_登録エラー";
        }

        /// <summary>
        /// 来店通知サービスエラーコード
        /// </summary>
        public static class NotifiVisitServiceErrorCd
        {
            /// <summary>
            /// 終了コード：データチェックエラー(来店通知)
            /// </summary>
            public const string ResultCodeCheckError_Notify = "1001";

            /// <summary>
            /// 終了コード：データチェックエラー(車両)
            /// </summary>
            public const string resultCodeCheckError_Vehicle = "1002";

            /// <summary>
            /// 終了コード：データチェックエラー(顧客)
            /// </summary>
            public const string resultCodeCheckError_Customer = "1003";

            /// <summary>
            /// 終了コード：データチェックエラー(徒歩フラグ)
            /// </summary>
            public const string resultCodeCheckError_FgToho = "1004";

            /// <summary>
            /// 終了コード：データチェックエラー(再来店フラグ)
            /// </summary>
            public const string resultCodeCheckError_FgSraiten = "1005";

            /// <summary>
            /// 終了コード：データチェックエラー(前回来店日時)
            /// </summary>
            public const string resultCodeCheckError_DtZraiten = "1006";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知)
            /// </summary>
            public const string resultCodeNotificationDbUpdate = "9001";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_車両)
            /// </summary>
            public const string resultCodeVehicleInfoDbUpdate = "9002";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_顧客)
            /// </summary>
            public const string resultCodeCustomerInfoDbUpdate = "9003";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_予定)
            /// </summary>
            public const string resultCodePlanInfoDbUpdate = "9004";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_eケア)
            /// </summary>
            public const string resultCodeEcareInfosDbUpdate = "9005";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_予約との紐づけ処理)
            /// </summary>
            public const string resultCodeConnectedResinfoDbUpdate = "9006";
        }

        /// <summary>
        /// 来店通知サービスエラーコード
        /// </summary>
        public static class NotifiVisitServiceErrorMessage
        {
            /// <summary>
            /// 終了コード：データチェックエラー(来店通知)
            /// </summary>
            public const string msgResultCodeCheckError_Notify = "データチェックエラー(来店通知)";

            /// <summary>
            /// 終了コード：データチェックエラー(車両)
            /// </summary>
            public const string msgResultCodeCheckError_Vehicle = "データチェックエラー(車両)";

            /// <summary>
            /// 終了コード：データチェックエラー(顧客)
            /// </summary>
            public const string msgResultCodeCheckError_Customer = "データチェックエラー(顧客)";

            /// <summary>
            /// 終了コード：データチェックエラー(徒歩フラグ)
            /// </summary>
            public const string msgResultCodeCheckError_FgToho = "データチェックエラー(徒歩フラグ)";

            /// <summary>
            /// 終了コード：データチェックエラー(再来店フラグ)
            /// </summary>
            public const string msgResultCodeCheckError_FgSraiten = "データチェックエラー(再来店フラグ)";

            /// <summary>
            /// 終了コード：データチェックエラー(前回来店日時)
            /// </summary>
            public const string msgResultCodeCheckError_DtZraiten = "データチェックエラー(前回来店日時)";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知)
            /// </summary>
            public const string msgResultCodeNotificationDbUpdate = "データ更新エラー(来店通知)";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_車両)
            /// </summary>
            public const string msgResultCodeVehicleInfoDbUpdate = "データ更新エラー(来店通知_車両)";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_顧客)
            /// </summary>
            public const string msgResultCodeCustomerInfoDbUpdate = "データ更新エラー(来店通知_顧客)";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_予定)
            /// </summary>
            public const string msgResultCodePlanInfoDbUpdate = "データ更新エラー(来店通知_予定)";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_eケア)
            /// </summary>
            public const string msgResultCodeEcareInfosDbUpdate = "データ更新エラー(来店通知_eケア)";

            /// <summary>
            /// 終了コード：データ更新エラー(来店通知_予約との紐づけ処理)
            /// </summary>
            public const string msgResultCodeConnectedResinfoDbUpdate = "データ更新エラー(来店通知_予約との紐づけ処理)";
        }

        /// <summary>
        /// 顔認証使用有無
        /// </summary>
        public static class FaceAuthenticatonKbn
        {
            /// <summary>
            /// 業務ブロックコード
            /// </summary>
            public static readonly string CdGmBlock = "L02";

            /// <summary>
            /// 設定値コード（予約あり車）
            /// </summary>
            public static readonly string CdReservationCarSetting = "0016";

            /// <summary>
            /// 設定値コード（予約あり徒歩）
            /// </summary>
            public static readonly string CdReservationTohoSetting = "0017";

            /// <summary>
            /// 設定値コード（予約なし車）
            /// </summary>
            public static readonly string CdNoReservationCarSetting = "0018";

            /// <summary>
            /// 設定値コード（予約なし徒歩）
            /// </summary>
            public static readonly string CdNoReservationTohoSetting = "0019";

            /// <summary>
            /// 顔認証有
            /// </summary>
            public static readonly string ON = "1";

            /// <summary>
            /// 顔認証無
            /// </summary>
            public static readonly string OFF = "0";
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="ret">処理結果のリスト</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20130ResponseXmlData CreateResponseXml(List<IC9L20130ResultData> ret, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20130ResponseXmlData createResponse = new IC9L20130ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20130ResponseXmlData.RootHead createRespHead = new IC9L20130ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラスに値をセット
            IC9L20130ResponseXmlData.RootDetail createRespDetail = new IC9L20130ResponseXmlData.RootDetail();
            createRespDetail.ResultInformationList = new List<IC9L20130ResponseXmlData.ResultInformation>();

            // リクエストの件数だけ結果をセットする
            foreach (IC9L20130ResultData info in ret)
            {
                createRespDetail.ResultInformationList.Add(new IC9L20130ResponseXmlData.ResultInformation()
                {
                    ResultCode = info.resultCode,
                    Message = info.resultMessage
                });
            }

            // Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            return createResponse;
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックし、
        /// データをDBに登録する
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>実行結果</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public List<IC9L20130ResultData> CheckAndSaveData(IC9L20130RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null
                || xmlData.Detail.KaoNinshoList == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // チェックの結果を保持
            List<IC9L20130ResultData> resultList = new List<IC9L20130ResultData>();

            // 送信日付をDateTime型に変換して変数に格納
            DateTime tutiDt = DateTime.Parse(xmlData.Head.TransmissionDate);
            //リクエストXMLの会社コード
            string kaisyaCd = string.Empty;
            //リクエストXMLの店舗コード
            string tenpoCd = string.Empty;
            // 顔認証情報のリストを取得
            List<IC9L20130RequestXmlData.RootKaoNinshoInformation> listInfo = new List<IC9L20130RequestXmlData.RootKaoNinshoInformation>();
            listInfo = xmlData.Detail.KaoNinshoList.KaoNinshoInformation.OrderBy(x => x.IdKaoTouroku).ThenByDescending(x => x.VerifyScore).ToList();  // 2024/04/25 顔認証対応 EDIT

            //通知ID:2200(新規/既存紐付無)のPush通知送信有無
            bool sinkiOrNolinkingPushFlg = false;
            //通知ID:2210(既存紐付有)のPush通知送信有無
            bool linkingPushFlg = false;

            // Requestの顔認証情報の件数だけチェックする
            foreach (IC9L20130RequestXmlData.RootKaoNinshoInformation info in listInfo)
            {
                // チェック結果
                IC9L20130ResultData result = new IC9L20130ResultData()
                {
                    resultCode = WebServiceUtil.Succeed,
                    resultMessage = string.Empty
                };

                try
                {
                    // 販売店コード
                    WebServiceUtil.CheckItemValue(info.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.OPTIONAL, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

                    // 会社コード
                    WebServiceUtil.CheckItemValue(info.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

                    // 店舗コード
                    WebServiceUtil.CheckItemValue(info.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

                    // 顔登録ID
                    WebServiceUtil.CheckItemValue(info.IdKaoTouroku, ItemID.IdKaoTouroku, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdKaoTouroku, WebServiceUtil.ValueType.NUMERIC);

                    // 顔画像ファイルベース名
                    WebServiceUtil.CheckItemValue(info.MjKaoImageBaseName, ItemID.MjKaoImageBaseName, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageBaseName, WebServiceUtil.ValueType.OTHER);

                    // 顔画像ファイル拡張子
                    WebServiceUtil.CheckItemValue(info.MjKaoImageExt, ItemID.MjKaoImageExt, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageExt, WebServiceUtil.ValueType.OTHER);

                    // カメラコード
                    WebServiceUtil.CheckItemValue(info.CameraCode, ItemID.CameraCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.CameraCode, WebServiceUtil.ValueType.OTHER);

                    // グループID
                    WebServiceUtil.CheckItemValue(info.GroupId, ItemID.GroupId, WebServiceUtil.ItemType.MANDATORY, ItemSize.GroupId, WebServiceUtil.ValueType.NUMERIC);

                    // 照合スコア  2024/04/25 顔認証対応 ADD
                    if(String.IsNullOrEmpty(info.VerifyScore))
                    {
                        info.VerifyScore = "0";
                    }
                    WebServiceUtil.CheckItemValue(info.VerifyScore, ItemID.VerifyScore, WebServiceUtil.ItemType.OPTIONAL, ItemSize.VerifyScore, WebServiceUtil.ValueType.NUMERIC);

                    // 販売店コードをコンテキストに設定する
                    string cdHanbaiten = string.IsNullOrEmpty(info.CdHanbaiten) ? ConfigurationManager.AppSettings["CD_HANBAITEN"] : info.CdHanbaiten;
                    this.ServiceContext.SetCdHanbaitenFunc(() => cdHanbaiten);
                    this.DbContext.SetCdHanbaitenFunc(() => cdHanbaiten);
                    l0ServiceContent.SetCdHanbaitenFunc(() => cdHanbaiten);

                    //Push通知用の会社コード
                    kaisyaCd = info.CdKaisya;
                    //Push通知用の店舗コード
                    tenpoCd = info.CdTenpo;
                    //顔通知ID(シーケンス)を取得する
                    decimal kaotutiCd =this.DbContext.IC9L20130Repository.GetSequence();
                    //顔登録IDを数字に変換
                    decimal kaoTourokuId = decimal.Parse(info.IdKaoTouroku);
                    //グループIDを数字に変換
                    decimal GroupId = decimal.Parse(info.GroupId);
                    //照合スコアを数字に変換
                    decimal VerifyScore = decimal.Parse(info.VerifyScore);
                    //状態区分を0:新規に設定
                    string zyotaiKb = ItemUpdate.mjSinkiZyotaiKb;
                    //顔登録IDが0(新規)以外だった場合、4(登録済み)を設定する
                    if (kaoTourokuId != ItemUpdate.numSinkiZyotaiKb)
                    {
                        zyotaiKb = ItemUpdate.mjTourokuZyotaiKb;
                    }
                    //来店通知APIの処理結果
                    var resultCode = "0";

                    // 設定値マスタ取得APIを使用して「顔認証使用有無フラグ」を取得する 2024/05/15 顔認証設定追加対応 ADD
                    L0ServiceContext l0ServiceContext = new L0ServiceContext(ProgramId, cdHanbaiten);
                    var l2Settings = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, FaceAuthenticatonKbn.CdGmBlock);
                    var reservationTohoSetting =l2Settings.FirstOrDefault(setting => setting.SettingCode == FaceAuthenticatonKbn.CdReservationTohoSetting);
                    var reservationCarSetting =l2Settings.FirstOrDefault(setting => setting.SettingCode == FaceAuthenticatonKbn.CdReservationCarSetting);
                    var noReservationTohoSetting =l2Settings.FirstOrDefault(setting => setting.SettingCode == FaceAuthenticatonKbn.CdNoReservationTohoSetting);
                    var noReservationCarSetting =l2Settings.FirstOrDefault(setting => setting.SettingCode == FaceAuthenticatonKbn.CdNoReservationCarSetting);

                    bool dtReservationTohoKaoRec = false;
                    bool dtReservationCarKaoRec = false;
                    bool dtNoReservationTohoKaoRec = false;
                    bool dtNoReservationCarKaoRec = false;

                    if (reservationTohoSetting != null && reservationTohoSetting.SettingValue == FaceAuthenticatonKbn.ON)
                    {
                        dtReservationTohoKaoRec = true;
                    }

                    if (reservationCarSetting != null && reservationCarSetting.SettingValue == FaceAuthenticatonKbn.ON)
                    {
                        dtReservationCarKaoRec = true;
                    }

                    if (noReservationTohoSetting != null && noReservationTohoSetting.SettingValue == FaceAuthenticatonKbn.ON)
                    {
                        dtNoReservationTohoKaoRec = true;
                    }

                    if (noReservationCarSetting != null && noReservationCarSetting.SettingValue == FaceAuthenticatonKbn.ON)
                    {
                        dtNoReservationCarKaoRec = true;
                    }

                    if (kaoTourokuId == decimal.Zero)
                    {
                        //リクエストXML．顔登録IDの設定値が0の場合
                        try
                        {
                            // 既に同一グループIDの顔情報が来店通知に紐づいている場合
                            // 状態区分=5:処理済(同一グループID)として顔通知履歴を作成する
                            if (this.DbContext.IC9L20130Repository.IsFaceChipAssignToVisitChip(GroupId))
                            {
                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.SameGroupProcessed, GroupId, VerifyScore);
                            }
                            else
                            {
                                //2017/03/02 仕様変更　削除済みチェック不要
                                //// 既に同一グループIDの顔情報が削除済みか
                                //if (this.DbContext.IC9L20130Repository.IsDeleted(kaisyaCd, tenpoCd, GroupId))
                                //{
                                //    // 削除済みの場合
                                //    // 状態区分=5:処理済(同一グループID)として顔通知履歴を作成する
                                //    CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.SameGroupProcessed, GroupId);
                                //}
                                //else
                                //{
                                // 未削除の場合
                                // 状態区分=5:処理済(同一グループID)として顔通知履歴を作成する
                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);

                                //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                sinkiOrNolinkingPushFlg = true;
                                //}
                            }
                        }
                        catch (Exception ex)
                        {
                            result.resultCode = ItemError.saveKaotutiError;
                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                            resultList.Add(result);
                            Log.Error(ex.Message);
                            continue;
                        }
                        resultList.Add(result);
                        continue;
                    }
                    else
                    {
                        //新規以外の顔情報の場合
                        //顔認証非通知設定を取得する
                        DataTable dtKaoHtt = this.DbContext.IC9L20130Repository.GetNonNotifFaceInfo(kaisyaCd, tenpoCd, kaoTourokuId);

                        //該当データが存在する場合
                        if (dtKaoHtt != null && dtKaoHtt.Rows.Count != 0)
                        {
                            try
                            {
                                TVWL229TDTO dto = new TVWL229TDTO();
                                CommonUtil.SetDTOValueFromDataTable(dto, dtKaoHtt);
                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.NonNotify, GroupId, VerifyScore);  // 2024/04/25 顔認証対応 EDIT
                                this.DbContext.IC9L20130Repository.UpdateNonNotifFaceInfo(kaotutiCd, dto.CdKaohtt);
                            }
                            catch (Exception ex)
                            {
                                result.resultCode = ItemError.saveKaotutiError;
                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                resultList.Add(result);
                                Log.Error(ex.Message);
                                continue;
                            }
                            resultList.Add(result);
                            // 通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                            // linkingPushFlg = true;
                            continue;
                        }
                        else
                        {
                            //該当データが存在しない場合
                            //おもてなし_顧客基本の取得
                            DataTable dtKokyakukihon = this.DbContext.IC9L20130Repository.GetKokyakuKihon(kaisyaCd, tenpoCd, kaoTourokuId);
                            //おもてなし_顧客基本に紐付くデータが存在する場合
                            if (dtKokyakukihon.Rows.Count > 0)
                            {
                                //おもてなし_顧客基本の該当データの行を取得
                                DataRow dtKokyakukihonRow = dtKokyakukihon.Rows[ItemSelect.numLineIndex];
                                // 顧客関連性
                                var dtKokyakuKnarensei = new DataTable();
                                // 来店通知
                                var dtRaitenTuti = new DataTable();
                                // 予約リスト
                                var resInfoList = new List<ReservationModel>();

                                // 車で来店しているか確認
                                var isVehicle = false;
                                var isKokyakukanrenSeiFirstIteration = true;

                                foreach (DataRow kokyakukihon in dtKokyakukihon.Rows)
                                {
                                    decimal tempKokyakuId = Convert.ToDecimal(kokyakukihon["CD_CSTMR"]);

                                    // 顧客関連性を取得
                                    var tempKokyakuKanrensei = this.DbContext.IC9L20130Repository.GetKokyakuKanrensei(tempKokyakuId);
                                    if (tempKokyakuKanrensei.Rows.Count == 0)
                                    {
                                        continue;
                                    }

                                    if (isKokyakukanrenSeiFirstIteration)
                                    {
                                        dtKokyakuKnarensei = tempKokyakuKanrensei.Clone();
                                        isKokyakukanrenSeiFirstIteration = false;
                                    }
                                    dtKokyakuKnarensei.ImportRow(tempKokyakuKanrensei.Rows[ItemSelect.numLineIndex]);

                                    foreach (DataRow kokyakukanrensei in tempKokyakuKanrensei.Rows)
                                    {
                                        // 車両Id取得
                                        decimal tempSyaryoId = Convert.ToDecimal(kokyakukanrensei["CD_VCL"]);

                                        // 既に車で来店しているか来店通知を取得
                                        dtRaitenTuti = this.DbContext.IC9L20130Repository.GetRaitenTuti(kaisyaCd, tenpoCd, tempSyaryoId, tempKokyakuId);

                                        // 既に車で来店していた場合、その来店チップの顧客情報で以降を処理
                                        if (dtRaitenTuti.Rows.Count > 0)
                                        {
                                            isVehicle = true;
                                            dtKokyakukihonRow = kokyakukihon;
                                            break;
                                        }
                                    }
                                    if (isVehicle) break;
                                }

                                // 顧客関連性ごとに当日の来店予定を取得
                                foreach (DataRow kokyakuKanrensei in dtKokyakuKnarensei.Rows)
                                {
                                    decimal tempKokyakuId = Convert.ToDecimal(kokyakuKanrensei["CD_CSTMR"]);

                                    // 当日の来店予定を取得
                                    var tempResInfo = GetRaitenYotei(kaisyaCd, tenpoCd, tempKokyakuId);
                                    if (tempResInfo.Count > 0)
                                    {
                                        resInfoList.AddRange(tempResInfo);
                                    }
                                }

                                // 車で来店していなかった場合、個人か法人で予約をしているか確認
                                if (!isVehicle)
                                {
                                    // 個人・法人ともに予約していた場合、予約時間が現在時刻に近い方の顧客情報で以降を処理
                                    if (resInfoList.Count > 1)
                                    {
                                        var nearestResInfoList = GetNearestResInfoList(resInfoList);
                                        if (nearestResInfoList.Count == 1)
                                        {
                                            dtKokyakukihonRow = dtKokyakukihon
                                                .AsEnumerable()
                                                .FirstOrDefault(row => row["CD_CSTMR"].ToString() == nearestResInfoList[0].CdCstmr);
                                        }
                                        else
                                        {
                                            dtKokyakukihonRow = GetLatestUpdateRow(dtKokyakukihon);
                                        }
                                    }
                                    // どちらかで予約していた場合、そちらの顧客情報で以降を処理
                                    else if (resInfoList.Count == 1)
                                    {
                                        var tempKokyakuId = resInfoList[0].CdCstmr;
                                        dtKokyakukihonRow = dtKokyakukihon
                                            .AsEnumerable()
                                            .FirstOrDefault(row => row["CD_CSTMR"].ToString() == tempKokyakuId);
                                    }
                                    // 個人・法人ともに予約していない場合、顧客基本の更新日時が新しい顧客情報で以降を処理
                                    else
                                    {
                                        dtKokyakukihonRow = GetLatestUpdateRow(dtKokyakukihon);
                                    }
                                }

                                // 該当顧客以外の顧客関連性を除外
                                var dtKokyakuKnarenseifiltered = dtKokyakuKnarensei.AsEnumerable()
                                    .Where(row => row["CD_CSTMR"].Equals(dtKokyakukihonRow["CD_CSTMR"]));

                                if (dtKokyakuKnarenseifiltered.Any())
                                {
                                    dtKokyakuKnarensei = dtKokyakuKnarenseifiltered.CopyToDataTable();
                                }
                                else
                                {
                                    // 空のテーブルにする
                                    dtKokyakuKnarensei.Clear();
                                }

                                // 該当顧客以外の予約リストを除外
                                resInfoList = resInfoList
                                    .Where(resInfo => resInfo.CdCstmr == dtKokyakukihonRow["CD_CSTMR"].ToString())
                                    .OrderBy(resInfo => resInfo.TmYotei)
                                    .ToList();

                                //該当データの顧客IDを保持
                                decimal kokyakuId = Convert.ToDecimal(dtKokyakukihonRow["CD_CSTMR"]);

                                //顧客関連性に紐付くデータが存在する場合
                                if (dtKokyakuKnarensei.Rows.Count > 0)
                                {
                                    //顧客関連の該当データの行を取得
                                    DataRow dtKokyakuKnarenseiRow = dtKokyakuKnarensei.Rows[ItemSelect.numLineIndex];
                                    //該当データの車両IDを保持
                                    decimal syaryoId = Convert.ToDecimal(dtKokyakuKnarenseiRow["CD_VCL"]);
                                    //該当データの顧客IDを保持する
                                    decimal KokyakuId = Convert.ToDecimal(dtKokyakuKnarenseiRow["CD_CSTMR"]);

                                    //来店通知に紐付くデータが存在する場合
                                    if (dtRaitenTuti.Rows.Count > 0)
                                    {
                                        decimal raitenTutiId = Convert.ToDecimal(dtRaitenTuti.Rows[ItemSelect.numLineIndex]["CD_RTT"]);
                                        //来店客リストを取得する	
                                        DataTable RaitenKyakuList = this.DbContext.IC9L20130Repository.GetRaitenKyakuList(raitenTutiId, GroupId);
                                        try
                                        {
                                            if ((resInfoList.Count > 0 && dtReservationCarKaoRec) || (resInfoList.Count == 0 && dtNoReservationCarKaoRec))
                                            {
                                                //顔通知履歴を作成する
                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                            }
                                            else
                                            {
                                                //顔通知履歴を作成する
                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered, GroupId, VerifyScore);
                                                sinkiOrNolinkingPushFlg = true;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            result.resultCode = ItemError.saveKaotutiError;
                                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                            resultList.Add(result);
                                            Log.Error(ex.Message);
                                            continue;
                                        }
                                        //※ 該当データが取得できる場合、終了コードへ「正常終了」を設定し次の繰り返しへ
                                        if (RaitenKyakuList.Rows.Count != 0)
                                        {
                                            result.resultCode = WebServiceUtil.Succeed;
                                            result.resultMessage = string.Empty;
                                            resultList.Add(result);

                                            //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                            linkingPushFlg = true;
                                            continue;
                                        }

                                        //おもてなし_顧客基本の更新と来店_客リストの登録を実施
                                        try
                                        {
                                            //おもてなし_顧客基本の更新
                                            if (UpdateKokyakuKihon(info, kaisyaCd, tenpoCd, kaoTourokuId) < 1)
                                            {
                                                //更新件数が0件の場合、9002：おもてなし_顧客基本_更新エラーとする
                                                result.resultCode = ItemError.updateKokyakukihonError;
                                                result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                                resultList.Add(result);
                                                continue;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            result.resultCode = ItemError.updateKokyakukihonError;
                                            result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                            resultList.Add(result);
                                            Log.Error(ex.Message);
                                            continue;
                                        }

                                        //顔認証を使用する場合のみ、来店_客リストの登録を実施
                                        if ((resInfoList.Count > 0 && dtReservationCarKaoRec) || (resInfoList.Count == 0 && dtNoReservationCarKaoRec))
                                        {
                                            //既にご本人様が来店済みか確認する	
                                            DataTable RaitenKyakuListPrincipal = this.DbContext.IC9L20130Repository.GetRaitenKyakuListPrincipal(raitenTutiId);
                                            if (RaitenKyakuListPrincipal.Rows.Count == 0)
                                            {
                                                try
                                                {
                                                    this.DbContext.Connection.Open();
                                                    using (DbTransaction tx = this.DbContext.Connection.BeginTransaction())
                                                    {
                                                        try
                                                        {
                                                            //来店通知の該当データの行を取得
                                                            DataRow dtRaitenTutiRow = dtRaitenTuti.Rows[ItemSelect.numLineIndex];
                                                            //来店_客リストの登録
                                                            this.DbContext.IC9L20130Repository.SaveRaitenKyakuList(
                                                                tx,
                                                                Convert.ToDecimal(dtRaitenTutiRow["CD_RTT"]),
                                                                kaotutiCd,
                                                                kokyakuId,
                                                                dtKokyakukihonRow.Field<string>("KN_OKYAKUSE"),
                                                                dtKokyakukihonRow.Field<string>("KN_OKYAKUME"),
                                                                dtKokyakukihonRow.Field<string>("KJ_OKYAKUM"),
                                                                dtKokyakuKnarenseiRow.Field<string>("KB_ZOKUGARA"));
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            tx.Rollback();
                                                            result.resultCode = ItemError.saveRaitenKyakulistError;
                                                            result.resultMessage = ItemErrorMessage.msgSaveRaitenKyakulistError;
                                                            resultList.Add(result);
                                                            Log.Error(ex.Message);
                                                            continue;
                                                        }
                                                        //更新と登録が正常終了した場合はコミットする
                                                        tx.Commit();

                                                        //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                        linkingPushFlg = true;
                                                    }
                                                }
                                                finally
                                                {
                                                    this.DbContext.Connection.Close();
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //2024/08 徒歩来店対応
                                        if ((resInfoList.Count > 0 && dtReservationTohoKaoRec) || (resInfoList.Count == 0 && dtNoReservationTohoKaoRec))
                                        {
                                            // 来店予定がある場合
                                            if (resInfoList.Count > 0)
                                            {
                                                // 来店予定EntityList設定
                                                SetReservationEntityList(resInfoList);
                                            }

                                            // 顧客Entity設定
                                            customerEntity = l0ServiceContext.NotifyVisitInfomationService.GetCustomerInfo(kokyakuId);
                                            // 車両Entity設定
                                            //syaryoId = Convert.ToDecimal(resInfoList.FirstOrDefault(x => x.CdVcl != null).CdVcl);
                                            carEntity = l0ServiceContext.NotifyVisitInfomationService.GetCarInfo(syaryoId, kokyakuId);
                                            // 来店通知エEntity設定
                                            SetNotifyEntity(kaisyaCd, tenpoCd, tutiDt);
                                            // 来店状況判定
                                            DataTable raitenCheck = l0ServiceContext.NotifyVisitInfomationService.GetRaitenStatusInfo(kaisyaCd, tenpoCd, syaryoId, kokyakuId);
                                            notifyEntity.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit;
                                            DateTime dtZraiten;
                                            if (raitenCheck != null && raitenCheck.Rows.Count > 0)
                                            {
                                                if (DateTime.TryParse(raitenCheck.Rows[0]["DT_ZRITEN"].ToString(), out dtZraiten))
                                                {
                                                    notifyEntity.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.VisitAgain;
                                                    notifyEntity.DtZraiten = dtZraiten;
                                                }
                                            }

                                            try
                                            {
                                                // 来店通知API呼び出し
                                                resultCode = l0ServiceContext.NotifyVisitService.Notify(new NotifyVisitInfo()
                                                {
                                                    Notification = notifyEntity,
                                                    VehicleInfo = carEntity,
                                                    CustomerInfo = customerEntity,
                                                    PlanInfoList = reservationEntityList,
                                                    FgToho = L2Constant.TVWL225TConst.FG_TOHO.WalkIn,
                                                    FgSraiten = notifyEntity.FgSraiten,
                                                    DtZraiten = notifyEntity.FgSraiten == L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit ? null : notifyEntity.DtZraiten
                                                });

                                                if (resultCode != WebServiceUtil.Succeed)
                                                {
                                                    string errMsg = SetRaitenTutiErrMsg(resultCode);
                                                    result.resultCode = ItemError.saveRaitenTutiError;
                                                    result.resultMessage = ItemErrorMessage.msgSaveRaitenTutiError;
                                                    resultList.Add(result);
                                                    Log.Error(errMsg);
                                                    continue;
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                result.resultCode = ItemError.saveRaitenTutiError;
                                                result.resultMessage = ItemErrorMessage.msgSaveRaitenTutiError;
                                                resultList.Add(result);
                                                Log.Error(ex.Message);
                                                continue;
                                            }

                                            //来店通知の取得
                                            dtRaitenTuti = this.DbContext.IC9L20130Repository.GetRaitenTuti(kaisyaCd, tenpoCd, syaryoId, KokyakuId);
                                            try
                                            {
                                                this.DbContext.Connection.Open();
                                                using (DbTransaction tx = this.DbContext.Connection.BeginTransaction())
                                                {
                                                    try
                                                    {
                                                        //来店通知の該当データの行を取得
                                                        DataRow dtRaitenTutiRow = dtRaitenTuti.Rows[ItemSelect.numLineIndex];
                                                        //来店_客リストの登録
                                                        this.DbContext.IC9L20130Repository.SaveRaitenKyakuList(
                                                            tx,
                                                            Convert.ToDecimal(dtRaitenTutiRow["CD_RTT"]),
                                                            kaotutiCd,
                                                            kokyakuId,
                                                            dtKokyakukihonRow.Field<string>("KN_OKYAKUSE"),
                                                            dtKokyakukihonRow.Field<string>("KN_OKYAKUME"),
                                                            dtKokyakukihonRow.Field<string>("KJ_OKYAKUM"),
                                                            dtKokyakuKnarenseiRow.Field<string>("KB_ZOKUGARA"));
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        tx.Rollback();
                                                        result.resultCode = ItemError.saveRaitenKyakulistError;
                                                        result.resultMessage = ItemErrorMessage.msgSaveRaitenKyakulistError;
                                                        resultList.Add(result);
                                                        Log.Error(ex.Message);
                                                        continue;
                                                    }
                                                    //更新と登録が正常終了した場合はコミットする
                                                    tx.Commit();

                                                    //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                    linkingPushFlg = true;
                                                }
                                            }
                                            finally
                                            {
                                                this.DbContext.Connection.Close();
                                            }

                                            try
                                            {
                                                //顔通知履歴を作成する
                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                            }
                                            catch (Exception ex)
                                            {
                                                result.resultCode = ItemError.saveKaotutiError;
                                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                resultList.Add(result);
                                                Log.Error(ex.Message);
                                                continue;
                                            }
                                            //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                            linkingPushFlg = true;
                                        }
                                        else
                                        {
                                            try
                                            {
                                                //顔通知履歴を作成する
                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered, GroupId, VerifyScore);  // 2024/04/25 顔認証対応 EDIT
                                            }
                                            catch (Exception ex)
                                            {
                                                result.resultCode = ItemError.saveKaotutiError;
                                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                resultList.Add(result);
                                                Log.Error(ex.Message);
                                                continue;
                                            }
                                            //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                            sinkiOrNolinkingPushFlg = true;
                                        }

                                        try
                                        {
                                            //おもてなし_顧客基本の更新
                                            if (UpdateKokyakuKihon(info, kaisyaCd, tenpoCd, kaoTourokuId) < 1)
                                            {
                                                //更新件数が0件の場合、9002：おもてなし_顧客基本_更新エラーとする
                                                result.resultCode = ItemError.updateKokyakukihonError;
                                                result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                                resultList.Add(result);
                                                continue;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            result.resultCode = ItemError.updateKokyakukihonError;
                                            result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                            resultList.Add(result);
                                            Log.Error(ex.Message);
                                            continue;
                                        }
                                    }
                                }
                                //顧客関連性の取得に失敗した場合は「顧客関連性_存在エラー」とする
                                else
                                {
                                    try
                                    {
                                        //顔通知履歴を作成する
                                        CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered, GroupId, VerifyScore);  // 2024/04/25 顔認証対応 EDIT
                                    }
                                    catch (Exception ex)
                                    {
                                        result.resultCode = ItemError.saveKaotutiError;
                                        result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                        resultList.Add(result);
                                        Log.Error(ex.Message);
                                        continue;
                                    }
                                    try
                                    {
                                        //おもてなし_顧客基本の更新
                                        if (UpdateKokyakuKihon(info, kaisyaCd, tenpoCd, kaoTourokuId) < 1)
                                        {
                                            //更新件数が0件の場合、9002：おもてなし_顧客基本_更新エラーとする
                                            result.resultCode = ItemError.updateKokyakukihonError;
                                            result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                            resultList.Add(result);
                                            continue;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        result.resultCode = ItemError.updateKokyakukihonError;
                                        result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                        resultList.Add(result);
                                        Log.Error(ex.Message);
                                        continue;
                                    }

                                    result.resultCode = ItemError.kokyakukanrenError;
                                    result.resultMessage = ItemErrorMessage.msgKokyakukanrenError;
                                }
                            }
                            //おもてなし_顧客基本の取得に失敗した場合
                            else
                            {
                                // 2024/04/25 顔認証対応 EDIT START
                                //顧客関連顔情報を取得する
                                DataTable dtKokyakuKanrenKao = this.DbContext.IC9L20130Repository.GetKokyakuKanrenKaoInfo(kaoTourokuId);
                                //顧客関連顔情報に紐付くデータが存在する場合
                                if (dtKokyakuKanrenKao.Rows.Count > 0)
                                {
                                    //顧客関連顔情報の該当データの行を取得
                                    DataRow dtKokyakuKanrenKaoRow = dtKokyakuKanrenKao.Rows[ItemSelect.numLineIndex];

                                    // 顧客関連性
                                    var dtKokyakuKnarensei = new DataTable();
                                    // 来店通知
                                    var dtRaitenTuti = new DataTable();
                                    // 予約リスト
                                    var resInfoList = new List<ReservationModel>();

                                    // 車で来店しているか確認
                                    var isVehicle = false;
                                    var isKokyakukanrenSeiFirstIteration = true;

                                    foreach (DataRow kokyakuKanrenKao in dtKokyakuKanrenKao.Rows)
                                    {
                                        decimal tempKokyakuId = Convert.ToDecimal(kokyakuKanrenKao["CD_CSTMR"]);

                                        // 顧客関連性を取得
                                        DataTable tempDtKokyakuKnarensei = this.DbContext.IC9L20130Repository.GetKokyakuKanrensei(tempKokyakuId);
                                        if (tempDtKokyakuKnarensei.Rows.Count == 0)
                                        {
                                            continue;
                                        }

                                        if (isKokyakukanrenSeiFirstIteration)
                                        {
                                            dtKokyakuKnarensei = tempDtKokyakuKnarensei.Clone();
                                            isKokyakukanrenSeiFirstIteration = false;
                                        }
                                        dtKokyakuKnarensei.ImportRow(tempDtKokyakuKnarensei.Rows[ItemSelect.numLineIndex]);

                                        foreach(DataRow kokyakukanrensei in tempDtKokyakuKnarensei.Rows)
                                        {
                                            // 車両Id取得
                                            decimal tempSyaryoId = Convert.ToDecimal(kokyakukanrensei["CD_VCL"]);

                                            // 既に車で来店しているか来店通知を取得
                                            dtRaitenTuti = this.DbContext.IC9L20130Repository.GetRaitenTuti(kaisyaCd, tenpoCd, tempSyaryoId, tempKokyakuId);

                                            // 既に車で来店していた場合、その来店チップの顧客情報で以降を処理
                                            if (dtRaitenTuti.Rows.Count > 0)
                                            {
                                                isVehicle = true;
                                                dtKokyakuKanrenKaoRow = kokyakuKanrenKao;
                                                break;
                                            }
                                        }
                                        if (isVehicle) break;
                                    }

                                    foreach (DataRow kokyakuKanrenKao in dtKokyakuKanrenKao.Rows)
                                    {
                                        decimal tempKokyakuId = Convert.ToDecimal(kokyakuKanrenKao["CD_CSTMR"]);

                                        // 当日の来店予定を取得
                                        var tempResInfo = GetRaitenYotei(kaisyaCd, tenpoCd, tempKokyakuId);
                                        if (tempResInfo.Count > 0)
                                        {
                                            resInfoList.AddRange(tempResInfo);
                                        }
                                    }

                                    // 車で来店していなかった場合、個人か法人かで予約をしているか確認
                                    if (!isVehicle)
                                    {
                                        // 顧客関連顔情報に紐づく顧客基本を取得
                                        var dtKokyakukihonList = new DataTable();
                                        bool isFirstIteration = true;

                                        foreach (DataRow kokyakukanrenKao in dtKokyakuKanrenKao.Rows)
                                        {
                                            var tempRow = this.DbContext.IC9L20130Repository.GetKokyakuKihon(kaisyaCd, tenpoCd, kaoTourokuId, Convert.ToDecimal(kokyakukanrenKao["CD_CSTMR"]));
                                            if (isFirstIteration)
                                            {
                                                dtKokyakukihonList = tempRow.Clone();
                                                isFirstIteration = false;
                                            }
                                            if (tempRow.Rows.Count != 0)
                                            {
                                                dtKokyakukihonList.ImportRow(tempRow.Rows[0]);
                                            }
                                        }

                                        // 顧客基本が複数取得できた場合
                                        if (dtKokyakukihonList.Rows.Count > 1) {

                                            // 個人・法人ともに予約していた場合、予約時間が現在時刻に近い方の顧客情報で以降を処理
                                            if (resInfoList.Count > 1)
                                            {
                                                var nearestResInfoList = GetNearestResInfoList(resInfoList);
                                                if (nearestResInfoList.Count == 1)
                                                {
                                                    dtKokyakuKanrenKaoRow = dtKokyakuKanrenKao
                                                        .AsEnumerable()
                                                        .FirstOrDefault(row => row["CD_CSTMR"].ToString() == nearestResInfoList[0].CdCstmr);
                                                }
                                                else
                                                {
                                                    var latestUpdateKokyakukihonRow = GetLatestUpdateRow(dtKokyakukihonList);
                                                    dtKokyakuKanrenKaoRow = dtKokyakuKanrenKao
                                                        .AsEnumerable()
                                                        .FirstOrDefault(row => row["CD_CSTMR"].ToString() == latestUpdateKokyakukihonRow["CD_CSTMR"].ToString());
                                                }
                                            }
                                            // どちらかで予約していた場合、そちらの顧客情報で以降を処理
                                            else if (resInfoList.Count == 1)
                                            {
                                                var tempKokyakuId = resInfoList[0].CdCstmr;
                                                dtKokyakuKanrenKaoRow = dtKokyakuKanrenKao
                                                    .AsEnumerable()
                                                    .FirstOrDefault(row => row["CD_CSTMR"].ToString() == tempKokyakuId);
                                            }
                                            // 個人・法人ともに予約していない場合、顧客基本の更新日時が新しい顧客情報で以降を処理
                                            else
                                            {
                                                var latestUpdateKokyakukihonRow = GetLatestUpdateRow(dtKokyakukihonList);
                                                dtKokyakuKanrenKaoRow = dtKokyakuKanrenKao
                                                    .AsEnumerable()
                                                    .FirstOrDefault(row => row["CD_CSTMR"].ToString() == latestUpdateKokyakukihonRow["CD_CSTMR"].ToString());
                                            }
                                        }
                                    }

                                    // 該当顧客以外の顧客関連性を除外
                                    var dtKokyakuKnarenseifiltered = dtKokyakuKnarensei.AsEnumerable()
                                        .Where(row => row["CD_CSTMR"].Equals(dtKokyakuKanrenKaoRow["CD_CSTMR"]));

                                    if (dtKokyakuKnarenseifiltered.Any())
                                    {
                                        dtKokyakuKnarensei = dtKokyakuKnarenseifiltered.CopyToDataTable();
                                    }
                                    else
                                    {
                                        // 空のテーブルにする
                                        dtKokyakuKnarensei.Clear();
                                    }

                                    // 該当顧客以外の予約リストを除外
                                    resInfoList = resInfoList
                                        .Where(resInfo => resInfo.CdCstmr == dtKokyakuKanrenKaoRow["CD_CSTMR"].ToString())
                                        .OrderBy(resInfo => resInfo.TmYotei)
                                        .ToList();

                                    //該当データの顧客ID、続柄区分を保持
                                    decimal kokyakuId = Convert.ToDecimal(dtKokyakuKanrenKaoRow["CD_CSTMR"]);
                                    string zokugaraKb = Convert.ToString(dtKokyakuKanrenKaoRow["KB_ZOKUGARA"]);

                                    //顧客関連性に紐付くデータが存在する場合
                                    if (dtKokyakuKnarensei.Rows.Count > 0)
                                    {
                                        //顧客関連の該当データの行を取得
                                        DataRow dtKokyakuKnarenseiRow = dtKokyakuKnarensei.Rows[ItemSelect.numLineIndex];
                                        //該当データの車両IDを保持
                                        decimal syaryoId = Convert.ToDecimal(dtKokyakuKnarenseiRow["CD_VCL"]);
                                        //該当データの顧客IDを保持する
                                        decimal KokyakuId = Convert.ToDecimal(dtKokyakuKnarenseiRow["CD_CSTMR"]);
                                        //来店通知に紐付くデータが存在する場合
                                        if (dtRaitenTuti.Rows.Count > 0)
                                        {
                                            decimal raitenTutiId = Convert.ToDecimal(dtRaitenTuti.Rows[ItemSelect.numLineIndex]["CD_RTT"]);
                                            //来店客リストを取得する	
                                            DataTable RaitenKyakuList = this.DbContext.IC9L20130Repository.GetRaitenKyakuList(raitenTutiId, GroupId);
                                            //※ 該当データが取得できる場合、終了コードへ「正常終了」を設定し次の繰り返しへ
                                            if (RaitenKyakuList.Rows.Count != 0)
                                            {
                                                try
                                                {
                                                    //顔通知履歴を作成する
                                                    CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                                }
                                                catch (Exception ex)
                                                {
                                                    result.resultCode = ItemError.saveKaotutiError;
                                                    result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                    resultList.Add(result);
                                                    Log.Error(ex.Message);
                                                    continue;
                                                }

                                                result.resultCode = WebServiceUtil.Succeed;
                                                result.resultMessage = string.Empty;
                                                resultList.Add(result);

                                                //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                linkingPushFlg = true;
                                                continue;
                                            }
                                            else
                                            {
                                                //既にご本人様が来店済みか確認する	
                                                DataTable RaitenKyakuListPrincipal = this.DbContext.IC9L20130Repository.GetRaitenKyakuListPrincipal(raitenTutiId);
                                                if (RaitenKyakuListPrincipal.Rows.Count > 0)
                                                {
                                                    // お連れ様として登録
                                                    if (zokugaraKb != L2Constant.TVWL246TConst.KB_ZOKUGARA.Principal)
                                                    {
                                                        var isToho = dtRaitenTuti.Rows[ItemSelect.numLineIndex]["FG_TOHO"] == null ? "0" : dtRaitenTuti.Rows[ItemSelect.numLineIndex]["FG_TOHO"].ToString();
                                                        var isYotei = dtRaitenTuti.Rows[ItemSelect.numLineIndex]["FG_YOTEI"] == null ? "0" : dtRaitenTuti.Rows[ItemSelect.numLineIndex]["FG_YOTEI"].ToString();
                                                        if (
                                                            (isToho == "0" && isYotei == "1" && dtReservationCarKaoRec) || (isToho == "0" && isYotei == "0" && dtNoReservationCarKaoRec) ||
                                                            (isToho == "1" && isYotei == "1" && dtReservationTohoKaoRec) || (isToho == "1" && isYotei == "0" && dtNoReservationTohoKaoRec)
                                                            )
                                                        {
                                                            //来店_客リストの登録を実施
                                                            try
                                                            {
                                                                this.DbContext.Connection.Open();
                                                                using (DbTransaction tx = this.DbContext.Connection.BeginTransaction())
                                                                {
                                                                    try
                                                                    {
                                                                        //来店通知の該当データの行を取得
                                                                        DataRow dtRaitenTutiRow = dtRaitenTuti.Rows[ItemSelect.numLineIndex];
                                                                        //来店_客リストの登録
                                                                        this.DbContext.IC9L20130Repository.SaveRaitenKyakuList(
                                                                            tx,
                                                                            Convert.ToDecimal(dtRaitenTutiRow["CD_RTT"]),
                                                                            kaotutiCd,
                                                                            kokyakuId,
                                                                            null,
                                                                            null,
                                                                            null,
                                                                            zokugaraKb);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        tx.Rollback();
                                                                        result.resultCode = ItemError.saveRaitenKyakulistError;
                                                                        result.resultMessage = ItemErrorMessage.msgSaveRaitenKyakulistError;
                                                                        resultList.Add(result);
                                                                        Log.Error(ex.Message);
                                                                        continue;
                                                                    }

                                                                    //顔通知履歴を作成する
                                                                    try
                                                                    {
                                                                        CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        result.resultCode = ItemError.saveKaotutiError;
                                                                        result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                                        resultList.Add(result);
                                                                        Log.Error(ex.Message);
                                                                        continue;
                                                                    }

                                                                    //更新と登録が正常終了した場合はコミットする
                                                                    tx.Commit();

                                                                    //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                                    linkingPushFlg = true;
                                                                }
                                                            }
                                                            finally
                                                            {
                                                                this.DbContext.Connection.Close();
                                                            }

                                                        }
                                                        else
                                                        {
                                                            //顔通知履歴を作成する
                                                            try
                                                            {
                                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                result.resultCode = ItemError.saveKaotutiError;
                                                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                                resultList.Add(result);
                                                                Log.Error(ex.Message);
                                                                continue;
                                                            }
                                                            sinkiOrNolinkingPushFlg = true;
                                                        }
                                                    }
                                                    // 本人だった場合は登録完了
                                                    else
                                                    {
                                                        //顔通知履歴を作成する
                                                        try
                                                        {
                                                            CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            result.resultCode = ItemError.saveKaotutiError;
                                                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                            resultList.Add(result);
                                                            Log.Error(ex.Message);
                                                            continue;
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    if ((resInfoList.Count > 0 && dtReservationCarKaoRec) || (resInfoList.Count == 0 && dtNoReservationCarKaoRec))
                                                    {
                                                        // 本人として登録
                                                        if (zokugaraKb == L2Constant.TVWL246TConst.KB_ZOKUGARA.Principal)
                                                        {
                                                            //顔通知履歴を作成する
                                                            try
                                                            {
                                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                result.resultCode = ItemError.saveKaotutiError;
                                                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                                resultList.Add(result);
                                                                Log.Error(ex.Message);
                                                                continue;
                                                            }
                                                            //来店_客リストの登録を実施
                                                            try
                                                            {
                                                                this.DbContext.Connection.Open();
                                                                using (DbTransaction tx = this.DbContext.Connection.BeginTransaction())
                                                                {
                                                                    try
                                                                    {
                                                                        //来店通知の該当データの行を取得
                                                                        DataRow dtRaitenTutiRow = dtRaitenTuti.Rows[ItemSelect.numLineIndex];
                                                                        //来店_客リストの登録
                                                                        this.DbContext.IC9L20130Repository.SaveRaitenKyakuList(
                                                                            tx,
                                                                            Convert.ToDecimal(dtRaitenTutiRow["CD_RTT"]),
                                                                            kaotutiCd,
                                                                            kokyakuId,
                                                                            null,
                                                                            null,
                                                                            null,
                                                                            zokugaraKb);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        tx.Rollback();
                                                                        result.resultCode = ItemError.saveRaitenKyakulistError;
                                                                        result.resultMessage = ItemErrorMessage.msgSaveRaitenKyakulistError;
                                                                        resultList.Add(result);
                                                                        Log.Error(ex.Message);
                                                                        continue;
                                                                    }
                                                                    //更新と登録が正常終了した場合はコミットする
                                                                    tx.Commit();

                                                                    //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                                    linkingPushFlg = true;
                                                                }
                                                            }
                                                            finally
                                                            {
                                                                this.DbContext.Connection.Close();
                                                            }

                                                        }
                                                        // 本人が未来店なので新規として登録
                                                        else
                                                        {
                                                            //顔通知履歴を作成する
                                                            try
                                                            {
                                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                result.resultCode = ItemError.saveKaotutiError;
                                                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                                resultList.Add(result);
                                                                Log.Error(ex.Message);
                                                                continue;
                                                            }
                                                            sinkiOrNolinkingPushFlg = true;
                                                        }

                                                    }
                                                    else
                                                    {
                                                        //顔通知履歴を作成する
                                                        try
                                                        {
                                                            CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            result.resultCode = ItemError.saveKaotutiError;
                                                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                            resultList.Add(result);
                                                            Log.Error(ex.Message);
                                                            continue;
                                                        }
                                                        sinkiOrNolinkingPushFlg = true;
                                                    }
                                                }
                                            }
                                        }
                                        else if ((resInfoList.Count > 0 && dtReservationTohoKaoRec) || (resInfoList.Count == 0 && dtNoReservationTohoKaoRec))
                                        {
                                            //2024/07　徒歩来店対応
                                            if (zokugaraKb == L2Constant.TVWL246TConst.KB_ZOKUGARA.Principal)
                                            {
                                                // 当日来店予定がある場合
                                                if (resInfoList.Count > 0)
                                                {
                                                    // 来店予定EntityList設定
                                                    SetReservationEntityList(resInfoList);
                                                }

                                                // 顧客Entity設定
                                                customerEntity = l0ServiceContext.NotifyVisitInfomationService.GetCustomerInfo(kokyakuId);

                                                // 車両Entity設定
                                                //syaryoId = Convert.ToDecimal(resInfoList.FirstOrDefault(x => x.CdVcl != null).CdVcl);
                                                carEntity = l0ServiceContext.NotifyVisitInfomationService.GetCarInfo(syaryoId, kokyakuId);

                                                // 来店通知Entity設定
                                                SetNotifyEntity(kaisyaCd, tenpoCd, tutiDt);

                                                // 来店状況判定
                                                DataTable raitenCheck = l0ServiceContext.NotifyVisitInfomationService.GetRaitenStatusInfo(kaisyaCd, tenpoCd, syaryoId, kokyakuId);
                                                notifyEntity.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit;
                                                DateTime dtZraiten;
                                                if (raitenCheck != null && raitenCheck.Rows.Count > 0)
                                                {
                                                    if (DateTime.TryParse(raitenCheck.Rows[0]["DT_ZRITEN"].ToString(), out dtZraiten))
                                                    {
                                                        notifyEntity.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.VisitAgain;
                                                        notifyEntity.DtZraiten = dtZraiten;
                                                    }
                                                }

                                                try
                                                {
                                                    // 来店通知API呼び出し
                                                    resultCode = l0ServiceContext.NotifyVisitService.Notify(new NotifyVisitInfo()
                                                    {
                                                        Notification = notifyEntity,
                                                        VehicleInfo = carEntity,
                                                        CustomerInfo = customerEntity,
                                                        PlanInfoList = reservationEntityList,
                                                        FgToho = L2Constant.TVWL225TConst.FG_TOHO.WalkIn,
                                                        FgSraiten = notifyEntity.FgSraiten,
                                                        DtZraiten = notifyEntity.FgSraiten == L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit ? null : notifyEntity.DtZraiten
                                                    });

                                                    if (resultCode != WebServiceUtil.Succeed)
                                                    {
                                                        string errMsg = SetRaitenTutiErrMsg(resultCode);
                                                        result.resultCode = ItemError.saveRaitenTutiError;
                                                        result.resultMessage = ItemErrorMessage.msgSaveRaitenTutiError;
                                                        resultList.Add(result);
                                                        Log.Error(errMsg);
                                                        continue;
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    result.resultCode = ItemError.saveRaitenTutiError;
                                                    result.resultMessage = ItemErrorMessage.msgSaveRaitenTutiError;
                                                    resultList.Add(result);
                                                    Log.Error(ex.Message);
                                                    continue;
                                                }

                                                //来店通知の取得
                                                dtRaitenTuti = this.DbContext.IC9L20130Repository.GetRaitenTuti(kaisyaCd, tenpoCd, syaryoId, KokyakuId);
                                                try
                                                {
                                                    this.DbContext.Connection.Open();
                                                    using (DbTransaction tx = this.DbContext.Connection.BeginTransaction())
                                                    {
                                                        try
                                                        {
                                                            //来店通知の該当データの行を取得
                                                            var dtRaitenTutiRow = dtRaitenTuti.Rows[ItemSelect.numLineIndex];
                                                            //来店_客リストの登録
                                                            this.DbContext.IC9L20130Repository.SaveRaitenKyakuList(
                                                                tx,
                                                                Convert.ToDecimal(dtRaitenTutiRow["CD_RTT"]),
                                                                kaotutiCd,
                                                                kokyakuId,
                                                                customerEntity.KnOkyakuse,
                                                                customerEntity.KnOkyakuse,
                                                                customerEntity.KjOkyakum,
                                                                zokugaraKb);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            tx.Rollback();
                                                            result.resultCode = ItemError.saveRaitenKyakulistError;
                                                            result.resultMessage = ItemErrorMessage.msgSaveRaitenKyakulistError;
                                                            resultList.Add(result);
                                                            Log.Error(ex.Message);
                                                            continue;
                                                        }
                                                        //更新と登録が正常終了した場合はコミットする
                                                        tx.Commit();

                                                        //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                        linkingPushFlg = true;
                                                    }
                                                }
                                                finally
                                                {
                                                    this.DbContext.Connection.Close();
                                                }

                                                try
                                                {
                                                    //顔通知履歴を作成する
                                                    CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                                }
                                                catch (Exception ex)
                                                {
                                                    result.resultCode = ItemError.saveKaotutiError;
                                                    result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                    resultList.Add(result);
                                                    Log.Error(ex.Message);
                                                    continue;
                                                }

                                                //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                linkingPushFlg = true;

                                            }
                                            else
                                            {
                                                //リクエストXML．顔登録IDの設定値が0以外で来店通知が存在しない場合は、状態区分新規で作成するの場合
                                                try
                                                {
                                                    CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                                }
                                                catch (Exception ex)
                                                {
                                                    result.resultCode = ItemError.saveKaotutiError;
                                                    result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                    resultList.Add(result);
                                                    Log.Error(ex.Message);
                                                    continue;
                                                }

                                                resultList.Add(result);
                                                //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                                sinkiOrNolinkingPushFlg = true;
                                                continue;
                                            }
                                        }
                                        else
                                        {
                                            //リクエストXML．顔登録IDの設定値が0以外でおもてなし顧客が存在しない場合は、状態区分新規で作成するの場合
                                            try
                                            {
                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                            }
                                            catch (Exception ex)
                                            {
                                                result.resultCode = ItemError.saveKaotutiError;
                                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                resultList.Add(result);
                                                Log.Error(ex.Message);
                                                continue;
                                            }

                                            resultList.Add(result);
                                            //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                            sinkiOrNolinkingPushFlg = true;
                                            continue;
                                        }
                                    }
                                    else
                                    {
                                        //リクエストXML．顔登録IDの設定値が0以外で顧客関連性が存在しない場合は、状態区分新規で作成するの場合
                                        try
                                        {
                                            CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                        }
                                        catch (Exception ex)
                                        {
                                            result.resultCode = ItemError.saveKaotutiError;
                                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                            resultList.Add(result);
                                            Log.Error(ex.Message);
                                            continue;
                                        }

                                        resultList.Add(result);
                                        //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                        sinkiOrNolinkingPushFlg = true;
                                        continue;
                                    }
                                }
                                else
                                {
                                    //リクエストXML．顔登録IDの設定値が0以外で顧客関連顔情報が存在しない場合は、状態区分新規で作成するの場合
                                    try
                                    {
                                        CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                    }
                                    catch (Exception ex)
                                    {
                                        result.resultCode = ItemError.saveKaotutiError;
                                        result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                        resultList.Add(result);
                                        Log.Error(ex.Message);
                                        continue;
                                    }

                                    resultList.Add(result);
                                    //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                    sinkiOrNolinkingPushFlg = true;
                                    continue;
                                }
                                // 2024/04/25 顔認証対応 EDIT END
                            }
                        }
                    }

                    // 登録完了後、処理結果を登録
                    resultList.Add(result);

                }
                catch (WebServiceException wex)
                {
                    //項目チェックエラー
                    result.resultCode = wex.ResultCode;
                    result.resultMessage = wex.Message;
                    resultList.Add(result);
                    // おもてなし-1183 sh.ka 2019/07/29 START
                    //Log.Error(wex.Message);
                    Log.Error(wex.ToString());
                    // おもてなし-1183 sh.ka 2019/07/29 END
                    continue;
                }
                catch (Exception ex)
                {
                    //システムエラー
                    result.resultCode = WebServiceUtil.SystemError;
                    result.resultMessage = ex.Message;
                    resultList.Add(result);
                    Log.Error(ex.Message);
                    continue;
                }
            }

            //リクエストの顔情報で新規または既存の紐付くデータが存在しない場合
            if (sinkiOrNolinkingPushFlg)
            {
                //管理モニターにPush送信
                SendPush(kaisyaCd, tenpoCd, ItemPush.sinkiOrNolinkTutiId);
            }
            //リクエストの顔情報で既存の紐付くデータが存在する場合
            if (linkingPushFlg)
            {
                //管理モニターにPush送信
                SendPush(kaisyaCd, tenpoCd, ItemPush.linkingTutiId);
            }

            return resultList;
        }

        /// <summary>
        /// 顔通知履歴を作成する
        /// </summary>
        /// <param name="tutiDt"></param>
        /// <param name="info"></param>
        /// <param name="kaotutiCd"></param>
        /// <param name="kaoTourokuId"></param>
        /// <param name="zyotaiKb"></param>
        /// <param name="GroupId"></param>
        /// <param name="VerifyScore>
        private void CreateFaceHistoryInfo(DateTime tutiDt, IC9L20130RequestXmlData.RootKaoNinshoInformation info, decimal kaotutiCd, decimal kaoTourokuId, string zyotaiKb, decimal GroupId, decimal VerifyScore)
        {
            // 顔通知履歴を作成する
            var MjKaoImageSPath = this.ServiceContext.HanbaitenCd + "\\" + info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_1." + info.MjKaoImageExt;
            var MjKaoImageLPath = this.ServiceContext.HanbaitenCd + "\\" + info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_2." + info.MjKaoImageExt;
            var MjKaoImageSSPath = this.ServiceContext.HanbaitenCd + "\\" + info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_3." + info.MjKaoImageExt;
            this.DbContext.IC9L20130Repository.SaveKaoTuti(kaotutiCd, info.CdKaisya, info.CdTenpo, tutiDt, kaoTourokuId, MjKaoImageSPath, MjKaoImageLPath, MjKaoImageSSPath, zyotaiKb, info.CameraCode, GroupId, VerifyScore);
        }

        /// <summary>
        /// 顧客基本を更新する
        /// </summary>
        /// <param name="info"></param>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="kaoTourokuId"></param>
        private int UpdateKokyakuKihon(IC9L20130RequestXmlData.RootKaoNinshoInformation info, string kaisyaCd, string tenpoCd, decimal kaoTourokuId)
        {
            //おもてなし_顧客基本の更新
            var MjKaoImageSPath = this.ServiceContext.HanbaitenCd + "\\" + info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_1." + info.MjKaoImageExt;
            var MjKaoImageLPath = this.ServiceContext.HanbaitenCd + "\\" + info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_2." + info.MjKaoImageExt;
            var MjKaoImageSSPath = this.ServiceContext.HanbaitenCd + "\\" + info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_3." + info.MjKaoImageExt;

            return this.DbContext.IC9L20130Repository.UpdateKokyakuKihon(null, kaisyaCd, tenpoCd, kaoTourokuId, MjKaoImageSPath, MjKaoImageLPath, MjKaoImageSSPath);
        }

        /// <summary>
        /// 当日の来店予定を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kokyakuId">顧客ID</param>
        private List<ReservationModel> GetRaitenYotei(string kaisyaCd, string tenpoCd, decimal kokyakuId)
        {
            // 当日の来店予定を取得する
            var reservarionList = this.DbContext.IC9L20130Repository.GetRaitenYotei(kaisyaCd, tenpoCd, kokyakuId);
            List<ReservationModel> list = new List<ReservationModel>();

            //レコード件数分モデルに格納する
            foreach (ReservationDTO dto in reservarionList)
            {
                ReservationModel reservationModel = new ReservationModel(dto);
                list.Add(reservationModel);
            }
            return list;
        }

        /// <summary>
        /// 来店予定EntityList設定
        /// </summary>
        /// /// <param name="resInfoList">来店予定リスト</param>
        private void SetReservationEntityList(List<ReservationModel> resInfoList)
        {
            reservationEntityList = new List<L0DbAccess.DTO.TVWL101TDTO>();
            foreach (ReservationModel item in resInfoList)
            {
                reservationEntityList.Add(new L0DbAccess.DTO.TVWL101TDTO()
                {
                    CdYoyaku = string.IsNullOrWhiteSpace(item.CdYoyaku) ? 0 : decimal.Parse(item.CdYoyaku),
                    CdKaisya = item.CdKaisya,
                    CdTenpo = item.CdTenpo,
                    CdOkyaku = item.CdOkyaku,
                    CdSmbyoyaku = item.CdSmbyoyaku,
                    DtYoyaku = item.DtYoyaku,
                    TmYotei = item.TmYotei,
                    KnOkyakuse = item.KnOkyakuse,
                    KnOkyakume = item.KnOkyakume,
                    KjOkyakum1 = item.KjOkyakum1,
                    KjOkyakum2 = item.KjOkyakum2,
                    CdNorikusi = item.CdNorikusi,
                    KjRikusim = item.KjRikusim,
                    KbNosyasyu = item.KbNosyasyu,
                    CdNogyotai = item.CdNogyotai,
                    NoNoseiri = item.NoNoseiri,
                    MjSyamei = item.MjSyamei,
                    KjColor = item.KjColor,
                    CdColor = item.CdColor,
                    KjSyaryopoint = item.KjSyaryopoint,
                    CdMokuteki = item.CdMokuteki,
                    KjMokuteki = item.MjMokup,
                    KjTutimoku = item.MjMokua,
                    CdNyusyukko = item.CdNyushukko,
                    MjDaisyame = item.MjDaisyame,
                    KjDrikusim = item.KjDrikusim,
                    KbDnosyasyu = item.KbDnosyasyu,
                    CdDnogyotai = item.CdDnogyotai,
                    NoDnoseiri = item.NoDnoseiri,
                    KjHantenpo = item.KjHantenpo,
                    KjTanto = item.KjTanto,
                    KjMeka = item.KjMeka,
                    DdSyknmanr = item.DdSyknmanr,
                    DdSyodotor = item.DdSyodotor,
                    MjMem = item.MjMem,
                    MjSiyosya = item.MjSiyosya,
                    CdStatus = item.CdStatus,
                    CdVcl = string.IsNullOrWhiteSpace(item.CdVcl) ? 0 : decimal.Parse(item.CdVcl),
                    CdCstmr = string.IsNullOrWhiteSpace(item.CdCstmr) ? 0 : decimal.Parse(item.CdCstmr),
                    CdTodoid = string.IsNullOrWhiteSpace(item.CdTodoid) ? 0 : decimal.Parse(item.CdTodoid),
                    CdTntsc = item.CdTntsc,
                    NoTel = item.NoTel,
                    DdHkyotei = item.DdHkyotei,
                    TmHkyotei = item.TmHkyotei,
                    MjSntagyme = item.MjSntagyme,
                    DdSgyoed = item.DdSgyoed,
                    TmSgyoed = item.TmSgyoed
                });
            }
        }

        /// <summary>
        /// 来店通知Entity設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="tutiDt"></param>
        private void SetNotifyEntity(string kaisyaCd, string tenpoCd, DateTime tutiDt)
        {
            notifyEntity = new L0DbAccess.DTO.TVWL225TDTO()
            {
                CdKaisya = kaisyaCd,
                CdTenpo = tenpoCd,
                DtKenti = tutiDt,
                KjRikusim = carEntity.KjRikusim,
                KbNosyasyu = carEntity.KbNosyasyu,
                CdNogyotai = string.IsNullOrWhiteSpace(carEntity.CdNogyotaid) ? carEntity.CdNogyotaid : carEntity.CdNogyotaid.Trim(),
                NoNoseiri = carEntity.NoNoseiri,
                KbRtt = L2Constant.TVWL225TConst.KB_RTT.NotificationTarget
            };
        }

        /// <summary>
        /// 来店通知APIエラーメッセージ設定
        /// </summary>
        /// <param name="resultCode">処理結果コード</param>
        /// <return">エラーメッセージ</return>
        /// <param name="tutiDt"></param>
        private string SetRaitenTutiErrMsg(string resultCode)
        {
            string errMsg = null;

            switch (resultCode)
            {
                // 終了コード：データチェックエラー(来店通知)
                case NotifiVisitServiceErrorCd.ResultCodeCheckError_Notify:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeCheckError_Notify;
                    break;
                // 終了コード：データチェックエラー(車両)
                case NotifiVisitServiceErrorCd.resultCodeCheckError_Vehicle:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeCheckError_Vehicle;
                    break;
                // 終了コード：データチェックエラー(顧客)
                case NotifiVisitServiceErrorCd.resultCodeCheckError_Customer:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeCheckError_Customer;
                    break;
                // 終了コード：データチェックエラー(徒歩フラグ)
                case NotifiVisitServiceErrorCd.resultCodeCheckError_FgToho:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeCheckError_FgToho;
                    break;
                // 終了コード：データチェックエラー(再来店フラグ)
                case NotifiVisitServiceErrorCd.resultCodeCheckError_FgSraiten:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeCheckError_FgSraiten;
                    break;
                // 終了コード：データチェックエラー(前回来店日時)
                case NotifiVisitServiceErrorCd.resultCodeCheckError_DtZraiten:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeCheckError_DtZraiten;
                    break;
                // 終了コード：データ更新エラー(来店通知)
                case NotifiVisitServiceErrorCd.resultCodeNotificationDbUpdate:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeNotificationDbUpdate;
                    break;
                // 終了コード：データ更新エラー(来店通知_車両)
                case NotifiVisitServiceErrorCd.resultCodeVehicleInfoDbUpdate:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeVehicleInfoDbUpdate;
                    break;
                // 終了コード：データ更新エラー(来店通知_顧客)
                case NotifiVisitServiceErrorCd.resultCodeCustomerInfoDbUpdate:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeCustomerInfoDbUpdate;
                    break;
                // 終了コード：データ更新エラー(来店通知_予定)
                case NotifiVisitServiceErrorCd.resultCodePlanInfoDbUpdate:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodePlanInfoDbUpdate;
                    break;
                // 終了コード：データ更新エラー(来店通知_eケア)
                case NotifiVisitServiceErrorCd.resultCodeEcareInfosDbUpdate:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeEcareInfosDbUpdate;
                    break;
                // 終了コード：データ更新エラー(来店通知_予約との紐づけ処理)
                case NotifiVisitServiceErrorCd.resultCodeConnectedResinfoDbUpdate:
                    errMsg = NotifiVisitServiceErrorMessage.msgResultCodeConnectedResinfoDbUpdate;
                    break;
                default:
                    break;
            }
            return errMsg;
        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// プッシュ送信
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知コード</param>
        /// <param name="parameters">パラメータ</param>
        private void SendPush(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null)
        {
            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd.PadRight(3, ' '), tutiCd, parameters);
        }

        // 更新日時の最新行を取得
        DataRow GetLatestUpdateRow(DataTable table)
        {
            var latestUpdate = table.AsEnumerable().Max(row => row.Field<DateTime>("DT_KOSIN"));
            return table.AsEnumerable()
                        .Where(row => row.Field<DateTime>("DT_KOSIN") == latestUpdate)
                        .OrderByDescending(row => row.Field<DateTime>("DT_SAKUSEI")) // 同時更新なら登録日時が新しい方
                        .FirstOrDefault();
        }

        // 予約時間に最も近い行を取得
        List<ReservationModel> GetNearestResInfoList(List<ReservationModel> resInfoList)
        {
            var nowTime = DateTime.Now.TimeOfDay;
            return resInfoList
                    .Select(resInfo => new { ResInfo = resInfo, Diff = Math.Abs((ParseTime(resInfo.TmYotei) - nowTime).Ticks) })
                    .GroupBy(e => e.Diff)
                    .OrderBy(g => g.Key)
                    .First()
                    .Select(e => e.ResInfo)
                    .ToList();
        }

        /// <summary>
        /// 予約時間TimeSpan変換
        /// </summary>
        /// <param name="tmYotei">予約時間</param>
        private TimeSpan ParseTime(string tmYotei)
        {
            int hours = int.Parse(tmYotei.Substring(0, 2));
            int minutes = int.Parse(tmYotei.Substring(2, 2));
            return new TimeSpan(hours, minutes, 0);
        }

        #endregion
    }
}
