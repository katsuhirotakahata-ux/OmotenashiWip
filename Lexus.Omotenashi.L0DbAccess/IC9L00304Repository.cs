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
    class IC9L00304Repository : BaseRepository, IIC9L00304Repository
    {
        #region コンストラクタ
        public IC9L00304Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 工程情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>工程情報</returns>
        public List<IC9L00304DTO> GetProcessList(string kaisyaCd, string tenpoCd)
        {
            string sql = "SELECT TRIM(CD_PROCESS) AS CD_PROCESS "
                       + "     , MJ_PROCESS "
                       + "     , NO_DISPODR "
                       + "     , KB_NOTICE "
                       + "  FROM TVWL019M "
                       + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
                       + "   AND CD_KAISYA = :CD_KAISYA "
                       + "   AND CD_TENPO = :CD_TENPO "
                       + " ORDER BY NO_DISPODR "
                       + "     , CD_PROCESS ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<IC9L00304DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
        #endregion
    }
}