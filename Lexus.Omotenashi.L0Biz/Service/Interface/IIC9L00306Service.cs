using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
	public interface IIC9L00306Service
	{
		/// <summary>
		/// ウォッチ設定値情報取得
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		IC9L00306Model GetWatchSettings(IC9L00306RequestXmlData request);


		/// <summary>
		/// ウォッチ設定値情報返却用のXML作成
		/// </summary>
		/// <param name="creCommon"></param>
		/// <param name="washFunc"></param>
		/// <param name="rcvDate"></param>
		/// <returns></returns>
		IC9L00306ResponseXmlData CreateResponseXml(IC9L00306ResponseXmlData.DetailCommon creCommon, IC9L00306Model watchSettings, DateTime rcvDate);

		/// <summary>
		/// リクエストXMLチェックメソッド
		/// </summary>
		/// <param name="xmlData"></param>
		void CheckXmlData(IC9L00306RequestXmlData xmlData);
	}
}
