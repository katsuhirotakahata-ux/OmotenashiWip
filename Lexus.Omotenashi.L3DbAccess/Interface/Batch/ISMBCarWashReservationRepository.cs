using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Api
{
    public interface ISMBCarWashReservationRepository
    {
        /// <summary>
        /// 洗車予約削除対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        List<MC9L30901DTO> SelectRemoveReserv(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 洗車予約追加/更新対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        List<MC9L30901DTO> SelectCarWashResev(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 実績ステータス更新対象取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        List<MC9L30901DTOJiseki> SelectChangeJisekiSt(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 実績ステータス更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        int UpdateJisekiSt(string kaisyaCd, string tenpoCd, string ddWashPlan, int noWash, string cdJisekiSt);
    }
}
