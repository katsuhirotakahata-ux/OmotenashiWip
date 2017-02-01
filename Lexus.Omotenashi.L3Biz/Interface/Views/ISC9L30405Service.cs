using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    public interface ISC9L30405Service
    {
        /// <summary>
        /// 車両検索結果一覧情報の取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="NoNoseiri">登録NO整理番号</param>
        /// <returns>車両検索結果一覧モデル</returns>
        SC9L30405Model GetViechleInfo(CommonKey ck, string NoNoseiri);
    }
}
