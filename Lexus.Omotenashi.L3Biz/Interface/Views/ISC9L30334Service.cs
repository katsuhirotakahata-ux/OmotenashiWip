using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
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
        /// <returns></returns>
        SC9L30334Model GetViewInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="ro">退店登録クラス</param>
        /// <returns>処理結果</returns>        
        int RegistOutside(CommonKey ck, RegistOutside ro);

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
