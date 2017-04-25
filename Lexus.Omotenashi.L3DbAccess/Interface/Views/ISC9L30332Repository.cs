using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    /// <summary>
    /// お客様行先管理画面(統合管理タブ)
    /// </summary>
    public interface ISC9L30332Repository : IL3BaseRepository
    {
        #region 初期ステータス取得
        /// <summary>
        /// レイアウト設定を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="LayoutId"></param>
        /// <returns></returns>
        List<LAYOUT_DTO> GetLayout(string cdKaisya, string cdTenpo, string LayoutId);

        /// <summary>
        /// フロア情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<TFLOOR_DTO> GetTFloorInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// エリア情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<TAREA_DTO> GetTAreaInfo(string cdKaisya, string cdTenpo);
        #endregion

        #region お客様情報
        /// <summary>
        /// お客様情報取得(フロア全て)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfo(string cdKaisya, string cdTenpo);
        
        /// <summary>
        /// お客様情報取得(フロア毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdTFloor"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfo(string cdKaisya, string cdTenpo, string cdTFloor);

        /// <summary>
        /// お客様情報取得(来店通知毎)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfo(string cdKaisya, string cdTenpo, decimal rttId);

        /// <summary>
        /// お客様情報取得(チップ単位) 
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        List<CSTMR_DTO> GetCustmrInfo(string cdKaisya, string cdTenpo, decimal rttId, decimal chipNo);

        /// <summary>
        /// 同伴者リスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<COMPANION_DTO> GetCompanionList(string cdKaisya, string cdTenpo, decimal rttId);
        #endregion

        #region SC情報取得

        /// <summary>
        /// SC情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="scCode"></param>
        /// <returns></returns>
        IEnumerable<STAFF_DTO> GetStaffData(string kaisyaCd, string tenpoCd, string scPstCode, string scCode = null);

        /// <summary>
        /// SCの応対人数を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        int CntOutaiVisitor(string kaisyaCd, string tenpoCd, string syainCd);

        /// <summary>
        /// 紐づけられたSCの社員コード
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        string GetOutaiSyainCode(string kaisyaCd, string tenpoCd, decimal rttId);
    	#endregion
    }
}
