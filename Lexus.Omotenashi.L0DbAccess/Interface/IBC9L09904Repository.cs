using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// 顧客車両取込データアクセスインタフェース
    /// </summary>
    public interface IBC9L09904Repository
    {
        /// <summary>
        /// 取込対象データ取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="importCnt">取込件数</param>
        /// <returns>取込対象データ</returns>
        List<TVWL099WDTO> GetImportTarget(string cdKaisya, string cdTenpo, int importCnt);

        /// <summary>
        /// おもてなし_顧客基本、おもてなし_車両基本を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kjRikusim">陸支名称</param>
        /// <param name="kbNosyasyu">車種区分</param>
        /// <param name="cdNogyotai">業態コード</param>
        /// <param name="noNoseiri">整理番号</param>
        /// <returns>おもてなし_顧客基本、おもてなし_車両基本情報</returns>
        BC9L09904OmotenashiDTO GetOmotenashiInfo(string cdKaisya, string cdTenpo, string kjRikusim, string kbNosyasyu, string cdNogyotai, string noNoseiri);

        /// <summary>
        /// 来店者メモ更新
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="mjRtmemo">来店者メモ</param>
        /// <returns>更新件数</returns>
        int UpdateMjRtMemo(decimal cstmrCd, string mjRtmemo);

        /// <summary>
        /// お客様名更新
        /// </summary>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="knOkyakuse">お客様カナ姓</param>
        /// <param name="knOkyakume">お客様カナ名</param>
        /// <param name="kjOkyakum">お客さま名漢字</param>
        /// <returns>更新件数</returns>
        int UpdateOkyakumei(decimal cstmrCd, string knOkyakuse, string knOkyakume, string kjOkyakum);

        /// <summary>
        /// 車名更新
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="mjSyamei">車名</param>
        /// <returns>更新件数</returns>
        int UpdateMjSyamei(decimal cdVcl, decimal cdCstmr, string mjSyamei);

        // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi START
        /// <summary>
        /// 留意事項
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="mjRyuui">留意事項</param> 
        /// <returns>件数</returns>
        int CreateRyuui(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr,string mjRyuui);
        // 2018/09/06 おもてなし-一宮点導入対応 ken.takeuchi END

        /// <summary>
        /// 取込処理を実施済みに更新する
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRnban">連番</param>
        /// <returns>更新件数</returns>
        int UpdateImportDone(decimal cdVcl, decimal cdCstmr, string cdKaisya, string cdTenpo, decimal cdRnban);

    }
}
