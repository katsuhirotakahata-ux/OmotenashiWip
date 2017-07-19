using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class IC9L00303Service : BaseService<L0ServiceContext, L0DbAccessContext>, IIC9L00303Service
    {
        #region コンストラクタ
        public IC9L00303Service(L0ServiceContext serviceContext)
            : base(serviceContext)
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
        }
        #endregion

        #region メソッド
        /// <summary>
        /// Beacon設定を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>Beacon設定</returns>
        public IC9L00303Model GetBeaconSetting(string kaisyaCd, string tenpoCd)
        {
            var model = new IC9L00303Model();
            // Beacon取得数取得
            model.beaconNumber = this.DbContext.IC9L00303Repository.GetBeaconNumber(kaisyaCd, tenpoCd);

            if (model.beaconNumber > 0)
            {
                // Beacon設定取得
                model.beaconSettingList = this.DbContext.IC9L00303Repository.GetBeaconSettingList(kaisyaCd, tenpoCd);
            }
            else
            {
                // 0以下なら空のリスト
                model.beaconSettingList = new List<IC9L00303DTO>();
            }
            return model;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="creCommon">Common値</param>
        /// <param name="IC9L00303Model">iBeacon設定情報</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L00303ResponseXmlData CreateResponseXml(IC9L00303ResponseXmlData.DetailCommon creCommon, IC9L00303Model IC9L00303Model, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L00303ResponseXmlData createResponse = new IC9L00303ResponseXmlData();

            // Headerクラスに値をセット
            IC9L00303ResponseXmlData.RootHead createRespHead = new IC9L00303ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L00303ResponseXmlData.RootDetail createRespDetail = new IC9L00303ResponseXmlData.RootDetail();

            // Common値の設定
            createRespDetail.Common = creCommon;


            // BeaconSettingModelList値の設定
            createRespDetail.BeaconSettingModelList = new List<IC9L00303ResponseXmlData.BeaconSettingModelList>();
            if (IC9L00303Model != null)
            {
                foreach (IC9L00303DTO beaconSetting in IC9L00303Model.beaconSettingList)
                {
                    createRespDetail.BeaconSettingModelList.Add(new IC9L00303ResponseXmlData.BeaconSettingModelList()
                    {
                        beaconNumber = IC9L00303Model.beaconNumber,
                        CdUuid = beaconSetting.CdUuid,
                        CdMajor = beaconSetting.NuBeacoma,
                        CdMinor = beaconSetting.NuBeacomi,
                        MjRssi = beaconSetting.MjRssi,
                        CdTarea = beaconSetting.CdTarea,
                        CdTableno = beaconSetting.CdTableno,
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
        public void CheckXmlData(IC9L00303RequestXmlData xmlData)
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
        }
        #endregion
    }
}