using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    class SC9L09813Repository : BaseRepository, ISC9L09813Repository
    {
        public SC9L09813Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// エリア情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<SC9L09813DTO_AREA> GetAreas(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"
                SELECT L301M.CD_TAREA
                    ,L301M.MJ_TANAME
                    ,L301M.MJ_TANAMEA
                    ,L301M.KN_TANAME
                    ,L301M.KB_TAREA
                    ,L301M.CD_TFLOOR
                    ,L301M.KB_DISPCAPA
                    ,L301M.NU_DISPORDR
                    ,L301M.NO_RECPDEST
                    ,L301M.NO_RANDON
                    ,L301M.KB_TEICYAALERT
                    ,L301M.KB_TEICYAAREA
                    ,L301M.DT_KOSIN
                    ,L316M.KB_TFLOOR
                    ,CASE
                        WHEN L301M.CD_TAREA = L316M.CD_TAREA
                            THEN 1
                        ELSE 0
                        END FLG_DSTN_AREA
                FROM TVWL301M L301M
                INNER JOIN TVWL316M L316M
                    ON L301M.CD_HANBAITEN = L316M.CD_HANBAITEN
                        AND L301M.CD_KAISYA = L316M.CD_KAISYA
                        AND L301M.CD_TENPO = L316M.CD_TENPO
                        AND L301M.CD_TFLOOR = L316M.CD_TFLOOR
                WHERE L301M.CD_HANBAITEN = :CD_HANBAITEN
                    AND L301M.CD_KAISYA = :CD_KAISYA
                    AND L301M.CD_TENPO = :CD_TENPO
                    ORDER BY L301M.NU_DISPORDR";

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<SC9L09813DTO_AREA> list = new List<SC9L09813DTO_AREA>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// フロア情報取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<SC9L09813DTO_FLOOR> GetFloors(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"
                SELECT CD_TFLOOR
                    ,KB_TFLOOR
                    ,MJ_TFLOORA
                FROM TVWL316M
                WHERE CD_HANBAITEN = :CD_HANBAITEN
                    AND CD_KAISYA = :CD_KAISYA
                    AND CD_TENPO = :CD_TENPO
                ORDER BY NO_DISPORDR";
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<SC9L09813DTO_FLOOR> list = new List<SC9L09813DTO_FLOOR>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// エリア情報の最終更新日時を取得する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public string GetAreaLastUpdated(string cdKaisya, string cdTenpo)
        {
            string lastUpdate = "";

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"
                SELECT
                    MAX(TO_CHAR(L301M.DT_KOSIN, 'YYYY/MM/DD HH24:MI:SS.FF3')) AS DT_KOSIN
                FROM TVWL301M L301M
                INNER JOIN TVWL316M L316M
                    ON L301M.CD_HANBAITEN = L316M.CD_HANBAITEN
                        AND L301M.CD_KAISYA = L316M.CD_KAISYA
                        AND L301M.CD_TENPO = L316M.CD_TENPO
                        AND L301M.CD_TFLOOR = L316M.CD_TFLOOR
                WHERE L301M.CD_HANBAITEN = :CD_HANBAITEN
                    AND L301M.CD_KAISYA = :CD_KAISYA
                    AND L301M.CD_TENPO = :CD_TENPO";
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            if (0 < dt.Rows.Count)
            {
                lastUpdate = dt.Rows[0][0].ToString();
            }

            return lastUpdate;
        }

        /// <summary>
        /// エリア情報を削除する
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="tx"></param>
        public void DeleteAreas(string cdKaisya, string cdTenpo, DbTransaction tx)
        {
            string sql = "DELETE FROM TVWL301M "
                + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
                + "AND CD_KAISYA = :CD_KAISYA "
                + "AND CD_TENPO = :CD_TENPO ";

            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;
            command.CommandText = sql;

            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// エリア情報を挿入する
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="tx"></param>
        public void InsertArea(SC9L09813DTO_TVWL301M dto, DbTransaction tx)
        {
            string sql = "INSERT INTO TVWL301M( "
                        + "       CD_HANBAITEN "
                        + "     , CD_KAISYA "
                        + "     , CD_TENPO "
                        + "     , CD_TAREA "
                        + "     , MJ_TANAME "
                        + "     , MJ_TANAMEA "
                        + "     , KN_TANAME "
                        + "     , KB_TAREA "
                        + "     , CD_TFLOOR "
                        + "     , KB_DISPCAPA "
                        + "     , KB_MANSEKI "
                        + "     , NU_DISPORDR "
                        + "     , DT_SAKUSEI "
                        + "     , DT_KOSIN "
                        + "     , CD_SKSISYA "
                        + "     , CD_KSNSYA "
                        + "     , CD_SKSIKINO "
                        + "     , CD_KSNKINO "
                        + "     , FL_RECPDEST "
                        + "     , NO_RECPDEST "
                        + "     , FL_RANDON "
                        + "     , NO_RANDON "
                        + "     , NU_DSPORDRA "
                        + "     , KB_TEICYAALERT "
                        + "     , KB_TEICYAAREA "
                        + ") "
                        + "VALUES( "
                        + "       :CD_HANBAITEN "
                        + "     , :CD_KAISYA "
                        + "     , :CD_TENPO "
                        + "     , :CD_TAREA "
                        + "     , :MJ_TANAME "
                        + "     , :MJ_TANAMEA "
                        + "     , :KN_TANAME "
                        + "     , :KB_TAREA "
                        + "     , :CD_TFLOOR "
                        + "     , :KB_DISPCAPA "
                        + "     , :KB_MANSEKI "
                        + "     , :NU_DISPORDR "
                        + "     , SYSDATE "
                        + "     , SYSDATE "
                        + "     , :CD_SKSISYA "
                        + "     , :CD_KSNSYA "
                        + "     , :CD_SKSIKINO "
                        + "     , :CD_KSNKINO "
                        + "     , :FL_RECPDEST "
                        + "     , :NO_RECPDEST "
                        + "     , :FL_RANDON "
                        + "     , :NO_RANDON "
                        + "     , :NU_DSPORDRA "
                        + "     , :KB_TEICYAALERT "
                        + "     , :KB_TEICYAAREA "
                        + ") ";

            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;
            command.CommandText = sql;

            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", dto.cdKaisya);
            command.Add(":CD_TENPO", dto.cdTenpo);
            command.Add(":CD_TAREA", dto.cdTArea);
            command.Add(":MJ_TANAME", dto.mjTaname);
            command.Add(":MJ_TANAMEA", dto.mjTanamea);
            command.Add(":KN_TANAME", dto.knTaname ?? string.Empty);
            command.Add(":KB_TAREA", dto.kbTArea);
            command.Add(":CD_TFLOOR", dto.cdTFloor);
            command.Add(":KB_DISPCAPA", dto.kbDispcapa);
            command.Add(":KB_MANSEKI", dto.kbManseki);
            command.Add(":NU_DISPORDR", dto.nuDispordr);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":FL_RECPDEST", dto.flRecpdest);
            command.Add(":NO_RECPDEST", dto.noRecpdest);
            command.Add(":FL_RANDON", dto.flRandon);
            command.Add(":NO_RANDON", dto.noRandon);
            command.Add(":NU_DSPORDRA", dto.nuDspordra);
            command.Add(":KB_TEICYAALERT", dto.kbTeicyaalert);
            command.Add(":KB_TEICYAAREA", dto.kbTeicyaarea);

            this.ExecuteNonQuery(command);
        }
    }
}
