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
    public class IC9L00306Repository : BaseRepository, IIC9L00306Repository
    {
        #region コンストラクタ
        public IC9L00306Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 洗車使用有無を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>洗車使用有無</returns>
        public string GetWashFunc(string kaisyaCd, string tenpoCd)
        {
            string sql = "SELECT MJ_SETVALUE "
                       + "  FROM TVWL003M "
                       + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
                       + "   AND CD_KAISYA = :CD_KAISYA "
                       + "   AND CD_TENPO = :CD_TENPO "
                       + "   AND CD_GMBLOCK = 'L00' "
                       + "   AND CD_SETTING = '0024' ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count != 1)
            {
                return string.Empty;
            }

            return dt.Rows[0]["MJ_SETVALUE"].ToString();
        }
        #endregion
    }
}
