using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    public interface ITenpoAreaRepository
    {
        int UpdateVisitorTable(string kaisyaCd, string tenpoCd, decimal RttCd, decimal ChipNo, string TAreaCd, string TableNo);

        /// <summary>
        /// 店内エリアの空き情報を取得して返却する(エリア単位)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>データテーブル</returns>
        List<TenpoAreaDTO> GetAreaCapacity(string kaisyaCd, string tenpoCd, string[] tAreaCd);

        /// <summary>
        /// 店内エリアの空き情報を取得して返却する(テーブル単位)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>取得情報</returns>
        List<TenpoAreaDTO> GetTableCapacity(string kaisyaCd, string tenpoCd, string[] tAreaCd);
        
        /// <summary>
        /// 店内エリアの空き情報を取得して返却する(設定対象テーブル単位)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="settingSeats">人掛数設定値</param>
        /// <returns>取得情報</returns>
        List<TenpoEmptyAreaDTO> GetAreaEmpty(string kaisyaCd, string tenpoCd, List<int> settingSeats);
    }
}
