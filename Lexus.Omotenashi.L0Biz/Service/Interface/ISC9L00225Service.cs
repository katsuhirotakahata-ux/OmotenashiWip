using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L00225_新規登録・お客様検索サービスのInterface
    /// </summary>
    public interface ISC9L00225Service
    {
        /// <summary>
        /// 初期表示用の画面表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        SC9L00225Model GetInitData(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 明細部データを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">陸支名称</param>
        /// <param name="noSyasyuKb">車種区分</param>
        /// <param name="noGyotaiCd">業態コード</param>
        /// <param name="noSeiriNo">登録No整理番号</param>
        /// <param name="KnOkyakuse">お客様カナ姓</param>
        /// <param name="KnOkyakume">お客様カナ名</param>
        /// <param name="KjOkyakum">お客さま名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種名</param>
        /// <param name="CdTantoSc">担当SCコード</param>
        /// <param name="CdDealer">ディーラーコード</param>
        /// <param name="AllStoreFlg">全店舗検索フラグ</param>
        /// <param name="searchPattern">検索方式</param>
        /// <returns>検索結果</returns>
        List<SC9L00225Detail> SearchDetail(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
            string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc, string CdDealer, string AllStoreFlg, string[] customerType);

        /// <summary>
        /// 画面入力値より新規におもてなし顧客車両情報を作成（おもてなしDB更新・追加）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録ＮＯ陸支名称</param>
        /// <param name="noSyasyuKb">登録ＮＯ車種区分</param>
        /// <param name="noGyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="noSeiriNo">登録ＮＯ整理番号</param>
        /// <param name="KnOkyakuse">お客様カナ姓</param>
        /// <param name="KnOkyakume">お客様カナ名</param>
        /// <param name="KjOkyakum">お客さま名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="mode">表示モード</param>
        /// <param name="NoSaysyu">車種名</param>
        /// <param name="CdTantoSc">担当SCコード</param>
        /// <param name="OutCdVcl">おもてなし車両の車両ID</param>
        /// <param name="OutCdCstmr">おもてなし顧客の顧客ID</param>
        /// <returns></returns>
        string CreateVclAndCustFromNew(string kaisyaCd, string tenpoCd, string userId, string rikusimKj, string noSyasyuKb,
            string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string flgToho,
            string mode, string NoSaysyu, string CdTantoSc, ref decimal? OutCdVcl, ref decimal? OutCdCstmr);

        /// <summary>
        /// 来店通知予約紐づけ解除
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="userId">ユーザID</param>
        /// <param name="oldNotifyVisitModel">元の来店通知</param>
        /// <param name="OutCdVcl">登録した車両ID</param>
        /// <param name="OutCdCstmr">登録した顧客ID</param>
        /// <returns></returns>
        string InitRaitenTuti(string kaisyaCd, string tenpoCd, string userId, NotifyVisitModel oldNotifyVisitModel, ref decimal? OutCdVcl, ref decimal? OutCdCstmr);
        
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
