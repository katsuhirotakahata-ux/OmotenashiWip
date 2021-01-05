using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.BC9L09909Common.DbUtil;
using Lexus.Omotenashi.BC9L09909DBAccess.DTO;
using Lexus.Omotenashi.BC9L09909DBAccess.Interface;
using Lexus.Omotenashi.BC9L09909DBAccess.Repository;

namespace Lexus.Omotenashi.BC9L09909DBAccess
{
    public partial class BC9L09909DbAccessContext : BaseDbAccessContext
    {
        private IBC9L09909Repository _BC9L09909Repository = null;
        public IBC9L09909Repository BC9L09909Repository
        {
            get { return _BC9L09909Repository ?? (_BC9L09909Repository = new BC9L09909Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.BC9L09909DBAccess.Repository
{
    public class BC9L09909Repository : BC9L09909BaseRepository, IBC9L09909Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public BC9L09909Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// TVWL041Tを取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="dtOnlnEd"></param>
        /// <returns></returns>
        public BC9L09909TVWL041TDTO SelectTVWL041T(string cdKaisya, string dtOnlnEd)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("SELECT CD_KAISYA                    ");
            sql.AppendLine("    ,DT_ONLN_ED                     ");
            sql.AppendLine("    ,TM_ONLN_ED                     ");
            sql.AppendLine("    ,FL_ONLN_FAIL                   ");
            sql.AppendLine("    ,FL_ONLN_STOP                   ");
            sql.AppendLine("    ,DT_SAKUSEI                     ");
            sql.AppendLine("    ,DT_KOSIN                       ");
            sql.AppendLine("    ,CD_SKSISYA                     ");
            sql.AppendLine("    ,CD_KSNSYA                      ");
            sql.AppendLine("    ,CD_SKSIKINO                    ");
            sql.AppendLine("    ,CD_KSNKINO                     ");
            sql.AppendLine("FROM TVWL041T                       ");
            sql.AppendLine("WHERE CD_KAISYA = :CD_KAISYA        ");
            sql.AppendLine("    AND DT_ONLN_ED = :DT_ONLN_ED    ");
            cmd.CommandText = sql.ToString();

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":DT_ONLN_ED", dtOnlnEd);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            if (dt.Rows.Count != 1)
            {
                return null;
            }
            BC9L09909TVWL041TDTO dto = new BC9L09909TVWL041TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }
    }
}
