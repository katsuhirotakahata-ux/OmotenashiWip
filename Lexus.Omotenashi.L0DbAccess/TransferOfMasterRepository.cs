using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 申し送り入力マスタリポジトリ
    /// </summary>
    public class TransferOfMasterRepository : BaseRepository, ITransferOfMasterRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public TransferOfMasterRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 申し送り入力マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>申し送り入力マスタリスト</returns>
        public List<TransferOfMasterDTO> GetTransferOfMasterList(string cdKaisya, string cdTenpo)
        {
            StringBuilder sql = new StringBuilder();

            sql.Append("SELECT CD_MOUSI");
            sql.Append("     , MJ_TEXT");
            sql.Append("     , MJ_VALUE");
            sql.Append("  FROM TVWL025M ");
            sql.Append(" WHERE CD_KAISYA = :CD_KAISYA ");
            sql.Append("   AND CD_TENPO = :CD_TENPO ");
            sql.Append("   AND MJ_SIYO = :MJ_SIYO ");
            sql.Append(" ORDER BY CD_SORT ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":MJ_SIYO", L0Constant.TVWL025MConst.MJ_SIYO.Use);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<TransferOfMasterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
    }
}
