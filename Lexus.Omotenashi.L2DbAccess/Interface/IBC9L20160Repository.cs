using System.Data;

namespace Lexus.Omotenashi.L2DbAccess.Interface
{
    public interface IBC9L20160Repository
    {
        /// <summary>
        /// TVWL010T登録ファイル取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns></returns>
        DataTable GetFilesFromTVWL010T(string kaisyaCd);
        /// <summary>
        /// TVWL226T登録ファイル取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        DataTable GetFilesFromTVWL226T(string kaisyaCd, string tenpoCd);
    }
}
