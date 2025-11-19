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
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30326;

namespace Lexus.Omotenashi.L3Biz.Service
{
    class IC9L30326Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30326Service
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30326";
        #endregion

        #region コンストラクタ
        public IC9L30326Service(L3ServiceContext context)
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
            /// 販売店コード
            /// </summary>
            public static readonly string HanbaitenCode = "004";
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
        }
        #endregion


        #region メソッド
        /// </summary>
        /// エリア情報一覧を取得する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>エリア情報</returns>
        public List<IC9L30326AreaInfoData> GetTAreaInfo(string kaisyaCd, string tenpoCd)
        {
            // エリア情報一覧を取得する
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetTAreaInfo"));
            List<IC9L30326AreaInfoDataDTO> dto = DbContext.IC9L30326.GetTAreaInfo(kaisyaCd, tenpoCd);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetTAreaInfo"));
            if (dto.Count < 1)
            {
                return null;
            }

            // 変換
            List<IC9L30326AreaInfoData> list = new List<IC9L30326AreaInfoData>();
            DbUtil.SetDTOListValueFromDTOList<IC9L30326AreaInfoData, IC9L30326AreaInfoDataDTO>(list, dto);

            return list;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="tAreaInfoData">エリア情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30326ResponseXmlData CreateResponseXml(string retCode, string msg, List<IC9L30326AreaInfoData> tAreaInfoData, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L30326ResponseXmlData createResponse = new IC9L30326ResponseXmlData();

            // Headerクラスに値をセット
            IC9L30326ResponseXmlData.RootHead createRespHead = new IC9L30326ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L30326ResponseXmlData.RootDetail createRespDetail = new IC9L30326ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = new IC9L30326ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            // AreaList値の設定
            createRespDetail.AreaList = new IC9L30326ResponseXmlData.AreaList();
            createRespDetail.AreaList.AreaInfo = new List<IC9L30326ResponseXmlData.AreaInfo>();

            if (tAreaInfoData != null)
            {
                // リクエストの件数だけ結果をセットする
                foreach (IC9L30326AreaInfoData info in tAreaInfoData)
                {
                    createRespDetail.AreaList.AreaInfo.Add(new IC9L30326ResponseXmlData.AreaInfo()
                    {
                        AreaCode = info.CdTarea,
                        AreaKbn = info.KbnTarea,
                        AreaName = info.MjTAName,
                        DisplayOrder = info.NoDispodr.ToString(),
                        Capacity = info.CapacityTable != null ? info.CapacityTable : "",
                        Space = info.EmptyTable != null ? info.EmptyTable : "",
                        Manseki = info.KbnManseki
                    });
                }
            }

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
        public void CheckXmlData(IC9L30326RequestXmlData xmlData)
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
        }

        #endregion

    }
}
