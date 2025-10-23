using System;
using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30331;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L3Biz.Service
{
    /// <summary>
    /// 作業通知別ウォッチ表示選択状態取得サービス
    /// </summary>
    class IC9L30331Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30331Service
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30331";

        /// <summary>
        /// 初期化処理を行います。
        /// </summary>
        /// <param name="context">サービスコンテキスト</param>
        public IC9L30331Service(L3ServiceContext context) : base(context)
        {
        }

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
            /// 社員コード
            /// </summary>
            public static readonly string ShainCode = "004";

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "005";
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
            /// 社員コード
            /// </summary>
            public static readonly int ShainCode = 6;

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;
        }

        /// <summary>
        /// 作業通知コード
        /// </summary>
        private static class WORK_NOTICE_CODE
        {
            /// <summary>
            /// 作業完了
            /// </summary>
            public const string Complete = "1";

            /// <summary>
            /// 作業遅延
            /// </summary>
            public const string Delayed = "2";

            /// <summary>
            /// 再呈茶
            /// </summary>
            public const string PresentingTea = "3";

            /// <summary>
            /// 作業完了前
            /// </summary>
            public const string BeforeComplete = "4";
        }

        /// <summary>
        /// 成否を表す定数
        /// </summary>
        public static class BOOL
        {
            /// <summary>
            /// False
            /// </summary>
            public const string False = "0";

            /// <summary>
            /// True
            /// </summary>
            public const string True = "1";
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        public List<IC9L30331WorkNotificationWatchDisplaySelectionData> GetWorkNotificationWatchDisplaySelectionList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            List<IC9L30331WorkNotificationWatchDisplaySelectionDTO> dto = DbContext.IC9L30331.GetWorkNotificationWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd);
            List<IC9L30331WorkNotificationWatchDisplaySelectionData> dataList = new List<IC9L30331WorkNotificationWatchDisplaySelectionData>();
            DbUtil.SetDTOListValueFromDTOList(dataList, dto);

            List<string> workNoticeCodes = new List<string>()
            {
                WORK_NOTICE_CODE.Complete, 
                WORK_NOTICE_CODE.Delayed, 
                WORK_NOTICE_CODE.PresentingTea
            };

            // 作業完了前通知有無区分がONの場合は、結果に作業完了前を含める。
            L0ServiceContext l0Service = new L0ServiceContext(FUNC_ID, ServiceContext);
            SettingMasterModel useNotifyBeforeCompleteModel = l0Service.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.WORK_COMPBFR_NOTICE);
            if ((useNotifyBeforeCompleteModel?.SettingValue ?? L3Constant.DB.KB_WORK_COMPBFR_NOTICE.OFF) == L3Constant.DB.KB_WORK_COMPBFR_NOTICE.ON)
            {
                workNoticeCodes.Add(WORK_NOTICE_CODE.BeforeComplete);
            }

            List<IC9L30331WorkNotificationWatchDisplaySelectionData> results = new List<IC9L30331WorkNotificationWatchDisplaySelectionData>();
            foreach (string code in workNoticeCodes)
            {
                IC9L30331WorkNotificationWatchDisplaySelectionData data = dataList.FirstOrDefault(x => x.CdWorkNoti == code);

                // ウォッチ表示選択状態に登録がないレコードは追加
                if (data == null)
                {
                    string flVariableInitialValue = code == WORK_NOTICE_CODE.BeforeComplete ? BOOL.False : BOOL.True;
                    data = new IC9L30331WorkNotificationWatchDisplaySelectionData()
                    {
                        CdWorkNoti = code,
                        FlSelect = BOOL.True,
                        FlSmbServ = flVariableInitialValue,
                        FlWash = flVariableInitialValue,
                        FlOwnAsgOnly = BOOL.False
                    };

                    DbContext.IC9L30332.InsertWorkNotificationWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.CdWorkNoti, data.FlSelect, data.FlSmbServ, data.FlWash, data.FlOwnAsgOnly);
                }

                results.Add(data);
            }

            return results;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="dataList">作業通知別ウォッチ表示選択状態リスト</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30331ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L30331WorkNotificationWatchDisplaySelectionData> dataList, DateTime rcvDate)
        {
            return new IC9L30331ResponseXmlData()
            {
                Head = new IC9L30331ResponseXmlData.RootHead()
                {
                    ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                    TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
                },
                Detail = new IC9L30331ResponseXmlData.RootDetail()
                {
                    Common = new IC9L30331ResponseXmlData.DetailCommon()
                    {
                        ResultCode = retCode,
                        Message = msg
                    },
                    WorkNotificationWatchDisplaySelectionList = new IC9L30331ResponseXmlData.WorkNotificationWatchDisplaySelectionList
                    {
                        WorkNotificationWatchDisplaySelection = dataList?.Select(x => new IC9L30331ResponseXmlData.WorkNotificationWatchDisplaySelection()
                        {
                            WorkNotificationCode = x.CdWorkNoti,
                            Selection = x.FlSelect,
                            SmbServiceNotification = x.FlSmbServ,
                            WashNotification = x.FlWash,
                            OwnAssignedOnlyNotification = x.FlOwnAsgOnly
                        }).ToList()
                    }
                }
            };
        }

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30331RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            WebServiceUtil.CheckItemValue(xmlData.Detail.CdHanbaiten, ItemID.HanbaitenCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.HanbaitenCode, WebServiceUtil.ValueType.OTHER);
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdShain, ItemID.ShainCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.ShainCode, WebServiceUtil.ValueType.OTHER);
        }

    }
}
