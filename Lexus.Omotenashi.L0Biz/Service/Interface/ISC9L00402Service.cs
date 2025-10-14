using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L00402_顧客車両情報検索サービスのInterface
    /// </summary>
    public interface ISC9L00402Service
    {
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cameraList">除外カメラコードリスト</param>
        /// <returns></returns>
        List<SC9L00402SelectItems> GetInitData(string kaisyaCd, string tenpoCd, string[] cameraList);

        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tuutiDt">通知日</param>
        /// <returns></returns>
        List<SC9L00402Detail> SearchDetail(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel);

        /// <summary>
        /// 画面入力値より新規におもてなし顧客車両情報を作成（おもてなしDB更新・追加）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録ＮＯ陸支名称く氏</param>
        /// <param name="noSyasyuKb">登録ＮＯ車種区分</param>
        /// <param name="noGyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="noSeiriNo">登録ＮＯ整理番号</param>
        /// <param name="KnOkyakuse">お客様カナ姓</param>
        /// <param name="KnOkyakume">お客様カナ名</param>
        /// <param name="KjOkyakum">お客さま名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="mode"></param>
        /// <param name="OutCdVcl">おもてなし車両の車両ID</param>
        /// <param name="OutCdCstmr">おもてなし顧客の顧客ID</param>
        /// <returns></returns>
        string CreateVclAndCustFromNew(string kaisyaCd, string tenpoCd, string userId, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string flgToho, string visitPurposeSel, string mode, ref decimal? OutCdVcl, ref decimal? OutCdCstmr);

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
        string CreateNewCustomer(string kaisyaCd, string tenpoCd, string userId, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string orgCdCstmr, string orgCdVcl, string flgToho, string visitPurposeSel, string mode, ref decimal? OutCdVcl, ref decimal? OutCdCstmr);

    }
}
