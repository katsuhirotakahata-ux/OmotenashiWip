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
    /// 顧客基本操作APIインターフェース
    /// </summary>
    public interface IOmotenashiKokyakuService
    {
        /// <summary>
        /// 顧客関連性の作成及び更新
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdSiyosha">使用者顧客ID</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string CreateUpdateRelation(decimal CdVcl, decimal CdCstmr, decimal? CdSiyosha);

        /// <summary>
        /// おもてなし_顧客基本の作成及び更新.
        /// </summary>
        /// <param name="Kokyaku">おもてなし_顧客基本Model(名義人用)</param>
        /// <param name="Siyosha">おもてなし_顧客基本Model(使用者用)</param>
        /// <returns>処理結果コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string CreateUpdate(OmotenashiKokyakuModel Kokyaku, OmotenashiKokyakuModel Siyosha);

        /// <summary>
        /// 使用者更新
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdOkyaku">お客コード</param>
        /// <param name="CdNorikusi">陸支コード</param>
        /// <param name="KbNosyasyu">車種区分</param>
        /// <param name="CdNogyotai">業態コード</param>
        /// <param name="NoNoseiri">整理No</param>
        /// <param name="KjOkyakum1">お客名１</param>
        /// <param name="KjOkyakum2">お客名２</param>
        /// <param name="KjSiyosya">使用者名</param>
        /// <returns>おもてなし_顧客基本</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        OmotenashiKokyakuModel CreateUpdateSiyosya(string CdKaisya, decimal CdVcl, decimal CdCstmr, string CdOkyaku, string CdNorikusi, string KbNosyasyu, string CdNogyotai, string NoNoseiri, string KjOkyakum1, string KjOkyakum2, string KjSiyosya);

        /// <summary>
        /// お客様属性の更新
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="KbSyutokuMoto">取得元</param>
        /// <param name="KbSyryskbt">車両識別区分</param>
        /// <param name="CdHanbaiKaisya">販売会社コード</param>
        /// <param name="CdHanbaiTenpo">販売店舗コード</param>
        /// <param name="CdStaffTenpo">スタッフ担当店舗</param>
        /// <param name="KjSyamei">車名</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns>属性コード</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        /// <exception cref="ApplicationException">DB更新エラーの場合に送出する</exception>
        string SetKyakuzokusei(string CdKaisya, string CdTenpo, string KbSyutokuMoto, string KbSyryskbt, string CdHanbaiKaisya, string CdHanbaiTenpo, string CdStaffTenpo, string KjSyamei, decimal CdCstmr);

        /// <summary>
        /// Ai21車両検索
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rikusimKj"></param>
        /// <param name="noSyasyuKb"></param>
        /// <param name="noGyotaiCd"></param>
        /// <param name="noSeiriNo"></param>
        /// <returns></returns>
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
        /// <param name="noSyasyuKb">登録NO車種番号</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報顧客情報</returns>
        DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);


        /// <summary>
        /// 顧客IDを新規で採番
        /// </summary>
        /// <returns>顧客ID</returns>
        decimal GetCdCstmr();
    }
}
