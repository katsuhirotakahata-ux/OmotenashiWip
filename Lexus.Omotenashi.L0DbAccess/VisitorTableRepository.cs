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

        public int SetUpdateTableNo(string kaisyaCd, string tenpoCd, string TAreaCd, string TableNo, int RttCd, int ChipNo) 
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
            @"-- 店内エリア情報登録(AC9L30325)
                UPDATE
                  TVWL310T
                SET
                  CD_TABLE_NO = :TableNo
                  CD_TAREA    = :TAreaCd
                WHERE
                      CD_KAISYA = :kaisyaCd
                  AND CD_TENPO  = :tenpoCd
                  AND CD_RTT    = :RttCd
                  AND NO_RCHIP  = :ChipNo
             ";
            
            cmd.Add(":TableNo",TableNo);

            cmd.Add(":TAreaCd",TAreaCd);
            cmd.Add(":kaisyaCd",kaisyaCd);
            cmd.Add(":tenpoCd",tenpoCd);
            cmd.Add(":RttCd", RttCd);
            cmd.Add(":ChipNo", ChipNo);
           
            int ret = cmd.ExecuteNonQuery();

            return ret;
        }
        #endregion
    }
}
