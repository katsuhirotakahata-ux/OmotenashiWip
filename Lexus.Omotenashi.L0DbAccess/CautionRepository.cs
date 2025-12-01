using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class CautionRepository : BaseRepository, ICautionRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public CautionRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 留意事項を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <returns></returns>
        public List<CautionDTO> GetCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                "SELECT CD_RYUI "
              + "     , MJ_RYUUI "
              + "     , DT_SAKUSEI "
              + "     , DT_KOSIN "
              + "     , CD_RYUUI "
              + "     , NO_PRIORITY "
              + "  FROM TVWL012T "
              + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "   AND CD_KAISYA = :CD_KAISYA "
              + "   AND CD_TENPO = :CD_TENPO "
              + "   AND CD_VCL = :CD_VCL "
              + "   AND CD_CSTMR = :CD_CSTMR "
              + " ORDER BY CD_RYUI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<CautionDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 留意事項を作成する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <param name="mjRyuui"></param>
        /// <param name="cdRyuui"></param>
        /// <param name="dtSakusei"></param>
        /// <param name="dtKosin"></param>
        /// <param name="noPriority"></param>
        public void CreateCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr, string mjRyuui, string cdRyuui, string dtSakusei, string dtKosin, string noPriority)
        {
            string sql =
                "INSERT INTO TVWL012T( "
              + "       CD_HANBAITEN "
              + "     , CD_RYUI "
              + "     , CD_KAISYA "
              + "     , CD_TENPO "
              + "     , CD_VCL "
              + "     , CD_CSTMR "
              + "     , CD_KOTEI "
              + "     , MJ_RYUUI "
              + "     , DT_SAKUSEI "
              + "     , DT_KOSIN "
              + "     , CD_SKSISYA "
              + "     , CD_KSNSYA "
              + "     , CD_SKSIKINO "
              + "     , CD_KSNKINO "
              + "     , NO_PRIORITY "
              + "     , CD_RYUUI "
              + ") "
              + "VALUES ( "
              + "       :CD_HANBAITEN "
              + "     , TVWL012S.NEXTVAL "
              + "     , :CD_KAISYA "
              + "     , :CD_TENPO "
              + "     , :CD_VCL "
              + "     , :CD_CSTMR "
              + "     , :CD_KOTEI "
              + "     , :MJ_RYUUI "
              + "     , :DT_SAKUSEI "
              + "     , :DT_KOSIN "
              + "     , :CD_SKSISYA "
              + "     , :CD_KSNSYA "
              + "     , :CD_SKSIKINO "
              + "     , :CD_KSNKINO "
              + "     , :NO_PRIORITY ";
            if (string.IsNullOrEmpty(cdRyuui))
            {
                sql = sql + " , null) ";
            }
            else
            {
                sql = sql + " , :CD_RYUUI) ";
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_KOTEI", L0Constant.TVWL012TConst.CD_KOTEI.KYOTSU);
            command.Add(":MJ_RYUUI", mjRyuui);
            command.Add(":DT_SAKUSEI", dtSakusei);
            command.Add(":DT_KOSIN", dtKosin);
            command.Add(":NO_PRIORITY", noPriority);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            if (!string.IsNullOrEmpty(cdRyuui))
            {
                command.Add(":CD_RYUUI", cdRyuui);
            }

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 留意事項を削除する
        /// </summary>
        /// <param name="cdRyui"></param>
        public void DeleteCautionList(decimal cdRyui)
        {
            string sql =
                "DELETE TVWL012T "
              + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "   AND CD_RYUI = :CD_RYUI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RYUI", cdRyui);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 留意事項を更新する
        /// </summary>
        /// <param name="mjRyuui"></param>
        /// <param name="cdRyui"></param>
        /// <param name="dtKosin"</param>
        public void UpdateCautionList(string mjRyuui, decimal cdRyui, string dtKosin, string noPriority)
        {
            string sql =
                "UPDATE TVWL012T "
              + "   SET MJ_RYUUI = :MJ_RYUUI "
              + "     , DT_KOSIN = :DT_KOSIN "
              + "     , CD_KSNSYA = :CD_KSNSYA "
              + "     , CD_KSNKINO = CD_KSNKINO "
              + "     , NO_PRIORITY = :NO_PRIORITY "
              + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "   AND CD_RYUI = :CD_RYUI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RYUI", cdRyui);
            command.Add(":MJ_RYUUI", mjRyuui);
            command.Add(":DT_KOSIN", dtKosin);
            command.Add(":NO_PRIORITY", noPriority);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);

            this.ExecuteNonQuery(command);
        }
    }
}
