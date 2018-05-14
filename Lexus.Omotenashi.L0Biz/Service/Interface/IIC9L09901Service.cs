using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
	public interface IIC9L09901Service
	{
		/// <summary>
		/// T-Connect開通ステイタス取得
		/// </summary>
		/// <param name="postData"></param>
		/// <returns></returns>
		IC9L09901ResponseXmlData GetTConnectStatus(string postData);

		/// <summary>
		/// リクエストXMLチェックメソッド
		/// </summary>
		/// <param name="xmlData"></param>
		void CheckXmlData(IC9L09901RequestXmlData xmlData);
	}
}
