using Lexus.Omotenashi.L2Biz.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// SC9L20218_洗車一覧ボードサービス
    /// </summary>
    public interface ISC9L20218Service
    {
        /// <summary>
        /// 洗車一覧を取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="knOkyakuseum">お客様名</param>
        /// <param name="noSeiriNo">車番</param>
        /// <returns></returns>
        List<SC9L20218Detail> GetWashCarList(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo);

        /// <summary>
        /// 洗車一覧をCSVデータで取得します。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="knOkyakuseum">お客様名</param>
        /// <param name="noSeiriNo">車番</param>
        /// <returns></returns>
        string GetWashCarCsv(string kaisyaCd, string tenpoCd, string knOkyakuseum, string noSeiriNo);
    }
}
