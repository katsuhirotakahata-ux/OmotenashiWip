using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// お客様チップ情報
    /// </summary>
    public interface ISC9L30337Repository : IL3BaseRepository
    {
        /// <summary>
        /// お客様情報取得(フロア全て)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfoAll(string aCdKaisya, string aCdTenpo, string aOrder = null);
        
        /// <summary>
        /// お客様情報取得(フロア毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdTFloor"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfoTFloor(string aCdKaisya, string aCdTenpo, string aCdTFloor, string aOrder = null);

        /// <summary>
        /// お客様情報取得(エリア毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdTFloor"></param>
        /// <param name="tArea"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfoTArea(string aCdKaisya, string aCdTenpo, string aCdTArea, string aOrder = null);

        /// <summary>
        /// お客様情報取得(エリアテーブル毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdTFloor"></param>
        /// <param name="tArea"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfoTAreaTable(string aCdKaisya, string aCdTenpo, string aCdTArea, string aNoTable, string aOrder = null);

        /// <summary>
        /// お客様情報取得(来店通知毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfoRtt(string aCdKaisya, string aCdTenpo, decimal aRttId, string aOrder = null);

        /// <summary>
        /// お客様情報取得(チップ単位) 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfoRttChip(string aCdKaisya, string aCdTenpo, decimal aRttId, decimal aChipNo, string aOrder = null);

        /// <summary>
        /// 同伴者リスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<COMPANION_DTO> GetCompanionList(string cdKaisya, string cdTenpo, decimal rttId);
    }
}
