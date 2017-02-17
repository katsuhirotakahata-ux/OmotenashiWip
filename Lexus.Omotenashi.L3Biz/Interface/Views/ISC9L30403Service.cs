using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface;

namespace Lexus.Omotenashi.L3Biz.Interface.Views
{
    public interface ISC9L30403Service
    {
        /// <summary>
        /// 駐車不可台数設定情報の取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <returns>駐車不可台数設定モデルリスト</returns>
        SC9L30403Model GetPareaInfo(CommonKey ck);

        /// <summary>
        /// 駐車不可台数の更新
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <param name="aData">更新する駐車エリアマスタのリスト</param>
        void UpdatePareaM(CommonKey ck, L30403_PareaM[] aData);
    }
}
