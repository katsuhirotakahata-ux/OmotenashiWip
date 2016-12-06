using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20145_非通知設定管理(顔認証)画面サービスのInterface
    /// </summary>
    public interface ISC9L20145Service
    {
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        List<SC9L20145Detail> GetInitData(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="searchType">検索タイプ</param>
        /// <returns></returns>
        List<SC9L20145Detail> SearchDetail(string kaisyaCd, string tenpoCd, string searchType);

        /// <summary>
        /// 取消
        /// </summary>
        /// <returns></returns>
        int Reset(string kaisyaCd, string tenpoCd, string searchType, string KaoTutiId, string KaoTourokuId, string KaoTouHttId);
    }
}
