
namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IKaisoService
    {
        /// <summary>
        /// 回送指示/取消登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="Siji"></param>
        /// <returns></returns>
        int SetKaisoSiji(CommonKey ck, KaisoSiji Siji);
    }
}
