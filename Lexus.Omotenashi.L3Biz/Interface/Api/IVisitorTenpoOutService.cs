
using Lexus.Omotenashi.L0Biz.Models;
namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IVisitorTenpoOutService
    {
        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns></returns>
        int Set(CommonKey commonKey, RegistOutside registOutside);

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns></returns>
        int Set(CommonParameter commonParam, RegistOutside registOutside);

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="cp"></param>
        /// <param name="registOutside"></param>
        /// <returns></returns>
        int SetTaiten(CommonParameter cp, RegistOutside registOutside);
    }
}
