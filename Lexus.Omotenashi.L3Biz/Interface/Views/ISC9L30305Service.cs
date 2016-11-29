using System.Collections.Generic;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L3Biz.Service.Interface.Views
{

    public interface ISC9L30305Service
    {
        /// <summary>
        /// 退店客リスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        SC9L30305Model GetViewInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="ro">退店登録クラス</param>
        /// <returns>処理結果</returns>
        int RegistOutside(CommonKey ck, RegistOutside ro);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck">Commonkey</param>
        /// <param name="cdRtt">通知ID</param>
        /// <param name="panousya">納車時駐車エリアコード</param>
        /// <returns></returns>
        int PushVisitor(CommonKey ck, string cdRtt, string panousya);


        /// <summary>
        /// PUSH通知番号の取得
        /// </summary>
        /// <returns></returns>
        Dictionary<string, string> GetPushNofityNo();



    }
}
