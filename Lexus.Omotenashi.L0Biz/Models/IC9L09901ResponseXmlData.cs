using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Models
{
	/// <summary>
	/// T-Connect開通ステイタス取得IFの応答用XMLのIFクラス
	/// </summary>
	/// <remarks>応答用のXML情報を格納するクラス</remarks>
	[System.Xml.Serialization.XmlRoot("Response", Namespace = "http://tempuri.org/IC9S10003Response.xsd")]
	public class IC9L09901ResponseXmlData
	{
		/// <summary>
		/// HEADタグ
		/// </summary>
		[System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
		public RootHead Head { get; set; }
		
		/// <summary>
		/// DETAILタグ
		/// </summary>
		[System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
		public RootDetail Detail { get; set; }

		/// <summary>
		/// Headタグ用クラス
		/// </summary>
		public class RootHead
		{
			/// <summary>
			/// ReceivedDateタグ
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "ReceivedDate", IsNullable = false)]
			public string ReceivedDate { get; set; }

			/// <summary>
			/// TransmissionDateタグ
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
			public string TransmissionDate { get; set; }
		}


		/// <summary>
		/// Detailタグ用クラス
		/// </summary>
		public class RootDetail
		{
			/// <summary>
			/// Commonタグ
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "Common", IsNullable = false)]
			public DetailCommon Common { get; set; }

			/// <summary>
			/// SettingInfoタグ
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute( IsNullable = false)]
			public StatusInfo[] StatusInfo { get; set; }
		}

		/// <summary>
		/// Commonタグ用クラス
		/// </summary>
		public class DetailCommon
		{ 
			#region プロパティ
			/// <summary>
			/// ResultCodeタグ用
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "ResultCode", IsNullable = false)]
			public string ResultCode { get; set; }

			/// <summary>
			/// Messageタグ用
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "Message", IsNullable = false)]
			public string Message { get; set; }
			#endregion
		}

		/// <summary>
		/// StatusInfoタグ用クラス
		/// </summary>
		public class StatusInfo
		{
			#region プロパティ
			/// <summary>
			/// ステイタス
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "Status", IsNullable = false)]
			public string Status { get; set; }

			/// <summary>
			/// 顧客表示名称(ｶﾅ)
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanamei", IsNullable = false)]
			public string Kanamei { get; set; }

			/// <summary>
			/// 顧客表示名称(漢字)
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "Kanjimei", IsNullable = false)]
			public string Kanjimei { get; set; }

			/// <summary>
			/// 基準日
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "BaseDate", IsNullable = false)]
			public string BaseDate { get; set; }

			/// <summary>
			/// 初度登録日
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "FirstRegisterDate", IsNullable = false)]
			public string FirstRegisterDate { get; set; }

			/// <summary>
			/// 振当て状況区分
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "AssignmentKb", IsNullable = false)]
			public string AssignmentKb { get; set; }

			/// <summary>
			/// 登録状況区分
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "RegistrationKb", IsNullable = false)]
			public string RegistrationKb { get; set; }

			/// <summary>
			/// 車両到着状況区分
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "ArrivalKb", IsNullable = false)]
			public string ArrivalKb { get; set; }

			/// <summary>
			/// ロケ情報
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "Location", IsNullable = false)]
			public string Location { get; set; }

			/// <summary>
			/// 遅れフラグ
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "DelayFlg", IsNullable = false)]
			public string DelayFlg { get; set; }


			/// <summary>
			/// 営業担当コード
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "TantoCd", IsNullable = false)]
			public string TantoCd { get; set; }


			/// <summary>
			/// 営業担当名
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "TantoName", IsNullable = false)]
			public string TantoName { get; set; }


			/// <summary>
			/// 注文書No
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "OrderNo", IsNullable = false)]
			public string OrderNo { get; set; }


			/// <summary>
			/// 車種
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "CarType", IsNullable = false)]
			public string CarType { get; set; }


			/// <summary>
			/// 陸運支局コード
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "Flame", IsNullable = false)]
			public string Flame { get; set; }


			/// <summary>
			/// 陸運支局名
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "RikushiName", IsNullable = false)]
			public string RikushiName { get; set; }


			/// <summary>
			/// 分類番号
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "BunruiNo", IsNullable = false)]
			public string BunruiNo { get; set; }

			/// <summary>
			/// 用途コード
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "YoutoCd", IsNullable = false)]
			public string YoutoCd { get; set; }

			/// <summary>
			/// 車両番号
			/// </summary>
			[System.Xml.Serialization.XmlElementAttribute(ElementName = "CarNo", IsNullable = false)]
			public string CarNo { get; set; }

			#endregion
		}
	}
}
