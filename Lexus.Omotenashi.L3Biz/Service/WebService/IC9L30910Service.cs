using System;
using System.Collections.Generic;
using System.Data;                      // DataTable
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           // WebServiceException
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L0Biz.Util;      // WebServiceUtil
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30326AreaInfoData
using Lexus.Omotenashi.Common.DbUtil;   // CommonUtil
using Lexus.Omotenashi.L3Biz;           // DbUtil
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30910Service _IC9L30910 = null;
        public IIC9L30910Service IC9L30910Service
        {
            get { return _IC9L30910 ?? (_IC9L30910 = new IC9L30910Service((L3ServiceContext)this)); }
        }
    }
    #endregion

    class IC9L30910Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30910Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30910";
        #endregion

        #region コンストラクタ
        public IC9L30910Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion


        #region 公開定数
        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// 送信日付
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
            /// 車両ID
            /// </summary>
            public static readonly string VehicleCode = "004";

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly string NotifyVisitCode = "005";

            /// <summary>
            /// 洗車予約希望日時
            /// </summary>
            public static readonly string WashWishedDate = "006";

            /// <summary>
            /// 洗車予約区分
            /// </summary>
            public static readonly string WashReservationKubu = "007";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日付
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
            /// 車両ID
            /// </summary>
            public static readonly int VehicleCode = 10;

            /// <summary>
            /// 来店通知ID
            /// </summary>
            public static readonly int NotifyVisitCode = 10;

            /// <summary>
            /// 洗車予約希望日時
            /// </summary>
            public static readonly int WashWishedDate = 19;

            /// <summary>
            /// 洗車予約区分
            /// </summary>
            public static readonly int WashReservationKubu = 1;
        }
        #endregion


        #region メソッド
        /// </summary>
        /// 洗車拭上作業予約する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleCd">車両ID</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="washWishedDt">洗車予約希望日時</param>
        /// <param name="washReservationKb">洗車予約区分</param>
        /// <returns>エリア情報</returns>
        public string UpdateYoyakuCarWashWipeUp(string kaisyaCd, string tenpoCd, string vehicleCd, string notifyVisitCd, string washWishedDt, string washReservationKb)
        {
            // エリア情報一覧を取得する
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-UpdateYoyakuCarWashWipeUp"));
            string washCompletionDt = "";
            int result = DbContext.IC9L30910.UpdateYoyakuCarWashWipeUp(kaisyaCd, tenpoCd, vehicleCd, notifyVisitCd, washWishedDt, washReservationKb);
            if (result > 0) {
                washCompletionDt = "";
            }
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-UpdateYoyakuCarWashWipeUp"));

            return washCompletionDt;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <param name="washCompletionDate">洗車完了予定日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30910ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate, string washCompletionDate)
        {
            // Responseクラス生成
            IC9L30910ResponseXmlData createResponse = new IC9L30910ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30910ResponseXmlData.RootHead createRespHead = new IC9L30910ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30910ResponseXmlData.RootDetail createRespDetail = new IC9L30910ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30910ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg,
                DtWashCompletion = washCompletionDate
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }


        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30910RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }
            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 車両ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdVehicle, ItemID.VehicleCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.VehicleCode, WebServiceUtil.ValueType.NUMERIC);

            // 来店通知ID
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdNotifyVisit, ItemID.NotifyVisitCode, WebServiceUtil.ItemType.OPTIONAL, ItemSize.NotifyVisitCode, WebServiceUtil.ValueType.NUMERIC);

            // 洗車予約希望日時
            WebServiceUtil.CheckItemValue(xmlData.Detail.DtWashWished, ItemID.WashWishedDate, WebServiceUtil.ItemType.OPTIONAL, ItemSize.WashWishedDate, WebServiceUtil.ValueType.DATETIME);

            // 洗車予約区分
            WebServiceUtil.CheckItemValue(xmlData.Detail.KbWashReservation, ItemID.WashReservationKubu, WebServiceUtil.ItemType.MANDATORY, ItemSize.WashReservationKubu, WebServiceUtil.ValueType.OTHER);
        }

        #endregion

    }
}
