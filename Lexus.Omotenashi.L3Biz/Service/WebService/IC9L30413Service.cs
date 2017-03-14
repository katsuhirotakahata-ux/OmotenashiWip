using System;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Interface.WebService;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3DbAccess;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext
    {
        private IIC9L30413Service _IC9L30413 = null;
        public IIC9L30413Service IC9L30413Service
        {
            get { return _IC9L30413 ?? (_IC9L30413 = new IC9L30413Service((L3ServiceContext)this)); }
        }
    }
    #endregion

    /// <summary>
    /// 回送応対受信IF
    /// </summary>
    public class IC9L30413Service : BaseService<L3ServiceContext, L3DbAccessContext>, IIC9L30413Service
    {
        #region 定数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "IC9L30413";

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
        }

        #endregion

        #region コンストラクタ
        public IC9L30413Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックする
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>無し</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public void CheckXmlData(IC9L30413RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + PgConst.XmlItemSize.TransmissionDate,
                    WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode,
                    WebServiceUtil.ErrorTypeMessage.Necessary);
            }
            // 会社コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

            // 店舗コード
            WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode,
                WebServiceUtil.ItemType.MANDATORY, PgConst.XmlItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);
        }

        /// <summary>
        /// エリア空き情報取得APIの実行
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<ParkingAreaModel.ParkingInfo> GetParkingAreaInfo(string kaisyaCd, string tenpoCd)
        {
            var l0Context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // エリア空き情報取得APIの実行
            var list = l0Context.ParkingAreaService.Get(kaisyaCd, tenpoCd);
            return list;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="list">駐車場空き情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L30413ResponseXmlData CreateResponseXml(string retCode, string msg, List<ParkingAreaModel.ParkingInfo> list, DateTime rcvDate)
        {
            // Responseクラス生成
            var createResponse = new IC9L30413ResponseXmlData();

            // Headerクラスに値をセット
            var createRespHead = new IC9L30413ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            var createRespDetail = new IC9L30413ResponseXmlData.RootDetail();

            // Commonクラス生成
            createRespDetail.Common = new IC9L30413ResponseXmlData.DetailCommon()
            {
                ResultCode = retCode,
                Message = msg
            };

            // AreaListクラス生成
            createRespDetail.AreaList = new IC9L30413ResponseXmlData.AreaList();

            // AreaInfoクラス生成
            createRespDetail.AreaList.AreaInfo = new List<IC9L30413ResponseXmlData.AreaInfo>();
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    // AreaInfoデータ追加
                    createRespDetail.AreaList.AreaInfo.Add(new IC9L30413ResponseXmlData.AreaInfo()
                    {
                        AreaCode = list[i].CdArea,
                        AreaName = list[i].AppName,
                        AreaKbn = list[i].KbArea,
                        DisplayOrder = i.ToString(),
                        DispKbn = list[i].DispKb,
                        Capacity = list[i].DispKb == L3Constant.DB.KB_DISPCAPA_VEHICLE.INFINITY ? "" : list[i].MaxCount.ToString(),
                        Space = list[i].DispKb == L3Constant.DB.KB_DISPCAPA_VEHICLE.INFINITY ? "" : list[i].EmptyCount.ToString(),
                        SpaceKbn = list[i].VacantKb
                    });
                }
            }

            // Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        #endregion
    }
}
