using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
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
    public class ParkingAreaRepository : L3BaseRepository, IParkingAreaRepository
    {
        #region 変数
        #endregion

        #region 定数
        /// <summary>
        /// 駐車場空き区分
        /// </summary>
        public class KB_EMPTY
        {
            /// <summary>
            /// 差が2以上
            /// </summary>
            public static string TWO = "2";

            /// <summary>
            /// 差が1
            /// </summary>
            public static string ONE = "1";

            /// <summary>
            /// 差が0以下
            /// </summary>
            public static string ZERO = "0";
        }
        #endregion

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
        /// 駐車場情報取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns></returns>
        public List<AC9L30408_DTO> GetParkingArea(string kaisyaCd, string tenpoCd)
        {
            var cmd = this.Connection.CreateCommand();
            cmd.CommandText =
              @"-- エリア空き情報取得(AC9L30408)
              SELECT
                L306M.CD_PAREA,             -- 駐車エリアコード
                L306M.KB_PAREA,             -- 駐車区分
                L306M.MJ_PANAMEP,           -- 駐車名(PC)
                L306M.MJ_PANAMEA,           -- 駐車名(AppleWatch)
                L306M.KB_DISPCAPA,          -- 駐車可能台数表示区分
                L306M.NU_CAPACITY,          -- 駐車可能台数
                L306M.NU_DISABLE,           -- 駐車不可台数
                NVL(L306TM.CNT, 0) AS CNT,  -- 使用台数
                L306M.NU_CAPACITY - L306M.NU_DISABLE - NVL(L306TM.CNT, 0) AS NU_EMPTY, -- 空き数
                CASE
                  WHEN (L306M.NU_CAPACITY - L306M.NU_DISABLE - NVL(L306TM.CNT, 0)) >= 2 
                    THEN :TWO
                  WHEN (L306M.NU_CAPACITY - L306M.NU_DISABLE - NVL(L306TM.CNT, 0)) = 1 
                    THEN :ONE
                  ELSE :ZERO
                END AS KB_EMPTY              -- 駐車場空き区分（2：空き２台以上、1：空き１台、0：空き無）
              FROM
                TVWL306M L306M
              LEFT JOIN 
                (SELECT
                  L306T.CD_KAISYA,
                  L306T.CD_TENPO,
                  L306T.CD_PAREA,
                  COUNT(1) AS CNT
                FROM
                  TVWL306T L306T
                INNER JOIN TVWL306M L306M 
                        ON L306T.CD_KAISYA = L306M.CD_KAISYA
                       AND L306T.CD_TENPO  = L306M.CD_TENPO
                       AND L306T.CD_PAREA  = L306M.CD_PAREA
                WHERE
                      L306T.DD_DELIVERY IS NULL 
                  AND L306T.CD_PAREA IS NOT NULL
                  AND L306M.KB_DISPCAPA    = :KB_DISPCAPA
                GROUP BY
                  L306T.CD_KAISYA,
                  L306T.CD_TENPO,
                  L306T.CD_PAREA
                ) L306TM
                     ON L306M.CD_KAISYA = L306TM.CD_KAISYA
                    AND L306M.CD_TENPO  = L306TM.CD_TENPO
                    AND L306M.CD_PAREA  = L306TM.CD_PAREA
              WHERE
                    L306M.CD_KAISYA = :CD_KAISYA
                AND L306M.CD_TENPO  = :CD_TENPO
              ORDER BY
                L306M.NU_PAREAORD ASC";

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":KB_DISPCAPA", L3Constant.DB.KB_DISPCAPA.NONE);

            cmd.Add(":TWO", KB_EMPTY.TWO);
            cmd.Add(":ONE", KB_EMPTY.ONE);
            cmd.Add(":ZERO", KB_EMPTY.ZERO);

            var dt = new DataTable();
            Fill(dt, cmd);

            var list = new List<AC9L30408_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<AC9L30408_DTO>(list, dt);

            return list;
        }
        #endregion
    }
}
