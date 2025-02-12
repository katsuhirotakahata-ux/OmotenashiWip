using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;

namespace Lexus.Omotenashi.L3DbAccess.Interface
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public interface ISC9L30333Repository
    {
        FloorM_DTO GetFloorMaster(string cdKaisya, string cdTenpo, string cdFloor);

        /// <summary>
        /// 同伴者リスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<SC9L30333Companion_DTO> GetCompanionList(string cdKaisya, string cdTenpo, decimal rttId);

        /// <summary>
        /// チップの所属エリアを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <param name="includeOut"></param>
        /// <returns></returns>
        SC9L30333_DTO GetAreaCode(string kaisyaCd, string tenpoCd, decimal rttId, int chipNo);

        /// <summary>
        /// 移動履歴を登録
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <param name="cdTfloor">フロアコード</param>
        /// <param name="chipNo">チップNO</param>
        /// <param name="kbTfloor">フロア区分</param>
        void CreateMoveHistory(string cdKaisya, string cdTenpo, decimal cdRtt, string cdTarea, string cdTableNo, string cdTfloor, string chipNo, string kbTfloor);

        /// <summary>
        /// 移動回数を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbTfloor">フロア区分</param>
        /// <param name="cdTfoor">フロアコード</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTarea">エリアコード</param>
        /// <returns>使用回数</returns>
        List<CountList_DTO> GetSeatCount(string cdKaisya, string cdTenpo, string kbTfloor, string cdTfoor, List<string> cdTarea);

        /// <summary>
        /// 座席またはエリア使用情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="kbTfloor">フロア区分</param>
        /// <param name="cdTfloor">フロアコード</param>
        /// <param name="cdTarea">店内エリアコード</param>
        /// <param name="cdTableNo">テーブルNO</param>
        /// <returns>座席使用情報</returns>
        List<SC9L30333SeatList_DTO> GetSeatList(string cdKaisya, string cdTenpo, string kbTfloor, string cdTfloor, string cdTarea, string cdTableNo);
    }
}
