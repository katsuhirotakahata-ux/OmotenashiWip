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
    class IC9L00307Repository : BaseRepository, IIC9L00307Repository
    {
        #region コンストラクタ
        public IC9L00307Repository(BaseDbAccessContext context)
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
        /// <param name="shainCd">社員コード</param>
        /// <returns>工程情報</returns>
        public List<IC9L00307DTO> GetProcessList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            DataTable dt = new DataTable();

            using (DbCommand command = Connection.CreateCommand())
            {
                command.CommandText = @"
    SELECT TRIM(PROCM.CD_PROCESS)        AS CD_PROCESS 
         , PROCM.MJ_PROCESS 
         , PROCM.NO_DISPODR 
         , PROCM.KB_NOTICE 
         , PROC.FL_SELECT
         , PROC.FL_NOTI
         , PROC.FL_OWNASGONLY
      FROM TVWL019M PROCM 
 LEFT JOIN TVWL045T PROC
        ON PROC.CD_HANBAITEN  = PROCM.CD_HANBAITEN
       AND PROC.CD_KAISYA  = PROCM.CD_KAISYA
       AND PROC.CD_TENPO   = PROCM.CD_TENPO
       AND PROC.CD_PROCESS = PROCM.CD_PROCESS
       AND PROC.CD_SYAIN   = :CD_SYAIN
     WHERE PROCM.CD_HANBAITEN = :CD_HANBAITEN
       AND PROCM.CD_KAISYA = :CD_KAISYA
       AND PROCM.CD_TENPO  = :CD_TENPO
  ORDER BY PROCM.NO_DISPODR 
         , PROCM.CD_PROCESS
";

                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_SYAIN", shainCd);

                Fill(dt, command);
            }

            List<IC9L00307DTO> list = new List<IC9L00307DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
        #endregion
    }
}