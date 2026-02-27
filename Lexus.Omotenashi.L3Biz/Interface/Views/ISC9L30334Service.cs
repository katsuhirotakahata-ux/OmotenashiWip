using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using System;

namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public interface ISC9L30334Service
    {
        /// <summary>
        /// 退店客リスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <returns></returns>
        SC9L30334Model GetViewInfo(string cdKaisya, string cdTenpo, string sortTarget, string order, DateTime dateFrom, DateTime dateTo, int page);

        /// <summary>
        /// 退店客リスト取得（検索）
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="sortTarget">並び替え対象(visit: 来店時間, leave: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="searchTarget">検索対象項目(1: 名前、2: 車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <returns></returns>
        SC9L30334Model GetViewInfo(string cdKaisya, string cdTenpo, string sortTarget, string order, int searchTarget, string word, DateTime dateFrom, DateTime dateTo, int page);

        /// <summary>
        /// 退店客リスト取得（お客様検索からの遷移）
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="sortTarget">並び替え対象(visit: 来店時間, leave: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="searchTarget">検索対象項目(1: 名前、2: 車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <param name="dateFrom">開始日</param>
        /// <param name="dateTo">終了日</param>
        /// <returns></returns>
        SC9L30334Model GetViewInfo(string cdKaisya, string cdTenpo, string sortTarget, string order, int searchTarget, string word, decimal rttId, decimal chipNo, DateTime dateFrom, DateTime dateTo, int page);

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="ro">退店登録クラス</param>
        /// <returns>処理結果</returns>        
        int RegistOutside(CommonParameter cp, RegistOutside ro);

        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        Dictionary<string, string> GetPushNofityNo();
    }
}
