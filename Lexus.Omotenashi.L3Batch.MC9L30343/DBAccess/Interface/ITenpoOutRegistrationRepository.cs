using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.MC9L30343.Repository.DTO;

namespace Lexus.Omotenashi.MC9L30343
{
    public interface ITenpoOutRegistrationRepository
    {
        /// <summary>
        /// 対象の退店客リスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        List<MC9L30343DTO> GetTaitenCstmr(string cdKaisya, string cdTenpo);


        /// <summary>
        /// 退店処理
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="kbRChip"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        int SetTaiten(string cdKaisya, string cdTenpo, decimal rttId, string kbRChip, decimal chipNo);

        /// <summary>
        /// TVWL307Tのデータを削除
        /// </summary>
        void DeleteTVWL307T();

        /// <summary>
        /// TVWL313Tのデータを削除
        /// </summary>
        void DeleteTVWL313T();

        /// <summary>
        /// TVWL318Tのデータを削除
        /// </summary>
        void DeleteTVWL318T();

        /// <summary>
        /// TVWL021Tのデータを削除
        /// </summary>
        void DeleteTVWL021T();

        /// <summary>
        /// TVWL022Tのデータを削除
        /// </summary>
        void DeleteTVWL022T();

        /// <summary>
        /// TVWL310Tのデータを削除
        /// </summary>
        void DeleteTVWL310T();

        /// <summary>
        /// 退店顧客コードリスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="hanbaitenCd"></param>
        /// <returns></returns>
        List<string> GetCstmrIdList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 最終来店日更新
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="hanbaitenCd"></param>
        /// <returns></returns>
        int UpdateLraiten(string cdKaisya, List<string> cdCstmr);
    }
}
