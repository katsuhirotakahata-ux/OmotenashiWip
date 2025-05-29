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
        private IIC9L30909Service _IC9L30909 = null;
        public IIC9L30909Service IC9L30909Service
        {
            get { return _IC9L30909 ?? (_IC9L30909 = new IC9L30909Service((L3ServiceContext)this)); }
        }
    }
    #endregion

    class IC9L30909Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30909Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30909";
        #endregion

        #region コンストラクタ
        public IC9L30909Service(L3ServiceContext context)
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
            /// ステータスコード
            /// </summary>
            public static readonly string StatusCode = "006";

            /// <summary>
            /// 社員コード
            /// </summary>
            public static readonly string SyainCode = "007";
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
            /// ステータスコード
            /// </summary>
            public static readonly int StatusCode = 2;

            /// <summary>
            /// 社員コード
            /// </summary>
            public static readonly int SyainCode = 6;
        }
        #endregion


        #region メソッド
        /// </summary>
        /// 洗車拭上実績登録する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleCd">車両ID</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="statusCd">ステータスコード</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        public int UpdateCarWashWipeUp(string kaisyaCd, string tenpoCd, string vehicleCd, string notifyVisitCd, string statusCd, string syainCd)
        {
            // 洗車拭上実績登録する
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-UpdateCarWashWipeUp"));

            L0ServiceContext l0ServiceContext = new L0ServiceContext("IC9L30909", this.ServiceContext.HanbaitenCd);
            int result = l0ServiceContext.VehicleWash.SetResultWash(kaisyaCd, tenpoCd, decimal.Parse(vehicleCd), decimal.Parse(notifyVisitCd), statusCd, syainCd);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-UpdateCarWashWipeUp"));

            return result;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30909ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30909ResponseXmlData createResponse = new IC9L30909ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30909ResponseXmlData.RootHead createRespHead = new IC9L30909ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30909ResponseXmlData.RootDetail createRespDetail = new IC9L30909ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30909ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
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
        public void CheckXmlData(IC9L30909RequestXmlData xmlData)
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
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdNotifyVisit, ItemID.NotifyVisitCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.NotifyVisitCode, WebServiceUtil.ValueType.NUMERIC);

            // ステータスコード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdStatus, ItemID.StatusCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.StatusCode, WebServiceUtil.ValueType.OTHER);

            // 社員コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdSyain, ItemID.SyainCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.SyainCode, WebServiceUtil.ValueType.OTHER);
        }

        #endregion

    }
}
