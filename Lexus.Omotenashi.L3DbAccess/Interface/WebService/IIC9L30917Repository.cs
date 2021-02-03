using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30917_洗車実績登録I/FのデータアクセスInterface
    /// </summary>
    public interface IIC9L30917Repository
    {
        /// <summary>
        /// サービス洗車の予約情報取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="rikushCd">登録NO陸支コード</param>
        /// <param name="syasyuKbn">登録NO車種区分</param>
        /// <param name="gyotaiCd">登録NO業態コード</param>
        /// <param name="seiriNo">登録NO整理番号</param>
        /// <returns>予約情報</returns>
        List<IC9L30917ServiceWashReserveInfoDataDTO> GetServiceWashReserveInfo(string kaisyaCd, string rikushCd, string syasyuKbn, string gyotaiCd, string seiriNo);

        /// <summary>
        /// サービス洗車の洗車枠取得
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuId">予約ID</param>
        /// <returns>洗車枠情報</returns>
        List<IC9L30917WashFrameInfoDataDTO> GetServiceWashFrameInfo(string kaisyaCd, string tenpoCd, string yoyakuId);

        /// <summary>
        /// セルフ洗車の洗車枠取得
        /// <param name="washWorkKbn">洗車実績区分</param>
        /// <param name="rfidTag">RFIDタグ情報</param>
        /// <returns>洗車枠情報</returns>
        List<IC9L30917WashFrameInfoDataDTO> GetSelfWashFrameInfo(string washWorkKbn, string rfidTag);
    }
}
