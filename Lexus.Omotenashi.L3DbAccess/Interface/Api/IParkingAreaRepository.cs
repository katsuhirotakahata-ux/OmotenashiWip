using System.Data;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    public interface IParkingAreaRepository
    {
        /// <summary>
        /// 駐車場情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>
        /// </returns>
        DataTable GetParkingArea(string kaisyaCd, string tenpoCd);
    }
}
