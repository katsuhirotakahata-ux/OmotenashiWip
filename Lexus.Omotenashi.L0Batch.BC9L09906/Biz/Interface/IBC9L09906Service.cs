using Lexus.Omotenashi.BC9L09906Biz.Models;

namespace Lexus.Omotenashi.BC9L09906Biz.Interface
{
    public interface IBC9L09906Service
    {
        /// <summary>
        /// ai21疎通確認
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="model"></param>
        void TryConnectToAi21(BC9L09906Model model);

        /// <summary>
        /// ai21疎通結果登録
        /// </summary>
        /// <param name="Ai21ScheduleModelList"></param>
        /// <param name="OmtnsScheduleModelList"></param>
        void SaveConnectionResult(BC9L09906Model model);
    }
}
