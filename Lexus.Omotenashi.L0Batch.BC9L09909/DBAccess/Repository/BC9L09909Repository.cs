using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.BC9L09909Common.Constant;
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
    public class BC9L09909Repository : BaseRepository, IBC9L09909Repository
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
        /// <returns></returns>
        public BC9L09909TVWL041TDTO SelectTVWL041T()
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("SELECT FL_ONLN_FAIL           ");
            sql.AppendLine("  FROM TVWL041T               ");
            sql.AppendLine(" WHERE KB_SYSTEM = :KB_SYSTEM ");
            cmd.CommandText = sql.ToString();
            cmd.Add(":KB_SYSTEM", Constant.TVWL041TConst.KB_SYSTEM_AI21);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            BC9L09909TVWL041TDTO dto = null;
            if (dt.Rows.Count == 0)
            {
                return dto;
            }
            else
            {
                dto = new BC9L09909TVWL041TDTO();
                CommonUtil.SetDTOValueFromDataTable(dto, dt);
                return dto;
            }
        }
    }
}
