using System;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess;

namespace Lexus.Omotenashi.L0Biz.Service
{
	public class IC9L00306Service : BaseService<L0ServiceContext, L0DbAccessContext>, IIC9L00306Service
	{
		#region コンストラクタ
		public IC9L00306Service(L0ServiceContext serviceContext)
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
			/// 会社コード
			/// </summary>
			public static readonly int KaisyaCode = 2;

			/// <summary>
			/// 店舗コード
			/// </summary>
			public static readonly int TenpoCode = 3;

            /// <summary>
            /// 販売店コード
            /// </summary>
            public static readonly int HanbaitenCode = 5;
        }
		#endregion

		#region メソッド
		/// <summary>
		/// ウォッチの設定値情報取得
		/// </summary>
		/// <param name="request">WebAPIのリクエストXML</param>
		/// <returns>洗車使用有無</returns>
		public IC9L00306Model GetWatchSettings(IC9L00306RequestXmlData request)
		{
			
			IC9L00306Model watchSettings = new IC9L00306Model();

			// 洗車機能使用有無取得
			SettingMasterModel useWashFunc = ServiceContext.SettingMaster.GetSettingMaster(request.Detail.CdKaisya, request.Detail.CdTenpo, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting);
            if (useWashFunc != null)
            {
                watchSettings.UseWashFunc = useWashFunc.SettingValue;
            }
            else
            {
                watchSettings.UseWashFunc = L0Constant.TVWL003MConst.L0.WashManageKbn.OFF;

                Log.Error(string.Format("設定値マスタに洗車管理有無区分が設定されていません。 会社コード:{0}, 店舗コード:{1}", request.Detail.CdKaisya, request.Detail.CdTenpo));
            }

            // 作業完了前通知使用有無取得
            SettingMasterModel useNotifyBeforeComplete = ServiceContext.SettingMaster.GetSettingMaster(request.Detail.CdKaisya, request.Detail.CdTenpo, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.WORK_COMPBFR_NOTICE);
            if (useNotifyBeforeComplete != null)
            {
                watchSettings.UseNotifyBeforeCompleteFunc = useNotifyBeforeComplete.SettingValue;
            }
            else
            {
                watchSettings.UseNotifyBeforeCompleteFunc = L3Constant.DB.KB_WORK_COMPBFR_NOTICE.OFF;

                Log.Error(string.Format("設定値マスタに作業完了前通知使用有無区分が設定されていません。 会社コード:{0}, 店舗コード:{1}", request.Detail.CdKaisya, request.Detail.CdTenpo));
            }
			return watchSettings;
		}

		/// <summary>
		/// ResponseXMLの生成
		/// </summary>
		/// <param name="creCommon">Common値</param>
		/// <param name="list">工程情報</param>
		/// <param name="rcvDate">受信日時</param>
		/// <returns>ResponseXMLオブジェクト</returns>
		public IC9L00306ResponseXmlData CreateResponseXml(IC9L00306ResponseXmlData.DetailCommon creCommon, IC9L00306Model watchSettings, DateTime rcvDate)
		{
			// Responseクラス生成
			IC9L00306ResponseXmlData createResponse = new IC9L00306ResponseXmlData();

			// Headerクラスに値をセット
			IC9L00306ResponseXmlData.RootHead createRespHead = new IC9L00306ResponseXmlData.RootHead()
			{
				ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
				TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
			};

			// Detailクラス生成
			IC9L00306ResponseXmlData.RootDetail createRespDetail = new IC9L00306ResponseXmlData.RootDetail();

			// Common値の設定
			createRespDetail.Common = creCommon;

			createRespDetail.SettingInfo = new IC9L00306ResponseXmlData.SettingInfo();
			//洗車機能使用有無フラグ設定
			createRespDetail.SettingInfo.UseWashFunc = watchSettings.UseWashFunc;

            //作業完了前通知使用有無フラグ設定
            createRespDetail.SettingInfo.UseNotifyBeforeCompleteFunc = watchSettings.UseNotifyBeforeCompleteFunc;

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
		public void CheckXmlData(IC9L00306RequestXmlData xmlData)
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
