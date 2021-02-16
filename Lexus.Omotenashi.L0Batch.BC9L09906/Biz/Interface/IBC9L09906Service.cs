using Lexus.Omotenashi.BC9L09906Biz.Models;

namespace Lexus.Omotenashi.BC9L09906Biz.Interface
{
    public interface IBC9L09906Service
    {
        /// <summary>
        /// ai21疎通確認
        /// </summary>
        /// <param name="model"></param>
        void TryConnectToAi21(BC9L09906Model model);

        /// <summary>
        /// ai21疎通結果登録
        /// </summary>
        /// <param name="model"></param>
        void SaveConnectionResult(BC9L09906Model model);

        /// <summary>
        /// WebAPI「ai21運用情報連携登録IF」呼び出しデータを取得
        /// </summary>
        /// <param name="model"></param>
        void SetAi21UnyoRenkeiData(BC9L09906Model model);

        /// <summary>
        /// WebAPI「ai21運用情報連携登録IF」を呼び出す
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        IC9L09911ResponseXml CallWebApiAi21UnyoRenkei(BC9L09906Model model);
    }
}
