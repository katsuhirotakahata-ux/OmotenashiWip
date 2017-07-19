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
    class SyameiRepository : BaseRepository, ISyameiRepository
    {
        #region コンストラクタ
        public SyameiRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <sammary>
        /// TVWL245Cから車名情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// </sammary>
        public DataTable GetSyamei(string kaisyaCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" KJ_SYAMEKNJ, KN_MEISYOU, KN_HINMEI, MIN(SU_HYOJIJUN)");
            sb.AppendLine(" FROM TVWL245C");
            sb.AppendLine(" WHERE");
            sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" GROUP BY");
            sb.AppendLine(" KJ_SYAMEKNJ,KN_MEISYOU,KN_HINMEI");
            sb.AppendLine(" ORDER BY");
            sb.AppendLine(" 4,1,2,3");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }
        #endregion
    }
}
