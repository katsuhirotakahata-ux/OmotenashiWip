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
using Lexus.Omotenashi.Common.Util;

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
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
            @"-- 店内エリア情報登録(AC9L30325)
                UPDATE
                  TVWL310T
                SET
                  CD_TABLENO = :TableNo
                 ,CD_TAREA    = :TAreaCd
                WHERE
                      CD_KAISYA = :kaisyaCd
                  AND CD_TENPO  = :tenpoCd
                  AND CD_RTT    = :RttCd
                  AND NO_RCHIP  = :ChipNo
            ";

            cmd.Add(":TableNo", ChangeSetNull(TableNo));
            cmd.Add(":TAreaCd", ChangeSetNull(TAreaCd));
            cmd.Add(":kaisyaCd",kaisyaCd);
            cmd.Add(":tenpoCd",tenpoCd);
            cmd.Add(":RttCd", RttCd);
            cmd.Add(":ChipNo", ChipNo);
           
            int ret = cmd.ExecuteNonQuery();

            return ret;
        }

        /// <summary>
        /// null値の場合DBNullへ変更
        /// </summary>
        /// <param name="Set"></param>
        /// <returns></returns>
        private string ChangeSetNull(string Set) {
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
