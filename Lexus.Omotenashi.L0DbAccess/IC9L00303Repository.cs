using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    class IC9L00303Repository : BaseRepository, IIC9L00303Repository
    {
        #region 定数定義
        // Beacon取得数のデフォルト値
        const int DEFAULT_BEACON_NUMBER = 3;

        #endregion

        #region コンストラクタ
        public IC9L00303Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// Beacon設定を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>Beacon設定</returns>
        public List<IC9L00303DTO> GetBeaconSettingList(string kaisyaCd, string tenpoCd)
        {
            string sql = "SELECT TRIM(TVWL018M.CD_UUID) AS CD_UUID "
                       + "     , TVWL018M.NU_BEACOMA "
                       + "     , TVWL018M.NU_BEACOMI "
                       + "     , TVWL018M.MJ_RSSI "
                       + "     , TRIM(TVWL301M.CD_TAREA) AS CD_TAREA "
                       + "     , TRIM(TVWL302M.CD_TABLENO) AS CD_TABLENO "
                       + "  FROM TVWL018M "
                       + "  LEFT JOIN TVWL301M "
                       + "    ON TVWL018M.CD_HANBAITEN = TVWL301M.CD_HANBAITEN "
                       + "   AND TVWL018M.CD_KAISYA = TVWL301M.CD_KAISYA "
                       + "   AND TVWL018M.CD_TENPO = TVWL301M.CD_TENPO "
                       + "   AND TVWL018M.NU_BEACOMA = TVWL301M.NU_BEACOMA "
                       + "  LEFT JOIN TVWL302M "
                       + "    ON TVWL018M.CD_HANBAITEN = TVWL301M.CD_HANBAITEN "
                       + "   AND TVWL018M.CD_KAISYA = TVWL301M.CD_KAISYA "
                       + "   AND TVWL018M.CD_TENPO = TVWL302M.CD_TENPO "
                       + "   AND TVWL301M.CD_TAREA = TVWL302M.CD_TAREA "
                       + "   AND TVWL018M.NU_BEACOMI = TVWL302M.NU_BEACOMI "
                       + " WHERE TVWL018M.CD_HANBAITEN = :CD_HANBAITEN "
                       + "   AND TVWL018M.CD_KAISYA = :CD_KAISYA "
                       + "   AND TVWL018M.CD_TENPO = :CD_TENPO "
                       + "   AND TVWL302M.CD_TABLENO IS NOT NULL "
                       + " ORDER BY TVWL301M.CD_HANBAITEN "
                       + "     , TVWL301M.CD_TAREA "
                       + "     , TVWL302M.CD_TABLENO "
                       + "     , TVWL018M.CD_UUID ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<IC9L00303DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// Beacon取得数を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>Beacon取得数</returns>
        public int GetBeaconNumber(string kaisyaCd, string tenpoCd)
        {
            string sql = "SELECT TRIM(MJ_SETVALUE) "
                       + "  FROM TVWL003M "
                       + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
                       + "   AND CD_KAISYA = :CD_KAISYA "
                       + "   AND CD_TENPO = :CD_TENPO "
                       + "   AND CD_GMBLOCK = 'L00' "
                       + "   AND CD_SETTING = '0008' ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return 0;
            }

            string beaconNumber = dt.Rows[0].Field<string>(0);
            int numbar;
            if (int.TryParse(beaconNumber, out numbar))
            {
                if (numbar > 0)
                {
                    return numbar;
                }
                else
                {
                    return DEFAULT_BEACON_NUMBER;
                }
            }
            else
            {
                return DEFAULT_BEACON_NUMBER;
            }
        }
        #endregion
    }
}