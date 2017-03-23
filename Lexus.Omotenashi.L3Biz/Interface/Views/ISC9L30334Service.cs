using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public interface ISC9L30334Service
    {
        /// <summary>
        /// 飲み物マスタを表示分を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>ドリンクマスタリスト</returns>
        L30313_DrinkData_noda GetTeicyaMasterDisp_noda(CommonKey cmnkey);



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
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        Dictionary<string, string> GetPushNofityNo();
    }
}
