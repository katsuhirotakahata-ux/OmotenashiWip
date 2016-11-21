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
    ///SC9L20123_顧客車両情報検索サービスのInterface
    /// </summary>
    public interface ISC9L20123Service
    {
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns></returns>
        List<SC9L20123Detail> GetInitData(string kaisyaCd, string tenpoCd, string tuutiDt);

        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns></returns>
        List<SC9L20123Detail> SearchDetail(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel);
 
        /// <summary>
        /// おもてなし顧客新規作成（おもてなしDB更新・追加）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rikusimKj"></param>
        /// <param name="noSyasyuKb"></param>
        /// <param name="noGyotaiCd"></param>
        /// <param name="noSeiriNo"></param>
        /// <param name="KnOkyakuse"></param>
        /// <param name="KnOkyakume"></param>
        /// <param name="KjOkyakum"></param>
        /// <param name="NoTel"></param>
        /// <returns></returns>
        string CreateNewCustomer(string kaisyaCd, string tenpoCd, string userId, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string flgToho, string visitPurposeSel,string mode, ref decimal? OutCdVcl, ref decimal? OutCdCstmr);
    }
}
