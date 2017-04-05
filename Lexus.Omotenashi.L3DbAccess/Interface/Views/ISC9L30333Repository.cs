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
        /// 来店者情報取得(チップ単位)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        SC9L30333_DTO GetVisitor(string cdKaisya, string cdTenpo, decimal rttId, int chipNo);

        /// <summary>
        /// 来店者情報(フロア単位)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        IEnumerable<SC9L30333_DTO> GetVisitorInFloor(string cdKaisya, string cdTenpo, string cdFloor);

        /// <summary>
        /// 来店者情報(エリア単位)
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdArea"></param>
        /// <returns></returns>
        IEnumerable<SC9L30333_DTO> GetVisitorInArea(string cdKaisya, string cdTenpo, string cdArea);

        /// <summary>
        /// 来店者情報取得(グループ単位)
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        IEnumerable<SC9L30333_DTO> GetVisitorGroup(string cdKaisya, string cdTenpo, decimal rttId);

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
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        WashReserv_DTO GetFreeWash(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="noWash"></param>
        /// <returns></returns>
        int CancelWash(string kaisyaCd, string tenpoCd, decimal noWash);
    }
}
