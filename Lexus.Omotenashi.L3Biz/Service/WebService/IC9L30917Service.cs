using System;
using System.Collections.Generic;
using System.Data;                      // DataTable
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;           // WebServiceException
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L0Biz.Util;      // WebServiceUtil
using Lexus.Omotenashi.L3Biz.Models;    // IC9L30917AreaInfoData
using Lexus.Omotenashi.Common.DbUtil;   // CommonUtil
using Lexus.Omotenashi.L3Biz;           // DbUtil
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;

namespace Lexus.Omotenashi.L3Biz.Service
{
    class IC9L30917Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30917Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30917";
        #endregion
        
        #region コンストラクタ
        public IC9L30917Service(L3ServiceContext context)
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
            /// 洗車作業区分
            /// </summary>
            public static readonly string WashKubun = "004";

            /// <summary>
            /// 洗車実績区分
            /// </summary>
            public static readonly string WashWorkKubun = "005";

            /// <summary>
            /// 登録NO陸支コード
            /// </summary>
            public static readonly string RikushiCode = "006";

            /// <summary>
            /// 登録NO車種区分
            /// </summary>
            public static readonly string SyasyuKubun = "007";

            /// <summary>
            /// 登録NO業態コード
            /// </summary>
            public static readonly string GyotaiCode = "008";

            /// <summary>
            /// 登録NO整理番号
            /// </summary>
            public static readonly string SeiriNo = "009";

            /// <summary>
            /// RFIDタグ情報
            /// </summary>
            public static readonly string RFIDTag = "010";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "011";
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
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 洗車作業区分
            /// </summary>
            public static readonly int WashKubun = 1;

            /// <summary>
            /// 洗車実績区分
            /// </summary>
            public static readonly int WashWorkKubun = 2;

            /// <summary>
            /// 登録NO陸支コード
            /// </summary>
            public static readonly int RikushiCode = 5;

            /// <summary>
            /// 登録NO車種区分
            /// </summary>
            public static readonly int SyasyuKubun = 3;

            /// <summary>
            /// 登録NO業態コード
            /// </summary>
            public static readonly int GyotaiCode = 3;

            /// <summary>
            /// 登録NO整理番号
            /// </summary>
            public static readonly int SeiriNo = 4;

