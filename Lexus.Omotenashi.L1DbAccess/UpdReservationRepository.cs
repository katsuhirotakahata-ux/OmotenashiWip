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
        public UpdReservationRepository(BaseDbAccessContext context)
            : base(context)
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
            try
            {
                this.Connection.Open();
                using (var tx = this.Connection.BeginTransaction())
                {
                    try
                    {
                        DbCommand command = this.Connection.CreateCommand();
                        command.Transaction = tx;
                        StringBuilder sb = new StringBuilder();
                        DateTime strNow = DateTime.Now;
                        
                        // 対象の予約情報が、おもてなしDB「来店予定DB（TVWL101T）」に存在する場合Updateし、
                        // 存在しない場合はInsertする
                        sb.AppendLine("MERGE INTO TVWL101T");
                        sb.AppendLine(" USING");
                        sb.AppendLine(" (SELECT");
                        sb.AppendLine(" :CD_KAISYA AS CD_KAISYA,");
                        sb.AppendLine(" :CD_TENPO AS CD_TENPO,");
                        sb.AppendLine(" :CD_OKYAKU AS CD_OKYAKU,");
                        sb.AppendLine(" :DT_YOYAKU AS DT_YOYAKU,");
                        sb.AppendLine(" :CD_SMBYOYAKU AS CD_SMBYOYAKU,");
                        sb.AppendLine(" :TM_YOTEI AS TM_YOTEI,");
                        sb.AppendLine(" :KN_OKYAKUSE AS KN_OKYAKUSE,");
                        sb.AppendLine(" :KN_OKYAKUME AS KN_OKYAKUME,");
                        sb.AppendLine(" :KJ_OKYAKUM1 AS KJ_OKYAKUM1,");
                        sb.AppendLine(" :KJ_OKYAKUM2 AS KJ_OKYAKUM2,");
                        sb.AppendLine(" :CD_NORIKUSI AS CD_NORIKUSI,");
                        sb.AppendLine(" :KJ_RIKUSIM AS KJ_RIKUSIM,");
                        sb.AppendLine(" :KB_NOSYASYU AS KB_NOSYASYU,");
                        sb.AppendLine(" :CD_NOGYOTAI AS CD_NOGYOTAI,");
                        sb.AppendLine(" :NO_NOSEIRI AS NO_NOSEIRI,");
                        sb.AppendLine(" :MJ_SYAMEI AS MJ_SYAMEI,");
                        sb.AppendLine(" :KJ_COLOR AS KJ_COLOR,");
                        sb.AppendLine(" :CD_COLOR AS CD_COLOR,");
                        sb.AppendLine(" :CD_MOKUTEKI AS CD_MOKUTEKI,");
                        sb.AppendLine(" :MJ_MOKUA AS MJ_MOKUA,");
                        sb.AppendLine(" :MJ_MOKUP AS MJ_MOKUP,");
                        sb.AppendLine(" :CD_NYUSYUKKO AS CD_NYUSYUKKO,");
                        sb.AppendLine(" :MJ_DAISYAME AS MJ_DAISYAME,");
                        sb.AppendLine(" :CD_DNORIKUSI AS CD_DNORIKUSI,");
                        sb.AppendLine(" :KJ_DRIKUSIM AS KJ_DRIKUSIM,");
                        sb.AppendLine(" :KB_DNOSYASYU AS KB_DNOSYASYU,");
                        sb.AppendLine(" :CD_DNOGYOTAI AS CD_DNOGYOTAI,");
                        sb.AppendLine(" :NO_DNOSEIRI AS NO_DNOSEIRI,");
                        sb.AppendLine(" :KJ_BUNRUI AS KJ_BUNRUI,");
                        sb.AppendLine(" :KJ_HANTENPO AS KJ_HANTENPO,");
                        sb.AppendLine(" :KJ_TANTO AS KJ_TANTO,");
                        sb.AppendLine(" :KJ_MEKA AS KJ_MEKA,");
                        sb.AppendLine(" :DD_SYKNMANR AS DD_SYKNMANR,");
                        sb.AppendLine(" :DD_SYODOTOR AS DD_SYODOTOR,");
                        sb.AppendLine(" :NU_SOUKOUKM AS NU_SOUKOUKM,");
                        sb.AppendLine(" :MJ_ZYUYOMEM AS MJ_ZYUYOMEM,");
                        sb.AppendLine(" :MJ_SIYOSYA AS MJ_SIYOSYA,");
                        sb.AppendLine(" :CD_STATUS AS CD_STATUS,");
                        sb.AppendLine(" :CD_VCL AS CD_VCL,");
                        sb.AppendLine(" :CD_CSTMR AS CD_CSTMR,");
                        sb.AppendLine(" :CD_TODOID AS CD_TODOID,");
                        sb.AppendLine(" :CD_TNTSC AS CD_TNTSC,");
                        sb.AppendLine(" :NO_TEL AS NO_TEL,");
                        sb.AppendLine(" :DD_HKYOTEI AS DD_HKYOTEI,");
                        sb.AppendLine(" :TM_HKYOTEI AS TM_HKYOTEI,");
                        sb.AppendLine(" :KB_EXTBIRTH AS KB_EXTBIRTH,");
                        sb.AppendLine(" :KB_EXTECARE AS KB_EXTECARE,");
                        sb.AppendLine(" :KB_EXTVIP AS KB_EXTVIP,");
                        sb.AppendLine(" :DT_SAKUSEI AS DT_SAKUSEI,");
                        sb.AppendLine(" :DT_KOSIN AS DT_KOSIN,");
                        sb.AppendLine(" :CD_SKSIKINO AS CD_SKSIKINO,");
                        sb.AppendLine(" :CD_KSNKINO AS CD_KSNKINO");
                        sb.AppendLine("  FROM DUAL) SMB ");
                        sb.AppendLine("  ON (TVWL101T.CD_KAISYA = SMB.CD_KAISYA ");
                        sb.AppendLine("  and TVWL101T.CD_TENPO = SMB.CD_TENPO ");
                        sb.AppendLine("  and TVWL101T.DT_YOYAKU = SMB.DT_YOYAKU ");
                        sb.AppendLine("  and TVWL101T.CD_SMBYOYAKU = SMB.CD_SMBYOYAKU) ");
                        sb.AppendLine("  WHEN MATCHED THEN");
                        sb.AppendLine("  UPDATE SET");
                        sb.AppendLine("  TVWL101T.CD_OKYAKU = SMB.CD_OKYAKU,");
                        sb.AppendLine("  TVWL101T.TM_YOTEI = SMB.TM_YOTEI,");
                        sb.AppendLine("  TVWL101T.KN_OKYAKUSE = SMB.KN_OKYAKUSE,");
                        sb.AppendLine("  TVWL101T.KN_OKYAKUME = SMB.KN_OKYAKUME,");
                        sb.AppendLine("  TVWL101T.KJ_OKYAKUM1 = SMB.KJ_OKYAKUM1,");
                        sb.AppendLine("  TVWL101T.KJ_OKYAKUM2 = SMB.KJ_OKYAKUM2,");
                        sb.AppendLine("  TVWL101T.CD_NORIKUSI = SMB.CD_NORIKUSI,");
                        sb.AppendLine("  TVWL101T.KJ_RIKUSIM = SMB.KJ_RIKUSIM,");
                        sb.AppendLine("  TVWL101T.KB_NOSYASYU = SMB.KB_NOSYASYU,");
                        sb.AppendLine("  TVWL101T.CD_NOGYOTAI = SMB.CD_NOGYOTAI,");
                        sb.AppendLine("  TVWL101T.NO_NOSEIRI = SMB.NO_NOSEIRI,");
                        sb.AppendLine("  TVWL101T.MJ_SYAMEI = SMB.MJ_SYAMEI,");
                        sb.AppendLine("  TVWL101T.KJ_COLOR = SMB.KJ_COLOR,");
                        sb.AppendLine("  TVWL101T.CD_COLOR = SMB.CD_COLOR,");
                        sb.AppendLine("  TVWL101T.CD_MOKUTEKI = SMB.CD_MOKUTEKI,");
                        sb.AppendLine("  TVWL101T.MJ_MOKUA = SMB.MJ_MOKUA,");
                        sb.AppendLine("  TVWL101T.MJ_MOKUP = SMB.MJ_MOKUP,");
                        sb.AppendLine("  TVWL101T.CD_NYUSYUKKO = SMB.CD_NYUSYUKKO,");
                        sb.AppendLine("  TVWL101T.MJ_DAISYAME = SMB.MJ_DAISYAME,");
                        sb.AppendLine("  TVWL101T.CD_DNORIKUSI = SMB.CD_DNORIKUSI,");
                        sb.AppendLine("  TVWL101T.KJ_DRIKUSIM = SMB.KJ_DRIKUSIM,");
                        sb.AppendLine("  TVWL101T.KB_DNOSYASYU = SMB.KB_DNOSYASYU,");
                        sb.AppendLine("  TVWL101T.CD_DNOGYOTAI = SMB.CD_DNOGYOTAI,");
                        sb.AppendLine("  TVWL101T.NO_DNOSEIRI = SMB.NO_DNOSEIRI,");
                        sb.AppendLine("  TVWL101T.KJ_BUNRUI = SMB.KJ_BUNRUI,");
                        sb.AppendLine("  TVWL101T.KJ_HANTENPO = SMB.KJ_HANTENPO,");
                        sb.AppendLine("  TVWL101T.KJ_TANTO = SMB.KJ_TANTO,");
                        sb.AppendLine("  TVWL101T.KJ_MEKA = SMB.KJ_MEKA,");
                        sb.AppendLine("  TVWL101T.DD_SYKNMANR = SMB.DD_SYKNMANR,");
                        sb.AppendLine("  TVWL101T.DD_SYODOTOR = SMB.DD_SYODOTOR,");
                        sb.AppendLine("  TVWL101T.NU_SOUKOUKM = SMB.NU_SOUKOUKM,");
                        sb.AppendLine("  TVWL101T.MJ_ZYUYOMEM = SMB.MJ_ZYUYOMEM,");
                        sb.AppendLine("  TVWL101T.MJ_SIYOSYA = SMB.MJ_SIYOSYA,");
                        sb.AppendLine("  TVWL101T.CD_VCL = SMB.CD_VCL,");
                        sb.AppendLine("  TVWL101T.CD_CSTMR = SMB.CD_CSTMR,");
                        sb.AppendLine("  TVWL101T.CD_TODOID = SMB.CD_TODOID,");
                        sb.AppendLine("  TVWL101T.CD_TNTSC = SMB.CD_TNTSC,");
                        sb.AppendLine("  TVWL101T.NO_TEL = SMB.NO_TEL,");
                        sb.AppendLine("  TVWL101T.DD_HKYOTEI = SMB.DD_HKYOTEI,");
                        sb.AppendLine("  TVWL101T.TM_HKYOTEI = SMB.TM_HKYOTEI,");
                        sb.AppendLine("  TVWL101T.KB_EXTBIRTH = SMB.KB_EXTBIRTH,");
                        sb.AppendLine("  TVWL101T.KB_EXTECARE = SMB.KB_EXTECARE,");
                        sb.AppendLine("  TVWL101T.KB_EXTVIP = SMB.KB_EXTVIP,");
                        sb.AppendLine("  TVWL101T.DT_KOSIN = SMB.DT_KOSIN,");
                        sb.AppendLine("  TVWL101T.CD_KSNKINO = SMB.CD_KSNKINO");
                        sb.AppendLine("  WHEN NOT MATCHED THEN");
                        sb.AppendLine("  INSERT");
                        sb.AppendLine(" (CD_KAISYA,");
                        sb.AppendLine(" CD_TENPO,");
                        sb.AppendLine(" CD_OKYAKU,");
                        sb.AppendLine(" DT_YOYAKU,");
                        sb.AppendLine(" CD_YOYAKU,");
                        sb.AppendLine(" CD_SMBYOYAKU,");
                        sb.AppendLine(" TM_YOTEI,");
                        sb.AppendLine(" KN_OKYAKUSE,");
                        sb.AppendLine(" KN_OKYAKUME,");
                        sb.AppendLine(" KJ_OKYAKUM1,");
                        sb.AppendLine(" KJ_OKYAKUM2,");
                        sb.AppendLine(" CD_NORIKUSI,");
                        sb.AppendLine(" KJ_RIKUSIM,");
                        sb.AppendLine(" KB_NOSYASYU,");
                        sb.AppendLine(" CD_NOGYOTAI,");
                        sb.AppendLine(" NO_NOSEIRI,");
                        sb.AppendLine(" MJ_SYAMEI,");
                        sb.AppendLine(" KJ_COLOR,");
                        sb.AppendLine(" CD_COLOR,");
                        sb.AppendLine(" CD_MOKUTEKI,");
                        sb.AppendLine(" MJ_MOKUA,");
                        sb.AppendLine(" MJ_MOKUP,");
                        sb.AppendLine(" CD_NYUSYUKKO,");
                        sb.AppendLine(" MJ_DAISYAME,");
                        sb.AppendLine(" CD_DNORIKUSI,");
                        sb.AppendLine(" KJ_DRIKUSIM,");
                        sb.AppendLine(" KB_DNOSYASYU,");
                        sb.AppendLine(" CD_DNOGYOTAI,");
                        sb.AppendLine(" NO_DNOSEIRI,");
                        sb.AppendLine(" KJ_BUNRUI,");
                        sb.AppendLine(" KJ_HANTENPO,");
                        sb.AppendLine(" KJ_TANTO,");
                        sb.AppendLine(" KJ_MEKA,");
                        sb.AppendLine(" DD_SYKNMANR,");
                        sb.AppendLine(" DD_SYODOTOR,");
                        sb.AppendLine(" NU_SOUKOUKM,");
                        sb.AppendLine(" MJ_ZYUYOMEM,");
                        sb.AppendLine(" MJ_SIYOSYA,");
                        sb.AppendLine(" CD_STATUS,");
                        sb.AppendLine(" CD_VCL,");
                        sb.AppendLine(" CD_CSTMR,");
                        sb.AppendLine(" CD_TODOID,");
                        sb.AppendLine(" CD_TNTSC,");
                        sb.AppendLine(" NO_TEL,");
                        sb.AppendLine(" DD_HKYOTEI,");
                        sb.AppendLine(" TM_HKYOTEI,");
                        sb.AppendLine(" KB_EXTBIRTH,");
                        sb.AppendLine(" KB_EXTECARE,");
                        sb.AppendLine(" KB_EXTVIP,");
                        sb.AppendLine(" DT_SAKUSEI,");
                        sb.AppendLine(" DT_KOSIN,");
                        sb.AppendLine(" CD_SKSIKINO,");
                        sb.AppendLine(" CD_KSNKINO )");
                        sb.AppendLine("  VALUES");
                        sb.AppendLine(" (SMB.CD_KAISYA,");
                        sb.AppendLine(" SMB.CD_TENPO,");
                        sb.AppendLine(" SMB.CD_OKYAKU,");
                        sb.AppendLine(" SMB.DT_YOYAKU,");
                        sb.AppendLine(" TVWL101S.nextval,");   //主キー値はsequenceから取得
                        sb.AppendLine(" SMB.CD_SMBYOYAKU,");
                        sb.AppendLine(" SMB.TM_YOTEI,");
                        sb.AppendLine(" SMB.KN_OKYAKUSE,");
                        sb.AppendLine(" SMB.KN_OKYAKUME,");
                        sb.AppendLine(" SMB.KJ_OKYAKUM1,");
                        sb.AppendLine(" SMB.KJ_OKYAKUM2,");
                        sb.AppendLine(" SMB.CD_NORIKUSI,");
                        sb.AppendLine(" SMB.KJ_RIKUSIM,");
                        sb.AppendLine(" SMB.KB_NOSYASYU,");
                        sb.AppendLine(" SMB.CD_NOGYOTAI,");
                        sb.AppendLine(" SMB.NO_NOSEIRI,");
                        sb.AppendLine(" SMB.MJ_SYAMEI,");
                        sb.AppendLine(" SMB.KJ_COLOR,");
                        sb.AppendLine(" SMB.CD_COLOR,");
                        sb.AppendLine(" SMB.CD_MOKUTEKI,");
                        sb.AppendLine(" SMB.MJ_MOKUA,");
                        sb.AppendLine(" SMB.MJ_MOKUP,");
                        sb.AppendLine(" SMB.CD_NYUSYUKKO,");
                        sb.AppendLine(" SMB.MJ_DAISYAME,");
                        sb.AppendLine(" SMB.CD_DNORIKUSI,");
                        sb.AppendLine(" SMB.KJ_DRIKUSIM,");
                        sb.AppendLine(" SMB.KB_DNOSYASYU,");
                        sb.AppendLine(" SMB.CD_DNOGYOTAI,");
                        sb.AppendLine(" SMB.NO_DNOSEIRI,");
                        sb.AppendLine(" SMB.KJ_BUNRUI,");
                        sb.AppendLine(" SMB.KJ_HANTENPO,");
                        sb.AppendLine(" SMB.KJ_TANTO,");
                        sb.AppendLine(" SMB.KJ_MEKA,");
                        sb.AppendLine(" SMB.DD_SYKNMANR,");
                        sb.AppendLine(" SMB.DD_SYODOTOR,");
                        sb.AppendLine(" SMB.NU_SOUKOUKM,");
                        sb.AppendLine(" SMB.MJ_ZYUYOMEM,");
                        sb.AppendLine(" SMB.MJ_SIYOSYA,");
                        sb.AppendLine(" SMB.CD_STATUS,");
                        sb.AppendLine(" SMB.CD_VCL,");
                        sb.AppendLine(" SMB.CD_CSTMR,");
                        sb.AppendLine(" SMB.CD_TODOID,");
                        sb.AppendLine(" SMB.CD_TNTSC,");
                        sb.AppendLine(" SMB.NO_TEL,");
                        sb.AppendLine(" SMB.DD_HKYOTEI,");
                        sb.AppendLine(" SMB.TM_HKYOTEI,");
                        sb.AppendLine(" SMB.KB_EXTBIRTH,");
                        sb.AppendLine(" SMB.KB_EXTECARE,");
                        sb.AppendLine(" SMB.KB_EXTVIP,");
                        sb.AppendLine(" SMB.DT_SAKUSEI,");
                        sb.AppendLine(" SMB.DT_KOSIN,");
                        sb.AppendLine(" SMB.CD_SKSIKINO,");
                        sb.AppendLine(" SMB.CD_KSNKINO ) ");
                        command.CommandText = sb.ToString();

                        //パラメータ構築
                        command.Add(":CD_KAISYA", dto.CdKaisya);
                        command.Add(":CD_TENPO", dto.CdTenpo);
                        command.Add(":CD_OKYAKU", dto.CdOkyaku);
                        command.Add(":DT_YOYAKU", dto.DtYoyaku);
                        command.Add(":CD_SMBYOYAKU", dto.CdSmbyoyaku);
                        command.Add(":TM_YOTEI", dto.TmYotei);
                        command.Add(":KN_OKYAKUSE", dto.KnOkyakuse);
                        command.Add(":KN_OKYAKUME", dto.KnOkyakume);
                        command.Add(":KJ_OKYAKUM1", dto.KjOkyakum1);
                        command.Add(":KJ_OKYAKUM2", dto.KjOkyakum2);
                        command.Add(":CD_NORIKUSI", dto.CdNorikusi);
                        command.Add(":KJ_RIKUSIM", dto.KjRikusim);
                        command.Add(":KB_NOSYASYU", dto.KbNosyasyu);
                        command.Add(":CD_NOGYOTAI", dto.CdNogyotai);
                        command.Add(":NO_NOSEIRI", dto.NoNoseiri);
                        command.Add(":MJ_SYAMEI", dto.MjSyamei);
                        command.Add(":KJ_COLOR", dto.KjColor);
                        command.Add(":CD_COLOR", dto.CdColor);
                        command.Add(":CD_MOKUTEKI", dto.CdMokuteki);
                        command.Add(":MJ_MOKUA", dto.MjMokua);
                        command.Add(":MJ_MOKUP", dto.MjMokup);
                        command.Add(":CD_NYUSYUKKO", dto.CdNyushukko);
                        command.Add(":MJ_DAISYAME", dto.MjDaisyame);
                        command.Add(":CD_DNORIKUSI", dto.CdDnorikusi);
                        command.Add(":KJ_DRIKUSIM", dto.KjDrikusim);
                        command.Add(":KB_DNOSYASYU", dto.KbDnosyasyu);
                        command.Add(":CD_DNOGYOTAI", dto.CdDnogyotai);
                        command.Add(":NO_DNOSEIRI", dto.NoDnoseiri);
                        command.Add(":KJ_BUNRUI", dto.KjBunrui);
                        command.Add(":KJ_HANTENPO", dto.KjHantenpo);
                        command.Add(":KJ_TANTO", dto.KjTanto);
                        command.Add(":KJ_MEKA", dto.StallKjSyainmei);
                        command.Add(":DD_SYKNMANR", dto.DdSyknmanr);
                        command.Add(":DD_SYODOTOR", dto.DdSyodotor);
                        command.Add(":NU_SOUKOUKM", dto.NuSokoukm);
                        command.Add(":MJ_ZYUYOMEM", dto.MjZyuyomem);
                        command.Add(":MJ_SIYOSYA", dto.MjSiyosya);
                        command.Add(":CD_STATUS", dto.CdStatus);
                        command.Add(":CD_VCL", dto.CdVcl);
                        command.Add(":CD_CSTMR", dto.CdCstmr);
                        command.Add(":CD_TODOID", dto.CdTodoid);
                        command.Add(":CD_TNTSC", dto.CdTntsc);
                        command.Add(":NO_TEL", dto.NoTel);
                        command.Add(":DD_HKYOTEI", dto.DdHkyotei);
                        command.Add(":TM_HKYOTEI", dto.TmHkyotei);
                        command.Add(":KB_EXTBIRTH", dto.KbExtbirth);
                        command.Add(":KB_EXTECARE", dto.KbExtecare);
                        command.Add(":KB_EXTVIP", dto.KbExtvip);
                        command.Add(":DT_SAKUSEI", strNow);
                        command.Add(":DT_KOSIN", strNow);
                        command.Add(":CD_SKSIKINO", this.ProgramId);
                        command.Add(":CD_KSNKINO", this.ProgramId);

                        // SQL発行
                        int ret = this.ExecuteNonQuery(command);
                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        // 例外処理のメッセージをログ出力
                        Log.Error(string.Format("OracleErr. message{0},raitenid:{1}", ex.Message, dto.CdSmbyoyaku));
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
