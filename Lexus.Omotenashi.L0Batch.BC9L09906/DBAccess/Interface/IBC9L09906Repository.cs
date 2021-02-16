using Lexus.Omotenashi.BC9L09906DBAccess.DTO;
namespace Lexus.Omotenashi.BC9L09906DBAccess.Interface
{
    public interface IBC9L09906Repository
    {
        /// <summary>
        /// 会社コードDB取得
        /// </summary>
        void SelectKaisyaCodeDB();

        /// <summary>
        /// ai21運用情報データ取得
        /// </summary>
        /// <returns></returns>
        BC9L09906TVWL041TDTO GetAi21Unyo();

        /// <summary>
        /// ai21運用情報データ更新
        /// </summary>
        /// <param name="flOnlnFail"></param>
        void UpdateAi21Unyo(string flOnlnFail);

        /// <summary>
        /// ai21運用情報データ追加
        /// </summary>
        /// <param name="flOnlnFail"></param>
        void InsertAi21Unyo(string flOnlnFail);
    }
}
