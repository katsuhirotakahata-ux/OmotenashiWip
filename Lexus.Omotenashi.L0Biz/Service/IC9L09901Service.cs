using System;
using System.Net;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.IO;
using System.Xml.Serialization;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.Common.Util;
using System.Configuration;


namespace Lexus.Omotenashi.L0Biz.Service
{
	/// <summary>
	/// T-Connect開通ステイタス取得クラス
	/// </summary>
	public class IC9L09901Service : BaseService<L0ServiceContext, L0DbAccessContext>, IIC9L09901Service
	{


		#region コンストラクタ
		public IC9L09901Service(L0ServiceContext serviceContext)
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
			/// 販売店コード
			/// </summary>
			public static readonly string DealerCode = "002";

			/// <summary>
			/// 会社コード
			/// </summary>
			public static readonly string KaisyaCode = "003";

			/// <summary>
			/// 店舗コード
			/// </summary>
			public static readonly string TenpoCode = "004";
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
			public static readonly int DealerCode = 5;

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
		/// T-Connect開通ステイタス取得
		/// </summary>
		/// <param name="postData"></param>
		/// <returns></returns>
		public IC9L09901ResponseXmlData GetTConnectStatus(string postData)
		{
			IC9L09901ResponseXmlData response = default(IC9L09901ResponseXmlData);

			try
			{
				string webServiceUrl = ConfigurationManager.AppSettings["URL_TConnect_GetStatus"];
				string postxml = "paraXml=" + WebUtility.UrlEncode(postData) + "";

				byte[] postDataBytes = Encoding.ASCII.GetBytes(postxml);

				//T-Connect開通状況取得のリクエスト作成
				HttpWebRequest req = (HttpWebRequest)WebRequest.Create(webServiceUrl);
				req.Method = "POST";
				req.ContentType = "application/x-www-form-urlencoded;";
				req.ContentLength = postDataBytes.Length;

				//WebAPI経由でT-Connect開通状況取得
				using (Stream reqStream = req.GetRequestStream())
				{
					reqStream.Write(postDataBytes, 0, postDataBytes.Length);
				}

				Encoding enc = new UTF8Encoding(false);

				using (WebResponse res = req.GetResponse())
				using (Stream resStream = res.GetResponseStream())
				using (StreamReader sr = new StreamReader(resStream, enc))
				{
					string stringResponse = sr.ReadToEnd();
					Log.Info(string.Format("response=[{0}]", stringResponse));

					using (StringReader stringReader = new StringReader(stringResponse))
					{
						XmlSerializer serializer = new XmlSerializer(typeof(IC9L09901ResponseXmlData));
						response = (IC9L09901ResponseXmlData)serializer.Deserialize(stringReader);
					}

				}

			}
			catch (Exception)
			{
				throw;
			}

			return response;
		}

		/// <summary>
		/// プロパティに読み込んだ要求XML設定値をチェックする
		/// </summary>
		/// <param name="xmlData">Xmlデータ</param>
		/// <returns>無し</returns>
		/// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
		public void CheckXmlData(IC9L09901RequestXmlData xmlData)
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
			WebServiceUtil.CheckItemValue(xmlData.Detail.CdDealer, ItemID.DealerCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.DealerCode, WebServiceUtil.ValueType.OTHER);

			// 会社コード
			WebServiceUtil.CheckItemValue(xmlData.Detail.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

			// 店舗コード
			WebServiceUtil.CheckItemValue(xmlData.Detail.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);
		}
		#endregion
	}
}
