using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.MC9L30343
{
    public interface ITenpoOutRegistrationRepository
    {
        /// <summary>
        /// 退店日時登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="execDateTime"></param>
        /// <param name="tenpoOutDateTime">退店日時</param>
        /// <returns></returns>
        int UpdateDtTaiten(string kaisyaCd, string tenpoCd, DateTime execDateTime, DateTime tenpoOutDateTime);
    }
}
