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
    public class AtscLoginRepository : BaseRepository, IAtscLoginRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public AtscLoginRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 認証を行う
        /// </summary>
        /// <param name="syainCd">社員コード</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns></returns>
        public LoginDTO Authenticate(string syainCd, string kaisyaCd)
        {
            // ATSC認証の場合、ページが参照されている時点で認証は完了しているので
            // ユーザ情報を返すのみ
            return GetUserInfo(syainCd, kaisyaCd);
        }

        /// <summary>
        /// ユーザ情報を取得する
        /// </summary>
        /// <param name="syainCd">社員コード</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns></returns>
        public LoginDTO GetUserInfo(string syainCd, string kaisyaCd)
        {
            string sql =
                "SELECT CD_KAISYA, CD_TENPO CD_SYOZOTEN, CD_SYAIN, KJ_SYAINMEI "
                + "FROM TVWL224V "
                + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
                + "  AND CD_KAISYA = :CD_KAISYA "
                + "  AND CD_SYAIN = :CD_SYAIN "
                + "  AND (DD_TAISYOKU IS NULL OR DD_TAISYOKU > SYSDATE) ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd.PadRight(2));
            command.Add(":CD_SYAIN", syainCd.PadRight(6));

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count != 1)
            {
                return null;
            }

            LoginDTO dto = new LoginDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }
    }
}
