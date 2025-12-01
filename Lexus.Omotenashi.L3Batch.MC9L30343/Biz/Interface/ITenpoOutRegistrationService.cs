using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.MC9L30343Biz.Models;

namespace Lexus.Omotenashi.MC9L30343Biz.Interface
{
    public interface ITenpoOutRegistrationService
    {

        /// <summary>
        /// 退店客リストを取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="execDateTime"></param>
        /// <param name="tenpoOutDateTime"></param>
        /// <returns></returns>
        MC9L30343Model GetTaitenCstmr(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 退店登録をする
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="kbRChip"></param>
        /// <param name="noChip"></param>
        /// <returns></returns>
        int SetTaiten(string cdKaisya, string cdTenpo, MC9L30343Cstmr cstmr);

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
        /// 最終来店日登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>終了コード</returns>
        int SetLraiten(string cdKaisya, string cdTenpo);
    }
}
