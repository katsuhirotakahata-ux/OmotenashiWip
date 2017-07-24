using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Views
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
    }
}
