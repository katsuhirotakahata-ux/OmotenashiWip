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
    public class ParkingAreaRepository : BaseRepository, IParkingAreaRepository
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
        public List<ParkingArea_DTO> GetParkingArea(string kaisyaCd, string tenpoCd)
        {
            var sb = new StringBuilder();

            sb.AppendLine(" -- エリア空き情報取得(AC9L30408)                                                            ");
            sb.AppendLine(" SELECT                                                                                      ");
            sb.AppendLine("   L306M.CD_PAREA,             -- 駐車エリアコード                                           ");
            sb.AppendLine("   L306M.KB_PAREA,             -- 駐車区分                                                   ");
            sb.AppendLine("   L306M.MJ_PANAMEP,           -- 駐車名(PC)                                                 ");
            sb.AppendLine("   L306M.MJ_PANAMEA,           -- 駐車名(AppleWatch)                                         ");
            sb.AppendLine("   L306M.KB_DISPCAPA,          -- 駐車可能台数表示区分                                       ");
            sb.AppendLine("   L306M.NU_CAPACITY,          -- 駐車可能台数                                               ");
            sb.AppendLine("   L306M.NU_DISABLE,           -- 駐車不可台数                                               ");
            sb.AppendLine("   NVL(L306TM.CNT, 0) AS CNT,  -- 使用台数                                                   ");
            sb.AppendLine("   L306M.NU_CAPACITY - L306M.NU_DISABLE - NVL(L306TM.CNT, 0) AS NU_EMPTY, -- 空き数          ");
            sb.AppendLine("   CASE                                                                                      ");
            sb.AppendLine("     WHEN (L306M.NU_CAPACITY - L306M.NU_DISABLE - NVL(L306TM.CNT, 0)) >= 2                   ");
            sb.AppendLine("       THEN :TWO                                                                             ");
            sb.AppendLine("     WHEN (L306M.NU_CAPACITY - L306M.NU_DISABLE - NVL(L306TM.CNT, 0)) = 1                    ");
            sb.AppendLine("       THEN :ONE                                                                             ");
            sb.AppendLine("     ELSE :ZERO                                                                              ");
            sb.AppendLine("   END AS KB_EMPTY              -- 駐車場空き区分（2：空き２台以上、1：空き１台、0：空き無） ");
            sb.AppendLine(" FROM                                                                                        ");
            sb.AppendLine("   TVWL306M L306M                                                                            ");
            sb.AppendLine(" LEFT JOIN                                                                                   ");
            sb.AppendLine("   (SELECT                                                                                   ");
            sb.AppendLine("     L306T.CD_KAISYA,                                                                        ");
            sb.AppendLine("     L306T.CD_TENPO,                                                                         ");
            sb.AppendLine("     L306T.CD_PAREA,                                                                         ");
            sb.AppendLine("     COUNT(1) AS CNT                                                                         ");
            sb.AppendLine("   FROM                                                                                      ");
            sb.AppendLine("     TVWL306T L306T                                                                          ");
            sb.AppendLine("   INNER JOIN TVWL306M L306M                                                                 ");
            sb.AppendLine("           ON L306T.CD_KAISYA = L306M.CD_KAISYA                                              ");
            sb.AppendLine("          AND L306T.CD_TENPO  = L306M.CD_TENPO                                               ");
            sb.AppendLine("          AND L306T.CD_PAREA  = L306M.CD_PAREA                                               ");
            sb.AppendLine("   WHERE                                                                                     ");
            sb.AppendLine("         L306T.DT_DELIVERY IS NULL                                                           ");
            sb.AppendLine("     AND L306T.CD_PAREA IS NOT NULL                                                          ");
            sb.AppendLine("     AND L306M.KB_DISPCAPA    = :KB_DISPCAPA                                                 ");
            sb.AppendLine("   GROUP BY                                                                                  ");
            sb.AppendLine("     L306T.CD_KAISYA,                                                                        ");
            sb.AppendLine("     L306T.CD_TENPO,                                                                         ");
            sb.AppendLine("     L306T.CD_PAREA                                                                          ");
            sb.AppendLine("   ) L306TM                                                                                  ");
            sb.AppendLine("        ON L306M.CD_KAISYA = L306TM.CD_KAISYA                                                ");
            sb.AppendLine("       AND L306M.CD_TENPO  = L306TM.CD_TENPO                                                 ");
            sb.AppendLine("       AND L306M.CD_PAREA  = L306TM.CD_PAREA                                                 ");
            sb.AppendLine(" WHERE                                                                                       ");
            sb.AppendLine("       L306M.CD_KAISYA = :CD_KAISYA                                                          ");
            sb.AppendLine("   AND L306M.CD_TENPO  = :CD_TENPO                                                           ");
            sb.AppendLine(" ORDER BY                                                                                    ");
            sb.AppendLine("   L306M.NU_PAREAORD ASC                                                                     ");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":KB_DISPCAPA", L3Constant.DB.KB_DISPCAPA.NONE);

            cmd.Add(":TWO", KB_EMPTY.TWO);
            cmd.Add(":ONE", KB_EMPTY.ONE);
            cmd.Add(":ZERO", KB_EMPTY.ZERO);

            var dt = new DataTable();
            Fill(dt, cmd);

            var list = new List<ParkingArea_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<ParkingArea_DTO>(list, dt);

            return list;
        }
        #endregion
    }
}
