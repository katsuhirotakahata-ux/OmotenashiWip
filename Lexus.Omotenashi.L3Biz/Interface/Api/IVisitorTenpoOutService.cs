
namespace Lexus.Omotenashi.L3Biz.Service.Interface
{
    public interface IVisitorTenpoOutService
    {
        /// <summary>
        /// 関数名呼び出し
        /// </summary>
        /// <returns>関数名</returns>
        string GetFuncID();

        /// <summary>
        /// 退店登録
        /// </summary>
        /// <param name="commonKey">共通キークラス</param>
        /// <param name="registOutside">退店登録クラス</param>
        /// <returns></returns>
        int Set(CommonKey commonKey, RegistOutside registOutside);
    }
}
