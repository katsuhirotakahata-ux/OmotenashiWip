using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30334;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public interface ISC9L30334Repository
    {
        /// <summary>
        /// 退店客リストの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visit: 来店時間, leave: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="page">ページャー設定</param>
        /// <returns></returns>
        List<SC9L30334_Visitor_DTO> GetAllClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, DateTime dateFrom, DateTime dateTo, int page);

        /// <summary>
        /// 検索退店客リストの取得(検索)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visit: 来店時間, leave: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="searchTarget">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <param name="page">ページャー設定</param>
        /// <returns></returns>
        List<SC9L30334_Visitor_DTO> GetSearchClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int searchTarget, string word, bool? isKanji, DateTime dateFrom, DateTime dateTo, int page);

        /// <summary>
        /// 検索退店客リストの取得(お客様検索からの遷移)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visit: 来店時間, leave: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="searchTarget">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <param name="page">ページャー設定</param>
        /// <returns></returns>
        List<SC9L30334_Visitor_DTO> GetSearchClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int searchTarget, string word, decimal rttId, decimal chipNo, bool? isKanji, DateTime dateFrom, DateTime dateTo, int page);

        /// <summary>
        /// 検索退店客リストの取得(お客様検索からの遷移)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visit: 来店時間, leave: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="searchTarget">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="isKanji">漢字フラグ</param>
        /// <param name="page">ページャー設定</param>
        /// <returns></returns>
        int CountClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int? searchTarget, string word, decimal? rttId, decimal? chipNo, bool? isKanji, DateTime dateFrom, DateTime dateTo);
    }
}
