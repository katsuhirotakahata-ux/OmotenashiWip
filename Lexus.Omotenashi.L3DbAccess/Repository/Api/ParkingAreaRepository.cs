using System.Data;
using System.Data.OracleClient;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface;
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
    /// <summary>
    /// 駐車場エリアマスタテーブル用リポジトリ
    /// </summary>
    public class ParkingAreaRepository : L3BaseRepository, IParkingAreaRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public ParkingAreaRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region メソッド
        /// <summary>
        /// 駐車場情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>
        /// </returns>
        public DataTable GetParkingArea(string kaisyaCd, string tenpoCd)
        {
            var cmd = this.Connection.CreateCommand();
            cmd.CommandText =
              @"-- エリア空き情報取得(AC9L30407)
                SELECT
                  L306M.CD_PAREA, -- 駐車場エリアコード
                  L306M.MJ_PANAME, -- 駐車場名称
                  T2.CNT, -- 駐車台数
                  L306M.NU_CAPACITY,-- 最大駐車可能台数
                  L306M.KB_DISPCAPA, -- 最大駐車可能台数表示区分
                  CASE
                    L306M.NU_CAPACITY - L306M.NU_DISABLE - T2.CNT -- 駐車場空き区分
                    WHEN 0 THEN 0
                    WHEN 1 THEN 1
                    ELSE 2
                  END KB_AKI
                FROM
                  TVWL306M L306M,
                  TVWL306T L306T,
                  (SELECT
                    T1.CD_PAREA,
                    COUNT(T1.CD_PAREA) AS CNT,
                    T1.CD_KAISYA,
                    T1.CD_TENPO
                  FROM
                    TVWL306T T1
                  WHERE
                        T1.CD_KAISYA = :kaisyaCd
                    AND T1.CD_TENPO  = :tenpoCd
                  GROUP BY
                    T1.CD_PAREA,
                    T1.CD_KAISYA,
                    T1.CD_TENPO) T2
                WHERE
                      L306M.CD_KAISYA = L306T.CD_KAISYA(+)
                  AND L306M.CD_TENPO  = L306T.CD_TENPO(+)
                  AND L306M.CD_KAISYA = :kaisyaCd
                  AND L306M.CD_TENPO  = :tenpoCd
                  AND L306M.CD_KAISYA = T2.CD_KAISYA(+)
                  AND L306M.CD_TENPO  = T2.CD_TENPO(+)
                  AND L306M.CD_PAREA  = T2.CD_PAREA(+)
                ORDER BY
                  L306M.CD_PAREA";
            cmd.Parameters.Add(new OracleParameter(":kaisyaCd", kaisyaCd));
            cmd.Parameters.Add(new OracleParameter(":tenpoCd", tenpoCd));
            var dt = new DataTable();
            this.Fill(dt, cmd);
            return dt;
        }
        #endregion
    }
}
