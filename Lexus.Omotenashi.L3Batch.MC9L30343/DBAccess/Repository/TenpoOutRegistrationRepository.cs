using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.MC9L30343;
using Lexus.Omotenashi.MC9L30343DbAccess;
using Lexus.Omotenashi.MC9L30343.Repository;


namespace Lexus.Omotenashi.MC9L30343DbAccess
{
    public partial class MC9L30343DbAccessContext : BaseDbAccessContext
    {
        private ITenpoOutRegistrationRepository _TenpoOut = null;
        public ITenpoOutRegistrationRepository TenpoOut
        {
            get { return _TenpoOut ?? (_TenpoOut = new TenpoOutRegistrationRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.MC9L30343.Repository
{
    public class TenpoOutRegistrationRepository : MC9L30341BaseRepository, ITenpoOutRegistrationRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public TenpoOutRegistrationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region DBConst
        /// <summary>
        /// DB定義値
        /// </summary>
        const string TENPO_OUT  = "03";
        const string NOT_DELETE = "0";
        #endregion

        #region 退店日時登録

        /// <summary>
        /// 退店日時登録
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="execDateTime"></param>
        /// <returns></returns>
        public int UpdateDtTaiten(string kaisyaCd, string tenpoCd, DateTime execDateTime, DateTime tenpoOutDateTime)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 
                    UPDATE 
                    (
                        SELECT L310T.DD_TAITEN DD_TAITEN,
                               L310T.DT_SAKUSEI DT_SAKUSEI,
                               L310T.DT_KOSIN DT_KOSIN,
                               L310T.CD_KSNSYA CD_KSNSYA,
                               L310T.CD_KSNKINO CD_KSNKINO
                          FROM TVWL310T L310T
                         INNER JOIN TVWL301M L301M
                            ON L310T.CD_KAISYA = L301M.CD_KAISYA
                           AND L310T.CD_TENPO = L301M.CD_TENPO
                           AND L310T.CD_TAREA = L301M.CD_TAREA
                         WHERE L310T.CD_KAISYA  = :CD_KAISYA
                           AND L310T.CD_TENPO   = :CD_TENPO
                           AND L310T.DD_TAITEN  IS NULL
                           AND L301M.KB_TAREA   <> :TENPO_OUT
                           AND L310T.KB_DELETE  = :KB_DELETE
                           AND L310T.DT_SAKUSEI < TO_DATE(TO_CHAR(:EXEC_DATETIME, 'YYYY-MM-DD'), 'YYYY-MM-DD') 
                    )
                           SET DD_TAITEN  = :TENPOOUT_DATETIME
                             , DT_KOSIN     = SYSTIMESTAMP
                             , CD_KSNSYA    = :CD_KSNSYA
                             , CD_KSNKINO   = :CD_KSNKINO
                    ";

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":TENPOOUT_DATETIME", tenpoOutDateTime);
                cmd.Add(":EXEC_DATETIME", execDateTime);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":TENPO_OUT", TENPO_OUT);
                cmd.Add(":KB_DELETE", NOT_DELETE);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        #endregion
    
    
    }
}
