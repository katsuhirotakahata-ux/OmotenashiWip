using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    class SC9L09818Repository : BaseRepository, ISC9L09818Repository
    {
        public SC9L09818Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 来店目的マスタ情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public List<SC9L09818_DTO> GetMokutekiMaster(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"
                SELECT
                     CD_MOKUTEKI
                    ,MJ_MOKUTEKI
                    ,KN_MOKUTEKI
                    ,MJ_SIYO
                    ,NO_DISPODR
                    ,KB_MEMO
                FROM
                  TVWL221M
                WHERE
                      CD_HANBAITEN = :CD_HANBAITEN
                  AND CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO
                  AND NO_DISPODR IS NOT NULL
                ORDER BY
                      NO_DISPODR ASC";

            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<SC9L09818_DTO> list = new List<SC9L09818_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }


        /// <summary>
        /// 来店目的マスタ情報更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的コード</param>
        /// <param name="dispOrder">表示順</param>
        /// <param name="tx">トランザクション</param>
        /// <returns></returns>
        public void UpdateMokutekiMaster(string cdKaisya, string cdTenpo, string cdMokuteki, int dispOrder, string knMokuteki, DbTransaction tx)
        {
            string sql = "UPDATE TVWL221M "
                        + "SET "
                        + "       DT_KOSIN        = SYSDATE "
                        + "      ,CD_KSNSYA       = :CD_KSNSYA "
                        + "      ,CD_KSNKINO      = :CD_KSNKINO "
                        + "      ,NO_DISPODR      = :NO_DISPODR "
                        + "      ,KN_MOKUTEKI     = :KN_MOKUTEKI "
                        + "WHERE "
                        + "       CD_HANBAITEN    = :CD_HANBAITEN "
                        + "AND    CD_KAISYA       = :CD_KAISYA "
                        + "AND    CD_TENPO        = :CD_TENPO "
                        + "AND    CD_MOKUTEKI     = :CD_MOKUTEKI "
                        + "AND    CD_MOKUTEKI     < 100 ";

            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;
            command.CommandText = sql;

            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_MOKUTEKI", cdMokuteki);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":NO_DISPODR", dispOrder);
            command.Add(":KN_MOKUTEKI", knMokuteki ?? string.Empty);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店目的マスタ削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="tx">トランザクション</param>
        /// <returns></returns>
        public void DeleteMokutekiMaster(string cdKaisya, string cdTenpo, DbTransaction tx)
        {
            string sql = "DELETE FROM TVWL221M "
                + "WHERE CD_HANBAITEN    = :CD_HANBAITEN "
                + "AND CD_KAISYA    = :CD_KAISYA "
                + "AND CD_TENPO       = :CD_TENPO "
                + "AND CD_MOKUTEKI    > 99 ";

            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;
            command.CommandText = sql;

            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            this.ExecuteNonQuery(command);
        }



        /// <summary>
        /// 来店目的マスタを挿入する
        /// </summary>
        /// <param name="mokutekiList">来店目的リスト</param>
        /// <param name="tx">トランザクション</param>
        /// <returns></returns>
        public void InsertMokutekiMaster(List<SC9L09818DTO_TVWL221M> mokutekiList, DbTransaction tx)
        {
            if (mokutekiList == null || mokutekiList.Count == 0) return;

            DbCommand command = this.Connection.CreateCommand();

            string sql = "INSERT ALL ";
            int index = 0;

            foreach (var item in mokutekiList)
            {
                string paramPrefix = $":p{index}_";

                sql += "INTO TVWL221M (CD_HANBAITEN, CD_KAISYA, CD_TENPO, CD_MOKUTEKI, KB_MOKUTEKI, MJ_MOKUTEKI, KN_MOKUTEKI, MJ_RSIYO, MJ_WRSIYO, MJ_SIYO, DT_SAKUSEI, DT_KOSIN, CD_SKSISYA, CD_KSNSYA, CD_SKSIKINO, CD_KSNKINO, MJ_SRSIYO, NO_DISPODR, KB_MEMO) ";
                sql += $"VALUES ({paramPrefix}CD_HANBAITEN, {paramPrefix}CD_KAISYA, {paramPrefix}CD_TENPO, {paramPrefix}CD_MOKUTEKI, {paramPrefix}KB_MOKUTEKI, {paramPrefix}MJ_MOKUTEKI, {paramPrefix}KN_MOKUTEKI, {paramPrefix}MJ_RSIYO, {paramPrefix}MJ_WRSIYO, {paramPrefix}MJ_SIYO, SYSDATE, SYSDATE, {paramPrefix}CD_SKSISYA, {paramPrefix}CD_KSNSYA, {paramPrefix}CD_SKSIKINO, {paramPrefix}CD_KSNKINO, {paramPrefix}MJ_SRSIYO, {paramPrefix}NO_DISPODR, {paramPrefix}KB_MEMO) ";

                command.Add($"{paramPrefix}CD_HANBAITEN", this.HanbaitenCd);
                command.Add($"{paramPrefix}CD_KAISYA", item.cdKaisya);
                command.Add($"{paramPrefix}CD_TENPO", item.cdTenpo);
                command.Add($"{paramPrefix}CD_MOKUTEKI", item.cdMokuteki);
                command.Add($"{paramPrefix}KB_MOKUTEKI", "4");
                command.Add($"{paramPrefix}MJ_MOKUTEKI", item.mjMokuteki);
                command.Add($"{paramPrefix}KN_MOKUTEKI", item.knMokuteki ?? string.Empty);
                command.Add($"{paramPrefix}MJ_RSIYO", item.mjRsiyo);
                command.Add($"{paramPrefix}MJ_WRSIYO", item.mjWrsiyo);
                command.Add($"{paramPrefix}MJ_SIYO", item.mjSiyo);
                command.Add($"{paramPrefix}CD_SKSISYA", this.UserId);
                command.Add($"{paramPrefix}CD_KSNSYA", this.UserId);
                command.Add($"{paramPrefix}CD_SKSIKINO", this.ProgramId);
                command.Add($"{paramPrefix}CD_KSNKINO", this.ProgramId);
                command.Add($"{paramPrefix}MJ_SRSIYO", item.mjSrsiyo);
                command.Add($"{paramPrefix}NO_DISPODR", item.dispOrder);
                command.Add($"{paramPrefix}KB_MEMO", item.kbMemo);

                index++;
            }

            sql += "SELECT * FROM DUAL ";

            command.Transaction = tx;
            command.CommandText = sql;

            this.ExecuteNonQuery(command);
        }
    }
}
