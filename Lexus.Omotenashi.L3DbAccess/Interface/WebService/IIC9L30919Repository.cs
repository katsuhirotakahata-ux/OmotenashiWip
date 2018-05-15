using System.Collections.Generic;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// IC9L30919 PIM/Watch用洗車待ち時間取得
    /// </summary>
    public interface IIC9L30919Repository
    {
        /// <summary>
        /// PIM/Watch用洗車待ち時間取得DTO
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>IC9L30919_PIM/Watch用洗車待ち時間取得モデルDTOリスト</returns>
        List<IC9L30919WaitWashListDTO> GetWaitWashList(string kaisyaCd, string tenpoCd, int washMinute);

        /// <summary>
        /// PIM/Watch用洗車待ち時間取得(洗車中)DTO
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>IC9L30919_PIM/Watch用洗車待ち時間取得(洗車中)モデルDTO</returns>
        IC9L30919StartedWashInfoDTO GetStartedWashInfo(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// 1時間あたりの洗車可能台数取得DTO
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="washMinute">洗車時間帯</param>
        /// <returns>IC9L30919_1時間あたりの洗車可能台数取得モデルDTO</returns>
        IC9L30919GetHourSpecDTO GetHourSpec(string kaisyaCd, string tenpoCd, int washMinute);
    }
}
