using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30406Repository _SC9L30406 = null;
        public ISC9L30406Repository SC9L30406
        {
            get { return _SC9L30406 ?? (_SC9L30406 = new SC9L30406Repository(this)); }
        }
    }
}



namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// 動作選択リポジトリ
    /// </summary>
    public class SC9L30406Repository : L3BaseRepository, ISC9L30406Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30406Repository(L3DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 顧客名・車両情報を取得する[POP初期画面]
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="prevParkingArea">移動元</param>
        /// <param name="nextParkingArea">移動先</param>
        /// <param name="tanmatuID">端末ID</param>
        /// <returns></returns>
        public DataTable GetViewInfo(string cdKaisya, string cdTenpo, string cdRtt, string prevParkingArea, string nextParkingArea, string tanmatuID)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText =
            @"--動作選択検索結果一覧(SC9L30406)
            SELECT
              L201T.KJ_RIKUSIM,
              L201T.KB_NOSYASYU,
              L201T.CD_NOGYOTAI,
              L201T.NO_NOSEIRI,
              L203T.KN_MEIGIME,
              L203T.KJ_MEIGIME,
              L306M_PREV.MJ_PANAME PREV_PARKINGAREA,
              L306M_NEXT.MJ_PANAME NEXT_PARKINGAREA
            FROM 
              TVWL201T L201T,
              TVWL203T L203T,
              TVWL306M L306M_PREV,
              TVWL306M L306M_NEXT
            WHERE 
                  L201T.CD_RTT        = L203T.CD_RTT
              AND L201T.CD_KAISYA     = L203T.CD_KAISYA
              AND L201T.CD_TENPO      = L203T.CD_TENPO 
              AND L201T.CD_KAISYA     = L306M_PREV.CD_KAISYA(+)
              AND L201T.CD_TENPO      = L306M_PREV.CD_TENPO(+) 
              AND L201T.CD_KAISYA     = L306M_NEXT.CD_KAISYA(+)
              AND L201T.CD_TENPO      = L306M_NEXT.CD_TENPO(+) 
              AND L201T.CD_KAISYA     = :CD_KAISYA
              AND L201T.CD_TENPO      = :CD_TENPO 
              AND L201T.CD_RTT        = :CD_RTT
			  AND L306M_PREV.CD_PAREA = :PREV_CD_PARKING_AREA
			  AND L306M_NEXT.CD_PAREA = :NEXT_CD_PARKING_AREA
            ";
            DataTable dt = new DataTable();
            
            // パラメータ設定
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO" , cdTenpo);
            command.Add(":CD_RTT"   , cdRtt);
            command.Add(":PREV_CD_PARKING_AREA", prevParkingArea);
            command.Add(":NEXT_CD_PARKING_AREA", nextParkingArea);

            this.Fill(dt, command);
            return dt;
        }

        /// <summary>
        /// 動作選択画面: 車両情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="vclCd">車両ID</param>
        /// <returns></returns>
        public SC9L30406_DTO GetVehicleInfo(string kaisyaCd, decimal vclCd)
        {
            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText =
                @"-- 動作選択画面: 車両情報取得(SC9L30406)
                SELECT
                  L306T.KB_KAISOST,
                  L306T.CD_RTT,
                  L225T.KJ_RIKUSIM,
                  L225T.KB_NOSYASYU,
                  L225T.CD_NOGYOTAI,
                  L225T.NO_NOSEIRI,
                  L225T.MJ_SYASYU,
                  L225T.MJ_COLOR,
                  L225T.KB_ONAJI,
                  L225T.KN_OKYAKUSE,
                  L225T.KN_OKYAKUME,
                  L225T.KN_SIYOSEI,
                  L225T.KN_SIYOMEI
                FROM
                  TVWL306T L306T
                LEFT JOIN TVWL225T L225T
                       ON L306T.CD_RTT = L225T.CD_RTT
                WHERE
                      L306T.CD_KAISYA = :CD_KAISYA
                  AND L306T.CD_VCL    = :CD_VCL";
            
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_VCL", vclCd);

            var dt = new DataTable();
            Fill(dt, cmd);

            var dto = new SC9L30406_DTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// 動作選択画面: 駐車場名称(PC表示名称)取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="pAreaCd">駐車エリアコード</param>
        /// <returns></returns>
        public string GetPanamep(string kaisyaCd, string tenpoCd, string pAreaCd)
        {
            DbCommand cmd = Connection.CreateCommand();
            cmd.CommandText =
                @"-- 動作選択画面: 駐車場名称(PC表示名称)取得(SC9L30406)
                SELECT
                  MJ_PANAMEP
                FROM
                  TVWL306M
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND CD_PAREA  = :CD_PAREA";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_PAREA", pAreaCd);

            var dt = new DataTable();
            Fill(dt, cmd);

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0][0].ToString();
            }
            return null;
        }
        #endregion
    }
}
