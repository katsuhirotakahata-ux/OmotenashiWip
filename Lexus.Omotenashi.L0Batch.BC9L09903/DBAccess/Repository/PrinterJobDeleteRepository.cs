using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.BC9L09903;
using Lexus.Omotenashi.BC9L09903DbAccess;
using Lexus.Omotenashi.BC9L09903.Repository;
using Lexus.Omotenashi.BC9L09903.Repository.DTO;


namespace Lexus.Omotenashi.BC9L09903DbAccess
{
    public partial class BC9L09903DbAccessContext : BaseDbAccessContext
    {
        private IPrinterJobDeleteRepository _PrinterJobDelete = null;
        public IPrinterJobDeleteRepository PrinterJobDelete
        {
            get { return _PrinterJobDelete ?? (_PrinterJobDelete = new PrinterJobDeleteRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.BC9L09903.Repository
{
    public class PrinterJobDeleteRepository : BC9L09903BaseRepository, IPrinterJobDeleteRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public PrinterJobDeleteRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        
        #region 対象のプリンターリスト取得
        /// <summary>
        /// 対象のプリンターリスト取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<BC9L09903DTO> GetPrinter(string cdKaisya, string cdTenpo)
        {
            StringBuilder sql = new StringBuilder();
            DbCommand cmd = this.Connection.CreateCommand();

            sql.AppendLine("-- スプール削除対象プリンターリスト取得 BC9L09903  ");
            sql.AppendLine("SELECT CD_GETO                                     ");
            sql.AppendLine("     , MJ_PRINTER                                  ");
            sql.AppendLine("  FROM TVWL030M                                    ");
            sql.AppendLine(" WHERE CD_HANBAITEN  =  :CD_HANBAITEN              ");
            sql.AppendLine("   AND CD_KAISYA  =  :CD_KAISYA                    ");
            sql.AppendLine("   AND CD_TENPO   =  :CD_TENPO                     ");
            cmd.CommandText = sql.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<BC9L09903DTO> list = new List<BC9L09903DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        #endregion
    
    }
}
