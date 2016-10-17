using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L1DbAccess
{
    class UpdReservationRepository : BaseRepository, IUpdReservationRepository
    {
        #region コンストラクタ
        public UpdReservationRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 渡された引数をおもてなし「来店予定リストＤＢ」に更新します。
        /// </summary>
        /// <param name="dto">更新対象のリスト</param>
        /// <returns>法人名を略称に置換した文字列</returns>
        public void UpdReservation(ReservationDTO dto)
        {
            //
            int ret;

            try
            {
                //
                this.Connection.Open();
                using (var tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        //
                        DbCommand command = this.Connection.CreateCommand();
                        command.Transaction = tx;

                        StringBuilder sb = new StringBuilder();
                        DateTime strNow = DateTime.Now;
                        string strProgramID = "AC9L10102";

                        //Log.Trace("programId.." + this.ProgramId);

                        //対象の予約情報が、おもてなしDB「来店予定DB（TVWL101T）」に存在する場合Updateし、
                        //存在しない場合はInsertする
                        sb.AppendLine("MERGE INTO TVWL101T");
                        sb.AppendLine(" USING");
                        sb.AppendLine(" (select");
                        sb.AppendLine(" :CD_KAISYA AS CD_KAISYA,");
                        sb.AppendLine(" :CD_TENPO AS CD_TENPO,");
                        sb.AppendLine(" :CD_OKYAKU AS CD_OKYAKU,");
                        sb.AppendLine(" :DT_YOYAKU AS DT_YOYAKU,");
                        sb.AppendLine(" :CD_RAITENID AS CD_RAITENID,");
                        sb.AppendLine(" :TM_YOTEI AS TM_YOTEI,");
                        sb.AppendLine(" :KN_OKYAKUSE AS KN_OKYAKUSE,");
                        sb.AppendLine(" :KN_OKYAKUME AS KN_OKYAKUME,");
                        sb.AppendLine(" :KJ_OKYAKUM1 AS KJ_OKYAKUM1,");
                        sb.AppendLine(" :KJ_OKYAKUM2 AS KJ_OKYAKUM2,");
                        sb.AppendLine(" :CD_NORIKUSI AS CD_NORIKUSI,");
                        sb.AppendLine(" :KJ_NORIKUSIME AS KJ_NORIKUSIME,");
                        sb.AppendLine(" :KB_NOSYASYU AS KB_NOSYASYU,");
                        sb.AppendLine(" :CD_NOGYOTAI AS CD_NOGYOTAI,");
                        sb.AppendLine(" :NO_NOSEIRI AS NO_NOSEIRI,");
                        sb.AppendLine(" :MJ_SYAMEI AS MJ_SYAMEI,");
                        sb.AppendLine(" :KJ_COLOR AS KJ_COLOR,");
                        sb.AppendLine(" :CD_COLOR AS CD_COLOR,");
                        sb.AppendLine(" :KJ_MOKUTEKI AS KJ_MOKUTEKI,");
                        sb.AppendLine(" :CD_MOKUTEKI AS CD_MOKUTEKI,");
                        sb.AppendLine(" :DT_SAKUSEI AS DT_SAKUSEI,");
                        sb.AppendLine(" :DT_KOSIN AS DT_KOSIN,");
                        sb.AppendLine(" :CD_SKSIAPP AS CD_SKSIAPP,");
                        sb.AppendLine(" :CD_KSNAPP AS CD_KSNAPP");
                        sb.AppendLine("  from dual) SMB ");
                        sb.AppendLine("  ON (TVWL101T.CD_KAISYA = SMB.CD_KAISYA and  TVWL101T.CD_TENPO = SMB.CD_TENPO and TVWL101T.DT_YOYAKU = SMB.DT_YOYAKU and TVWL101T.CD_RAITENID = SMB.CD_RAITENID) ");
                        sb.AppendLine("  WHEN MATCHED THEN");
                        sb.AppendLine("  UPDATE SET");
                        sb.AppendLine("  TVWL101T.CD_OKYAKU = SMB.CD_OKYAKU,");
                        sb.AppendLine("  TVWL101T.TM_YOTEI = SMB.TM_YOTEI,");
                        sb.AppendLine("  TVWL101T.KN_OKYAKUSE = SMB.KN_OKYAKUSE,");
                        sb.AppendLine("  TVWL101T.KN_OKYAKUME = SMB.KN_OKYAKUME,");
                        sb.AppendLine("  TVWL101T.KJ_OKYAKUM1 = SMB.KJ_OKYAKUM1,");
                        sb.AppendLine("  TVWL101T.KJ_OKYAKUM2 = SMB.KJ_OKYAKUM2,");
                        sb.AppendLine("  TVWL101T.CD_NORIKUSI = SMB.CD_NORIKUSI,");
                        sb.AppendLine("  TVWL101T.KJ_NORIKUSIME = SMB.KJ_NORIKUSIME,");
                        sb.AppendLine("  TVWL101T.KB_NOSYASYU = SMB.KB_NOSYASYU,");
                        sb.AppendLine("  TVWL101T.CD_NOGYOTAI = SMB.CD_NOGYOTAI,");
                        sb.AppendLine("  TVWL101T.NO_NOSEIRI = SMB.NO_NOSEIRI,");
                        sb.AppendLine("  TVWL101T.MJ_SYAMEI = SMB.MJ_SYAMEI,");
                        sb.AppendLine("  TVWL101T.KJ_COLOR = SMB.KJ_COLOR,");
                        sb.AppendLine("  TVWL101T.CD_COLOR = SMB.CD_COLOR,");
                        sb.AppendLine("  TVWL101T.KJ_MOKUTEKI = SMB.KJ_MOKUTEKI,");
                        sb.AppendLine("  TVWL101T.CD_MOKUTEKI = SMB.CD_MOKUTEKI,");
                        sb.AppendLine("  TVWL101T.DT_KOSIN = SMB.DT_KOSIN,");
                        sb.AppendLine("  TVWL101T.CD_KSNAPP = SMB.CD_KSNAPP");
                        sb.AppendLine("  WHEN NOT MATCHED THEN");
                        sb.AppendLine("  INSERT (CD_KAISYA, CD_TENPO, CD_OKYAKU, DT_YOYAKU, CD_RAITENID, TM_YOTEI, KN_OKYAKUSE, KN_OKYAKUME, KJ_OKYAKUM1, KJ_OKYAKUM2, CD_NORIKUSI, KJ_NORIKUSIME, KB_NOSYASYU, CD_NOGYOTAI, NO_NOSEIRI, MJ_SYAMEI, KJ_COLOR, CD_COLOR, KJ_MOKUTEKI, CD_MOKUTEKI, DT_SAKUSEI, DT_KOSIN, CD_SKSIAPP, CD_KSNAPP )");
                        sb.AppendLine("  VALUES (SMB.CD_KAISYA, SMB.CD_TENPO, SMB.CD_OKYAKU, SMB.DT_YOYAKU, SMB.CD_RAITENID, SMB.TM_YOTEI, SMB.KN_OKYAKUSE, SMB.KN_OKYAKUME, SMB.KJ_OKYAKUM1, SMB.KJ_OKYAKUM2, SMB.CD_NORIKUSI, SMB.KJ_NORIKUSIME, SMB.KB_NOSYASYU, SMB.CD_NOGYOTAI, SMB.NO_NOSEIRI, SMB.MJ_SYAMEI, SMB.KJ_COLOR, SMB.CD_COLOR, SMB.KJ_MOKUTEKI, SMB.CD_MOKUTEKI, SMB.DT_SAKUSEI, SMB.DT_KOSIN, SMB.CD_SKSIAPP, SMB.CD_KSNAPP ) ");

                        command.CommandText = sb.ToString();

                        //パラメータ構築
                        command.Add(":CD_KAISYA", dto.CdKaisya);
                        command.Add(":CD_TENPO", dto.CdTenpo);
                        command.Add(":CD_OKYAKU", dto.CdOkyaku);
                        command.Add(":DT_YOYAKU", dto.DtYoyaku);
                        command.Add(":CD_RAITENID", dto.Cdraitenid);
                        command.Add(":TM_YOTEI", dto.TmYotei);
                        command.Add(":KN_OKYAKUSE", dto.KnOkyakuse);
                        command.Add(":KN_OKYAKUME", dto.KnOkyakume);
                        command.Add(":KJ_OKYAKUM1", dto.KjOkyakum1);
                        command.Add(":KJ_OKYAKUM2", dto.KjOkyakum2);
                        command.Add(":CD_NORIKUSI", dto.CdNorikusi);
                        command.Add(":KJ_NORIKUSIME", dto.KjNorikusime);
                        command.Add(":KB_NOSYASYU", dto.KbNosyasyu);
                        command.Add(":CD_NOGYOTAI", dto.CdNogyotai);
                        command.Add(":NO_NOSEIRI", dto.NoNoseiri);
                        command.Add(":MJ_SYAMEI", dto.MjSyamei);
                        command.Add(":KJ_COLOR", dto.KjColor);
                        command.Add(":CD_COLOR", dto.CdColor);
                        command.Add(":KJ_MOKUTEKI", dto.KjMokuteki);
                        command.Add(":CD_MOKUTEKI", dto.CdMokuteki);
                        command.Add(":DT_SAKUSEI", strNow);
                        command.Add(":DT_KOSIN", strNow);
                        command.Add(":CD_SKSIAPP", strProgramID);
                        command.Add(":CD_KSNAPP", strProgramID);

                        //
                        ret = this.ExecuteNonQuery(command);
                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();

                        // 例外処理のメッセージをログ出力
                        Log.Error(string.Format("OracleErr. message{0},raitenid:{1}", ex.Message, dto.Cdraitenid));

                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }
        #endregion
    }
}
