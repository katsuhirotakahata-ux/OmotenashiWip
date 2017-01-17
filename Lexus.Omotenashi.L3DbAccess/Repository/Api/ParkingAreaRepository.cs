using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface.Api;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IParkingAreaRepository _parkingArea = null;
        public IParkingAreaRepository parkingArea
        {
            get { return _parkingArea ?? (_parkingArea = new ParkingAreaRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    public class ParkingAreaRepository : L3BaseRepository, IParkingAreaRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public ParkingAreaRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 駐車場エリア登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="nextPAreaCd">移動先駐車エリアコード</param>
        /// <returns>駐車エリア登録DTO</returns>
        public AC9L30401_DTO GetVehicleInfo(string kaisyaCd, decimal vclCd, string nextPAreaCd)
        {
            DbCommand cmd = Connection.CreateCommand();

            cmd.CommandText =
                @"-- 駐車エリア登録　車両情報取得(AC9L30401-1)
                SELECT
                  L306T.CD_RTT,       -- 来店通知ID
                  L306T.KB_KAISOST,   -- 回送ステータス区分
                  L306T.CD_ORGPAREA,  -- 回送元駐車エリアコード
                  L306T.CD_DSTPAREA,  -- 回送先駐車エリアコード
                  L306T.CD_KASYAIN,   -- 回送応対社員コード

                  L225T.CD_UMOKUTEKI, -- 受付時来店目的コード
                  L306T.CD_STTSWORK,  -- 作業ステータスコード
                  L306M.KB_PAREA,     -- 駐車場区分
                  L306T.DD_LASTWASH,  -- 洗車場最終入場日時
                  L306T.DD_SERVCEND   -- サービス作業終了日時
                FROM
                  TVWL306T L306T
                INNER JOIN TVWL306M L306M
                        ON L306T.CD_KAISYA = L306M.CD_KAISYA
                       AND L306T.CD_TENPO  = L306M.CD_TENPO
                       AND L306M.CD_PAREA  = :CD_PAREA
                LEFT  JOIN TVWL225T L225T
                        ON L306T.CD_RTT    = L225T.CD_RTT
                WHERE
                      L306T.CD_KAISYA = :CD_KAISYA
                  AND L306T.CD_VCL    = :CD_VCL";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vclCd);
            cmd.Add(":CD_PAREA", nextPAreaCd);

            var dt = new DataTable();
            Fill(dt, cmd);

            var dto = new AC9L30401_DTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }
        #endregion
    }
}