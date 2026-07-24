using System.Collections.Generic;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    public interface IBC9L20160Service
    {
        /// <summary>
        /// TVWL010Tに登録されている顔画像パスを取得する。
        /// TVWL010Tは店舗コードを保持していないため、
        /// 会社コード単位で一括取得して再利用する。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="imageRoot">画像ルートパス</param>
        /// <returns>TVWL010T登録ファイル</returns>
        HashSet<string> GetFilesFromTVWL010T(string kaisyaCd, string imageRoot);
        /// <summary>
        /// 未使用画像削除（販売店・店舗単位）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="imageRoot">画像ルートパス</param>
        /// <param name="registeredFiles">TVWL010T登録ファイル</param>
        /// <param name="processMode">動作モード</param>
        void CleanUnusedImages(string kaisyaCd, string tenpoCd, string imageRoot, HashSet<string> registeredFiles, string processMode);
    }
}
