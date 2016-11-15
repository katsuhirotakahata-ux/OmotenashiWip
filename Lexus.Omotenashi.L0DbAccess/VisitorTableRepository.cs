using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    class VisitorTableRepository : BaseRepository, IVisitorTableRepository
    {
        #region コンストラクタ
        public VisitorTableRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        ///  店内エリア情報を更新する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="RttCd"></param>
        /// <param name="ChipNo"></param>
        /// <param name="TableNo"></param>
        /// <param name="TAreaCd"></param>
        /// <returns></returns>
        public int UpdateVisitorTable(string kaisyaCd, string tenpoCd, int RttCd, int ChipNo, string TableNo, string TAreaCd) 
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("-- 店内エリア情報登録(AC9L30325)  ");
            sb.AppendLine("  UPDATE                          ");
            sb.AppendLine("    TVWL310T                      ");
            sb.AppendLine("  SET                             ");
            sb.AppendLine("    CD_TABLENO = :TableNo         ");
            sb.AppendLine("   ,CD_TAREA    = :TAreaCd        ");
            sb.AppendLine("  WHERE                           ");
            sb.AppendLine("        CD_KAISYA = :kaisyaCd     ");
            sb.AppendLine("    AND CD_TENPO  = :tenpoCd      ");
            sb.AppendLine("    AND CD_RTT    = :RttCd        ");
            sb.AppendLine("    AND NO_RCHIP  = :ChipNo       ");
           
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            cmd.Add(":TableNo", NullSet(TableNo));
            cmd.Add(":TAreaCd", NullSet(TAreaCd));
            cmd.Add(":kaisyaCd", kaisyaCd);
            cmd.Add(":tenpoCd", tenpoCd);
            cmd.Add(":RttCd", RttCd);
            cmd.Add(":ChipNo", ChipNo);
           
            int count = cmd.ExecuteNonQuery();
            return count;
        }

        /// <summary>
        /// null値の場合DBNullへ変更
        /// </summary>
        /// <param name="Set"></param>
        /// <returns></returns>
        private string NullSet(string Set)
        {
            string ret = "";
            if (Set == null)
            {
                ret = DBNull.Value.ToString();
            }
            else 
            {
                ret = Set;
            }
            return ret;
        }
        #endregion
    }
}
