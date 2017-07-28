using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30341;

namespace Lexus.Omotenashi.L3DbAccess.Interface.Common
{
    public interface IVisitorRepository
    {
        #region シーケンス情報取得
        /// <summary>
        /// 
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="syainCd"></param>
        /// <param name="date"></param>
        /// <param name="txn"></param>
        /// <returns></returns>
        int GetMaxSeqNoStaffSchedule(string funcId,
                                     string kaisyaCd,
                                     string tenpoCd,
                                     string syainCd,
                                     DateTime date,
                                     DbTransaction txn);
        #endregion

        /// <summary>
        /// スタッフ行動マスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        IEnumerable<StaffActionM_DTO> GetStaffActions(string funcId, string cdKaisya, string cdTenpo);

        /// <summary>
        /// スケジュール登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="seqNo"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        int InsertStaffSchedule(string kaisyaCd, string tenpoCd, StaffScheduleT_DTO dto);

        /// <summary>
        /// タブマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        IEnumerable<TabM_DTO> GetTabMaster(string funcId, string cdKaisya, string cdTenpo);

        /// <summary>
        /// レイアウトマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        IEnumerable<VisitorDispAreaM_DTO> GetLayoutMaster(string funcId, string cdKaisya, string cdTenpo, string cdFloor, string cdLayout);

        /// <summary>
        /// 店内フロア移動マスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        IEnumerable<ButtonM_DTO> GetButtonMaster(string funcId, string cdKaisya, string cdTenpo, string cdFloor);

        /// <summary>
        /// 店内エリアマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        IEnumerable<TenpoAreaM_DTO> GetAreaMaster(string funcId, string cdKaisya, string cdTenpo, string cdFloor);

        /// <summary>
        /// テーブルマスタ取得
        /// </summary>
        /// <param name="funcId"></param>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdArea"></param>
        /// <returns></returns>
        IEnumerable<TenpoAreaTableM_DTO> GetAreaTableMaster(string funcId, string cdKaisya, string cdTenpo);

        /// <summary>
        /// 未着手無料洗車枠取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        WashReserv_DTO GetFreeWash(string kaisyaCd, string tenpoCd, decimal rttId);

        /// <summary>
        /// 未着手無料洗車枠取得(複数来店通知ID一括確認)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        List<WashReservRtt_DTO> GetFreeWash(string kaisyaCd, string tenpoCd, List<decimal> rttIds);

        /// <summary>
        /// 外出のエリアコード取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        IEnumerable<TenpoAreaM_DTO> GetOutTAreaCode(string kaisyaCd, string tenpoCd);

        /// <summary>
        /// フロア内の人数を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="floorCd"></param>
        /// <param name="onlyMain"></param>
        /// <returns></returns>
        IEnumerable<VisitorTenpoInfoT_DTO> GetFloorVisitors(string cdKaisya, string cdTenpo, string floorCd, bool onlyMain, bool onlyToday);

        /// <summary>
        /// 外出人数取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdFloor"></param>
        IEnumerable<VisitorTenpoInfoT_DTO> GetOutVisitors(string cdKaisya, string cdTenpo, string floorCd, bool onlyMain, bool onlyToday);

        /// <summary>
        /// レイアウトID取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        string GetLayoutId(string cdKaisya, string cdTenpo, string syainCd);
    }
}
