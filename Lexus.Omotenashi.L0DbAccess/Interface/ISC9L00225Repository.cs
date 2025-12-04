using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L00225_新規登録・お客様検索のデータアクセスInterface
    /// </summary>
    public interface ISC9L00225Repository
    {
        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoList(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel);

        /// <summary>
        /// ai21・i-CROP-Jの顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="rikushiCd">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="KnOkyakuse">お客姓カナ</param>
        /// <param name="KnOkyakume">お客名カナ</param>
        /// <param name="KjOkyakum">お客名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種</param>
        /// <param name="CdTantoSc">担当SC</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="searchPattern">検索方式</param>
        /// <param name="allStoreFlg">全店舗フラグ</param>
        /// <returns>顧客車両情報</returns>
        DataTable GetCarAndCostomerInfoListForAi21ICJ(string kaisyaCd, string tenpoCd, string rikusimKj, string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1");

        /// <summary>
        /// 顧客車両情報を取得(車両あり)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <param name="KnOkyakuse">お客姓カナ</param>
        /// <param name="KnOkyakume">お客名カナ</param>
        /// <param name="KjOkyakum">お客名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種</param>
        /// <param name="CdTantoSc">担当SC</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="CdDealer">ディーラーコード</param>
        /// <param name="allStoreFlg">全店舗フラグ</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoListForAi21(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc, string CdDcstmr, string CdDealer = "", string allStoreFlg = "1");

        /// <summary>
        /// 顧客車両情報を取得(車両あり)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoListForICJ(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1");

        /// <summary>
        /// 顧客車両情報を取得(車両なし)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="okyakuCd">お客様コード</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoListForAi21NoCar(string kaisyaCd, string tenpoCd, string okyakuCd);

        /// <summary>
        /// 顧客車両情報を取得(車両なし)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="okyakuCd">お客様コード</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoListForICJNoCar(string kaisyaCd, string tenpoCd, string okyakuCd);

        /// <summary>
        /// 基幹、おもてなしSysの顧客・車両を検索する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <param name="KnOkyakuse">カナ氏名（性）</param>
        /// <param name="KnOkyakume">カナ氏名（名）</param>
        /// <param name="KjOkyakum">漢字氏名</param>
        /// <param name="NoTel">電話番号</param>
        /// <returns>顧客・車両情報</returns>
        DataTable GetCarAndCustomerInfoListForOmtns(string kaisyaCd, string tenpoCd, string rikusimKj,string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc, string allStoreFlg = "1");

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCostomerInfoListForOmtns(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string CdDcstmr, string CdCstmr);

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        DataTable GetCarAndCustInfoForOmtns(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

        /// <summary>
        /// ゲートカメラマスタ情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="cameraList">除外カメラコードリスト</param>
        /// <returns></returns>
        DataTable GetGetoCameraMaster(string kaisyaCd, string tenpoCd, string[] cameraList);

        /// <summary>
        /// 顧客車両情報を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdCstmr"></param>
        /// <param name="CdVcl"></param>
        /// <returns></returns>
        DataTable GetCarAndCostomerInfo(string kaisyaCd, string CdCstmr, string CdVcl);

        /// <summary>
        /// SCリストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="scCode">SC役職コード</param>
        /// <returns>スタッフ情報</returns>
        DataTable GetSCSyainList(string kaisyaCd, string tenpoCd, string scCode);

        /// <summary>
        /// 陸支名称リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns>スタッフ情報</returns>
        DataTable GetRikusiList(string kaisyaCd);

        /// <summary>
        /// 陸支名称から陸支コードを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="rikusimKj">陸支名称</param>
        /// <returns>陸支コード</returns>
        string GetRikushiCd(string kaisyaCd, string rikusimKj);

        /// <summary>
        /// ai21（レプリカDB）の顧客車両情報取得SQLを生成
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="rikushiCd">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="KnOkyakuse">お客姓カナ</param>
        /// <param name="KnOkyakume">お客名カナ</param>
        /// <param name="KjOkyakum">お客名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種</param>
        /// <param name="CdTantoSc">担当SC</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="allStoreFlg">全店舗フラグ</param>
        /// <returns>顧客車両情報取得SQL</returns>
        string GetCarAndCostomerInfoListForAi21Search(string kaisyaCd, string tenpoCd, string rikusimKj,
           string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
           string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
           string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1");

        /// <summary>
        /// i-CROP-J（レプリカDB）の顧客車両情報取得SQLを生成
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="rikushiCd">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="KnOkyakuse">お客姓カナ</param>
        /// <param name="KnOkyakume">お客名カナ</param>
        /// <param name="KjOkyakum">お客名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種</param>
        /// <param name="CdTantoSc">担当SC</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="allStoreFlg">全店舗フラグ</param>
        /// <returns>顧客車両情報取得SQL</returns>
        string GetCarAndCostomerInfoListForICJSearch(string kaisyaCd, string tenpoCd, string rikusimKj,
            string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
            string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
            string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1");
        /// <summary>
        /// ai21（レプリカDB）顧客の該当件数取得元SQLを生成
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="rikushiCd">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="KnOkyakuse">お客姓カナ</param>
        /// <param name="KnOkyakume">お客名カナ</param>
        /// <param name="KjOkyakum">お客名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種</param>
        /// <param name="CdTantoSc">担当SC</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="allStoreFlg">全店舗フラグ</param>
        /// <returns>件数取得元SQL</returns>
        string GetCarAndCostomerInfoListForAi21Count(string kaisyaCd, string tenpoCd, string rikusimKj,
            string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
            string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
            string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1");

        /// <summary>
        /// i-CROP-J（レプリカDB）顧客の該当件数取得元SQLを生成
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="rikushiCd">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="KnOkyakuse">お客姓カナ</param>
        /// <param name="KnOkyakume">お客名カナ</param>
        /// <param name="KjOkyakum">お客名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種</param>
        /// <param name="CdTantoSc">担当SC</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="allStoreFlg">全店舗フラグ</param>
        /// <returns>件数取得元SQL</returns>
        string GetCarAndCostomerInfoListForICJCount(string kaisyaCd, string tenpoCd, string rikusimKj,
            string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo,
            string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel,
            string NoSaysyu, string CdTantoSc, string CdDcstmr, string allStoreFlg = "1");

        /// <summary>
        /// おもてなし顧客の該当件数を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="rikushiCd">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="KnOkyakuse">お客姓カナ</param>
        /// <param name="KnOkyakume">お客名カナ</param>
        /// <param name="KjOkyakum">お客名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="NoSaysyu">車種</param>
        /// <param name="CdTantoSc">担当SC</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <param name="allStoreFlg">全店舗フラグ</param>
        /// <returns>件数</returns>
        int GetCarAndCustomerInfoListForOmtnsCount(string kaisyaCd, string tenpoCd, string rikusimKj, string rikushiCd, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume, string KjOkyakum, string NoTel, string NoSaysyu, string CdTantoSc, string allStoreFlg = "1");

        /// <summary>
        /// 来店予定情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="setFlg">J客設定フラグ</param>
        /// <returns>来店予定情報</returns>
        DataTable GetReservationList(string kaisyaCd, string tenpoCd, bool setFlg);
    }
}
