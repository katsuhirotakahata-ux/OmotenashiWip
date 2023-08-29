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
    public class GetCopyBatchTargetTenpoRepository : BaseRepository, IGetCopyBatchTargetTenpoRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public GetCopyBatchTargetTenpoRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 複製バッチ処理対象店舗取得
        /// </summary>
        public List<CopyBatchTargetTenpoDTO> GetCopyBatchTargetTenpo()
        {
            StringBuilder sb = new StringBuilder();
                sb.AppendLine("SELECT");
                sb.AppendLine("  CD_FROMKAISYA");
                sb.AppendLine(" ,CD_TOKAISYA");
                sb.AppendLine(" ,CD_FROMTENPO");
                sb.AppendLine(" ,CD_TOTENPO");
                sb.AppendLine(" ,MJ_MOKUPREFIX");
                sb.AppendLine(" ,DT_LASTUPDATE");
                sb.AppendLine(" FROM TVWL120M");
                sb.AppendLine(" WHERE");
                sb.AppendLine(" KB_ENABLE = :KB_ENABLE");
          
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":KB_ENABLE", L0Constant.TVWL120MConst.FL_ENABLE.ENABLE);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            List<CopyBatchTargetTenpoDTO> list = new List<CopyBatchTargetTenpoDTO>();
            CommonUtil.SetDTOListValueFromDataTable<CopyBatchTargetTenpoDTO>(list, dt);

            return list;
        }
    }
}
