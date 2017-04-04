using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class ReservationRepository : BaseRepository, IReservationRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public ReservationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// おもてなし_車両基本を取得します。
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <returns></returns>
        public TVWL011TDTO GetVehicleInfo(decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                "SELECT CD_VCL, CD_CSTMR, CD_KAISYA, CD_NORIKUSI, KJ_RIKUSIM, "
              + "KB_NOSYASYU, CD_NOGYOTAI, CD_NOGYOTAID, NO_NOSEIRI, MJ_SYAMEI, "
              + "MJ_COLOR, DD_SYOTORO, CD_HANKAISY, CD_HANTENPO, MJ_FRAMEKAT, NO_FRAME, KB_SYRYSKBT "
              + "FROM TVWL011T "
              + "WHERE CD_VCL = :CD_VCL AND CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new TVWL011TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// おもてなし_顧客基本を取得します。
        /// </summary>
        /// <param name="cdCstmr"></param>
        /// <returns></returns>
        public TVWL010TDTO GetCustomerInfo(decimal cdCstmr)
        {
            string sql =
                "SELECT CD_CSTMR, CD_DCSTMR, CD_KAISYA, "
              + "KN_OKYAKUSE, KN_OKYAKUME, KJ_OKYAKUM, "
              + "CD_STAFFTEN, CD_STAFF, NO_TEL, NO_KEITAI, KB_SEX, "
              + "KJ_KYYOBIT1, KJ_KYAYOBI1, KJ_KYYOBIT2, KJ_KYAYOBI2, "
              + "CD_KAOTOROKU, MJ_SKAOIMG, MJ_LKAOIMG, MJ_SSKAOIMG, "
              + "MJ_RTMEMO, KB_KYAKUZOKUSEI "
              + "FROM TVWL010T "
              + "WHERE CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new TVWL010TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 予約情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        public TVWL101TDTO GetReservationInfo(decimal cdYoyaku)
        {
            string sql =
                "SELECT CD_YOYAKU, CD_KAISYA, CD_TENPO, CD_OKYAKU, DT_YOYAKU, CD_SMBYOYAKU, "
              + "TM_YOTEI, KN_OKYAKUSE, KN_OKYAKUME, KJ_OKYAKUM1, KJ_OKYAKUM2, CD_NORIKUSI, "
              + "KJ_RIKUSIM, KB_NOSYASYU, CD_NOGYOTAI, CD_NOGYOTAID, NO_NOSEIRI, MJ_SYAMEI, "
              + "KJ_COLOR, CD_COLOR, KJ_SYARYOPOINT, CD_MOKUTEKI, MJ_MOKUA, MJ_MOKUP AS KJ_MOKUTEKI, "
              + "CD_NYUSYUKKO, MJ_DAISYAME, KJ_BUNRUI, KJ_HANTENPO, KJ_TANTO, KJ_MEKA, "
              + "DD_SYKNMANR, DD_SYODOTOR, NU_SOUKOUKM, MJ_MEM, MJ_SIYOSYA, CD_STATUS, "
              + "CD_VCL, CD_CSTMR, CD_RTT, CD_TODOID, CD_TNTSC, NO_TEL, DD_HKYOTEI, TM_HKYOTEI, "
              + "DD_SGYOED, TM_SGYOED, KB_EXTBIRTH, KB_EXTECARE, KB_EXTVIP, KB_LYOYAKU, "
              + "MJ_SNTAGYME, KB_DELETE  "
              + "FROM TVWL101T "
              + "WHERE CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_YOYAKU", cdYoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new TVWL101TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }
    }
}
