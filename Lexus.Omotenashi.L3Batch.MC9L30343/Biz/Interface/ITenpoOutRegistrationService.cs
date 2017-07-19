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
    }
}
