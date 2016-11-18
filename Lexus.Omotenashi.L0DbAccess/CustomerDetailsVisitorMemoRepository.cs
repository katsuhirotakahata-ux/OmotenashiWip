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
    public class CustomerDetailsVisitorMemoRepository : BaseRepository, ICustomerDetailsVisitorMemoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public CustomerDetailsVisitorMemoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// テーブル情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<CustomerDetailsMemoInfoTableInfoDTO> GetTableInfo(string cdKaisya, string cdTenpo)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT L301M.CD_TAREA  , ");
            sb.AppendLine("        L301M.MJ_TANAME , ");
            sb.AppendLine("        L302M.CD_TABLENO  ");
            sb.AppendLine("   FROM TVWL301M L301M,   ");
            sb.AppendLine("        TVWL302M L302M    ");
            sb.AppendLine("  WHERE L301M.CD_KAISYA = L302M.CD_KAISYA(+)");
            sb.AppendLine("    AND L301M.CD_TENPO  = L302M.CD_TENPO(+) ");
            sb.AppendLine("    AND L301M.CD_TAREA  = L302M.CD_TAREA(+) ");
            sb.AppendLine("    AND L301M.CD_KAISYA = :CD_KAISYA        ");
            sb.AppendLine("    AND L301M.CD_TENPO  = :CD_TENPO         ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var data = new List<CustomerDetailsMemoInfoTableInfoDTO>();
            CommonUtil.SetDTOListValueFromDataTable(data, dt);
            return data;
        }

        /// <summary>
        /// 来店者情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public CustomerDetailsMemoInfoVisitorInfoDTO GetVisitorInfo(string cdKaisya, string cdTenpo, string cstnrId)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT L303M.MJ_DNAME   ");
            sb.AppendLine("      , L301T.DT_TJISSEKI");
            sb.AppendLine("      , L010T.MJ_RTMEMO  ");
            sb.AppendLine("   FROM TVWL301T L301T   ");
            sb.AppendLine("      , TVWL303M L303M   ");
            sb.AppendLine("      , TVWL010T L010T   ");
            sb.AppendLine("  WHERE L301T.CD_KAISYA = L303M.CD_KAISYA(+) ");
            sb.AppendLine("    AND L301T.CD_TENPO  = L303M.CD_TENPO(+)  ");
            sb.AppendLine("    AND L301T.CD_DRINK  = L303M.CD_DRINK(+)  ");
            sb.AppendLine("    AND L301T.CD_CSTMR  = L010T.CD_CSTMR(+)  ");
            sb.AppendLine("    AND L301T.CD_KAISYA = :CD_KAISYA         ");
            sb.AppendLine("    AND L301T.CD_TENPO  = :CD_TENPO          ");
            sb.AppendLine("    AND L301T.CD_CSTMR  = :CD_CSTMR          ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cstnrId);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var data = new CustomerDetailsMemoInfoVisitorInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(data, dt);

            // レコード数を設定する
            data.cnt = dt.Rows.Count;
            return data;
        }

        /// <summary>
        /// チップ情報を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public CustomerDetailsMemoInfoChipInfoDTO GetChipInfo(string cdKaisya, string cdTenpo, decimal rttId, string chipNo)
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT CD_TAREA   ");
            sb.AppendLine("      , CD_TABLENO ");
            sb.AppendLine("   FROM TVWL310T   ");
            sb.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("    AND CD_TENPO  = :CD_TENPO  ");
            sb.AppendLine("    AND CD_RTT    = :CD_RTT    ");
            sb.AppendLine("    AND NO_RCHIP  = :NO_RCHIP  ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_RTT", rttId);
            command.Add(":NO_RCHIP", chipNo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            var data = new CustomerDetailsMemoInfoChipInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(data, dt);
            
            return data;
        }

    }
}
