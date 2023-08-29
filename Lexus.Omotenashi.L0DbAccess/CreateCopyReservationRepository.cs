using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class CreateCopyReservationRepository : BaseRepository, ICreateCopyReservationRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="mjMokuPrefix"></param>
        /// <param name="dtLastUpdate"></param>
        public CreateCopyReservationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 来店予定リストDBの複製元取得
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="mjMokuPrefix"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        public List<TVWL101TDTO> GetOrigTVWL101T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using(DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT * ");
                sb.AppendLine("  FROM TVWL101T ");
                sb.AppendLine("  WHERE");
                sb.AppendLine("   CD_KAISYA = :CD_FROMKAISYA ");
                sb.AppendLine("   AND CD_TENPO = :CD_FROMTENPO ");
                sb.AppendLine("   AND DT_KOSIN >= :DT_LASTUPDATE ");
                sb.AppendLine("   AND KB_COPY = :ORIG ");

                command.CommandText = sb.ToString();
                command.Add(":CD_FROMKAISYA", cdFromKaisya);
                command.Add(":CD_FROMTENPO", cdFromTenpo);
                command.Add(":DT_LASTUPDATE", dtLastUpdate);
                command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);

                DataTable dt = new DataTable();
                command.Transaction = tx;
                this.Fill(dt, command);

                List<TVWL101TDTO> list = new List<TVWL101TDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TVWL101TDTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// 来店予定リストDBの複製先取得
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT101"></param>
        /// <returns></returns>
        public int GetCopyTVWL101T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL101TDTO origT101)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製先を取得
                sb.AppendLine(" SELECT CD_RYUI ");
                sb.AppendLine("  FROM TVWL101T ");
                sb.AppendLine("  WHERE");
                sb.AppendLine("   CD_KAISYA = :CD_TOKAISYA ");
                sb.AppendLine("   AND CD_TENPO = :CD_TOTENPO ");
                sb.AppendLine("   AND CD_ORIGYOYAKU = :CD_YOYAKU ");
                sb.AppendLine("   AND KB_COPY = :COPY ");

                command.CommandText = sb.ToString();
                command.Add(":CD_TOKAISYA", cdToKaisya);
                command.Add(":CD_TOTENPO", cdToTenpo);
                command.Add(":CD_RYUI", origT101.CdYoyaku);
                command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);

                DataTable dt = new DataTable();
                command.Transaction = tx;
                this.Fill(dt, command);

                return dt.Rows.Count;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT101"></param>
        /// <returns></returns>
        public int UpdateCopyTVWL101T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL101TDTO origT101, string mjMokuPrefix)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //複製先を取得
                    sb.AppendLine("  UPDATE ");
                    sb.AppendLine("   TVWL101T ");
                    sb.AppendLine("  SET ");
                    sb.AppendLine("  CD_OKYAKU = :CD_OKYAKU ");
                    sb.AppendLine("  ,DT_YOYAKU = :DT_YOYAKU ");
                    sb.AppendLine("  ,CD_SMBYOYAKU = :CD_SMBYOYAKU ");
                    sb.AppendLine("  ,TM_YOTEI = :TM_YOTEI ");
                    sb.AppendLine("  ,KN_OKYAKUSE = :KN_OKYAKUSE ");
                    sb.AppendLine("  ,KN_OKYAKUME = :KN_OKYAKUME ");
                    sb.AppendLine("  ,KJ_OKYAKUM1 = :KJ_OKYAKUM1 ");
                    sb.AppendLine("  ,KJ_OKYAKUM2 = :KJ_OKYAKUM2 ");
                    sb.AppendLine("  ,CD_NORIKUSI = :CD_NORIKUSI ");
                    sb.AppendLine("  ,KJ_RIKUSIM = :KJ_RIKUSIM ");
                    sb.AppendLine("  ,KB_NOSYASYU = :KB_NOSYASYU ");
                    sb.AppendLine("  ,CD_NOGYOTAI = :CD_NOGYOTAI ");
                    sb.AppendLine("  ,CD_NOGYOTAID = :CD_NOGYOTAID ");
                    sb.AppendLine("  ,NO_NOSEIRI = :NO_NOSEIRI ");
                    sb.AppendLine("  ,MJ_SYAMEI = :MJ_SYAMEI ");
                    sb.AppendLine("  ,KJ_COLOR = :KJ_COLOR ");
                    sb.AppendLine("  ,CD_COLOR = :CD_COLOR ");
                    sb.AppendLine("  ,KJ_SYARYOPOINT = :KJ_SYARYOPOINT ");
                    sb.AppendLine("  ,CD_MOKUTEKI = :CD_MOKUTEKI ");
                    sb.AppendLine("  ,MJ_MOKUA = :MJ_MOKUPREFIX + :MJ_MOKUA ");
                    sb.AppendLine("  ,MJ_MOKUP = :MJ_MOKUPREFIX + :MJ_MOKUP ");
                    sb.AppendLine("  ,CD_NYUSYUKKO = :CD_NYUSYUKKO ");
                    sb.AppendLine("  ,MJ_DAISYAME = :MJ_DAISYAME ");
                    sb.AppendLine("  ,KJ_BUNRUI = :KJ_BUNRUI ");
                    sb.AppendLine("  ,KJ_HANTENPO = :KJ_HANTENPO ");
                    sb.AppendLine("  ,KJ_TANTO = :KJ_TANTO ");
                    sb.AppendLine("  ,KJ_MEKA = :KJ_MEKA ");
                    sb.AppendLine("  ,DD_SYKNMANR = :DD_SYKNMANR ");
                    sb.AppendLine("  ,DD_SYODOTOR = :DD_SYODOTOR ");
                    sb.AppendLine("  ,NU_SOUKOUKM = :NU_SOUKOUKM ");
                    sb.AppendLine("  ,MJ_SIYOSYA = :MJ_SIYOSYA ");
                    sb.AppendLine("  ,CD_STATUS = :CD_STATUS ");
                    sb.AppendLine("  ,CD_VCL = :CD_VCL ");
                    sb.AppendLine("  ,CD_CSTMR = :CD_CSTMR ");
                    sb.AppendLine("  ,CD_RTT = :CD_RTT ");
                    sb.AppendLine("  ,CD_TODOID = :CD_TODOID ");
                    sb.AppendLine("  ,CD_TNTSC = :CD_TNTSC ");
                    sb.AppendLine("  ,NO_TEL = :NO_TEL ");
                    sb.AppendLine("  ,DD_HKYOTEI = :DD_HKYOTEI ");
                    sb.AppendLine("  ,TM_HKYOTEI = :TM_HKYOTEI ");
                    sb.AppendLine("  ,KB_EXTBIRTH = :KB_EXTBIRTH ");
                    sb.AppendLine("  ,KB_EXTECARE = :KB_EXTECARE ");
                    sb.AppendLine("  ,KB_EXTVIP = :KB_EXTVIP ");
                    sb.AppendLine("  ,KB_LYOYAKU = :KB_LYOYAKU ");
                    sb.AppendLine("  ,MJ_SNTAGYME = :MJ_SNTAGYME ");
                    sb.AppendLine("  ,DT_KOSIN = SYSDATE ");
                    sb.AppendLine("  ,CD_KSNSYA = :CD_KSNSYA "); ;
                    sb.AppendLine("  ,CD_KSNKINO = :CD_KSNKINO ");
                    sb.AppendLine("  ,MJ_MEM = :MJ_MEM ");
                    sb.AppendLine("  ,DD_SGYOED = :DD_SGYOED ");
                    sb.AppendLine("  ,TM_SGYOED = :TM_SGYOED ");
                    sb.AppendLine("  ,KB_DELETE = :KB_DELETE ");
                    sb.AppendLine("  ,CD_DNORIKUSI = :CD_DNORIKUSI ");
                    sb.AppendLine("  ,KJ_DRIKUSIM = :KJ_DRIKUSIM ");
                    sb.AppendLine("  ,KB_DNOSYASYU = :KB_DNOSYASYU ");
                    sb.AppendLine("  ,CD_DNOGYOTAI = :CD_DNOGYOTAI ");
                    sb.AppendLine("  ,CD_DNOGYOTAID = :CD_DNOGYOTAID ");
                    sb.AppendLine("  ,NO_DNOSEIRI = :NO_DNOSEIRI ");
                    sb.AppendLine("  ,DD_SGYOST = :DD_SGYOST ");
                    sb.AppendLine("  ,TM_SGYOST = :TM_SGYOST ");
                    sb.AppendLine("  ,CD_JISEKIST_PREV = :CD_JISEKIST_PREV ");
                    sb.AppendLine("  ,CD_JISEKIST = :CD_JISEKIST ");
                    sb.AppendLine("  ,DT_SYUKOYT = :DT_SYUKOYT ");
                    sb.AppendLine("  ,KB_SENSHA = :KB_SENSHA ");
                    sb.AppendLine("  ,KB_TOROKMOT = :KB_TOROKMOT ");
                    sb.AppendLine("  ,CD_TNTTOJI = :CD_TNTTOJI ");
                    sb.AppendLine("  ,DT_CKARTE = :DT_CKARTE ");
                    sb.AppendLine("  ,CD_YOYKMSAI = :CD_YOYKMSAI ");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_OKYAKU", origT101.CdOkyaku);
                    command.Add(":DT_YOYAKU", origT101.DtYoyaku);
                    command.Add(":CD_SMBYOYAKU", origT101.CdSmbyoyaku);
                    command.Add(":TM_YOTEI", origT101.TmYotei);
                    command.Add(":KN_OKYAKUSE", origT101.KnOkyakuse);
                    command.Add(":KN_OKYAKUME", origT101.KnOkyakume);
                    command.Add(":KJ_OKYAKUM1", origT101.KjOkyakum1);
                    command.Add(":KJ_OKYAKUM2", origT101.KjOkyakum2);
                    command.Add(":CD_NORIKUSI", origT101.CdNorikusi);
                    command.Add(":KJ_RIKUSIM", origT101.KjRikusim);
                    command.Add(":KB_NOSYASYU", origT101.KbNosyasyu);
                    command.Add(":CD_NOGYOTAI", origT101.CdNogyotai);
                    command.Add(":CD_NOGYOTAID", origT101.CdNogyotaid);
                    command.Add(":NO_NOSEIRI", origT101.NoNoseiri);
                    command.Add(":MJ_SYAMEI", origT101.MjSyamei);
                    command.Add(":KJ_COLOR", origT101.KjColor);
                    command.Add(":CD_COLOR", origT101.CdColor);
                    command.Add(":KJ_SYARYOPOINT", origT101.KjSyaryopoint);
                    command.Add(":CD_MOKUTEKI", origT101.CdMokuteki);
                    command.Add(":MJ_MOKUA", origT101.Mjmokua);
                    command.Add(":MJ_MOKUP", origT101.Mjmokup);
                    command.Add(":MJ_MOKUPREFIX", mjMokuPrefix);
                    command.Add(":CD_NYUSYUKKO", origT101.CdNyusyukko);
                    command.Add(":MJ_DAISYAME", origT101.MjDaisyame);
                    command.Add(":KJ_BUNRUI", origT101.KjBunrui);
                    command.Add(":KJ_HANTENPO", origT101.KjHantenpo);
                    command.Add(":KJ_TANTO", origT101.KjTanto);
                    command.Add(":KJ_MEKA", origT101.KjMeka);
                    command.Add(":DD_SYKNMANR", origT101.DdSyknmanr);
                    command.Add(":DD_SYODOTOR", origT101.DdSyodotor);
                    command.Add(":NU_SOUKOUKM", origT101.NuSoukoukm);
                    command.Add(":MJ_SIYOSYA", origT101.MjSiyosya);
                    command.Add(":CD_STATUS", origT101.CdStatus);
                    command.Add(":CD_VCL", origT101.CdVcl);
                    command.Add(":CD_CSTMR", origT101.CdCstmr);
                    command.Add(":CD_RTT", origT101.CdRtt);
                    command.Add(":CD_TODOID", origT101.CdTodoid);
                    command.Add(":CD_TNTSC", origT101.CdTntsc);
                    command.Add(":NO_TEL", origT101.NoTel);
                    command.Add(":DD_HKYOTEI", origT101.DdHkyotei);
                    command.Add(":TM_HKYOTEI", origT101.TmHkyotei);
                    command.Add(":KB_EXTBIRTH", origT101.Kbextbirth);
                    command.Add(":KB_EXTECARE", origT101.Kbextecare);
                    command.Add(":KB_EXTVIP", origT101.Kbextvip);
                    command.Add(":KB_LYOYAKU", origT101.Kblyoyaku);
                    command.Add(":MJ_SNTAGYME", origT101.MjSntagyme);
                    command.Add(":CD_KSNSYA", origT101.CdKsnsya);
                    command.Add(":CD_KSNKINO", origT101.CdKsnkino);
                    command.Add(":MJ_MEM", origT101.MjMem);
                    command.Add(":DD_SGYOED", origT101.DdSgyoed);
                    command.Add(":TM_SGYOED", origT101.TmSgyoed);
                    command.Add(":KB_DELETE", origT101.Kbdelete);
                    command.Add(":CD_DNORIKUSI", origT101.CdDnorikusi);
                    command.Add(":KJ_DRIKUSIM", origT101.KjDrikusim);
                    command.Add(":KB_DNOSYASYU", origT101.KbDnosyasyu);
                    command.Add(":CD_DNOGYOTAI", origT101.CdDnogyotai);
                    command.Add(":CD_DNOGYOTAID", origT101.CdDnogyotaid);
                    command.Add(":NO_DNOSEIRI", origT101.NoDnoseiri);
                    command.Add(":DD_SGYOST", origT101.DdSgyost);
                    command.Add(":TM_SGYOST", origT101.TmSgyost);
                    command.Add(":CD_JISEKIST_PREV", origT101.CdJisekist_prev);
                    command.Add(":CD_JISEKIST", origT101.CdJisekist);
                    command.Add(":DT_SYUKOYT", origT101.DtSyukoyt);
                    command.Add(":KB_SENSHA", origT101.KbSensha);
                    command.Add(":KB_TOROKMOT", origT101.KbTorokumot);
                    command.Add(":CD_TNTTOJI", origT101.CdTnttoji);
                    command.Add(":DT_CKARTE", origT101.DtCkarte);
                    command.Add(":CD_YOYKMSAI", origT101.Cdyoykmsai);



                    command.Add(":MJ_RYUUI", origT101.MjRyuui);
                    command.Add(":CD_KSNSYA", origT101.CdKsnsya);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_RYUUI", origT101.CdRyuui);
                    command.Add(":CD_RYUI", origT101.CdRyui);
                    command.Add(":COPY", L0Constant.TVWL012TConst.KB_COPY.COPY);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL101T Update Error", ex);
            }

        }
            /*StringBuilder sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TVWL101T T101 ");
            sb.AppendLine(" USING ");
            sb.AppendLine(" (SELECT * ");
            sb.AppendLine("  FROM TVWL101T ");
            sb.AppendLine("  WHERE");
            sb.AppendLine("   CD_KAISYA = :CD_FROMKAISYA ");
            sb.AppendLine("   AND CD_TENPO = :CD_FROMTENPO ");
            sb.AppendLine("   AND DT_KOSIN >= :DT_LASTUPDATE ");
            sb.AppendLine("   AND KB_COPY = :ORIG ");
            sb.AppendLine("  ) ORIG ");
            sb.AppendLine("  ON (T101.CD_KAISYA = :CD_TOKAISYA ");
            sb.AppendLine("  AND T101.CD_TENPO = :CD_TOTENPO ");
            sb.AppendLine("  AND T101.CD_ORIGYOYAKU = ORIG.CD_YOYAKU ");
            sb.AppendLine("  AND T101.KB_COPY = :COPY ");
            sb.AppendLine("      ) ");
            sb.AppendLine("  WHEN MATCHED THEN ");
            sb.AppendLine("  UPDATE SET ");
            sb.AppendLine("  ORIG.CD_OKYAKU = T101.CD_OKYAKU ");
            sb.AppendLine("  ,ORIG.DT_YOYAKU = T101.DT_YOYAKU ");
            sb.AppendLine("  ,ORIG.CD_SMBYOYAKU = T101.CD_SMBYOYAKU ");
            sb.AppendLine("  ,ORIG.TM_YOTEI = T101.TM_YOTEI ");
            sb.AppendLine("  ,ORIG.KN_OKYAKUSE = T101.KN_OKYAKUSE ");
            sb.AppendLine("  ,ORIG.KN_OKYAKUME = T101.KN_OKYAKUME ");
            sb.AppendLine("  ,ORIG.KJ_OKYAKUM1 = T101.KJ_OKYAKUM1 ");
            sb.AppendLine("  ,ORIG.KJ_OKYAKUM2 = T101.KJ_OKYAKUM2 ");
            sb.AppendLine("  ,ORIG.CD_NORIKUSI = T101.CD_NORIKUSI ");
            sb.AppendLine("  ,ORIG.KJ_RIKUSIM = T101.KJ_RIKUSIM ");
            sb.AppendLine("  ,ORIG.KB_NOSYASYU = T101.KB_NOSYASYU ");
            sb.AppendLine("  ,ORIG.CD_NOGYOTAI = T101.CD_NOGYOTAI ");
            sb.AppendLine("  ,ORIG.CD_NOGYOTAID = T101.CD_NOGYOTAID ");
            sb.AppendLine("  ,ORIG.NO_NOSEIRI = T101.NO_NOSEIRI ");
            sb.AppendLine("  ,ORIG.MJ_SYAMEI = T101.MJ_SYAMEI ");
            sb.AppendLine("  ,ORIG.KJ_COLOR = T101.KJ_COLOR ");
            sb.AppendLine("  ,ORIG.CD_COLOR = T101.CD_COLOR ");
            sb.AppendLine("  ,ORIG.KJ_SYARYOPOINT = T101.KJ_SYARYOPOINT ");
            sb.AppendLine("  ,ORIG.CD_MOKUTEKI = T101.CD_MOKUTEKI ");
            sb.AppendLine("  ,ORIG.MJ_MOKUA = :MJ_MOKUPREFIX + T101.MJ_MOKUA ");
            sb.AppendLine("  ,ORIG.MJ_MOKUP = :MJ_MOKUPREFIX + T101.MJ_MOKUP ");
            sb.AppendLine("  ,ORIG.CD_NYUSYUKKO = T101.CD_NYUSYUKKO ");
            sb.AppendLine("  ,ORIG.MJ_DAISYAME = T101.MJ_DAISYAME ");
            sb.AppendLine("  ,ORIG.KJ_BUNRUI = T101.KJ_BUNRUI ");
            sb.AppendLine("  ,ORIG.KJ_HANTENPO = T101.KJ_HANTENPO ");
            sb.AppendLine("  ,ORIG.KJ_TANTO = T101.KJ_TANTO ");
            sb.AppendLine("  ,ORIG.KJ_MEKA = T101.KJ_MEKA ");
            sb.AppendLine("  ,ORIG.DD_SYKNMANR = T101.DD_SYKNMANR ");
            sb.AppendLine("  ,ORIG.DD_SYODOTOR = T101.DD_SYODOTOR ");
            sb.AppendLine("  ,ORIG.NU_SOUKOUKM = T101.NU_SOUKOUKM ");
            sb.AppendLine("  ,ORIG.MJ_SIYOSYA = T101.MJ_SIYOSYA ");
            sb.AppendLine("  ,ORIG.CD_STATUS = T101.CD_STATUS ");
            sb.AppendLine("  ,ORIG.CD_VCL = T101.CD_VCL ");
            sb.AppendLine("  ,ORIG.CD_CSTMR = T101.CD_CSTMR ");
            sb.AppendLine("  ,ORIG.CD_RTT = T101.CD_RTT ");
            sb.AppendLine("  ,ORIG.CD_TODOID = T101.CD_TODOID ");
            sb.AppendLine("  ,ORIG.CD_TNTSC = T101.CD_TNTSC ");
            sb.AppendLine("  ,ORIG.NO_TEL = T101.NO_TEL ");
            sb.AppendLine("  ,ORIG.DD_HKYOTEI = T101.DD_HKYOTEI ");
            sb.AppendLine("  ,ORIG.TM_HKYOTEI = T101.TM_HKYOTEI ");
            sb.AppendLine("  ,ORIG.KB_EXTBIRTH = T101.KB_EXTBIRTH ");
            sb.AppendLine("  ,ORIG.KB_EXTECARE = T101.KB_EXTECARE ");
            sb.AppendLine("  ,ORIG.KB_EXTVIP = T101.KB_EXTVIP ");
            sb.AppendLine("  ,ORIG.KB_LYOYAKU = T101.KB_LYOYAKU ");
            sb.AppendLine("  ,ORIG.MJ_SNTAGYME = T101.MJ_SNTAGYME ");
            sb.AppendLine("  ,ORIG.DT_KOSIN = SYSDATE ");
            sb.AppendLine("  ,ORIG.CD_KSNSYA = T101.CD_KSNSYA ");;
            sb.AppendLine("  ,ORIG.CD_KSNKINO = :CD_KSNKINO ");
            sb.AppendLine("  ,ORIG.MJ_MEM = T101.MJ_MEM ");
            sb.AppendLine("  ,ORIG.DD_SGYOED = T101.DD_SGYOED ");
            sb.AppendLine("  ,ORIG.TM_SGYOED = T101.TM_SGYOED ");
            sb.AppendLine("  ,ORIG.KB_DELETE = T101.KB_DELETE ");
            sb.AppendLine("  ,ORIG.CD_DNORIKUSI = T101.CD_DNORIKUSI ");
            sb.AppendLine("  ,ORIG.KJ_DRIKUSIM = T101.KJ_DRIKUSIM ");
            sb.AppendLine("  ,ORIG.KB_DNOSYASYU = T101.KB_DNOSYASYU ");
            sb.AppendLine("  ,ORIG.CD_DNOGYOTAI = T101.CD_DNOGYOTAI ");
            sb.AppendLine("  ,ORIG.CD_DNOGYOTAID = T101.CD_DNOGYOTAID ");
            sb.AppendLine("  ,ORIG.NO_DNOSEIRI = T101.NO_DNOSEIRI ");
            sb.AppendLine("  ,ORIG.DD_SGYOST = T101.DD_SGYOST ");
            sb.AppendLine("  ,ORIG.TM_SGYOST = T101.TM_SGYOST ");
            sb.AppendLine("  ,ORIG.CD_JISEKIST_PREV = T101.CD_JISEKIST_PREV ");
            sb.AppendLine("  ,ORIG.CD_JISEKIST = T101.CD_JISEKIST ");
            sb.AppendLine("  ,ORIG.DT_SYUKOYT = T101.DT_SYUKOYT ");
            sb.AppendLine("  ,ORIG.KB_SENSHA = T101.KB_SENSHA ");
            sb.AppendLine("  ,ORIG.KB_TOROKMOT = T101.KB_TOROKMOT ");
            sb.AppendLine("  ,ORIG.CD_TNTTOJI = T101.CD_TNTTOJI ");
            sb.AppendLine("  ,ORIG.DT_CKARTE = T101.DT_CKARTE ");
            sb.AppendLine("  ,ORIG.CD_YOYKMSAI = T101.CD_YOYKMSAI ");
            sb.AppendLine("  WHEN NOT MATCHED THEN ");
            sb.AppendLine("  INSERT ");
            sb.AppendLine(" (CD_YOYAKU ");
            sb.AppendLine(" ,CD_KAISYA ");
            sb.AppendLine(" ,CD_TENPO ");
            sb.AppendLine(" ,CD_OKYAKU ");
            sb.AppendLine(" ,DT_YOYAKU ");
            sb.AppendLine(" ,CD_SMBYOYAKU ");
            sb.AppendLine(" ,CD_YOYKMSAI ");
            sb.AppendLine(" ,TM_YOTEI ");
            sb.AppendLine(" ,KN_OKYAKUSE ");
            sb.AppendLine(" ,KN_OKYAKUME ");
            sb.AppendLine(" ,KJ_OKYAKUM1 ");
            sb.AppendLine(" ,KJ_OKYAKUM2 ");
            sb.AppendLine(" ,CD_NORIKUSI ");
            sb.AppendLine(" ,KJ_RIKUSIM ");
            sb.AppendLine(" ,KB_NOSYASYU ");
            sb.AppendLine(" ,CD_NOGYOTAI ");
            sb.AppendLine(" ,CD_NOGYOTAID ");
            sb.AppendLine(" ,NO_NOSEIRI ");
            sb.AppendLine(" ,MJ_SYAMEI ");
            sb.AppendLine(" ,KJ_COLOR ");
            sb.AppendLine(" ,CD_COLOR ");
            sb.AppendLine(" ,KJ_SYARYOPOINT ");
            sb.AppendLine(" ,CD_MOKUTEKI ");
            sb.AppendLine(" ,MJ_MOKUA ");
            sb.AppendLine(" ,MJ_MOKUP ");
            sb.AppendLine(" ,CD_NYUSYUKKO ");
            sb.AppendLine(" ,MJ_DAISYAME ");
            sb.AppendLine(" ,KJ_BUNRUI ");
            sb.AppendLine(" ,KJ_HANTENPO ");
            sb.AppendLine(" ,KJ_TANTO ");
            sb.AppendLine(" ,KJ_MEKA ");
            sb.AppendLine(" ,DD_SYKNMANR ");
            sb.AppendLine(" ,DD_SYODOTOR ");
            sb.AppendLine(" ,NU_SOUKOUKM ");
            sb.AppendLine(" ,MJ_SIYOSYA ");
            sb.AppendLine(" ,CD_STATUS ");
            sb.AppendLine(" ,CD_VCL ");
            sb.AppendLine(" ,CD_CSTMR ");
            sb.AppendLine(" ,CD_RTT ");
            sb.AppendLine(" ,CD_TODOID ");
            sb.AppendLine(" ,CD_TNTSC ");
            sb.AppendLine(" ,NO_TEL ");
            sb.AppendLine(" ,DD_HKYOTEI ");
            sb.AppendLine(" ,TM_HKYOTEI ");
            sb.AppendLine(" ,KB_EXTBIRTH ");
            sb.AppendLine(" ,KB_EXTECARE ");
            sb.AppendLine(" ,KB_EXTVIP ");
            sb.AppendLine(" ,KB_LYOYAKU ");
            sb.AppendLine(" ,MJ_SNTAGYME ");
            sb.AppendLine(" ,DT_SAKUSEI ");
            sb.AppendLine(" ,DT_KOSIN ");
            sb.AppendLine(" ,CD_SKSISYA ");
            sb.AppendLine(" ,CD_KSNSYA ");
            sb.AppendLine(" ,CD_SKSIKINO ");
            sb.AppendLine(" ,CD_KSNKINO ");
            sb.AppendLine(" ,MJ_MEM ");
            sb.AppendLine(" ,DD_SGYOED ");
            sb.AppendLine(" ,TM_SGYOED ");
            sb.AppendLine(" ,KB_DELETE ");
            sb.AppendLine(" ,CD_DNORIKUSI ");
            sb.AppendLine(" ,KJ_DRIKUSIM ");
            sb.AppendLine(" ,KB_DNOSYASYU ");
            sb.AppendLine(" ,CD_DNOGYOTAI ");
            sb.AppendLine(" ,CD_DNOGYOTAID ");
            sb.AppendLine(" ,NO_DNOSEIRI ");
            sb.AppendLine(" ,DD_SGYOST ");
            sb.AppendLine(" ,TM_SGYOST  ");
            sb.AppendLine(" ,CD_JISEKIST_PREV  ");
            sb.AppendLine(" ,CD_JISEKIST ");
            sb.AppendLine(" ,DT_SYUKOYT ");
            sb.AppendLine(" ,KB_SENSHA ");
            sb.AppendLine(" ,KB_TOROKMOT ");
            sb.AppendLine(" ,CD_TNTTOJI ");
            sb.AppendLine(" ,DT_CKARTE ");
            sb.AppendLine(" ,CD_YOYKMSAI ");
            sb.AppendLine(" ,CD_ORIGYOYAKU ");
            sb.AppendLine(" ,KB_COPY ) ");

            sb.AppendLine("  VALUES");
            sb.AppendLine(" (TVWL101S.nextval ");  //主キー値はsequenceから取得
            sb.AppendLine(" ,:CD_TOKAISYA ");
            sb.AppendLine(" ,:CD_TOTENPO ");
            sb.AppendLine(" ,T101.CD_OKYAKU ");
            sb.AppendLine(" ,T101.DT_YOYAKU ");
            sb.AppendLine(" ,T101.CD_SMBYOYAKU ");
            sb.AppendLine(" ,T101.CD_YOYKMSAI ");
            sb.AppendLine(" ,T101.TM_YOTEI ");
            sb.AppendLine(" ,T101.KN_OKYAKUSE ");
            sb.AppendLine(" ,T101.KN_OKYAKUME ");
            sb.AppendLine(" ,T101.KJ_OKYAKUM1 ");
            sb.AppendLine(" ,T101.KJ_OKYAKUM2 ");
            sb.AppendLine(" ,T101.CD_NORIKUSI ");
            sb.AppendLine(" ,T101.KJ_RIKUSIM ");
            sb.AppendLine(" ,T101.KB_NOSYASYU ");
            sb.AppendLine(" ,T101.CD_NOGYOTAI ");
            sb.AppendLine(" ,T101.CD_NOGYOTAID ");
            sb.AppendLine(" ,T101.NO_NOSEIRI ");
            sb.AppendLine(" ,T101.MJ_SYAMEI ");
            sb.AppendLine(" ,T101.KJ_COLOR ");
            sb.AppendLine(" ,T101.CD_COLOR ");
            sb.AppendLine(" ,T101.KJ_SYARYOPOINT ");
            sb.AppendLine(" ,T101.CD_MOKUTEKI ");
            sb.AppendLine(" ,:MJ_MOKUPREFIX + T101.MJ_MOKUA ");
            sb.AppendLine(" ,:MJ_MOKUPREFIX + T101.MJ_MOKUP");
            sb.AppendLine(" ,T101.CD_NYUSYUKKO ");
            sb.AppendLine(" ,T101.MJ_DAISYAME ");
            sb.AppendLine(" ,T101.KJ_BUNRUI ");
            sb.AppendLine(" ,T101.KJ_HANTENPO ");
            sb.AppendLine(" ,T101.KJ_TANTO ");
            sb.AppendLine(" ,T101.KJ_MEKA ");
            sb.AppendLine(" ,T101.DD_SYKNMANR ");
            sb.AppendLine(" ,T101.DD_SYODOTOR ");
            sb.AppendLine(" ,T101.NU_SOUKOUKM ");
            sb.AppendLine(" ,T101.MJ_SIYOSYA ");
            sb.AppendLine(" ,T101.CD_STATUS ");
            sb.AppendLine(" ,T101.CD_VCL ");
            sb.AppendLine(" ,T101.CD_CSTMR ");
            sb.AppendLine(" ,T101.CD_RTT ");
            sb.AppendLine(" ,T101.CD_TODOID ");
            sb.AppendLine(" ,T101.CD_TNTSC ");
            sb.AppendLine(" ,T101.NO_TEL ");
            sb.AppendLine(" ,T101.DD_HKYOTEI ");
            sb.AppendLine(" ,T101.TM_HKYOTEI ");
            sb.AppendLine(" ,T101.KB_EXTBIRTH ");
            sb.AppendLine(" ,T101.KB_EXTECARE ");
            sb.AppendLine(" ,T101.KB_EXTVIP ");
            sb.AppendLine(" ,T101.KB_LYOYAKU ");
            sb.AppendLine(" ,T101.MJ_SNTAGYME ");
            sb.AppendLine(" ,SYSDATE ");
            sb.AppendLine(" ,SYSDATE ");
            sb.AppendLine(" ,T101.CD_SKSISYA ");
            sb.AppendLine(" ,T101.CD_KSNSYA ");
            sb.AppendLine(" ,:CD_SKSIKINO ");
            sb.AppendLine(" ,:CD_KSNKINO ");
            sb.AppendLine(" ,T101.MJ_MEM ");
            sb.AppendLine(" ,T101.DD_SGYOED ");
            sb.AppendLine(" ,T101.TM_SGYOED ");
            sb.AppendLine(" ,T101.KB_DELETE ");
            sb.AppendLine(" ,T101.CD_DNORIKUSI ");
            sb.AppendLine(" ,T101.KJ_DRIKUSIM ");
            sb.AppendLine(" ,T101.KB_DNOSYASYU ");
            sb.AppendLine(" ,T101.CD_DNOGYOTAI ");
            sb.AppendLine(" ,T101.CD_DNOGYOTAID ");
            sb.AppendLine(" ,T101.NO_DNOSEIRI ");
            sb.AppendLine(" ,T101.DD_SGYOST ");
            sb.AppendLine(" ,T101.TM_SGYOST ");
            sb.AppendLine(" ,T101.CD_JISEKIST_PREV ");
            sb.AppendLine(" ,T101.CD_JISEKIST ");
            sb.AppendLine(" ,T101.DT_SYUKOYT ");
            sb.AppendLine(" ,T101.KB_SENSHA ");
            sb.AppendLine(" ,T101.KB_TOROKMOT ");
            sb.AppendLine(" ,T101.CD_TNTTOJI ");
            sb.AppendLine(" ,T101.DT_CKARTE ");
            sb.AppendLine(" ,T101.CD_YOYKMSAI ");
            sb.AppendLine(" ,T101.CD_YOYAKU ");  //複製元の予約IDを保持
            sb.AppendLine(" ,:COPY ");
            sb.AppendLine(" ) ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
            command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);
            command.Add(":CD_FROMKAISYA", cdFromKaisya);
            command.Add(":CD_FROMTENPO", cdFromTenpo);
            command.Add(":CD_TOKAISYA", cdToKaisya);
            command.Add(":CD_TOTENPO", cdToTenpo);
            command.Add(":DT_LASTUPDATE", dtLastUpdate);
            command.Add(":MJ_MOKUPREFIX", mjMokuPrefix);
            command.Add(":CD_SKSIKINO", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);


            DataTable dt = new DataTable();
            this.Fill(dt, command);

            List<CopyBatchTargetTenpoDTO> list = new List<CopyBatchTargetTenpoDTO>();
            CommonUtil.SetDTOListValueFromDataTable<CopyBatchTargetTenpoDTO>(list, dt);*/



        /// <summary>
        /// 商談_検討車種の複製元取得
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        public List<TVWL108TDTO> GetOrigTVWL108T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT  ");
                sb.AppendLine("  T108.CD_YOYAKU AS CD_YOYAKU ");
                sb.AppendLine("  ,T108.NO_SEQ AS NO_SEQ ");
                sb.AppendLine("  ,T108.MJ_SYAMEI AS MJ_SYAMEI ");
                sb.AppendLine("  ,T108.KN_MEISYOU AS KN_MEISYOU");
                sb.AppendLine("  ,T108.KN_HINMEI AS KN_HINMEI");
                sb.AppendLine("  ,T108.DT_SAKUSEI AS DT_SAKUSEI");
                sb.AppendLine("  ,T108.DT_KOSIN AS DT_KOSIN");
                sb.AppendLine("  ,T108.CD_SKSISYA AS CD_SKSISYA");
                sb.AppendLine("  ,T108.CD_KSNSYA AS CD_KSNSYA");
                sb.AppendLine("  ,T108.CD_SKSIKINO AS CD_SKSIKINO");
                sb.AppendLine("  ,T108.CD_KSNKINO AS CD_KSNKINO");
                sb.AppendLine("  ,T108.CD_ORIGYOYAKU AS CD_ORIGYOYAKU");
                sb.AppendLine("  ,T108.KB_COPY AS KB_COPY");
                sb.AppendLine("  ,T101.CD_KAISYA AS CD_KAISYA");
                sb.AppendLine("  ,T101.CD_TENPO AS CD_TENPO");
                sb.AppendLine("  ,T101.CD_YOYAKU AS T101_CD_YOYAKU");
                sb.AppendLine("  ,T101.CD_ORIGYOYAKU AS T101_CD_ORIGYOYAKU");
                sb.AppendLine(" FROM TVWL108T T108 ");
                sb.AppendLine(" INNER JOIN ");
                sb.AppendLine("  TVWL101T T101 ");
                sb.AppendLine(" ON ");
                sb.AppendLine("   T101.CD_KAISYA = :CD_FROMKAISYA ");
                sb.AppendLine("   AND T101.CD_TENPO = :CD_FROMTENPO ");
                sb.AppendLine("   AND T108.CD_YOYAKU = T101.CD_YOYAKU ");
                sb.AppendLine("   AND T108.DT_KOSIN >= :DT_LASTUPDATE ");
                sb.AppendLine("   AND T108.KB_COPY = :ORIG ");

                command.CommandText = sb.ToString();
                command.Add(":CD_FROMKAISYA", cdFromKaisya);
                command.Add(":CD_FROMTENPO", cdFromTenpo);
                command.Add(":DT_LASTUPDATE", dtLastUpdate);
                command.Add(":ORIG", L0Constant.TVWL108TConst.KB_COPY.ORIG);

                DataTable dt = new DataTable();
                command.Transaction = tx;
                this.Fill(dt, command);

                List<TVWL108TDTO> list = new List<TVWL108TDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TVWL108TDTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// 商談_検討車種の複製先取得
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT108"></param>
        /// <returns></returns>
        public int GetCopyTVWL108T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL108TDTO origT108)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製先を取得
                sb.AppendLine(" SELECT  ");
                sb.AppendLine("  T108.CD_YOYAKU ");
                sb.AppendLine(" FROM TVWL108T T108 ");
                sb.AppendLine(" INNER JOIN ");
                sb.AppendLine("  TVWL101T T101 ");
                sb.AppendLine(" ON ");
                sb.AppendLine("   T101.CD_KAISYA = :CD_TOKAISYA ");
                sb.AppendLine("   AND T101.CD_TENPO = :CD_TOTENPO ");
                sb.AppendLine("   AND T101.CD_YOYAKU = T108.CD_YOYAKU ");
                sb.AppendLine("   AND T108.NO_SEQ = :NO_SEQ ");
                sb.AppendLine("   AND T108.CD_ORIGYOYAKU = :CD_YOYAKU ");
                sb.AppendLine("   AND T108.KB_COPY = :COPY ");

                command.CommandText = sb.ToString();
                command.Add(":CD_TOKAISYA", cdToKaisya);
                command.Add(":CD_TOTENPO", cdToTenpo);
                command.Add(":NO_SEQ", origT108.NoSeq);
                command.Add(":CD_YOYAKU", origT108.CdYoyaku);
                command.Add(":ORIG", L0Constant.TVWL108TConst.KB_COPY.COPY);

                DataTable dt = new DataTable();
                command.Transaction = tx;
                this.Fill(dt, command);

                return dt.Rows.Count;
            }

        }

        /// <summary>
        /// 商談_検討車種の複製先更新
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT108"></param>
        /// <returns></returns>
        public int UpdateCopyTVWL108T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL108TDTO origT108)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //複製先を取得
                    sb.AppendLine("  UPDATE ");
                    sb.AppendLine("   TVWL108T ");
                    sb.AppendLine("  SET ");
                    sb.AppendLine("   NO_SEQ = :NO_SEQ ");
                    sb.AppendLine("   ,MJ_SYAMEI = :MJ_SYAMEI ");
                    sb.AppendLine("   ,KN_MEISYOU = :KN_MEISYOU ");
                    sb.AppendLine("   ,KN_HINMEI = :KN_HINMEI ");
                    sb.AppendLine("   ,DT_KOSIN = SYSDATE ");
                    sb.AppendLine("   ,CD_KSNSYA = :CD_KSNSYA ");
                    sb.AppendLine("   ,CD_KSNKINO = :CD_KSNKINO ");

                    //
                    sb.AppendLine("  WHERE ");
                    sb.AppendLine("   CD_KAISYA = :CD_TOKAISYA ");
                    sb.AppendLine("   AND CD_TENPO = :CD_TOTENPO ");
                    sb.AppendLine("   AND CD_ORIGRYUI = :CD_RYUI ");
                    sb.AppendLine("   AND KB_COPY = :COPY ");

                    command.CommandText = sb.ToString();
                    command.Add(":NO_SEQ", origT108.NoSeq);
                    command.Add(":MJ_SYAMEI", origT108.MjSyamei);
                    command.Add(":KN_MEISYOU", origT108.KnMeisyou);
                    command.Add(":KN_HINMEI", origT108.KnHinmei);
                    command.Add(":CD_KSNSYA", origT108.CdKsnsya);
                    command.Add(":CD_KSNKINO", origT108.CdKsnkino);

                    command.Add(":CD_KSNSYA", origT012.CdKsnsya);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_RYUUI", origT012.CdRyuui);
                    command.Add(":CD_RYUI", origT012.CdRyui);
                    command.Add(":COPY", L0Constant.TVWL012TConst.KB_COPY.COPY);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL012T Update Error", ex);
            }

        }

        /// <summary>
        /// 施設予約の予約複製
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        public int CreateCopyTVWL111T(string cdFromKaisya, string cdToKaisya, DateTime dtLastUpdate)
        {
            /*using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT * ");
                sb.AppendLine("  FROM TVWL012T ");
                sb.AppendLine("  WHERE");
                sb.AppendLine("   CD_KAISYA = :CD_FROMKAISYA ");
                sb.AppendLine("   AND CD_TENPO = :CD_FROMTENPO ");
                sb.AppendLine("   AND DT_KOSIN >= :DT_LASTUPDATE ");
                sb.AppendLine("   AND KB_COPY = :ORIG ");

                command.CommandText = sb.ToString();
                command.Add(":CD_FROMKAISYA", cdFromKaisya);
                command.Add(":CD_FROMTENPO", cdFromTenpo);
                command.Add(":DT_LASTUPDATE", dtLastUpdate);
                command.Add(":ORIG", L0Constant.TVWL012TConst.KB_COPY.ORIG);

                DataTable dt = new DataTable();
                command.Transaction = tx;
                this.Fill(dt, command);

                List<TVWL012TDTO> list = new List<TVWL012TDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TVWL012TDTO>(list, dt);

                return list;
            }*/
            int cnt = 0;
            return cnt;
        }

        /// <summary>
        /// おもてなし_留意事項の複製元取得
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        public List<TVWL012TDTO> GetOrigTVWL012T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using(DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT * ");
                sb.AppendLine("  FROM TVWL012T ");
                sb.AppendLine("  WHERE");
                sb.AppendLine("   CD_KAISYA = :CD_FROMKAISYA ");
                sb.AppendLine("   AND CD_TENPO = :CD_FROMTENPO ");
                sb.AppendLine("   AND DT_KOSIN >= :DT_LASTUPDATE ");
                sb.AppendLine("   AND KB_COPY = :ORIG ");

                command.CommandText = sb.ToString();
                command.Add(":CD_FROMKAISYA", cdFromKaisya);
                command.Add(":CD_FROMTENPO", cdFromTenpo);
                command.Add(":DT_LASTUPDATE", dtLastUpdate);
                command.Add(":ORIG", L0Constant.TVWL012TConst.KB_COPY.ORIG);

                DataTable dt = new DataTable();
                command.Transaction = tx;
                this.Fill(dt, command);

                List<TVWL012TDTO> list = new List<TVWL012TDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TVWL012TDTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// おもてなし_留意事項の複製先取得
        /// </summary>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <param name="rowT012"></param>
        /// <returns></returns>
        public int GetCopyTVWL012T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL012TDTO origT012)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製先を取得
                sb.AppendLine(" SELECT CD_RYUI ");
                sb.AppendLine("  FROM TVWL012T ");
                sb.AppendLine("  WHERE");
                sb.AppendLine("   CD_KAISYA = :CD_TOKAISYA ");
                sb.AppendLine("   AND CD_TENPO = :CD_TOTENPO ");
                sb.AppendLine("   AND CD_ORIGRYUI = :CD_RYUI ");
                sb.AppendLine("   AND KB_COPY = :COPY ");

                command.CommandText = sb.ToString();
                command.Add(":CD_TOKAISYA", cdToKaisya);
                command.Add(":CD_TOTENPO", cdToTenpo);
                command.Add(":CD_RYUI", origT012.CdRyui);
                command.Add(":COPY", L0Constant.TVWL012TConst.KB_COPY.COPY);

                DataTable dt = new DataTable();
                command.Transaction = tx;
                this.Fill(dt, command);

                return dt.Rows.Count;
            }

        }

        /// <summary>
        /// おもてなし_留意事項の複製先更新
        /// </summary>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="rowT012"></param>
        /// <returns></returns>
        public int UpdateCopyTVWL012T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL012TDTO origT012)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //複製先を取得
                    sb.AppendLine("  UPDATE ");
                    sb.AppendLine("   TVWL012T ");
                    sb.AppendLine("  SET ");
                    sb.AppendLine("   CD_KAISYA = :CD_TOKAISYA ");
                    sb.AppendLine("   ,CD_TENPO = :CD_TOTENPO ");
                    sb.AppendLine("   ,CD_VCL = :CD_VCL ");
                    sb.AppendLine("   ,CD_CSTMR = :CD_CSTMR ");
                    sb.AppendLine("   ,CD_KOTEI = :CD_KOTEI ");
                    sb.AppendLine("   ,MJ_RYUUI = :MJ_RYUUI ");
                    sb.AppendLine("   ,DT_KOSIN = SYSDATE ");
                    sb.AppendLine("   ,CD_KSNSYA = :CD_KSNSYA ");
                    sb.AppendLine("   ,CD_KSNKINO = :CD_KSNKINO ");
                    sb.AppendLine("   ,CD_RYUUI = :CD_RYUUI ");
                    sb.AppendLine("  WHERE ");
                    sb.AppendLine("   CD_KAISYA = :CD_TOKAISYA ");
                    sb.AppendLine("   AND CD_TENPO = :CD_TOTENPO ");
                    sb.AppendLine("   AND CD_ORIGRYUI = :CD_RYUI ");
                    sb.AppendLine("   AND KB_COPY = :COPY ");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_VCL", origT012.CdVcl);
                    command.Add(":CD_CSTMR", origT012.CdCstmr);
                    command.Add(":CD_KOTEI", origT012.CdKotei);
                    command.Add(":MJ_RYUUI", origT012.MjRyuui);
                    command.Add(":CD_KSNSYA", origT012.CdKsnsya);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_RYUUI", origT012.CdRyuui);
                    command.Add(":CD_RYUI", origT012.CdRyui);
                    command.Add(":COPY", L0Constant.TVWL012TConst.KB_COPY.COPY);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL012T Update Error", ex);
            }

        }

        /// <summary>
        /// おもてなし_留意事項の複製先作成
        /// </summary>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="rowT012"></param>
        /// <returns></returns>
        public int CreateCopyTVWL012T(DbTransaction tx, string cdToKaisya, string cdToTenpo, TVWL012TDTO origT012)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //複製先を取得
                    sb.AppendLine("  INSERT INTO ");
                    sb.AppendLine("   TVWL012T ");
                    sb.AppendLine("    (CD_RYUI ");
                    sb.AppendLine("    ,CD_KAISYA ");
                    sb.AppendLine("    ,CD_TENPO ");
                    sb.AppendLine("    ,CD_VCL ");
                    sb.AppendLine("    ,CD_CSTMR ");
                    sb.AppendLine("    ,CD_KOTEI ");
                    sb.AppendLine("    ,MJ_RYUUI ");
                    sb.AppendLine("    ,DT_SAKUSEI ");
                    sb.AppendLine("    ,DT_KOSIN ");
                    sb.AppendLine("    ,CD_SKSISYA ");
                    sb.AppendLine("    ,CD_KSNSYA ");
                    sb.AppendLine("    ,CD_SKSIKINO ");
                    sb.AppendLine("    ,CD_KSNKINO ");
                    sb.AppendLine("    ,CD_RYUUI ");
                    sb.AppendLine("    ,CD_ORIGRYUI ");
                    sb.AppendLine("    ,KB_COPY ");
                    sb.AppendLine("    ) ");
                    sb.AppendLine("   VALUES");
                    sb.AppendLine("    (TVWL012S.nextval ");  //主キー値はsequenceから取得
                    sb.AppendLine("    ,:CD_TOKAISYA ");
                    sb.AppendLine("    ,:CD_TOTENPO ");
                    sb.AppendLine("    ,:CD_VCL ");
                    sb.AppendLine("    ,:CD_CSTMR ");
                    sb.AppendLine("    ,:CD_KOTEI ");
                    sb.AppendLine("    ,:MJ_RYUUI ");
                    sb.AppendLine("    ,SYSDATE ");
                    sb.AppendLine("    ,SYSDATE ");
                    sb.AppendLine("    ,:CD_SKSISYA ");
                    sb.AppendLine("    ,:CD_KSNSYA ");
                    sb.AppendLine("    ,:CD_SKSIKINO ");
                    sb.AppendLine("    ,:CD_KSNKINO ");
                    sb.AppendLine("    ,:CD_RYUUI ");
                    sb.AppendLine("    ,:CD_RYUI ");
                    sb.AppendLine("    ,:COPY ");
                    sb.AppendLine("    ) ");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_VCL", origT012.CdVcl);
                    command.Add(":CD_CSTMR", origT012.CdCstmr);
                    command.Add(":CD_KOTEI", origT012.CdKotei);
                    command.Add(":MJ_RYUUI", origT012.MjRyuui);
                    command.Add(":CD_SKSISYA", origT012.CdSksisya);
                    command.Add(":CD_KSNSYA", origT012.CdKsnsya);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":CD_RYUUI", origT012.CdRyuui);
                    command.Add(":CD_RYUI", origT012.CdRyui);
                    command.Add(":COPY", L0Constant.TVWL012TConst.KB_COPY.COPY);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL012T Insert Error", ex);
            }
        }

        /// <summary>
        /// おもてなし_留意事項の複製先削除
        /// </summary>
        /// <param name="tx"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="origT012"></param>
        public int DeleteCopyTVWL012T(DbTransaction tx)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //複製元がない複製先データを削除
                    sb.AppendLine("  DELETE FROM ");
                    sb.AppendLine("   TVWL012T A");
                    sb.AppendLine("    WHERE NOT EXISTS ");
                    sb.AppendLine("    (SELECT 1 ");
                    sb.AppendLine("     FROM TVWL012T B ");
                    sb.AppendLine("     WHERE ");
                    sb.AppendLine("      B.CD_RYUI = A.CD_ORIGRYUI ");
                    sb.AppendLine("     ) ");
                    sb.AppendLine("      AND A.KB_COPY = :COPY ");

                    command.CommandText = sb.ToString();
                    command.Add(":COPY", L0Constant.TVWL012TConst.KB_COPY.COPY);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL012T Delete Error", ex);
            }
        }




        /// <summary>
        /// 申し送りリストの予約複製
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        public int CreateCopyTVWL022T(string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate)
        {
            int cnt = 0;
            return cnt;
        }

        /// <summary>
        /// ご用命リストの予約複製
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        public int CreateCopyTVWL021T(string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate)
        {
            int cnt = 0;
            return cnt;
        }

        /// <summary>
        /// ご用命リスト_予約時の予約複製
        /// </summary>
        /// <param name="cdFromKaisya"></param>
        /// <param name="cdToKaisya"></param>
        /// <param name="cdFromTenpo"></param>
        /// <param name="cdToTenpo"></param>
        /// <param name="dtLastUpdate"></param>
        /// <returns></returns>
        public int CreateCopyTVWL042T(string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate)
        {
            int cnt = 0;
            return cnt;
        }
    }
}
