using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L2Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20125_非通知設定管理画面サービスのInterface
    /// </summary>
    public interface ISC9L20125Service
    {
        /// <summary>
        /// 非通知種別情報リストを取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>非通知種別情報リスト</returns>
        List<NonNotifyTypeData> GetNonNotifyTypeList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 非通知車両情報リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="nonNotifyType">非通知種別</param>
        /// <param name="memo">メモ</param>
        /// <param name="regNumber">登録No</param>
        /// <returns>非通知車両情報リスト</returns>
        List<SC9L20125ChipData> GetNonNotifyVclList(string kaisyaCd, string tenpoCd, string nonNotifyType, string memo, string regNumber);

        /// <summary>
        /// 非通知車両情報を削除
        /// </summary>
        /// <param name="htsyaryoCd">非通知車両ID</param>
        /// <returns>処理結果</returns>
        int DeleteNonNotifyVcl(decimal htsyaryoCd);
    }
}
