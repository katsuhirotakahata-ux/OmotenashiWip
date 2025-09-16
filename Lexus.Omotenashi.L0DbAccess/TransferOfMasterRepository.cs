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
            sql.Append(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sql.Append("   AND CD_KAISYA = :CD_KAISYA ");
            sql.Append("   AND CD_TENPO = :CD_TENPO ");
            sql.Append("   AND MJ_SIYO = :MJ_SIYO ");
            sql.Append(" ORDER BY CD_SORT ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":MJ_SIYO", L0Constant.TVWL025MConst.MJ_SIYO.Use);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<TransferOfMasterDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 申し送り入力マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMousi">申し送りコード</param>
        /// <returns>申し送り入力マスタ</returns>
        public TransferOfMasterDTO GetTransferOfMaster(string cdKaisya, string cdTenpo, string cdMousi)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" SELECT T1.* ");
                sql.AppendLine("   FROM TVWL025M T1 ");
                sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
                sql.AppendLine("    AND T1.CD_MOUSI = :CD_MOUSI ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_MOUSI", cdMousi.PadRight(2));

                // 実行
                this.Fill(dt, command);
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            var dto = new TransferOfMasterDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }
    }
}
