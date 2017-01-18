using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class VehicleWashWaitTimeRepository : BaseRepository, IVehicleWashWaitTimeRepository
    {
        #region 変数
        #endregion

        #region 定数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VehicleWashWaitTimeRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        #region 洗車待ち時間取得

        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public VehicleWashWaitTimeDTO.VehicleWashWaitTimeInfoDTO GetVehicleWashWaitTime(string kaisyaCd, string tenpoCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 洗車待ち時間取得API:洗車待ち時間取得(AC9L30503-1) ");
            sb.AppendLine(" SELECT ");
            sb.AppendLine("   SUM( CASE WHEN ( L306M.KB_PAREA = :KB_PAREA_PARKING OR L306M.KB_PAREA = :KB_PAREA_STOLE )  ");
            sb.AppendLine("                    AND L306T.CD_STTSWORK  = :CD_STTSWORK_WAIT");
            sb.AppendLine("                    AND L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_WASH ");
            sb.AppendLine("                    AND L225T.KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU ");
            sb.AppendLine("             THEN 1 ELSE 0 END ) AS NOT_YET, -- 未着手 ");
            sb.AppendLine("   SUM( CASE WHEN L306M.KB_PAREA = :KB_PAREA_WAIT ");
            sb.AppendLine("                  AND ( ( L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_WASH AND L306T.CD_STTSWORK = :CD_STTSWORK_WAIT ) ");
            sb.AppendLine("                     OR ( L225T.CD_UMOKUTEKI = :CD_UMOKUTEKI_SERV AND L306T.CD_STTSWORK = :CD_STTSWORK_STOLE ) ) ");
            sb.AppendLine("             THEN 1 ELSE 0 END ) AS WAITING, -- 洗車待ち ");
            sb.AppendLine("   SUM( CASE WHEN L306M.KB_PAREA = :KB_PAREA_WORK ");
            sb.AppendLine("                  AND L306T.CD_STTSWORK = :CD_STTSWORK_WASH ");
            sb.AppendLine("             THEN 1 ELSE 0 END ) AS WASHING, -- 洗車中 ");
            sb.AppendLine("   SUM( CASE WHEN L306M.KB_PAREA = :KB_PAREA_WIPE ");
            sb.AppendLine("                  AND L306T.CD_STTSWORK = :CD_STTSWORK_WIPE ");
            sb.AppendLine("             THEN 1 ELSE 0 END ) AS WIPING -- 拭上中 ");
            sb.AppendLine(" FROM ");
            sb.AppendLine("   TVWL225T L225T ");
            sb.AppendLine(" LEFT JOIN TVWL306T L306T ");
            sb.AppendLine("        ON L225T.CD_RTT = L306T.CD_RTT ");
            sb.AppendLine(" INNER JOIN TVWL306M L306M ");
            sb.AppendLine("         ON L306T.CD_KAISYA = L306M.CD_KAISYA ");
            sb.AppendLine("        AND L306T.CD_TENPO  = L306M.CD_TENPO ");
            sb.AppendLine("        AND L306T.CD_PAREA  = L306M.CD_PAREA ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine("       L225T.CD_KAISYA    = :CD_KAISYA ");
            sb.AppendLine("   AND L225T.CD_TENPO     = :CD_TENPO ");
            sb.AppendLine("   AND L306T.CD_STTSWORK <> :CD_STTSWORK_FINISH ");
            sb.AppendLine("   AND L306T.DD_DELIVERY IS NULL ");
            sb.AppendLine("   AND L306M.KB_PAREA    <> :KB_PAREA_NOSYA ");

            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);

            cmd.Add(":KB_PAREA_PARKING", L3Constant.DB.KB_PAREA.PARKING);
            cmd.Add(":KB_PAREA_STOLE", L3Constant.DB.KB_PAREA.STOLE);
            cmd.Add(":KB_PAREA_NOSYA", L3Constant.DB.KB_PAREA.NOSYA);
            cmd.Add(":KB_PAREA_WAIT", L3Constant.DB.KB_PAREA.WAIT);
            cmd.Add(":KB_PAREA_WORK", L3Constant.DB.KB_PAREA.WORK);
            cmd.Add(":KB_PAREA_WIPE", L3Constant.DB.KB_PAREA.WIPING);

            cmd.Add(":CD_STTSWORK_WAIT", L3Constant.DB.CD_STTSWORK.WAIT);
            cmd.Add(":CD_STTSWORK_WASH", L3Constant.DB.CD_STTSWORK.WASH);
            cmd.Add(":CD_STTSWORK_WIPE", L3Constant.DB.CD_STTSWORK.WIPE);
            cmd.Add(":CD_STTSWORK_STOLE", L3Constant.DB.CD_STTSWORK.MAINTENANCE);
            cmd.Add(":CD_STTSWORK_FINISH", L3Constant.DB.CD_STTSWORK.COMPLETE);

            cmd.Add(":CD_UMOKUTEKI_WASH", L3Constant.DB_L2.CD_MOKUTEKI.WASH);
            cmd.Add(":CD_UMOKUTEKI_SERV", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
            
            cmd.Add(":KB_UMATIGAISYUTU", L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait);
            
            var dt = new DataTable();
            Fill(dt, cmd);

            var dto = new VehicleWashWaitTimeDTO.VehicleWashWaitTimeInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        #endregion

        #region 外出中リスト取得
        /// <summary>
        /// 外出中リスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<VehicleWashWaitTimeDTO.OutTenpoDTO> GetOutTenpoList(string kaisyaCd, string tenpoCd)
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 洗車待ち時間取得API:外出中リスト取得(AC9L30503-2) ");
            sb.AppendLine(" SELECT ");
            sb.AppendLine("   L225T.TM_UMODORI, -- 受付時戻り予定時間 ");
            sb.AppendLine("   COUNT(1) AS CNT   -- 車両台数 ");
            sb.AppendLine(" FROM ");
            sb.AppendLine("   TVWL225T L225T ");
            sb.AppendLine(" LEFT JOIN TVWL306T L306T ");
            sb.AppendLine("        ON L225T.CD_RTT    = L306T.CD_RTT ");
            sb.AppendLine("       AND L225T.CD_KAISYA = L306T.CD_KAISYA ");
            sb.AppendLine(" INNER JOIN TVWL306M L306M ");
            sb.AppendLine("         ON L306T.CD_KAISYA = L306M.CD_KAISYA ");
            sb.AppendLine("        AND L306T.CD_TENPO  = L306M.CD_TENPO ");
            sb.AppendLine("        AND L306T.CD_PAREA  = L306M.CD_PAREA ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine("       L225T.CD_KAISYA        = :CD_KAISYA ");
            sb.AppendLine("   AND L225T.CD_TENPO         = :CD_TENPO ");
            //sb.AppendLine("   AND L306T.CD_KAISYA        = :CD_KAISYA ");
            sb.AppendLine("   AND L225T.KB_UMATIGAISYUTU = :KB_UMATIGAISYUTU ");
            sb.AppendLine("   AND L225T.DD_UMODORI       = TO_CHAR(SYSDATE, 'YYYYMMDD') ");
            sb.AppendLine("   AND (L225T.TM_UMODORI       > TO_CHAR(SYSTIMESTAMP, 'HH24MI') ");
            sb.AppendLine("       OR  L225T.TM_UMODORI    IS NULL) ");
            sb.AppendLine("   AND L306T.CD_STTSWORK      = :CD_STTSWORK ");
            sb.AppendLine("   AND L306T.DD_DELIVERY      IS NULL ");
            sb.AppendLine("   AND (L306M.KB_PAREA        = :KB_PAREA_PARKING ");
            sb.AppendLine("   OR  L306M.KB_PAREA         = :KB_PAREA_STOLE) ");
            sb.AppendLine(" GROUP BY ");
            sb.AppendLine("   L225T.TM_UMODORI ");
            sb.AppendLine(" ORDER BY ");
            sb.AppendLine("   L225T.TM_UMODORI ASC ");

            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":KB_UMATIGAISYUTU", L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.GoOut);
            cmd.Add(":CD_STTSWORK", L3Constant.DB.CD_STTSWORK.WAIT);
            cmd.Add(":KB_PAREA_PARKING", L3Constant.DB.KB_PAREA.PARKING);
            cmd.Add(":KB_PAREA_STOLE", L3Constant.DB.KB_PAREA.STOLE);

            var dt = new DataTable();
            Fill(dt, cmd);

            var list = new List<VehicleWashWaitTimeDTO.OutTenpoDTO>();
            CommonUtil.SetDTOListValueFromDataTable<VehicleWashWaitTimeDTO.OutTenpoDTO>(list, dt);

            return list;
        }

        #endregion
        
        #endregion
    }
}
