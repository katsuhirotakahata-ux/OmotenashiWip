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
            string sql = "SELECT TVWL018M.CD_UUID "
                       + "     , TVWL018M.CD_MAJOR "
                       + "     , TVWL018M.CD_MINOR "
                       + "     , TVWL018M.MJ_RSSI "
                       + "     , TVWL315M.CD_TAREA "
                       + "     , TVWL315M.CD_TABLENO "
                       + "  FROM TVWL018M "
                       + "  LEFT JOIN TVWL315M "
                       + "    ON TVWL018M.CD_KAISYA = TVWL315M.CD_KAISYA "
                       + "   AND TVWL018M.CD_TENPO = TVWL315M.CD_TENPO "
                       + "   AND TVWL018M.CD_UUID = TVWL315M.CD_UUID "
                       + "   AND TVWL018M.CD_MAJOR = TVWL315M.NU_BEACOMA "
                       + "   AND TVWL018M.CD_MINOR = TVWL315M.NU_BEACOMI "
                       + " WHERE TVWL018M.CD_KAISYA = :CD_KAISYA "
                       + "   AND TVWL018M.CD_TENPO = :CD_TENPO "
                       + " ORDER BY TVWL315M.CD_TAREA "
                       + "     , TVWL315M.CD_TABLENO ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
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
                       + " WHERE CD_KAISYA = :CD_KAISYA "
                       + "   AND CD_TENPO = :CD_TENPO "
                       + "   AND CD_GMBLOCK = 'L00' "
                       + "   AND CD_SETTING = '0008' ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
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