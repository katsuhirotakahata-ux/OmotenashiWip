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
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0DbAccess
{
    class DummyLoginRepository : BaseRepository, IDummyLoginRepository
    {
        #region コンストラクタ
        public DummyLoginRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region メソッド
        public LoginDTO Authenticate(string syainCd, string dealerCd, string password)
        {
            StringBuilder sb = new StringBuilder();

            Log.Trace("programId.." + this.ProgramId);
            Log.Trace("userId.." + this.UserId);

            sb.AppendLine("SELECT");
            sb.AppendLine("  CD_KAISYA, CD_SYAIN, KJ_SYAINMEI, CD_SYOZOTEN, CD_DEALER, MJ_PASSWORD");
            sb.AppendLine("FROM TVWL001M");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_SYAIN = :CD_SYAIN");
            sb.AppendLine("  AND CD_DEALER = :CD_DEALER");
            //sb.AppendLine("  AND MJ_PASSWORD = :MJ_PASSWORD");

            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_SYAIN", syainCd.PadRight(6));
            command.Add(":CD_DEALER", dealerCd.PadRight(5));
            string pw = password.PadRight(20);
            //command.Add(":MJ_PASSWORD", password.PadRight(20));

            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            LoginDTO dto = new LoginDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        public LoginDTO GetUserInfo(string syainCd, string dealerCd)
        {
            StringBuilder sb = new StringBuilder();

            Log.Trace("programId(2).." + this.ProgramId);
            Log.Trace("userId(2).." + this.UserId);

            sb.AppendLine("SELECT");
            sb.AppendLine("  CD_KAISYA, CD_SYAIN, KJ_SYAINMEI, CD_SYOZOTEN, CD_DEALER, MJ_PASSWORD");
            sb.AppendLine("FROM TVWL001M");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_SYAIN = :CD_SYAIN");
            sb.AppendLine("  AND CD_DEALER = :CD_DEALER");

            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_SYAIN", syainCd.PadRight(6));
            command.Add(":CD_DEALER", dealerCd.PadRight(5));

            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            LoginDTO dto = new LoginDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }
        #endregion
    }
}
