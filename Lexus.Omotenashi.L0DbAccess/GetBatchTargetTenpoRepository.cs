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
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class GetBatchTargetTenpoRepository : BaseRepository, IGetBatchTargetTenpoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId"></param>
        /// <param name="userId"></param>
        /// <param name="connection"></param>
        public GetBatchTargetTenpoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// バッチ処理対象店舗取得
        /// </summary>
        /// <param name="cdProgram">プログラムID</param>
        /// <param name="kbEnable">有効フラグ</param>
        public List<BatchTargetTenpoDTO> GetBatchTargetTenpo(string cdProgram)
        {
            StringBuilder sb = new StringBuilder();
            if ("BC9L10104".Equals(cdProgram))
            {
                sb.AppendLine("SELECT");
                sb.AppendLine(" CD_KAISYA,");
                sb.AppendLine(" LISTAGG(CD_TENPO, ',') WITHIN GROUP(ORDER BY CD_TENPO) CD_TENPO");
                sb.AppendLine(" FROM TVWL034M");
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_PROGRAM = :CD_PROGRAM");
                sb.AppendLine(" AND KB_ENABLE = :KB_ENABLE");
                sb.AppendLine(" GROUP BY CD_KAISYA");
            }
            else
            {
                sb.AppendLine("SELECT");
                sb.AppendLine(" CD_KAISYA,");
                sb.AppendLine(" CD_TENPO,");
                sb.AppendLine(" CD_PROGRAM,");
                sb.AppendLine(" KB_ENABLE");
                sb.AppendLine(" FROM TVWL034M");
                sb.AppendLine(" WHERE");
                sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND CD_PROGRAM = :CD_PROGRAM");
                sb.AppendLine(" AND KB_ENABLE = :KB_ENABLE");
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_PROGRAM", cdProgram);
            command.Add(":KB_ENABLE", L0Constant.TVWL034MConst.FL_ENABLE.ENABLE);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            List<BatchTargetTenpoDTO> list = new List<BatchTargetTenpoDTO>();
            CommonUtil.SetDTOListValueFromDataTable<BatchTargetTenpoDTO>(list, dt);

            return list;
        }
    }
}
