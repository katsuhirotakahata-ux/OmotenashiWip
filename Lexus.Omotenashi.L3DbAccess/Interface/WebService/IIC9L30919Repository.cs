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
        /// PIM/Watch用洗車待ち時間取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>IC9L30919_PIM/Watch用洗車待ち時間取得モデルDTOリスト</returns>
        List<IC9L30919WaitWashListDTO> GetWaitWashList(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// PIM/Watch用洗車待ち時間取得(洗車中)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>IC9L30919_PIM/Watch用洗車待ち時間取得(洗車中)モデルDTOリスト</returns>
        List<IC9L30919StartedWashListDTO> GetStartedWashList(string kaisyaCd, string tenpoCd);
    }
}
