
namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IKaisoService
    {
        /// <summary>
        /// 回送指示 登録/取消
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="Siji"></param>
        /// <returns></returns>
        int SetKaisoSiji(CommonKey ck, KaisoSijiInfo Siji);

        /// <summary>
        /// 回送応対 登録/取消
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="Siji"></param>
        /// <returns></returns>
        int SetKaisoAnswer(CommonKey ck, KaisoAnswerInfo Siji);
    }
}
