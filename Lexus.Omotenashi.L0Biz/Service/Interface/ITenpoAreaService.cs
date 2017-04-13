using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    public interface ITenpoAreaService
    {
        /// <summary>
        /// 店内エリアの情報を登録する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="ChipNo"></param>
        /// <param name="TAreaCd"></param>
        /// <param name="TableNo"></param>
        /// <returns></returns>
        void SetTenpoAreaInfo(string kaisyaCd, string tenpoCd, decimal RttCd, decimal ChipNo, string TAreaCd, string TableNo);

        /// <summary>
        /// 店内エリアの空き情報を取得して返却する（エリア単位）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>店内空きテーブルクラス</returns>
        TenpoAreaModel.AreaCapacity GetAreaCapacity(string kaisyaCd, string tenpoCd, string[] tAreaCd = null);

        /// <summary>
        /// 店内エリアの空き情報を取得して返却する（テーブル単位）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>店内空きテーブルクラス</returns>
        TenpoAreaModel.TableCapacity GetTableCapacity(string kaisyaCd, string tenpoCd, string[] tAreaCd = null);

        /// <summary>
        /// 店内エリアの空き情報を取得して返却する(設定対象テーブル単位)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>取得情報</returns>
        TenpoAreaModel.AreaEmpty GetAreaEmpty(string kaisyaCd, string tenpoCd);
    }
}
