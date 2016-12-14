using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface IOC9L00216Repository
    {
        /// <summary>
        /// 呈茶マスタ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>選択可能な飲物リスト</returns>
        List<OC9L00216DTO.OC9L00216_Drink_DTO> GetTeicyaMaster(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// お客様情報の取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>お顧客情報DTO</returns>
        List<OC9L00216DTO.OC9L00216_Visitor_DTO> GetCustomerData(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 来店時紐づけ無し時に来店者のデータ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>お客様情報</returns>
        List<OC9L00216DTO.OC9L00216_Visitor_DTO> GetUsedCarCustomerData(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 座席情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="rchipNo">チップID</param>
        /// <returns>取得結果</returns>
        OC9L00216DTO.OC9L00216_MyLocation_DTO GetMyLocation(string kaisyaCd, string tenpoCd, decimal rttCd, decimal rchipNo);

        /// <summary>
        /// 店内エリア内のテーブルNoの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="rchipNo">チップID</param>
        /// <returns>テーブルNo</returns>
        List<OC9L00216DTO.OC9L00216_TableNo_DTO> GetTableNo(string kaisyaCd, string tenpoCd, decimal rttCd, decimal rchipNo);
    }
}
