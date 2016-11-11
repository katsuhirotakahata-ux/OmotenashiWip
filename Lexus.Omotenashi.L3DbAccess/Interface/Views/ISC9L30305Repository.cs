using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
{
    public interface ISC9L30305Repository : IL3BaseRepository
    {
        /// <summary>
        /// 退店客リストの取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        DataTable GetAllClosedCustomer(string kaisyaCd, string tenpoCd);

    }
}
