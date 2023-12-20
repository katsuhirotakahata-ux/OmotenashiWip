using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 来店通知APIデータアクセスクラスのInterface
    /// </summary>
    public interface INotifyVisitRepository
    {
        /// <summary>
        /// 来店通知テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        int InsertTVWL225T(TVWL225TDTO dto, DbTransaction tx = null);

        /// <summary>
        /// 顧客基本テーブル作成処理
        /// </summary>
        /// <param name="dto">顧客基本テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        int MergeTVWL010T(TVWL010TDTO dto, DbTransaction tx);

        /// <summary>
        /// 車両基本テーブル作成処理
        /// </summary>
        /// <param name="dto">車両基本テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        int MergeTVWL011T(TVWL011TDTO dto, DbTransaction tx);

        /// <summary>
        /// お客様名同一フラグ判定
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        decimal GetCdkanrencstmr(decimal CdVcl, decimal CdCstmr);

        /// <summary>
        /// 複製先予約を取得
        /// </summary>
        /// <param name="CdYoyaku">予約ID</param>
        /// <returns></returns>
        DataTable GetCopyReservation(decimal CdYoyaku);

        /// <summary>
        /// 使用者名取得
        /// </summary>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        DataTable GetSiyosyaMe(decimal CdCstmr);

        /// <summary>
        /// スタッフ名取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="CdStaff">担当スタッフコード</param>
        /// <returns></returns>
        string GetStaffMe(string kaisyaCd, string tenpoCd, string CdStaff);

        /// <summary>
        /// スタッフ名取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="CdStaff">担当スタッフコード</param>
        /// <returns></returns>
        string GetPStaffMe(string kaisyaCd, string tenpoCd, string CdStaff);

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        string GetFgRyuui(string kaisyaCd, string tenpoCd, decimal CdVcl, decimal CdCstmr, string[] CdKotei);

        /// <summary>
        /// 購入店舗名
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        string GetMjKonyutenpo(decimal CdVcl, decimal CdCstmr);

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <returns></returns>
        string GetFgTanjyobi(string kaisyaCd, string CdDcstmr);

        /// <summary>
        /// 入出庫区分名称
        /// </summary>
        /// <param name="CdNyusyukko">入出庫区分</param>
        /// <returns></returns>
        string GetCdNyusyukko(string kaisyaCd, string tenpoCd, string CdNyusyukko);

        /// <summary>
        /// 販売店コード
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="hanbaitnCd">販売店コード</param>
        /// <param name="lexhanCd">レクサス販売店コード</param>
        void GetHanbaitenCode(string kaisyaCd, string tenpoCd, ref string hanbaitnCd, ref string lexhanCd);

        /// <summary>
        /// メールマスタ取得
        /// </summary>
        /// <returns></returns>
        DataTable GetMailSettingMaster(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// メール文面マスタ取得
        /// </summary>
        /// <returns></returns>
        DataTable GetMailSettingBMMaster(string kaisyaCd, string tenpoCd,string blockCd,string mailCd);

        /// <summary>
        /// メールaddress取得
        /// </summary>
        /// <returns></returns>
        string GetMailAddress(string kaisyaCd, string tenpoCd, string CdStaff);

        // TODO
        // L2と統合する必要有

        /// <summary>
        /// 顧客ID採番
        /// </summary>
        /// <returns>顧客ID</returns>
        decimal GetCstmrCd(DbTransaction trans = null);

        /// <summary>
        /// 車両ID採番
        /// </summary>
        /// <returns>車両ID</returns>
        decimal GetVclCd(DbTransaction trans = null);

        /// <summary>
        /// 来店通知物理削除
        /// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <param name="tx">トランザクション</param>
        /// <returns></returns>
        int DeleteRaitenTuti(decimal CdRtt, DbTransaction tx);

        /// <summary>
        /// 複製先来店通知取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="DtKenti">検知日時</param>
        /// <param name="KjRikusim">陸支</param>
        /// <param name="KbNosyasyu">車種区分</param>
        /// <param name="CdNogyotai">業態コード</param>
        /// <param name="NoNoseiri">整理No</param>
        /// <returns></returns>
        DataTable GetCopyRaitenTuti(string CdKaisya, string CdTenpo, DateTime DtKenti, string KjRikusim, string KbNosyasyu, string CdNogyotai, string NoNoseiri);


        /// <summary>
        /// 予約IDから複製先来店通知取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtKenti">検知日時</param>
        /// <returns></returns>
        DataTable GetCopyRaitenTutiFromYoyaku(string CdKaisya, string CdTenpo, decimal cdYoyaku, DateTime dtKenti);

        /// <summary>
        /// 申し送りリスト紐づけ解除/// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <param name="tx">トランザクション</param>
        /// <returns></returns>
        int UpdateTVWL022T(string CdKaisya, string CdTenpo, decimal CdRtt,decimal CdVcl, decimal CdCstmr, DbTransaction tx);

        /// <summary>
        /// 顧客予備区分のタイトルと値名称の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdCstmr"></param>
        /// <param name="MjBlockid"></param>
        /// <param name="MjKubunid"></param>
        /// <returns></returns>
        DataTable GetCustomersYobiKbn(string kaisyaCd, string CdCstmr, bool ai21kbn,
            string MjBlockid1, string MjKubunid1, string column1
            , string MjBlockid2, string MjKubunid2, string column2);

        /// <summary>
        /// 車両予備区分のタイトルと値名称の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdCstmr"></param>
        /// <param name="MjBlockid"></param>
        /// <param name="MjKubunid"></param>
        /// <returns></returns>
        DataTable GetCarYobiKbn(string kaisyaCd, string CdCstmr, string CdNorikusi, string KbNosyasyu, string CdNogyotai, string NoNoseiri, bool ai21kbn,
            string MjBlockid1, string MjKubunid1, string column1
            , string MjBlockid2, string MjKubunid2, string column2);

        /// <summary>
        /// 顧客関連性を登録
        /// </summary>
        /// <param name="dto">顧客関連性DTO</param>
        /// <returns></returns>
        int SetRenkeiCustomerInfo(TVWL013TDTO dto, DbTransaction tx);

        /// <summary>
        /// 陸支名称DB存在チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns></returns>
        int GetRikush(string rikush);

        /// <summary>
        /// 陸支名称DBの陸支コードの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="rikush">陸支名称</param>
        /// <returns></returns>
        string GetRikush(string kaisyaCd, string rikush, DbTransaction tx);

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        /// <returns>来店通知ID</returns>
        decimal GetRttCd(DbTransaction trans = null);

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        /// <returns>来店通知ID</returns>
        decimal GetCdRttFromCdVclCdCstmr(string CdKaisya,string TempoCd, decimal? OutCdVcl, decimal? OutCdCstmr, DbTransaction trans = null);


        /// <summary>
        /// ゲートカメラマスタ情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdGcamera"></param>
        /// <returns></returns>
        string GetGetoCameraMaster(string kaisyaCd, string tenpoCd, string cdGcamera);

        /// <summary>
        /// 顧客関連情報取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdKanrencstmr">関連顧客ID</param>
        /// <returns></returns>
        int GetRenKeiInfo(decimal CdVcl, decimal CdCstmr, decimal CdKanrencstmr);

        /// <summary>
        /// 未来目的取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="addMonth">未来予約を取得する対象にする月数</param>
        /// <returns>未来予約情報</returns>
        DataTable GetMiraiYotei(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, int addMonth);

        /// <summary>
        /// 受信ナンバーからAi21の車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoForAi21j(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

        /// <summary>
        /// 受信ナンバーからi-CROP-Jの車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoForICJ(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

        /// <summary>
        /// 受信ナンバーからおもてなし_顧客基本とおもてなし_車両基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

    }
}