            /// <summary>
            /// RFIDタグ情報
            /// </summary>
            public static readonly int RFIDTag = 20;
        }
        #endregion

        #region メソッド

        /// <summary>
        /// 洗車実績登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="washKbn">洗車作業区分</param>
        /// <param name="washWorkKbn">洗車実績区分</param>
        /// <param name="rikushCd">登録NO陸支コード</param>
        /// <param name="syasyuKbn">登録NO車種区分</param>
        /// <param name="gyotaiCd">登録NO業態コード</param>
        /// <param name="seiriNo">登録NO整理番号</param>
        /// <param name="rfidTag">RFIDタグ情報</param>
        /// <returns>登録件数</returns>
        public int WashWorkRegist(string kaisyaCd, string tenpoCd, string washKbn, string washWorkKbn,
                                  string rikushCd, string syasyuKbn, string gyotaiCd, string seiriNo, string rfidTag)
        {
            List<IC9L30917ServiceWashReserveInfoDataDTO> tServiceWashReserveInfoList = new List<IC9L30917ServiceWashReserveInfoDataDTO>(); // 予約情報
            List<IC9L30917WashFrameInfoDataDTO>          tWashFrameInfoList          = new List<IC9L30917WashFrameInfoDataDTO>();          // 洗車枠
            int cnt = 0; // 登録件数

            switch (washKbn)
            {
                // 洗車作業区分が1：サービス洗車の場合
                case L3Constant.API_CONST.KB_WASH.SERVICE_WASH:

                    // 予約IDの取得
                    tServiceWashReserveInfoList = DbContext.IC9L30917.GetServiceWashReserveInfo(kaisyaCd, rikushCd, syasyuKbn, gyotaiCd, seiriNo);

                    if (tServiceWashReserveInfoList.Count > 0)
                    {
                        // 予約IDから洗車枠の取得
                        tWashFrameInfoList = DbContext.IC9L30917.GetServiceWashFrameInfo(kaisyaCd, tenpoCd, tServiceWashReserveInfoList[0].cdYoyaku);
                    }
                    break;

                // 洗車作業区分が2：セルフ洗車の場合
                case L3Constant.API_CONST.KB_WASH.SELF_WASH:
                    
                    // 来店通知ID、車両ID、洗車枠の取得
                    tWashFrameInfoList = DbContext.IC9L30917.GetSelfWashFrameInfo(washWorkKbn, rfidTag);
                    break;
            }

            if (tWashFrameInfoList.Count > 0)
            {
                Decimal vehicleCd = decimal.Parse(tWashFrameInfoList[0].cdVcl); // 車両ID
                Decimal notifyVisitCd = 0;                                      // 来店通知ID
                String statusCd = string.Empty;                                 // ステータスコード
                String syainCd = string.Empty;                                  // 社員コード

                // サービスコンテキスト生成
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID, this.ServiceContext.HanbaitenCd);

                // 来店通知ID
                if (tWashFrameInfoList[0].cdRtt == null)
                {
                    // 未来店の場合、来店通知IDにダミーデータ設定
                    ConvertWashPlan plan = new ConvertWashPlan(tWashFrameInfoList[0].ddWashPlan, int.Parse(tWashFrameInfoList[0].noWash));
                    notifyVisitCd = l0ServiceContext.VehicleWash.ecodeWashPlan(plan);
                }
                else
                {
                    notifyVisitCd = decimal.Parse(tWashFrameInfoList[0].cdRtt);
                }

                // ステータスコードの変換
                switch (washWorkKbn)
                {
                    case L3Constant.API_CONST.KB_WASH_WORK.WASH_START:
                        statusCd = L3Constant.DB.CD_STTSWORK.WASH_IN;
                        break;

                    case L3Constant.API_CONST.KB_WASH_WORK.WASH_END:
                        statusCd = L3Constant.DB.CD_STTSWORK.WASH_COMPLETE;
                        break;

                    //case L3Constant.API_CONST.KB_WASH_WORK.WASH_NONE:
                    //    statusCd = L3Constant.DB.CD_STTSWORK.WASH_WAIT;
                    //    break;
                }

                // 洗車実績登録
                cnt = l0ServiceContext.VehicleWash.SetResultWash(kaisyaCd, tenpoCd, vehicleCd, notifyVisitCd, statusCd, syainCd);
            }
            return cnt;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30917ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30917ResponseXmlData createResponse = new IC9L30917ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30917ResponseXmlData.RootHead createRespHead = new IC9L30917ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30917ResponseXmlData.RootDetail createRespDetail = new IC9L30917ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30917ResponseXmlData.DetailCommon()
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
        public void CheckXmlData(IC9L30917RequestXmlData xmlData)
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
            
            // 販売店コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);

            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

            // 洗車作業区分
            WebServiceUtil.CheckItemValue(xmlData.Detail.KbnWash, ItemID.WashKubun, WebServiceUtil.ItemType.MANDATORY, ItemSize.WashKubun, WebServiceUtil.ValueType.OTHER);

            // 洗車実績区分
            WebServiceUtil.CheckItemValue(xmlData.Detail.KbnWashWork, ItemID.WashWorkKubun, WebServiceUtil.ItemType.MANDATORY, ItemSize.WashWorkKubun, WebServiceUtil.ValueType.OTHER);

            // 登録NO陸支コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdRikush, ItemID.RikushiCode, WebServiceUtil.ItemType.OPTIONAL, ItemSize.RikushiCode, WebServiceUtil.ValueType.OTHER);

            // 登録NO車種区分
            WebServiceUtil.CheckItemValue(xmlData.Detail.KbnSyasyu, ItemID.SyasyuKubun, WebServiceUtil.ItemType.OPTIONAL, ItemSize.SyasyuKubun, WebServiceUtil.ValueType.OTHER);

            // 登録NO業態コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdGyotai, ItemID.GyotaiCode, WebServiceUtil.ItemType.OPTIONAL, ItemSize.GyotaiCode, WebServiceUtil.ValueType.OTHER);

            // 登録NO整理番号
            WebServiceUtil.CheckItemValue(xmlData.Detail.NoSeiri, ItemID.SeiriNo, WebServiceUtil.ItemType.OPTIONAL, ItemSize.SeiriNo, WebServiceUtil.ValueType.OTHER);

            // RFIDタグ情報
            WebServiceUtil.CheckItemValue(xmlData.Detail.MjRFIDTag, ItemID.RFIDTag, WebServiceUtil.ItemType.MANDATORY, ItemSize.RFIDTag, WebServiceUtil.ValueType.OTHER);

        }

        #endregion
    }
}
