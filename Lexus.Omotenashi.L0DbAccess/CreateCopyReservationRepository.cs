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
        public CreateCopyReservationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 来店予定リストDBの複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        public List<TVWL101TDTO> GetOrigTVWL101T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using(DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT CD_YOYAKU ");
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
        /// 来店予定リストDBのマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="mjMokuPrefix">来店目的プレフィックス</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        public int ReservationMergeTVWL101T(DbTransaction tx, string cdFromKaisya,string cdToKaisya, string cdFromTenpo,string cdToTenpo,string mjMokuPrefix, DateTime dtLastUpdate)
        {
            try
            {
                //処理件数
                int ret;

                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //マージ処理
                    sb.AppendLine(" MERGE INTO TVWL101T T101 ");
                    sb.AppendLine("  USING ");
                    sb.AppendLine("  (SELECT * ");
                    sb.AppendLine("   FROM TVWL101T ");
                    sb.AppendLine("   WHERE");
                    sb.AppendLine("    CD_KAISYA = :CD_FROMKAISYA ");
                    sb.AppendLine("    AND CD_TENPO = :CD_FROMTENPO ");
                    sb.AppendLine("    AND DT_KOSIN >= :DT_LASTUPDATE ");
                    sb.AppendLine("    AND KB_COPY = :ORIG ");
                    sb.AppendLine("   ) ORIG ");
                    sb.AppendLine("   ON (T101.CD_ORIGYOYAKU = ORIG.CD_YOYAKU  ");
                    sb.AppendLine("   AND T101.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("   AND T101.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("   AND T101.KB_COPY = :COPY");
                    sb.AppendLine("       ) ");
                    sb.AppendLine("   WHEN MATCHED THEN ");
                    sb.AppendLine("   UPDATE SET ");
                    sb.AppendLine("   T101.CD_OKYAKU = ORIG.CD_OKYAKU ");
                    sb.AppendLine("   ,T101.DT_YOYAKU = ORIG.DT_YOYAKU ");
                    sb.AppendLine("   ,T101.CD_SMBYOYAKU = ORIG.CD_SMBYOYAKU ");
                    sb.AppendLine("   ,T101.TM_YOTEI = ORIG.TM_YOTEI ");
                    sb.AppendLine("   ,T101.KN_OKYAKUSE = ORIG.KN_OKYAKUSE ");
                    sb.AppendLine("   ,T101.KN_OKYAKUME = ORIG.KN_OKYAKUME ");
                    sb.AppendLine("   ,T101.KJ_OKYAKUM1 = ORIG.KJ_OKYAKUM1 ");
                    sb.AppendLine("   ,T101.KJ_OKYAKUM2 = ORIG.KJ_OKYAKUM2 ");
                    sb.AppendLine("   ,T101.CD_NORIKUSI = ORIG.CD_NORIKUSI ");
                    sb.AppendLine("   ,T101.KJ_RIKUSIM = ORIG.KJ_RIKUSIM ");
                    sb.AppendLine("   ,T101.KB_NOSYASYU = ORIG.KB_NOSYASYU ");
                    sb.AppendLine("   ,T101.CD_NOGYOTAI = ORIG.CD_NOGYOTAI ");
                    sb.AppendLine("   ,T101.CD_NOGYOTAID = ORIG.CD_NOGYOTAID ");
                    sb.AppendLine("   ,T101.NO_NOSEIRI = ORIG.NO_NOSEIRI ");
                    sb.AppendLine("   ,T101.MJ_SYAMEI = ORIG.MJ_SYAMEI ");
                    sb.AppendLine("   ,T101.KJ_COLOR = ORIG.KJ_COLOR ");
                    sb.AppendLine("   ,T101.CD_COLOR = ORIG.CD_COLOR ");
                    sb.AppendLine("   ,T101.KJ_SYARYOPOINT = ORIG.KJ_SYARYOPOINT ");
                    sb.AppendLine("   ,T101.CD_MOKUTEKI = ORIG.CD_MOKUTEKI ");
                    sb.AppendLine("   ,T101.MJ_MOKUA = :MJ_MOKUPREFIX || ORIG.MJ_MOKUA ");
                    sb.AppendLine("   ,T101.MJ_MOKUP = :MJ_MOKUPREFIX || ORIG.MJ_MOKUP");
                    sb.AppendLine("   ,T101.CD_NYUSYUKKO = ORIG.CD_NYUSYUKKO ");
                    sb.AppendLine("   ,T101.MJ_DAISYAME = ORIG.MJ_DAISYAME ");
                    sb.AppendLine("   ,T101.KJ_BUNRUI = ORIG.KJ_BUNRUI ");
                    sb.AppendLine("   ,T101.KJ_HANTENPO = ORIG.KJ_HANTENPO ");
                    sb.AppendLine("   ,T101.KJ_TANTO = ORIG.KJ_TANTO ");
                    sb.AppendLine("   ,T101.KJ_MEKA = ORIG.KJ_MEKA ");
                    sb.AppendLine("   ,T101.DD_SYKNMANR = ORIG.DD_SYKNMANR ");
                    sb.AppendLine("   ,T101.DD_SYODOTOR = ORIG.DD_SYODOTOR ");
                    sb.AppendLine("   ,T101.NU_SOUKOUKM = ORIG.NU_SOUKOUKM ");
                    sb.AppendLine("   ,T101.MJ_SIYOSYA = ORIG.MJ_SIYOSYA ");
                    sb.AppendLine("   ,T101.CD_STATUS = ORIG.CD_STATUS ");
                    sb.AppendLine("   ,T101.CD_VCL = ORIG.CD_VCL ");
                    sb.AppendLine("   ,T101.CD_CSTMR = ORIG.CD_CSTMR ");
                    sb.AppendLine("   ,T101.CD_RTT = ORIG.CD_RTT ");
                    sb.AppendLine("   ,T101.CD_TODOID = ORIG.CD_TODOID ");
                    sb.AppendLine("   ,T101.CD_TNTSC = ORIG.CD_TNTSC ");
                    sb.AppendLine("   ,T101.NO_TEL = ORIG.NO_TEL ");
                    sb.AppendLine("   ,T101.DD_HKYOTEI = ORIG.DD_HKYOTEI ");
                    sb.AppendLine("   ,T101.TM_HKYOTEI = ORIG.TM_HKYOTEI ");
                    sb.AppendLine("   ,T101.KB_EXTBIRTH = ORIG.KB_EXTBIRTH ");
                    sb.AppendLine("   ,T101.KB_EXTECARE = ORIG.KB_EXTECARE ");
                    sb.AppendLine("   ,T101.KB_EXTVIP = ORIG.KB_EXTVIP ");
                    sb.AppendLine("   ,T101.KB_LYOYAKU = ORIG.KB_LYOYAKU ");
                    sb.AppendLine("   ,T101.MJ_SNTAGYME = ORIG.MJ_SNTAGYME ");
                    sb.AppendLine("   ,T101.DT_KOSIN = SYSDATE ");
                    sb.AppendLine("   ,T101.CD_KSNSYA = ORIG.CD_KSNSYA ");
                    sb.AppendLine("   ,T101.CD_KSNKINO = :CD_KSNKINO ");
                    sb.AppendLine("   ,T101.MJ_MEM = ORIG.MJ_MEM ");
                    sb.AppendLine("   ,T101.DD_SGYOED = ORIG.DD_SGYOED ");
                    sb.AppendLine("   ,T101.TM_SGYOED = ORIG.TM_SGYOED ");
                    sb.AppendLine("   ,T101.KB_DELETE = ORIG.KB_DELETE ");
                    sb.AppendLine("   ,T101.CD_DNORIKUSI = ORIG.CD_DNORIKUSI ");
                    sb.AppendLine("   ,T101.KJ_DRIKUSIM = ORIG.KJ_DRIKUSIM ");
                    sb.AppendLine("   ,T101.KB_DNOSYASYU = ORIG.KB_DNOSYASYU ");
                    sb.AppendLine("   ,T101.CD_DNOGYOTAI = ORIG.CD_DNOGYOTAI ");
                    sb.AppendLine("   ,T101.CD_DNOGYOTAID = ORIG.CD_DNOGYOTAID ");
                    sb.AppendLine("   ,T101.NO_DNOSEIRI = ORIG.NO_DNOSEIRI ");
                    sb.AppendLine("   ,T101.DD_SGYOST = ORIG.DD_SGYOST ");
                    sb.AppendLine("   ,T101.TM_SGYOST = ORIG.TM_SGYOST ");
                    sb.AppendLine("   ,T101.CD_JISEKIST_PREV = ORIG.CD_JISEKIST_PREV ");
                    sb.AppendLine("   ,T101.CD_JISEKIST = ORIG.CD_JISEKIST ");
                    sb.AppendLine("   ,T101.DT_SYUKOYT = ORIG.DT_SYUKOYT ");
                    sb.AppendLine("   ,T101.KB_SENSHA = ORIG.KB_SENSHA ");
                    sb.AppendLine("   ,T101.KB_TOROKMOT = ORIG.KB_TOROKMOT ");
                    sb.AppendLine("   ,T101.CD_TNTTOJI = ORIG.CD_TNTTOJI ");
                    sb.AppendLine("   ,T101.DT_CKARTE = ORIG.DT_CKARTE ");
                    sb.AppendLine("   ,T101.CD_YOYKMSAI = ORIG.CD_YOYKMSAI ");
                    sb.AppendLine("   WHEN NOT MATCHED THEN ");
                    sb.AppendLine("   INSERT ");
                    sb.AppendLine("  (CD_YOYAKU ");
                    sb.AppendLine("  ,CD_KAISYA ");
                    sb.AppendLine("  ,CD_TENPO ");
                    sb.AppendLine("  ,CD_OKYAKU ");
                    sb.AppendLine("  ,DT_YOYAKU ");
                    sb.AppendLine("  ,CD_SMBYOYAKU ");
                    sb.AppendLine("  ,CD_YOYKMSAI ");
                    sb.AppendLine("  ,TM_YOTEI ");
                    sb.AppendLine("  ,KN_OKYAKUSE ");
                    sb.AppendLine("  ,KN_OKYAKUME ");
                    sb.AppendLine("  ,KJ_OKYAKUM1 ");
                    sb.AppendLine("  ,KJ_OKYAKUM2 ");
                    sb.AppendLine("  ,CD_NORIKUSI ");
                    sb.AppendLine("  ,KJ_RIKUSIM ");
                    sb.AppendLine("  ,KB_NOSYASYU ");
                    sb.AppendLine("  ,CD_NOGYOTAI ");
                    sb.AppendLine("  ,CD_NOGYOTAID ");
                    sb.AppendLine("  ,NO_NOSEIRI ");
                    sb.AppendLine("  ,MJ_SYAMEI ");
                    sb.AppendLine("  ,KJ_COLOR ");
                    sb.AppendLine("  ,CD_COLOR ");
                    sb.AppendLine("  ,KJ_SYARYOPOINT ");
                    sb.AppendLine("  ,CD_MOKUTEKI ");
                    sb.AppendLine("  ,MJ_MOKUA ");
                    sb.AppendLine("  ,MJ_MOKUP ");
                    sb.AppendLine("  ,CD_NYUSYUKKO ");
                    sb.AppendLine("  ,MJ_DAISYAME ");
                    sb.AppendLine("  ,KJ_BUNRUI ");
                    sb.AppendLine("  ,KJ_HANTENPO ");
                    sb.AppendLine("  ,KJ_TANTO ");
                    sb.AppendLine("  ,KJ_MEKA ");
                    sb.AppendLine("  ,DD_SYKNMANR ");
                    sb.AppendLine("  ,DD_SYODOTOR ");
                    sb.AppendLine("  ,NU_SOUKOUKM ");
                    sb.AppendLine("  ,MJ_SIYOSYA ");
                    sb.AppendLine("  ,CD_STATUS ");
                    sb.AppendLine("  ,CD_VCL ");
                    sb.AppendLine("  ,CD_CSTMR ");
                    sb.AppendLine("  ,CD_RTT ");
                    sb.AppendLine("  ,CD_TODOID ");
                    sb.AppendLine("  ,CD_TNTSC ");
                    sb.AppendLine("  ,NO_TEL ");
                    sb.AppendLine("  ,DD_HKYOTEI ");
                    sb.AppendLine("  ,TM_HKYOTEI ");
                    sb.AppendLine("  ,KB_EXTBIRTH ");
                    sb.AppendLine("  ,KB_EXTECARE ");
                    sb.AppendLine("  ,KB_EXTVIP ");
                    sb.AppendLine("  ,KB_LYOYAKU ");
                    sb.AppendLine("  ,MJ_SNTAGYME ");
                    sb.AppendLine("  ,DT_SAKUSEI ");
                    sb.AppendLine("  ,DT_KOSIN ");
                    sb.AppendLine("  ,CD_SKSISYA ");
                    sb.AppendLine("  ,CD_KSNSYA ");
                    sb.AppendLine("  ,CD_SKSIKINO ");
                    sb.AppendLine("  ,CD_KSNKINO ");
                    sb.AppendLine("  ,MJ_MEM ");
                    sb.AppendLine("  ,DD_SGYOED ");
                    sb.AppendLine("  ,TM_SGYOED ");
                    sb.AppendLine("  ,KB_DELETE ");
                    sb.AppendLine("  ,CD_DNORIKUSI ");
                    sb.AppendLine("  ,KJ_DRIKUSIM ");
                    sb.AppendLine("  ,KB_DNOSYASYU ");
                    sb.AppendLine("  ,CD_DNOGYOTAI ");
                    sb.AppendLine("  ,CD_DNOGYOTAID ");
                    sb.AppendLine("  ,NO_DNOSEIRI ");
                    sb.AppendLine("  ,DD_SGYOST ");
                    sb.AppendLine("  ,TM_SGYOST  ");
                    sb.AppendLine("  ,CD_JISEKIST_PREV  ");
                    sb.AppendLine("  ,CD_JISEKIST ");
                    sb.AppendLine("  ,DT_SYUKOYT ");
                    sb.AppendLine("  ,KB_SENSHA ");
                    sb.AppendLine("  ,KB_TOROKMOT ");
                    sb.AppendLine("  ,CD_TNTTOJI ");
                    sb.AppendLine("  ,DT_CKARTE ");
                    sb.AppendLine("  ,CD_ORIGYOYAKU ");
                    sb.AppendLine("  ,KB_COPY ) ");
                    sb.AppendLine("   VALUES");
                    sb.AppendLine("  (TVWL101S.nextval   ");
                    sb.AppendLine("  ,:CD_TOKAISYA ");
                    sb.AppendLine("  ,:CD_TOTENPO ");
                    sb.AppendLine("  ,ORIG.CD_OKYAKU ");
                    sb.AppendLine("  ,ORIG.DT_YOYAKU ");
                    sb.AppendLine("  ,ORIG.CD_SMBYOYAKU ");
                    sb.AppendLine("  ,ORIG.CD_YOYKMSAI ");
                    sb.AppendLine("  ,ORIG.TM_YOTEI ");
                    sb.AppendLine("  ,ORIG.KN_OKYAKUSE ");
                    sb.AppendLine("  ,ORIG.KN_OKYAKUME ");
                    sb.AppendLine("  ,ORIG.KJ_OKYAKUM1 ");
                    sb.AppendLine("  ,ORIG.KJ_OKYAKUM2 ");
                    sb.AppendLine("  ,ORIG.CD_NORIKUSI ");
                    sb.AppendLine("  ,ORIG.KJ_RIKUSIM ");
                    sb.AppendLine("  ,ORIG.KB_NOSYASYU ");
                    sb.AppendLine("  ,ORIG.CD_NOGYOTAI ");
                    sb.AppendLine("  ,ORIG.CD_NOGYOTAID ");
                    sb.AppendLine("  ,ORIG.NO_NOSEIRI ");
                    sb.AppendLine("  ,ORIG.MJ_SYAMEI ");
                    sb.AppendLine("  ,ORIG.KJ_COLOR ");
                    sb.AppendLine("  ,ORIG.CD_COLOR ");
                    sb.AppendLine("  ,ORIG.KJ_SYARYOPOINT ");
                    sb.AppendLine("  ,ORIG.CD_MOKUTEKI ");
                    sb.AppendLine("  ,:MJ_MOKUPREFIX || ORIG.MJ_MOKUA ");
                    sb.AppendLine("  ,:MJ_MOKUPREFIX || ORIG.MJ_MOKUP ");
                    sb.AppendLine("  ,ORIG.CD_NYUSYUKKO ");
                    sb.AppendLine("  ,ORIG.MJ_DAISYAME ");
                    sb.AppendLine("  ,ORIG.KJ_BUNRUI ");
                    sb.AppendLine("  ,ORIG.KJ_HANTENPO ");
                    sb.AppendLine("  ,ORIG.KJ_TANTO ");
                    sb.AppendLine("  ,ORIG.KJ_MEKA ");
                    sb.AppendLine("  ,ORIG.DD_SYKNMANR ");
                    sb.AppendLine("  ,ORIG.DD_SYODOTOR ");
                    sb.AppendLine("  ,ORIG.NU_SOUKOUKM ");
                    sb.AppendLine("  ,ORIG.MJ_SIYOSYA ");
                    sb.AppendLine("  ,ORIG.CD_STATUS ");
                    sb.AppendLine("  ,ORIG.CD_VCL ");
                    sb.AppendLine("  ,ORIG.CD_CSTMR ");
                    sb.AppendLine("  ,ORIG.CD_RTT ");
                    sb.AppendLine("  ,ORIG.CD_TODOID ");
                    sb.AppendLine("  ,ORIG.CD_TNTSC ");
                    sb.AppendLine("  ,ORIG.NO_TEL ");
                    sb.AppendLine("  ,ORIG.DD_HKYOTEI ");
                    sb.AppendLine("  ,ORIG.TM_HKYOTEI ");
                    sb.AppendLine("  ,ORIG.KB_EXTBIRTH ");
                    sb.AppendLine("  ,ORIG.KB_EXTECARE ");
                    sb.AppendLine("  ,ORIG.KB_EXTVIP ");
                    sb.AppendLine("  ,ORIG.KB_LYOYAKU ");
                    sb.AppendLine("  ,ORIG.MJ_SNTAGYME ");
                    sb.AppendLine("  ,SYSDATE ");
                    sb.AppendLine("  ,SYSDATE ");
                    sb.AppendLine("  ,ORIG.CD_SKSISYA ");
                    sb.AppendLine("  ,ORIG.CD_KSNSYA ");
                    sb.AppendLine(" ,:CD_SKSIKINO ");
                    sb.AppendLine(" ,:CD_KSNKINO ");
                    sb.AppendLine("  ,ORIG.MJ_MEM ");
                    sb.AppendLine("  ,ORIG.DD_SGYOED ");
                    sb.AppendLine("  ,ORIG.TM_SGYOED ");
                    sb.AppendLine("  ,ORIG.KB_DELETE ");
                    sb.AppendLine("  ,ORIG.CD_DNORIKUSI ");
                    sb.AppendLine("  ,ORIG.KJ_DRIKUSIM ");
                    sb.AppendLine("  ,ORIG.KB_DNOSYASYU ");
                    sb.AppendLine("  ,ORIG.CD_DNOGYOTAI ");
                    sb.AppendLine("  ,ORIG.CD_DNOGYOTAID ");
                    sb.AppendLine("  ,ORIG.NO_DNOSEIRI ");
                    sb.AppendLine("  ,ORIG.DD_SGYOST ");
                    sb.AppendLine("  ,ORIG.TM_SGYOST ");
                    sb.AppendLine("  ,ORIG.CD_JISEKIST_PREV ");
                    sb.AppendLine("  ,ORIG.CD_JISEKIST ");
                    sb.AppendLine("  ,ORIG.DT_SYUKOYT ");
                    sb.AppendLine("  ,ORIG.KB_SENSHA ");
                    sb.AppendLine("  ,ORIG.KB_TOROKMOT ");
                    sb.AppendLine("  ,ORIG.CD_TNTTOJI ");
                    sb.AppendLine("  ,ORIG.DT_CKARTE ");
                    sb.AppendLine("  ,ORIG.CD_YOYAKU   ");
                    sb.AppendLine("  ,:COPY ");
                    sb.AppendLine("  ) ");
                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":DT_LASTUPDATE", dtLastUpdate);
                    command.Add(":MJ_MOKUPREFIX", mjMokuPrefix);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);


                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL101T Merge Error", ex);
            }
        }

        /// <summary>
        /// 商談_検討車種の複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        public List<TVWL108TDTO> GetOrigTVWL108T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT  ");
                sb.AppendLine("  T108.CD_YOYAKU");
                sb.AppendLine("  , T108.NO_SEQ");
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
        /// 商談_検討車種のマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        public int ReservationMergeTVWL108T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate)
        {
            try
            {
                //処理件数
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //複製
                    sb.AppendLine("MERGE INTO TVWL108T T1");
                    sb.AppendLine("USING(");
                    sb.AppendLine("    SELECT ");
                    sb.AppendLine("        T2.CD_YOYAKU AS T2_CD_YOYAKU");
                    sb.AppendLine("        , T2.NO_SEQ AS T2_NO_SEQ");
                    sb.AppendLine("        , T2.MJ_SYAMEI AS T2_MJ_SYAMEI");
                    sb.AppendLine("        , T2.KN_MEISYOU AS T2_KN_MEISYOU");
                    sb.AppendLine("        , T2.KN_HINMEI AS T2_KN_HINMEI");
                    sb.AppendLine("        , T2.DT_SAKUSEI AS T2_DT_SAKUSEI");
                    sb.AppendLine("        , T2.DT_KOSIN AS T2_DT_KOSIN");
                    sb.AppendLine("        , T2.CD_SKSISYA AS T2_CD_SKSISYA");
                    sb.AppendLine("        , T2.CD_KSNSYA AS T2_CD_KSNSYA");
                    sb.AppendLine("        , T2.CD_SKSIKINO AS T2_CD_SKSIKINO");
                    sb.AppendLine("        , T2.CD_KSNKINO AS T2_CD_KSNKINO");
                    sb.AppendLine("        , T2.CD_ORIGYOYAKU AS T2_CD_ORIGYOYAKU");
                    sb.AppendLine("        , T2.KB_COPY  AS T2_KB_COPY");
                    sb.AppendLine("        , T4.CD_YOYAKU AS CD_YOYAKU_COPY");
                    sb.AppendLine("    FROM");
                    sb.AppendLine("        TVWL108T T2");
                    sb.AppendLine("    LEFT JOIN");
                    sb.AppendLine("        (SELECT");
                    sb.AppendLine("            CD_YOYAKU");
                    sb.AppendLine("            , CD_KAISYA");
                    sb.AppendLine("            , CD_TENPO");
                    sb.AppendLine("            , CD_OKYAKU");
                    sb.AppendLine("            , DT_YOYAKU");
                    sb.AppendLine("            , CD_SMBYOYAKU");
                    sb.AppendLine("            , TM_YOTEI");
                    sb.AppendLine("            , KN_OKYAKUSE");
                    sb.AppendLine("            , KN_OKYAKUME");
                    sb.AppendLine("            , KJ_OKYAKUM1");
                    sb.AppendLine("            , KJ_OKYAKUM2");
                    sb.AppendLine("            , CD_NORIKUSI");
                    sb.AppendLine("            , KJ_RIKUSIM");
                    sb.AppendLine("            , KB_NOSYASYU");
                    sb.AppendLine("            , CD_NOGYOTAI");
                    sb.AppendLine("            , CD_NOGYOTAID");
                    sb.AppendLine("            , NO_NOSEIRI");
                    sb.AppendLine("            , MJ_SYAMEI");
                    sb.AppendLine("            , KJ_COLOR");
                    sb.AppendLine("            , CD_COLOR");
                    sb.AppendLine("            , KJ_SYARYOPOINT");
                    sb.AppendLine("            , CD_MOKUTEKI");
                    sb.AppendLine("            , MJ_MOKUA");
                    sb.AppendLine("            , MJ_MOKUP");
                    sb.AppendLine("            , CD_NYUSYUKKO");
                    sb.AppendLine("            , MJ_DAISYAME");
                    sb.AppendLine("            , KJ_BUNRUI");
                    sb.AppendLine("            , KJ_HANTENPO");
                    sb.AppendLine("            , KJ_TANTO");
                    sb.AppendLine("            , KJ_MEKA");
                    sb.AppendLine("            , DD_SYKNMANR");
                    sb.AppendLine("            , DD_SYODOTOR");
                    sb.AppendLine("            , NU_SOUKOUKM");
                    sb.AppendLine("            , MJ_SIYOSYA");
                    sb.AppendLine("            , CD_STATUS");
                    sb.AppendLine("            , CD_VCL");
                    sb.AppendLine("            , CD_CSTMR");
                    sb.AppendLine("            , CD_RTT");
                    sb.AppendLine("            , CD_TODOID");
                    sb.AppendLine("            , CD_TNTSC");
                    sb.AppendLine("            , NO_TEL");
                    sb.AppendLine("            , DD_HKYOTEI");
                    sb.AppendLine("            , TM_HKYOTEI");
                    sb.AppendLine("            , KB_EXTBIRTH");
                    sb.AppendLine("            , KB_EXTECARE");
                    sb.AppendLine("            , KB_EXTVIP");
                    sb.AppendLine("            , KB_LYOYAKU");
                    sb.AppendLine("            , MJ_SNTAGYME");
                    sb.AppendLine("            , DT_SAKUSEI");
                    sb.AppendLine("            , DT_KOSIN");
                    sb.AppendLine("            , CD_SKSISYA");
                    sb.AppendLine("            , CD_KSNSYA");
                    sb.AppendLine("            , CD_SKSIKINO");
                    sb.AppendLine("            , CD_KSNKINO");
                    sb.AppendLine("            , MJ_MEM");
                    sb.AppendLine("            , DD_SGYOED");
                    sb.AppendLine("            , TM_SGYOED");
                    sb.AppendLine("            , KB_DELETE");
                    sb.AppendLine("            , CD_DNORIKUSI");
                    sb.AppendLine("            , KJ_DRIKUSIM");
                    sb.AppendLine("            , KB_DNOSYASYU");
                    sb.AppendLine("            , CD_DNOGYOTAI");
                    sb.AppendLine("            , CD_DNOGYOTAID");
                    sb.AppendLine("            , NO_DNOSEIRI");
                    sb.AppendLine("            , DD_SGYOST");
                    sb.AppendLine("            , TM_SGYOST");
                    sb.AppendLine("            , CD_JISEKIST_PREV");
                    sb.AppendLine("            , CD_JISEKIST");
                    sb.AppendLine("            , DT_SYUKOYT");
                    sb.AppendLine("            , KB_SENSHA");
                    sb.AppendLine("            , KB_TOROKMOT");
                    sb.AppendLine("            , CD_TNTTOJI");
                    sb.AppendLine("            , DT_CKARTE");
                    sb.AppendLine("            , CD_YOYKMSAI");
                    sb.AppendLine("            , CD_ORIGYOYAKU");
                    sb.AppendLine("            , KB_COPY ");
                    sb.AppendLine("        FROM");
                    sb.AppendLine("            TVWL101T ");
                    sb.AppendLine("        WHERE");
                    sb.AppendLine("            KB_COPY = :ORIG");
                    sb.AppendLine("            AND CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("            AND CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("            AND DT_KOSIN >= :DT_LASTUPDATE ");
                    sb.AppendLine("        ) T3");
                    sb.AppendLine("    ON");
                    sb.AppendLine("        (");
                    sb.AppendLine("        T2.CD_YOYAKU = T3.CD_YOYAKU");
                    sb.AppendLine("        )");
                    sb.AppendLine("    LEFT JOIN");
                    sb.AppendLine("        (SELECT");
                    sb.AppendLine("            CD_YOYAKU");
                    sb.AppendLine("            , CD_KAISYA");
                    sb.AppendLine("            , CD_TENPO");
                    sb.AppendLine("            , CD_OKYAKU");
                    sb.AppendLine("            , DT_YOYAKU");
                    sb.AppendLine("            , CD_SMBYOYAKU");
                    sb.AppendLine("            , TM_YOTEI");
                    sb.AppendLine("            , KN_OKYAKUSE");
                    sb.AppendLine("            , KN_OKYAKUME");
                    sb.AppendLine("            , KJ_OKYAKUM1");
                    sb.AppendLine("            , KJ_OKYAKUM2");
                    sb.AppendLine("            , CD_NORIKUSI");
                    sb.AppendLine("            , KJ_RIKUSIM");
                    sb.AppendLine("            , KB_NOSYASYU");
                    sb.AppendLine("            , CD_NOGYOTAI");
                    sb.AppendLine("            , CD_NOGYOTAID");
                    sb.AppendLine("            , NO_NOSEIRI");
                    sb.AppendLine("            , MJ_SYAMEI");
                    sb.AppendLine("            , KJ_COLOR");
                    sb.AppendLine("            , CD_COLOR");
                    sb.AppendLine("            , KJ_SYARYOPOINT");
                    sb.AppendLine("            , CD_MOKUTEKI");
                    sb.AppendLine("            , MJ_MOKUA");
                    sb.AppendLine("            , MJ_MOKUP");
                    sb.AppendLine("            , CD_NYUSYUKKO");
                    sb.AppendLine("            , MJ_DAISYAME");
                    sb.AppendLine("            , KJ_BUNRUI");
                    sb.AppendLine("            , KJ_HANTENPO");
                    sb.AppendLine("            , KJ_TANTO");
                    sb.AppendLine("            , KJ_MEKA");
                    sb.AppendLine("            , DD_SYKNMANR");
                    sb.AppendLine("            , DD_SYODOTOR");
                    sb.AppendLine("            , NU_SOUKOUKM");
                    sb.AppendLine("            , MJ_SIYOSYA");
                    sb.AppendLine("            , CD_STATUS");
                    sb.AppendLine("            , CD_VCL");
                    sb.AppendLine("            , CD_CSTMR");
                    sb.AppendLine("            , CD_RTT");
                    sb.AppendLine("            , CD_TODOID");
                    sb.AppendLine("            , CD_TNTSC");
                    sb.AppendLine("            , NO_TEL");
                    sb.AppendLine("            , DD_HKYOTEI");
                    sb.AppendLine("            , TM_HKYOTEI");
                    sb.AppendLine("            , KB_EXTBIRTH");
                    sb.AppendLine("            , KB_EXTECARE");
                    sb.AppendLine("            , KB_EXTVIP");
                    sb.AppendLine("            , KB_LYOYAKU");
                    sb.AppendLine("            , MJ_SNTAGYME");
                    sb.AppendLine("            , DT_SAKUSEI");
                    sb.AppendLine("            , DT_KOSIN");
                    sb.AppendLine("            , CD_SKSISYA");
                    sb.AppendLine("            , CD_KSNSYA");
                    sb.AppendLine("            , CD_SKSIKINO");
                    sb.AppendLine("            , CD_KSNKINO");
                    sb.AppendLine("            , MJ_MEM");
                    sb.AppendLine("            , DD_SGYOED");
                    sb.AppendLine("            , TM_SGYOED");
                    sb.AppendLine("            , KB_DELETE");
                    sb.AppendLine("            , CD_DNORIKUSI");
                    sb.AppendLine("            , KJ_DRIKUSIM");
                    sb.AppendLine("            , KB_DNOSYASYU");
                    sb.AppendLine("            , CD_DNOGYOTAI");
                    sb.AppendLine("            , CD_DNOGYOTAID");
                    sb.AppendLine("            , NO_DNOSEIRI");
                    sb.AppendLine("            , DD_SGYOST");
                    sb.AppendLine("            , TM_SGYOST");
                    sb.AppendLine("            , CD_JISEKIST_PREV");
                    sb.AppendLine("            , CD_JISEKIST");
                    sb.AppendLine("            , DT_SYUKOYT");
                    sb.AppendLine("            , KB_SENSHA");
                    sb.AppendLine("            , KB_TOROKMOT");
                    sb.AppendLine("            , CD_TNTTOJI");
                    sb.AppendLine("            , DT_CKARTE");
                    sb.AppendLine("            , CD_YOYKMSAI");
                    sb.AppendLine("            , CD_ORIGYOYAKU");
                    sb.AppendLine("            , KB_COPY ");
                    sb.AppendLine("        FROM");
                    sb.AppendLine("            TVWL101T ");
                    sb.AppendLine("        WHERE");
                    sb.AppendLine("            KB_COPY = :COPY");
                    sb.AppendLine("            AND CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("            AND CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("        ) T4");
                    sb.AppendLine("    ON");
                    sb.AppendLine("        (");
                    sb.AppendLine("        T4.CD_ORIGYOYAKU = T3.CD_YOYAKU");
                    sb.AppendLine("        )");
                    sb.AppendLine("    WHERE");
                    sb.AppendLine("        T2.CD_ORIGYOYAKU IS NULL");
                    sb.AppendLine("        AND  T2.KB_COPY = :ORIG");
                    sb.AppendLine("        AND T2.DT_KOSIN >= :DT_LASTUPDATE ");
                    sb.AppendLine("        AND T3.CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("        AND T3.CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("        AND T3.KB_COPY = :ORIG");
                    sb.AppendLine("        AND T4.CD_KAISYA= :CD_TOKAISYA");
                    sb.AppendLine("        AND T4.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("        AND T4.KB_COPY = :COPY");
                    sb.AppendLine("    ) T5");
                    sb.AppendLine("ON(");
                    sb.AppendLine("    T1.CD_YOYAKU = T5.CD_YOYAKU_COPY");
                    sb.AppendLine("    AND T1.NO_SEQ = T5.T2_NO_SEQ");
                    sb.AppendLine(")");
                    sb.AppendLine("WHEN MATCHED THEN ");
                    sb.AppendLine("UPDATE SET");
                    sb.AppendLine("    MJ_SYAMEI = T5.T2_MJ_SYAMEI");
                    sb.AppendLine("    , KN_MEISYOU = T5.T2_KN_MEISYOU");
                    sb.AppendLine("    , KN_HINMEI = T5.T2_KN_HINMEI");
                    sb.AppendLine("    , DT_KOSIN = SYSDATE");
                    sb.AppendLine("    , CD_KSNSYA = T5.T2_CD_KSNSYA");
                    sb.AppendLine("    , CD_KSNKINO = :CD_KSNKINO");
                    sb.AppendLine("WHEN NOT MATCHED THEN ");
                    sb.AppendLine("INSERT");
                    sb.AppendLine("    (");
                    sb.AppendLine("    CD_YOYAKU");
                    sb.AppendLine("    ,NO_SEQ");
                    sb.AppendLine("    ,MJ_SYAMEI");
                    sb.AppendLine("    ,KN_MEISYOU");
                    sb.AppendLine("    ,KN_HINMEI");
                    sb.AppendLine("    ,DT_SAKUSEI");
                    sb.AppendLine("    ,DT_KOSIN");
                    sb.AppendLine("    ,CD_SKSISYA");
                    sb.AppendLine("    ,CD_KSNSYA");
                    sb.AppendLine("    ,CD_SKSIKINO");
                    sb.AppendLine("    ,CD_KSNKINO");
                    sb.AppendLine("    ,CD_ORIGYOYAKU");
                    sb.AppendLine("    ,KB_COPY");
                    sb.AppendLine("    ) ");
                    sb.AppendLine("VALUES");
                    sb.AppendLine("    (");
                    sb.AppendLine("    T5.CD_YOYAKU_COPY");
                    sb.AppendLine("    ,T5.T2_NO_SEQ");
                    sb.AppendLine("    ,T5.T2_MJ_SYAMEI");
                    sb.AppendLine("    ,T5.T2_KN_MEISYOU");
                    sb.AppendLine("    ,T5.T2_KN_HINMEI");
                    sb.AppendLine("    ,SYSDATE");
                    sb.AppendLine("    ,SYSDATE");
                    sb.AppendLine("    ,T5.T2_CD_SKSISYA");
                    sb.AppendLine("    ,T5.T2_CD_KSNSYA");
                    sb.AppendLine("    ,:CD_SKSIKINO");
                    sb.AppendLine("    ,:CD_KSNKINO");
                    sb.AppendLine("    ,T5.T2_CD_YOYAKU");
                    sb.AppendLine("    ,:COPY");
                    sb.AppendLine("    )");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":DT_LASTUPDATE", dtLastUpdate);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);


                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL108T Merge Error", ex);
            }
        }

        /// <summary>
        /// 商談_検討車種の複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        public int DeleteCopyTVWL108T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo)
        {
            try
            {
                //処理件数
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //削除対象(複製先のみが存在するデータ)を取得
                    sb.AppendLine("DELETE ");
                    sb.AppendLine("FROM ");
                    sb.AppendLine("    TVWL108T T1");
                    sb.AppendLine("WHERE EXISTS");
                    sb.AppendLine("    (");
                    sb.AppendLine("    SELECT ");
                    sb.AppendLine("        CD_YOYAKU");
                    sb.AppendLine("        , NO_SEQ");
                    sb.AppendLine("    FROM");
                    sb.AppendLine("        (SELECT");
                    sb.AppendLine("            T6.T2_CD_YOYAKU");
                    sb.AppendLine("            , T6.T2_NO_SEQ");
                    sb.AppendLine("            , T6.T2_MJ_SYAMEI");
                    sb.AppendLine("            , T6.T2_KN_MEISYOU");
                    sb.AppendLine("            , T6.T2_KN_HINMEI");
                    sb.AppendLine("            , T6.T2_DT_SAKUSEI");
                    sb.AppendLine("            , T6.T2_DT_KOSIN");
                    sb.AppendLine("            , T6.T2_CD_SKSISYA");
                    sb.AppendLine("            , T6.T2_CD_KSNSYA");
                    sb.AppendLine("            , T6.T2_CD_SKSIKINO");
                    sb.AppendLine("            , T6.T2_CD_KSNKINO");
                    sb.AppendLine("            , T6.T2_CD_ORIGYOYAKU");
                    sb.AppendLine("            , T6.T2_KB_COPY");
                    sb.AppendLine("            , T6.T3_CD_YOYAKU");
                    sb.AppendLine("            , T6.T3_CD_ORIGYOYAKU");
                    sb.AppendLine("            , T7.T4_CD_YOYAKU");
                    sb.AppendLine("            , T7.T4_NO_SEQ");
                    sb.AppendLine("            , T7.T4_MJ_SYAMEI");
                    sb.AppendLine("            , T7.T4_KN_MEISYOU");
                    sb.AppendLine("            , T7.T4_KN_HINMEI");
                    sb.AppendLine("            , T7.T4_DT_SAKUSEI");
                    sb.AppendLine("            , T7.T4_DT_KOSIN");
                    sb.AppendLine("            , T7.T4_CD_SKSISYA");
                    sb.AppendLine("            , T7.T4_CD_KSNSYA");
                    sb.AppendLine("            , T7.T4_CD_SKSIKINO");
                    sb.AppendLine("            , T7.T4_CD_KSNKINO");
                    sb.AppendLine("            , T7.T4_CD_ORIGYOYAKU");
                    sb.AppendLine("            , T7.T4_KB_COPY");
                    sb.AppendLine("            , T7.T5_CD_YOYAKU");
                    sb.AppendLine("            , T7.T5_CD_ORIGYOYAKU");
                    sb.AppendLine("        FROM");
                    sb.AppendLine("            (");
                    sb.AppendLine("            SELECT");
                    sb.AppendLine("                T2.CD_YOYAKU AS T2_CD_YOYAKU");
                    sb.AppendLine("                , T2.NO_SEQ AS T2_NO_SEQ");
                    sb.AppendLine("                , T2.MJ_SYAMEI AS T2_MJ_SYAMEI");
                    sb.AppendLine("                , T2.KN_MEISYOU AS T2_KN_MEISYOU");
                    sb.AppendLine("                , T2.KN_HINMEI AS T2_KN_HINMEI");
                    sb.AppendLine("                , T2.DT_SAKUSEI AS T2_DT_SAKUSEI");
                    sb.AppendLine("                , T2.DT_KOSIN AS T2_DT_KOSIN");
                    sb.AppendLine("                , T2.CD_SKSISYA AS T2_CD_SKSISYA");
                    sb.AppendLine("                , T2.CD_KSNSYA AS T2_CD_KSNSYA");
                    sb.AppendLine("                , T2.CD_SKSIKINO AS T2_CD_SKSIKINO");
                    sb.AppendLine("                , T2.CD_KSNKINO AS T2_CD_KSNKINO");
                    sb.AppendLine("                , T2.CD_ORIGYOYAKU AS T2_CD_ORIGYOYAKU");
                    sb.AppendLine("                , T2.KB_COPY  AS T2_KB_COPY");
                    sb.AppendLine("                , T3.CD_YOYAKU AS T3_CD_YOYAKU");
                    sb.AppendLine("                , T3.CD_ORIGYOYAKU AS T3_CD_ORIGYOYAKU");
                    sb.AppendLine("            FROM");
                    sb.AppendLine("                TVWL108T T2");
                    sb.AppendLine("            INNER JOIN");
                    sb.AppendLine("                (");
                    sb.AppendLine("                SELECT ");
                    sb.AppendLine("                    CD_YOYAKU");
                    sb.AppendLine("                    , CD_KAISYA");
                    sb.AppendLine("                    , CD_TENPO");
                    sb.AppendLine("                    , CD_ORIGYOYAKU");
                    sb.AppendLine("                    , KB_COPY ");
                    sb.AppendLine("                FROM");
                    sb.AppendLine("                    TVWL101T ");
                    sb.AppendLine("                WHERE");
                    sb.AppendLine("                    KB_COPY = :COPY");
                    sb.AppendLine("                    AND CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("                    AND CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("                ) T3");
                    sb.AppendLine("            ON");
                    sb.AppendLine("                (");
                    sb.AppendLine("                T2.CD_YOYAKU = T3.CD_YOYAKU");
                    sb.AppendLine("                ) ");
                    sb.AppendLine("            WHERE ");
                    sb.AppendLine("                T2.KB_COPY = :COPY");
                    sb.AppendLine("            ) T6");
                    sb.AppendLine("        LEFT JOIN");
                    sb.AppendLine("            (");
                    sb.AppendLine("            SELECT");
                    sb.AppendLine("                T4.CD_YOYAKU AS T4_CD_YOYAKU");
                    sb.AppendLine("                , T4.NO_SEQ AS T4_NO_SEQ");
                    sb.AppendLine("                , T4.MJ_SYAMEI AS T4_MJ_SYAMEI");
                    sb.AppendLine("                , T4.KN_MEISYOU AS T4_KN_MEISYOU");
                    sb.AppendLine("                , T4.KN_HINMEI AS T4_KN_HINMEI");
                    sb.AppendLine("                , T4.DT_SAKUSEI AS T4_DT_SAKUSEI");
                    sb.AppendLine("                , T4.DT_KOSIN AS T4_DT_KOSIN");
                    sb.AppendLine("                , T4.CD_SKSISYA AS T4_CD_SKSISYA");
                    sb.AppendLine("                , T4.CD_KSNSYA AS T4_CD_KSNSYA");
                    sb.AppendLine("                , T4.CD_SKSIKINO AS T4_CD_SKSIKINO");
                    sb.AppendLine("                , T4.CD_KSNKINO AS T4_CD_KSNKINO");
                    sb.AppendLine("                , T4.CD_ORIGYOYAKU AS T4_CD_ORIGYOYAKU");
                    sb.AppendLine("                , T4.KB_COPY  AS T4_KB_COPY");
                    sb.AppendLine("                , T5.CD_YOYAKU AS T5_CD_YOYAKU");
                    sb.AppendLine("                , T5.CD_ORIGYOYAKU AS T5_CD_ORIGYOYAKU");
                    sb.AppendLine("            FROM");
                    sb.AppendLine("                TVWL108T T4");
                    sb.AppendLine("            INNER JOIN");
                    sb.AppendLine("                (SELECT");
                    sb.AppendLine("                    CD_YOYAKU");
                    sb.AppendLine("                    , CD_KAISYA");
                    sb.AppendLine("                    , CD_TENPO");
                    sb.AppendLine("                    , CD_ORIGYOYAKU");
                    sb.AppendLine("                    , KB_COPY ");
                    sb.AppendLine("                FROM");
                    sb.AppendLine("                    TVWL101T ");
                    sb.AppendLine("                WHERE");
                    sb.AppendLine("                    KB_COPY = :ORIG");
                    sb.AppendLine("                    AND CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("                    AND CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("                ) T5");
                    sb.AppendLine("            ON");
                    sb.AppendLine("                (");
                    sb.AppendLine("                    T4.CD_YOYAKU = T5.CD_YOYAKU");
                    sb.AppendLine("                )");
                    sb.AppendLine("            WHERE");
                    sb.AppendLine("                T4.KB_COPY = :ORIG");
                    sb.AppendLine("            ) T7");
                    sb.AppendLine("        ON");
                    sb.AppendLine("            (");
                    sb.AppendLine("                T6.T2_CD_ORIGYOYAKU = T7.T4_CD_YOYAKU");
                    sb.AppendLine("                AND T6.T2_NO_SEQ = T7.T4_NO_SEQ");
                    sb.AppendLine("            )");
                    sb.AppendLine("        WHERE");
                    sb.AppendLine("            T7.T4_CD_YOYAKU IS NULL");
                    sb.AppendLine("        ) T8");
                    sb.AppendLine("    WHERE");
                    sb.AppendLine("        T1.CD_YOYAKU = T8.T2_CD_YOYAKU");
                    sb.AppendLine("        AND T1.NO_SEQ = T8.T2_NO_SEQ");
                    sb.AppendLine(")");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);
                    return ret;
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL108T Delete Error", ex);

            }
        }

        /// <summary>
        /// 施設予約の複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        public List<TVWL111TDTO> GetOrigTVWL111T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT  ");
                sb.AppendLine("  T111.CD_YOYAKU");
                sb.AppendLine("  , T111.NO_SEQ");
                sb.AppendLine("  , T111.CD_SISETU");
                sb.AppendLine(" FROM TVWL111T T111 ");
                sb.AppendLine(" INNER JOIN ");
                sb.AppendLine("  TVWL101T T101 ");
                sb.AppendLine(" ON ");
                sb.AppendLine("   T101.CD_KAISYA = :CD_FROMKAISYA ");
                sb.AppendLine("   AND T101.CD_TENPO = :CD_FROMTENPO ");
                sb.AppendLine("   AND T111.CD_YOYAKU = T101.CD_YOYAKU ");
                sb.AppendLine("   AND T111.DT_KOSIN >= :DT_LASTUPDATE ");
                sb.AppendLine("   AND T111.KB_COPY = :ORIG ");

                command.CommandText = sb.ToString();
                command.Add(":CD_FROMKAISYA", cdFromKaisya);
                command.Add(":CD_FROMTENPO", cdFromTenpo);
                command.Add(":DT_LASTUPDATE", dtLastUpdate);
                command.Add(":ORIG", L0Constant.TVWL108TConst.KB_COPY.ORIG);

                DataTable dt = new DataTable();
                command.Transaction = tx;
                this.Fill(dt, command);

                List<TVWL111TDTO> list = new List<TVWL111TDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TVWL111TDTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// 施設予約のマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        public int ReservationMergeTVWL111T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //複製
                    sb.AppendLine("MERGE INTO TVWL111T T1");
                    sb.AppendLine("USING(");
                    sb.AppendLine("    SELECT");
                    sb.AppendLine("        T2.CD_SISETU AS T2_CD_SISETU");
                    sb.AppendLine("        , T2.CD_YOYAKU AS T2_CD_YOYAKU");
                    sb.AppendLine("        , T2.NO_SEQ AS T2_NO_SEQ");
                    sb.AppendLine("        , T2.DD_KAISI AS T2_DD_KAISI");
                    sb.AppendLine("        , T2.DT_KAISI AS T2_DT_KAISI");
                    sb.AppendLine("        , T2.DD_SYURYO AS T2_DD_SYURYO");
                    sb.AppendLine("        , T2.DT_SYURYO AS T2_DT_SYURYO");
                    sb.AppendLine("        , T2.DT_SAKUSEI AS T2_DT_SAKUSEI");
                    sb.AppendLine("        , T2.DT_KOSIN AS T2_DT_KOSIN");
                    sb.AppendLine("        , T2.CD_SKSISYA AS T2_CD_SKSISYA");
                    sb.AppendLine("        , T2.CD_KSNSYA AS T2_CD_KSNSYA");
                    sb.AppendLine("        , T2.CD_SKSIKINO AS T2_CD_SKSIKINO");
                    sb.AppendLine("        , T2.CD_KSNKINO AS T2_CD_KSNKINO");
                    sb.AppendLine("        , T2.CD_ORIGYOYAKU AS T2_CD_ORIGYOYAKU");
                    sb.AppendLine("        , T2.KB_COPY  AS T2_KB_COPY");
                    sb.AppendLine("        , T4.CD_YOYAKU AS CD_YOYAKU_COPY");
                    sb.AppendLine("    FROM");
                    sb.AppendLine("        TVWL111T T2");
                    sb.AppendLine("    LEFT JOIN");
                    sb.AppendLine("        (SELECT");
                    sb.AppendLine("            CD_YOYAKU");
                    sb.AppendLine("            , CD_KAISYA");
                    sb.AppendLine("            , CD_TENPO");
                    sb.AppendLine("            , CD_OKYAKU");
                    sb.AppendLine("            , DT_YOYAKU");
                    sb.AppendLine("            , CD_SMBYOYAKU");
                    sb.AppendLine("            , TM_YOTEI");
                    sb.AppendLine("            , KN_OKYAKUSE");
                    sb.AppendLine("            , KN_OKYAKUME");
                    sb.AppendLine("            , KJ_OKYAKUM1");
                    sb.AppendLine("            , KJ_OKYAKUM2");
                    sb.AppendLine("            , CD_NORIKUSI");
                    sb.AppendLine("            , KJ_RIKUSIM");
                    sb.AppendLine("            , KB_NOSYASYU");
                    sb.AppendLine("            , CD_NOGYOTAI");
                    sb.AppendLine("            , CD_NOGYOTAID");
                    sb.AppendLine("            , NO_NOSEIRI");
                    sb.AppendLine("            , MJ_SYAMEI");
                    sb.AppendLine("            , KJ_COLOR");
                    sb.AppendLine("            , CD_COLOR");
                    sb.AppendLine("            , KJ_SYARYOPOINT");
                    sb.AppendLine("            , CD_MOKUTEKI");
                    sb.AppendLine("            , MJ_MOKUA");
                    sb.AppendLine("            , MJ_MOKUP");
                    sb.AppendLine("            , CD_NYUSYUKKO");
                    sb.AppendLine("            , MJ_DAISYAME");
                    sb.AppendLine("            , KJ_BUNRUI");
                    sb.AppendLine("            , KJ_HANTENPO");
                    sb.AppendLine("            , KJ_TANTO");
                    sb.AppendLine("            , KJ_MEKA");
                    sb.AppendLine("            , DD_SYKNMANR");
                    sb.AppendLine("            , DD_SYODOTOR");
                    sb.AppendLine("            , NU_SOUKOUKM");
                    sb.AppendLine("            , MJ_SIYOSYA");
                    sb.AppendLine("            , CD_STATUS");
                    sb.AppendLine("            , CD_VCL");
                    sb.AppendLine("            , CD_CSTMR");
                    sb.AppendLine("            , CD_RTT");
                    sb.AppendLine("            , CD_TODOID");
                    sb.AppendLine("            , CD_TNTSC");
                    sb.AppendLine("            , NO_TEL");
                    sb.AppendLine("            , DD_HKYOTEI");
                    sb.AppendLine("            , TM_HKYOTEI");
                    sb.AppendLine("            , KB_EXTBIRTH");
                    sb.AppendLine("            , KB_EXTECARE");
                    sb.AppendLine("            , KB_EXTVIP");
                    sb.AppendLine("            , KB_LYOYAKU");
                    sb.AppendLine("            , MJ_SNTAGYME");
                    sb.AppendLine("            , DT_SAKUSEI");
                    sb.AppendLine("            , DT_KOSIN");
                    sb.AppendLine("            , CD_SKSISYA");
                    sb.AppendLine("            , CD_KSNSYA");
                    sb.AppendLine("            , CD_SKSIKINO");
                    sb.AppendLine("            , CD_KSNKINO");
                    sb.AppendLine("            , MJ_MEM");
                    sb.AppendLine("            , DD_SGYOED");
                    sb.AppendLine("            , TM_SGYOED");
                    sb.AppendLine("            , KB_DELETE");
                    sb.AppendLine("            , CD_DNORIKUSI");
                    sb.AppendLine("            , KJ_DRIKUSIM");
                    sb.AppendLine("            , KB_DNOSYASYU");
                    sb.AppendLine("            , CD_DNOGYOTAI");
                    sb.AppendLine("            , CD_DNOGYOTAID");
                    sb.AppendLine("            , NO_DNOSEIRI");
                    sb.AppendLine("            , DD_SGYOST");
                    sb.AppendLine("            , TM_SGYOST");
                    sb.AppendLine("            , CD_JISEKIST_PREV");
                    sb.AppendLine("            , CD_JISEKIST");
                    sb.AppendLine("            , DT_SYUKOYT");
                    sb.AppendLine("            , KB_SENSHA");
                    sb.AppendLine("            , KB_TOROKMOT");
                    sb.AppendLine("            , CD_TNTTOJI");
                    sb.AppendLine("            , DT_CKARTE");
                    sb.AppendLine("            , CD_YOYKMSAI");
                    sb.AppendLine("            , CD_ORIGYOYAKU");
                    sb.AppendLine("            , KB_COPY ");
                    sb.AppendLine("        FROM");
                    sb.AppendLine("            TVWL101T ");
                    sb.AppendLine("        WHERE");
                    sb.AppendLine("            KB_COPY = :ORIG");
                    sb.AppendLine("            AND CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("            AND CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("            AND DT_KOSIN >= :DT_LASTUPDATE ");
                    sb.AppendLine("        ) T3");
                    sb.AppendLine("    ON");
                    sb.AppendLine("        (");
                    sb.AppendLine("        T2.CD_YOYAKU = T3.CD_YOYAKU");
                    sb.AppendLine("        )");
                    sb.AppendLine("    LEFT JOIN");
                    sb.AppendLine("        (SELECT");
                    sb.AppendLine("            CD_YOYAKU");
                    sb.AppendLine("            , CD_KAISYA");
                    sb.AppendLine("            , CD_TENPO");
                    sb.AppendLine("            , CD_OKYAKU");
                    sb.AppendLine("            , DT_YOYAKU");
                    sb.AppendLine("            , CD_SMBYOYAKU");
                    sb.AppendLine("            , TM_YOTEI");
                    sb.AppendLine("            , KN_OKYAKUSE");
                    sb.AppendLine("            , KN_OKYAKUME");
                    sb.AppendLine("            , KJ_OKYAKUM1");
                    sb.AppendLine("            , KJ_OKYAKUM2");
                    sb.AppendLine("            , CD_NORIKUSI");
                    sb.AppendLine("            , KJ_RIKUSIM");
                    sb.AppendLine("            , KB_NOSYASYU");
                    sb.AppendLine("            , CD_NOGYOTAI");
                    sb.AppendLine("            , CD_NOGYOTAID");
                    sb.AppendLine("            , NO_NOSEIRI");
                    sb.AppendLine("            , MJ_SYAMEI");
                    sb.AppendLine("            , KJ_COLOR");
                    sb.AppendLine("            , CD_COLOR");
                    sb.AppendLine("            , KJ_SYARYOPOINT");
                    sb.AppendLine("            , CD_MOKUTEKI");
                    sb.AppendLine("            , MJ_MOKUA");
                    sb.AppendLine("            , MJ_MOKUP");
                    sb.AppendLine("            , CD_NYUSYUKKO");
                    sb.AppendLine("            , MJ_DAISYAME");
                    sb.AppendLine("            , KJ_BUNRUI");
                    sb.AppendLine("            , KJ_HANTENPO");
                    sb.AppendLine("            , KJ_TANTO");
                    sb.AppendLine("            , KJ_MEKA");
                    sb.AppendLine("            , DD_SYKNMANR");
                    sb.AppendLine("            , DD_SYODOTOR");
                    sb.AppendLine("            , NU_SOUKOUKM");
                    sb.AppendLine("            , MJ_SIYOSYA");
                    sb.AppendLine("            , CD_STATUS");
                    sb.AppendLine("            , CD_VCL");
                    sb.AppendLine("            , CD_CSTMR");
                    sb.AppendLine("            , CD_RTT");
                    sb.AppendLine("            , CD_TODOID");
                    sb.AppendLine("            , CD_TNTSC");
                    sb.AppendLine("            , NO_TEL");
                    sb.AppendLine("            , DD_HKYOTEI");
                    sb.AppendLine("            , TM_HKYOTEI");
                    sb.AppendLine("            , KB_EXTBIRTH");
                    sb.AppendLine("            , KB_EXTECARE");
                    sb.AppendLine("            , KB_EXTVIP");
                    sb.AppendLine("            , KB_LYOYAKU");
                    sb.AppendLine("            , MJ_SNTAGYME");
                    sb.AppendLine("            , DT_SAKUSEI");
                    sb.AppendLine("            , DT_KOSIN");
                    sb.AppendLine("            , CD_SKSISYA");
                    sb.AppendLine("            , CD_KSNSYA");
                    sb.AppendLine("            , CD_SKSIKINO");
                    sb.AppendLine("            , CD_KSNKINO");
                    sb.AppendLine("            , MJ_MEM");
                    sb.AppendLine("            , DD_SGYOED");
                    sb.AppendLine("            , TM_SGYOED");
                    sb.AppendLine("            , KB_DELETE");
                    sb.AppendLine("            , CD_DNORIKUSI");
                    sb.AppendLine("            , KJ_DRIKUSIM");
                    sb.AppendLine("            , KB_DNOSYASYU");
                    sb.AppendLine("            , CD_DNOGYOTAI");
                    sb.AppendLine("            , CD_DNOGYOTAID");
                    sb.AppendLine("            , NO_DNOSEIRI");
                    sb.AppendLine("            , DD_SGYOST");
                    sb.AppendLine("            , TM_SGYOST");
                    sb.AppendLine("            , CD_JISEKIST_PREV");
                    sb.AppendLine("            , CD_JISEKIST");
                    sb.AppendLine("            , DT_SYUKOYT");
                    sb.AppendLine("            , KB_SENSHA");
                    sb.AppendLine("            , KB_TOROKMOT");
                    sb.AppendLine("            , CD_TNTTOJI");
                    sb.AppendLine("            , DT_CKARTE");
                    sb.AppendLine("            , CD_YOYKMSAI");
                    sb.AppendLine("            , CD_ORIGYOYAKU");
                    sb.AppendLine("            , KB_COPY ");
                    sb.AppendLine("        FROM");
                    sb.AppendLine("            TVWL101T ");
                    sb.AppendLine("        WHERE");
                    sb.AppendLine("            KB_COPY = :COPY");
                    sb.AppendLine("            AND CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("            AND CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("        ) T4");
                    sb.AppendLine("    ON");
                    sb.AppendLine("        (");
                    sb.AppendLine("        T4.CD_ORIGYOYAKU = T3.CD_YOYAKU");
                    sb.AppendLine("        )");
                    sb.AppendLine("    WHERE");
                    sb.AppendLine("        T2.CD_ORIGYOYAKU IS NULL");
                    sb.AppendLine("        AND  T2.KB_COPY = :ORIG");
                    sb.AppendLine("        AND T2.DT_KOSIN >= :DT_LASTUPDATE ");
                    sb.AppendLine("        AND T3.CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("        AND T3.CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("        AND T3.KB_COPY = :ORIG");
                    sb.AppendLine("        AND T4.CD_KAISYA= :CD_TOKAISYA");
                    sb.AppendLine("        AND T4.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("        AND T4.KB_COPY = :COPY");
                    sb.AppendLine("    ) T5");
                    sb.AppendLine("ON(");
                    sb.AppendLine("    T1.CD_YOYAKU = T5.CD_YOYAKU_COPY");
                    sb.AppendLine("    AND T1.CD_SISETU = T5.T2_CD_SISETU");
                    sb.AppendLine("    AND T1.NO_SEQ = T5.T2_NO_SEQ");
                    sb.AppendLine(")");
                    sb.AppendLine("WHEN MATCHED THEN ");
                    sb.AppendLine("UPDATE SET");
                    sb.AppendLine("    DD_KAISI = T5.T2_DD_KAISI");
                    sb.AppendLine("    , DT_KAISI = T5.T2_DT_KAISI");
                    sb.AppendLine("    , DD_SYURYO = T5.T2_DD_SYURYO");
                    sb.AppendLine("    , DT_SYURYO = T5.T2_DT_SYURYO");
                    sb.AppendLine("    , DT_KOSIN = SYSDATE");
                    sb.AppendLine("    , CD_KSNSYA = T5.T2_CD_KSNSYA");
                    sb.AppendLine("    , CD_KSNKINO = :CD_KSNKINO");
                    sb.AppendLine("WHEN NOT MATCHED THEN ");
                    sb.AppendLine("INSERT");
                    sb.AppendLine("    (CD_SISETU");
                    sb.AppendLine("    , CD_YOYAKU");
                    sb.AppendLine("    , NO_SEQ");
                    sb.AppendLine("    , DD_KAISI");
                    sb.AppendLine("    , DT_KAISI");
                    sb.AppendLine("    , DD_SYURYO");
                    sb.AppendLine("    , DT_SYURYO");
                    sb.AppendLine("    , DT_SAKUSEI");
                    sb.AppendLine("    , DT_KOSIN");
                    sb.AppendLine("    , CD_SKSISYA");
                    sb.AppendLine("    , CD_KSNSYA");
                    sb.AppendLine("    , CD_SKSIKINO");
                    sb.AppendLine("    , CD_KSNKINO");
                    sb.AppendLine("    , CD_ORIGYOYAKU");
                    sb.AppendLine("    , KB_COPY ");
                    sb.AppendLine("    )");
                    sb.AppendLine("VALUES");
                    sb.AppendLine("    (T5.T2_CD_SISETU");
                    sb.AppendLine("    , T5.CD_YOYAKU_COPY");
                    sb.AppendLine("    , T5.T2_NO_SEQ");
                    sb.AppendLine("    , T5.T2_DD_KAISI");
                    sb.AppendLine("    , T5.T2_DT_KAISI");
                    sb.AppendLine("    , T5.T2_DD_SYURYO");
                    sb.AppendLine("    , T5.T2_DT_SYURYO");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , T5.T2_CD_SKSISYA");
                    sb.AppendLine("    , T5.T2_CD_KSNSYA");
                    sb.AppendLine("    , :CD_SKSIKINO");
                    sb.AppendLine("    , :CD_KSNKINO");
                    sb.AppendLine("    , T5.T2_CD_YOYAKU");
                    sb.AppendLine("    , :COPY ");
                    sb.AppendLine("    )");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":DT_LASTUPDATE", dtLastUpdate);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);


                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL111T Merge Error", ex);
            }
        }

        /// <summary>
        /// 施設予約の複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        public int DeleteCopyTVWL111T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //削除対象(複製先のみが存在するデータ)を取得
                    sb.AppendLine("DELETE ");
                    sb.AppendLine("FROM ");
                    sb.AppendLine("    TVWL111T T1");
                    sb.AppendLine("WHERE EXISTS");
                    sb.AppendLine("    (");
                    sb.AppendLine("    SELECT");
                    sb.AppendLine("        CD_SISETU");
                    sb.AppendLine("        , CD_YOYAKU");
                    sb.AppendLine("        , NO_SEQ");
                    sb.AppendLine("    FROM");
                    sb.AppendLine("        (SELECT");
                    sb.AppendLine("            T6.T2_CD_SISETU");
                    sb.AppendLine("            , T6.T2_CD_YOYAKU");
                    sb.AppendLine("            , T6.T2_NO_SEQ");
                    sb.AppendLine("            , T6.T2_DD_KAISI");
                    sb.AppendLine("            , T6.T2_DT_KAISI");
                    sb.AppendLine("            , T6.T2_DD_SYURYO");
                    sb.AppendLine("            , T6.T2_DT_SYURYO");
                    sb.AppendLine("            , T6.T2_DT_SAKUSEI");
                    sb.AppendLine("            , T6.T2_DT_KOSIN");
                    sb.AppendLine("            , T6.T2_CD_SKSISYA");
                    sb.AppendLine("            , T6.T2_CD_KSNSYA");
                    sb.AppendLine("            , T6.T2_CD_SKSIKINO");
                    sb.AppendLine("            , T6.T2_CD_KSNKINO");
                    sb.AppendLine("            , T6.T2_CD_ORIGYOYAKU");
                    sb.AppendLine("            , T6.T2_KB_COPY");
                    sb.AppendLine("            , T6.T3_CD_YOYAKU");
                    sb.AppendLine("            , T6.T3_CD_ORIGYOYAKU");
                    sb.AppendLine("            , T7.T4_CD_SISETU");
                    sb.AppendLine("            , T7.T4_CD_YOYAKU");
                    sb.AppendLine("            , T7.T4_NO_SEQ");
                    sb.AppendLine("            , T7.T4_DD_KAISI");
                    sb.AppendLine("            , T7.T4_DT_KAISI");
                    sb.AppendLine("            , T7.T4_DD_SYURYO");
                    sb.AppendLine("            , T7.T4_DT_SYURYO");
                    sb.AppendLine("            , T7.T4_DT_SAKUSEI");
                    sb.AppendLine("            , T7.T4_DT_KOSIN");
                    sb.AppendLine("            , T7.T4_CD_SKSISYA");
                    sb.AppendLine("            , T7.T4_CD_KSNSYA");
                    sb.AppendLine("            , T7.T4_CD_SKSIKINO");
                    sb.AppendLine("            , T7.T4_CD_KSNKINO");
                    sb.AppendLine("            , T7.T4_CD_ORIGYOYAKU");
                    sb.AppendLine("            , T7.T4_KB_COPY");
                    sb.AppendLine("            , T7.T5_CD_YOYAKU");
                    sb.AppendLine("            , T7.T5_CD_ORIGYOYAKU");
                    sb.AppendLine("        FROM");
                    sb.AppendLine("            (SELECT");
                    sb.AppendLine("                T2.CD_SISETU AS T2_CD_SISETU");
                    sb.AppendLine("                , T2.CD_YOYAKU AS T2_CD_YOYAKU");
                    sb.AppendLine("                , T2.NO_SEQ AS T2_NO_SEQ");
                    sb.AppendLine("                , T2.DD_KAISI AS T2_DD_KAISI");
                    sb.AppendLine("                , T2.DT_KAISI AS T2_DT_KAISI");
                    sb.AppendLine("                , T2.DD_SYURYO AS T2_DD_SYURYO");
                    sb.AppendLine("                , T2.DT_SYURYO AS T2_DT_SYURYO");
                    sb.AppendLine("                , T2.DT_SAKUSEI AS T2_DT_SAKUSEI");
                    sb.AppendLine("                , T2.DT_KOSIN AS T2_DT_KOSIN");
                    sb.AppendLine("                , T2.CD_SKSISYA AS T2_CD_SKSISYA");
                    sb.AppendLine("                , T2.CD_KSNSYA AS T2_CD_KSNSYA");
                    sb.AppendLine("                , T2.CD_SKSIKINO AS T2_CD_SKSIKINO");
                    sb.AppendLine("                , T2.CD_KSNKINO AS T2_CD_KSNKINO");
                    sb.AppendLine("                , T2.CD_ORIGYOYAKU AS T2_CD_ORIGYOYAKU");
                    sb.AppendLine("                , T2.KB_COPY  AS T2_KB_COPY");
                    sb.AppendLine("                , T3.CD_YOYAKU AS T3_CD_YOYAKU");
                    sb.AppendLine("                , T3.CD_ORIGYOYAKU AS T3_CD_ORIGYOYAKU");
                    sb.AppendLine("            FROM");
                    sb.AppendLine("                TVWL111T T2");
                    sb.AppendLine("            INNER JOIN");
                    sb.AppendLine("                (");
                    sb.AppendLine("                SELECT");
                    sb.AppendLine("                    CD_YOYAKU");
                    sb.AppendLine("                    , CD_KAISYA");
                    sb.AppendLine("                    , CD_TENPO");
                    sb.AppendLine("                    , CD_ORIGYOYAKU");
                    sb.AppendLine("                    , KB_COPY");
                    sb.AppendLine("                FROM");
                    sb.AppendLine("                    TVWL101T ");
                    sb.AppendLine("                WHERE");
                    sb.AppendLine("                    KB_COPY = :COPY");
                    sb.AppendLine("                    AND CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("                    AND CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("                ) T3");
                    sb.AppendLine("            ON");
                    sb.AppendLine("                (");
                    sb.AppendLine("                T2.CD_YOYAKU = T3.CD_YOYAKU");
                    sb.AppendLine("                ) ");
                    sb.AppendLine("            WHERE");
                    sb.AppendLine("                T2.KB_COPY = :COPY");
                    sb.AppendLine("            ) T6");
                    sb.AppendLine("        LEFT JOIN");
                    sb.AppendLine("            (");
                    sb.AppendLine("            SELECT");
                    sb.AppendLine("                T4.CD_SISETU AS T4_CD_SISETU");
                    sb.AppendLine("                , T4.CD_YOYAKU AS T4_CD_YOYAKU");
                    sb.AppendLine("                , T4.NO_SEQ AS T4_NO_SEQ");
                    sb.AppendLine("                , T4.DD_KAISI AS T4_DD_KAISI");
                    sb.AppendLine("                , T4.DT_KAISI AS T4_DT_KAISI");
                    sb.AppendLine("                , T4.DD_SYURYO AS T4_DD_SYURYO");
                    sb.AppendLine("                , T4.DT_SYURYO AS T4_DT_SYURYO");
                    sb.AppendLine("                , T4.DT_SAKUSEI AS T4_DT_SAKUSEI");
                    sb.AppendLine("                , T4.DT_KOSIN AS T4_DT_KOSIN");
                    sb.AppendLine("                , T4.CD_SKSISYA AS T4_CD_SKSISYA");
                    sb.AppendLine("                , T4.CD_KSNSYA AS T4_CD_KSNSYA");
                    sb.AppendLine("                , T4.CD_SKSIKINO AS T4_CD_SKSIKINO");
                    sb.AppendLine("                , T4.CD_KSNKINO AS T4_CD_KSNKINO");
                    sb.AppendLine("                , T4.CD_ORIGYOYAKU AS T4_CD_ORIGYOYAKU");
                    sb.AppendLine("                , T4.KB_COPY  AS T4_KB_COPY");
                    sb.AppendLine("                , T5.CD_YOYAKU AS T5_CD_YOYAKU");
                    sb.AppendLine("                , T5.CD_ORIGYOYAKU AS T5_CD_ORIGYOYAKU");
                    sb.AppendLine("            FROM");
                    sb.AppendLine("                TVWL111T T4");
                    sb.AppendLine("            INNER JOIN");
                    sb.AppendLine("                (SELECT");
                    sb.AppendLine("                    CD_YOYAKU");
                    sb.AppendLine("                    , CD_KAISYA");
                    sb.AppendLine("                    , CD_TENPO");
                    sb.AppendLine("                    , CD_ORIGYOYAKU");
                    sb.AppendLine("                    , KB_COPY ");
                    sb.AppendLine("                FROM");
                    sb.AppendLine("                    TVWL101T ");
                    sb.AppendLine("                WHERE");
                    sb.AppendLine("                    KB_COPY = :ORIG");
                    sb.AppendLine("                    AND CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("                    AND CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("                ) T5");
                    sb.AppendLine("            ON");
                    sb.AppendLine("                (");
                    sb.AppendLine("                    T4.CD_YOYAKU = T5.CD_YOYAKU");
                    sb.AppendLine("                )");
                    sb.AppendLine("            WHERE");
                    sb.AppendLine("                T4.KB_COPY = :ORIG");
                    sb.AppendLine("            ) T7");
                    sb.AppendLine("        ON");
                    sb.AppendLine("            (");
                    sb.AppendLine("                T6.T2_CD_ORIGYOYAKU = T7.T4_CD_YOYAKU");
                    sb.AppendLine("                AND T6.T2_NO_SEQ = T7.T4_NO_SEQ");
                    sb.AppendLine("                AND T6.T2_CD_SISETU = T7.T4_CD_SISETU");
                    sb.AppendLine("            )");
                    sb.AppendLine("        WHERE");
                    sb.AppendLine("            T7.T4_CD_YOYAKU IS NULL");
                    sb.AppendLine("            AND T7.T4_CD_SISETU IS NULL");
                    sb.AppendLine("            AND T7.T4_NO_SEQ IS NULL");
                    sb.AppendLine("        ) T8");
                    sb.AppendLine("    WHERE");
                    sb.AppendLine("        T1.CD_YOYAKU = T8.T2_CD_YOYAKU");
                    sb.AppendLine("        AND T1.NO_SEQ = T8.T2_NO_SEQ");
                    sb.AppendLine(")");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);
                    return ret;
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL108T Delete Error", ex);

            }
        }

        /// <summary>
        /// 申し送りリストDBの複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        public List<TVWL022TDTO> GetOrigTVWL022T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT CD_MSOKLIST ");
                sb.AppendLine("  FROM TVWL022T ");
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

                List<TVWL022TDTO> list = new List<TVWL022TDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TVWL022TDTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// 申し送りリストDBのマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        public int ReservationMergeTVWL022T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate)
        {
            try
            {
                //処理件数
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("MERGE INTO TVWL022T T1");
                    sb.AppendLine("USING(");
                    sb.AppendLine("    SELECT");
                    sb.AppendLine("        T2.CD_MSOKLIST");
                    sb.AppendLine("        , T2.CD_KAISYA");
                    sb.AppendLine("        , T2.CD_TENPO");
                    sb.AppendLine("        , T2.CD_CSTMR");
                    sb.AppendLine("        , T2.CD_VCL");
                    sb.AppendLine("        , T2.MJ_VALUE");
                    sb.AppendLine("        , T2.KB_TUTI");
                    sb.AppendLine("        , T2.DD_TUTIED");
                    sb.AppendLine("        , T2.CD_STATUS");
                    sb.AppendLine("        , T2.CD_RTUKE");
                    sb.AppendLine("        , T2.DT_SAKUSEI");
                    sb.AppendLine("        , T2.DT_KOSIN");
                    sb.AppendLine("        , T2.CD_SKSISYA");
                    sb.AppendLine("        , T2.CD_KSNSYA");
                    sb.AppendLine("        , T2.CD_SKSIKINO");
                    sb.AppendLine("        , T2.CD_KSNKINO");
                    sb.AppendLine("        , T2.CD_MOUSI");
                    sb.AppendLine("        , T2.CD_YOYAKU");
                    sb.AppendLine("        , T2.CD_RTT");
                    sb.AppendLine("        , T2.CD_ORIGMSOKLIST");
                    sb.AppendLine("        , T2.KB_COPY ");
                    sb.AppendLine("        , T3.CD_YOYAKU AS T4_CD_YOYAKU");
                    sb.AppendLine("        , T5.CD_YOYAKU AS T5_CD_YOYAKU");
                    sb.AppendLine("");
                    sb.AppendLine("    FROM");
                    sb.AppendLine("        TVWL022T T2");
                    sb.AppendLine("        LEFT JOIN TVWL101T T3");
                    sb.AppendLine("        ON(");
                    sb.AppendLine("            T2.CD_YOYAKU = T3.CD_YOYAKU");
                    sb.AppendLine("            AND T2.CD_KAISYA = T3.CD_KAISYA");
                    sb.AppendLine("            AND T2.CD_TENPO = T3.CD_TENPO");
                    sb.AppendLine("        )");
                    sb.AppendLine("        LEFT JOIN TVWL101T T5");
                    sb.AppendLine("        ON(");
                    sb.AppendLine("            T3.CD_YOYAKU = T5.CD_ORIGYOYAKU");
                    sb.AppendLine("            AND T5.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("            AND T5.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("        )");
                    sb.AppendLine("    WHERE");
                    sb.AppendLine("       T2.CD_KAISYA = :CD_FROMKAISYA ");
                    sb.AppendLine("       AND T2.CD_TENPO = :CD_FROMTENPO ");
                    sb.AppendLine("       AND T2.DT_KOSIN >= :DT_LASTUPDATE ");
                    sb.AppendLine("       AND T2.KB_COPY = :ORIG ");
                    sb.AppendLine("    )T4");
                    sb.AppendLine("    ON(");
                    sb.AppendLine("        T1.CD_ORIGMSOKLIST = T4.CD_MSOKLIST  ");
                    sb.AppendLine("        AND T1.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("        AND T1.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("        AND T1.KB_COPY = :COPY");
                    sb.AppendLine("    )");
                    sb.AppendLine("WHEN MATCHED THEN ");
                    sb.AppendLine("UPDATE SET ");
                    sb.AppendLine("     T1.CD_CSTMR = T4.CD_CSTMR");
                    sb.AppendLine("    , T1.CD_VCL = T4.CD_VCL");
                    sb.AppendLine("    , T1.MJ_VALUE = T4.MJ_VALUE");
                    sb.AppendLine("    , T1.KB_TUTI = T4.KB_TUTI");
                    sb.AppendLine("    , T1.DD_TUTIED = T4.DD_TUTIED");
                    sb.AppendLine("    , T1.CD_STATUS = T4.CD_STATUS");
                    sb.AppendLine("    , T1.CD_RTUKE = T4.CD_RTUKE");
                    sb.AppendLine("    , T1.DT_KOSIN = SYSDATE");
                    sb.AppendLine("    , T1.CD_KSNSYA = T4.CD_KSNSYA");
                    sb.AppendLine("    , T1.CD_KSNKINO = :CD_KSNKINO");
                    sb.AppendLine("    , T1.CD_MOUSI = T4.CD_MOUSI");
                    sb.AppendLine("    , T1.CD_RTT = T4.CD_RTT");
                    sb.AppendLine("WHEN NOT MATCHED THEN ");
                    sb.AppendLine("INSERT ");
                    sb.AppendLine("    (CD_MSOKLIST");
                    sb.AppendLine("    , CD_KAISYA");
                    sb.AppendLine("    , CD_TENPO");
                    sb.AppendLine("    , CD_CSTMR");
                    sb.AppendLine("    , CD_VCL");
                    sb.AppendLine("    , MJ_VALUE");
                    sb.AppendLine("    , KB_TUTI");
                    sb.AppendLine("    , DD_TUTIED");
                    sb.AppendLine("    , CD_STATUS");
                    sb.AppendLine("    , CD_RTUKE");
                    sb.AppendLine("    , DT_SAKUSEI");
                    sb.AppendLine("    , DT_KOSIN");
                    sb.AppendLine("    , CD_SKSISYA");
                    sb.AppendLine("    , CD_KSNSYA");
                    sb.AppendLine("    , CD_SKSIKINO");
                    sb.AppendLine("    , CD_KSNKINO");
                    sb.AppendLine("    , CD_MOUSI");
                    sb.AppendLine("    , CD_YOYAKU");
                    sb.AppendLine("    , CD_RTT");
                    sb.AppendLine("    , CD_ORIGMSOKLIST");
                    sb.AppendLine("    , KB_COPY)");
                    sb.AppendLine("VALUES");
                    sb.AppendLine("    (TVWL022S.nextval");
                    sb.AppendLine("    ,:CD_TOKAISYA");
                    sb.AppendLine("    ,:CD_TOTENPO");
                    sb.AppendLine("    , T4.CD_CSTMR");
                    sb.AppendLine("    , T4.CD_VCL");
                    sb.AppendLine("    , T4.MJ_VALUE");
                    sb.AppendLine("    , T4.KB_TUTI");
                    sb.AppendLine("    , T4.DD_TUTIED");
                    sb.AppendLine("    , T4.CD_STATUS");
                    sb.AppendLine("    , T4.CD_RTUKE");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , T4.CD_SKSISYA");
                    sb.AppendLine("    , T4.CD_KSNSYA");
                    sb.AppendLine("    , :CD_SKSIKINO");
                    sb.AppendLine("    , :CD_KSNKINO");
                    sb.AppendLine("    , T4.CD_MOUSI");
                    sb.AppendLine("    , T4.T5_CD_YOYAKU");
                    sb.AppendLine("    , T4.CD_RTT");
                    sb.AppendLine("    , T4.CD_MSOKLIST");
                    sb.AppendLine("    , :COPY)");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":DT_LASTUPDATE", dtLastUpdate);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);


                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL022T Merge Error", ex);
            }
        }

        /// <summary>
        /// 申し送りリストDBの複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        public int DeleteCopyTVWL022T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //削除対象(複製先のみが存在するデータ)を取得
                    sb.AppendLine("DELETE ");
                    sb.AppendLine("FROM ");
                    sb.AppendLine("    TVWL022T T4");
                    sb.AppendLine("WHERE EXISTS");
                    sb.AppendLine("    (SELECT ");
                    sb.AppendLine("        CD_MSOKLIST");
                    sb.AppendLine("    FROM");
                    sb.AppendLine("        (SELECT");
                    sb.AppendLine("            T1.CD_MSOKLIST");
                    sb.AppendLine("            , T1.CD_KAISYA");
                    sb.AppendLine("            , T1.CD_TENPO");
                    sb.AppendLine("            , T1.CD_CSTMR");
                    sb.AppendLine("            , T1.CD_VCL");
                    sb.AppendLine("            , T1.MJ_VALUE");
                    sb.AppendLine("            , T1.KB_TUTI");
                    sb.AppendLine("            , T1.DD_TUTIED");
                    sb.AppendLine("            , T1.CD_STATUS");
                    sb.AppendLine("            , T1.CD_RTUKE");
                    sb.AppendLine("            , T1.DT_SAKUSEI");
                    sb.AppendLine("            , T1.DT_KOSIN");
                    sb.AppendLine("            , T1.CD_SKSISYA");
                    sb.AppendLine("            , T1.CD_KSNSYA");
                    sb.AppendLine("            , T1.CD_SKSIKINO");
                    sb.AppendLine("            , T1.CD_KSNKINO");
                    sb.AppendLine("            , T1.CD_MOUSI");
                    sb.AppendLine("            , T1.CD_YOYAKU");
                    sb.AppendLine("            , T1.CD_RTT");
                    sb.AppendLine("            , T1.CD_ORIGMSOKLIST");
                    sb.AppendLine("            , T1.KB_COPY ");
                    sb.AppendLine("        FROM");
                    sb.AppendLine("            TVWL022T T1");
                    sb.AppendLine("        LEFT JOIN (");
                    sb.AppendLine("            SELECT ");
                    sb.AppendLine("                CD_MSOKLIST");
                    sb.AppendLine("                , CD_KAISYA");
                    sb.AppendLine("                , CD_TENPO");
                    sb.AppendLine("                , CD_CSTMR");
                    sb.AppendLine("                , CD_VCL");
                    sb.AppendLine("                , MJ_VALUE");
                    sb.AppendLine("                , KB_TUTI");
                    sb.AppendLine("                , DD_TUTIED");
                    sb.AppendLine("                , CD_STATUS");
                    sb.AppendLine("                , CD_RTUKE");
                    sb.AppendLine("                , DT_SAKUSEI");
                    sb.AppendLine("                , DT_KOSIN");
                    sb.AppendLine("                , CD_SKSISYA");
                    sb.AppendLine("                , CD_KSNSYA");
                    sb.AppendLine("                , CD_SKSIKINO");
                    sb.AppendLine("                , CD_KSNKINO");
                    sb.AppendLine("                , CD_MOUSI");
                    sb.AppendLine("                , CD_YOYAKU");
                    sb.AppendLine("                , CD_RTT");
                    sb.AppendLine("                , CD_ORIGMSOKLIST");
                    sb.AppendLine("                , KB_COPY ");
                    sb.AppendLine("            FROM");
                    sb.AppendLine("                TVWL022T ");
                    sb.AppendLine("            WHERE");
                    sb.AppendLine("                CD_ORIGMSOKLIST IS NULL");
                    sb.AppendLine("                AND KB_COPY = :ORIG");
                    sb.AppendLine("                AND CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("                AND CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("            ) T2");
                    sb.AppendLine("            ON (");
                    sb.AppendLine("                T1.CD_ORIGMSOKLIST = T2.CD_MSOKLIST");
                    sb.AppendLine("            )");
                    sb.AppendLine("        WHERE ");
                    sb.AppendLine("            T1.KB_COPY = :COPY");
                    sb.AppendLine("            AND T1.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("            AND T1.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("            AND T2.CD_MSOKLIST IS NULL");
                    sb.AppendLine("        ) T5");
                    sb.AppendLine("    WHERE T4.CD_MSOKLIST = T5.CD_MSOKLIST");
                    sb.AppendLine("    )");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);
                    return ret;
                }

            }
            catch(Exception ex)
            {
                throw new ApplicationException("TVWL022T Delete Error", ex);

            }
        }

        /// <summary>
        /// おもてなし_留意事項の複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        public List<TVWL012TDTO> GetOrigTVWL012T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using(DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT CD_RYUI ");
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
        /// おもてなし_留意事項のマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        public int ReservationMergeTVWL012T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate)
        {
            try
            {
                //処理件数
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("MERGE INTO TVWL012T T1");
                    sb.AppendLine("USING(");
                    sb.AppendLine("    SELECT ");
                    sb.AppendLine("        CD_RYUI");
                    sb.AppendLine("        , CD_KAISYA");
                    sb.AppendLine("        , CD_TENPO");
                    sb.AppendLine("        , CD_VCL");
                    sb.AppendLine("        , CD_CSTMR");
                    sb.AppendLine("        , CD_KOTEI");
                    sb.AppendLine("        , MJ_RYUUI");
                    sb.AppendLine("        , DT_SAKUSEI");
                    sb.AppendLine("        , DT_KOSIN");
                    sb.AppendLine("        , CD_SKSISYA");
                    sb.AppendLine("        , CD_KSNSYA");
                    sb.AppendLine("        , CD_SKSIKINO");
                    sb.AppendLine("        , CD_KSNKINO");
                    sb.AppendLine("        , CD_RYUUI");
                    sb.AppendLine("        , CD_ORIGRYUI");
                    sb.AppendLine("        , KB_COPY ");
                    sb.AppendLine("    FROM");
                    sb.AppendLine("        TVWL012T ");
                    sb.AppendLine("    WHERE ");
                    sb.AppendLine("        CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("        AND CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("        AND DT_KOSIN >= :DT_LASTUPDATE");
                    sb.AppendLine("        AND KB_COPY = :ORIG");
                    sb.AppendLine("    ) T2");
                    sb.AppendLine("    ON(");
                    sb.AppendLine("        T1.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("        AND T1.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("        AND T1.CD_ORIGRYUI = T2.CD_RYUI");
                    sb.AppendLine("        AND T1.KB_COPY = :COPY");
                    sb.AppendLine("    )");
                    sb.AppendLine("WHEN MATCHED THEN ");
                    sb.AppendLine("UPDATE SET ");
                    sb.AppendLine("     T1.CD_VCL = T2.CD_VCL");
                    sb.AppendLine("    , T1.CD_CSTMR = T2.CD_CSTMR");
                    sb.AppendLine("    , T1.CD_KOTEI = T2.CD_KOTEI");
                    sb.AppendLine("    , T1.MJ_RYUUI = T2.MJ_RYUUI");
                    sb.AppendLine("    , T1.DT_KOSIN = SYSDATE");
                    sb.AppendLine("    , T1.CD_KSNSYA = T2.CD_KSNSYA");
                    sb.AppendLine("    , T1.CD_KSNKINO = :CD_KSNKINO");
                    sb.AppendLine("    , T1.CD_RYUUI = T2.CD_RYUUI");
                    sb.AppendLine("WHEN NOT MATCHED THEN ");
                    sb.AppendLine("INSERT ");
                    sb.AppendLine("    (CD_RYUI");
                    sb.AppendLine("    , CD_KAISYA");
                    sb.AppendLine("    , CD_TENPO");
                    sb.AppendLine("    , CD_VCL");
                    sb.AppendLine("    , CD_CSTMR");
                    sb.AppendLine("    , CD_KOTEI");
                    sb.AppendLine("    , MJ_RYUUI");
                    sb.AppendLine("    , DT_SAKUSEI");
                    sb.AppendLine("    , DT_KOSIN");
                    sb.AppendLine("    , CD_SKSISYA");
                    sb.AppendLine("    , CD_KSNSYA");
                    sb.AppendLine("    , CD_SKSIKINO");
                    sb.AppendLine("    , CD_KSNKINO");
                    sb.AppendLine("    , CD_RYUUI");
                    sb.AppendLine("    , CD_ORIGRYUI");
                    sb.AppendLine("    , KB_COPY )");
                    sb.AppendLine("VALUES");
                    sb.AppendLine("    (TVWL012S.nextval");
                    sb.AppendLine("    , :CD_TOKAISYA");
                    sb.AppendLine("    , :CD_TOTENPO");
                    sb.AppendLine("    , T2.CD_VCL");
                    sb.AppendLine("    , T2.CD_CSTMR");
                    sb.AppendLine("    , T2.CD_KOTEI");
                    sb.AppendLine("    , T2.MJ_RYUUI");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , T2.CD_SKSISYA");
                    sb.AppendLine("    , T2.CD_KSNSYA");
                    sb.AppendLine("    , :CD_SKSIKINO");
                    sb.AppendLine("    , :CD_KSNKINO");
                    sb.AppendLine("    , T2.CD_RYUUI");
                    sb.AppendLine("    , T2.CD_RYUI");
                    sb.AppendLine("    , :COPY )");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":DT_LASTUPDATE", dtLastUpdate);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);


                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL012T Merge Error", ex);
            }
        }

        /// <summary>
        /// おもてなし_留意事項の複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        public int DeleteCopyTVWL012T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //削除対象(複製先のみが存在するデータ)を取得
                    sb.AppendLine("DELETE ");
                    sb.AppendLine("FROM ");
                    sb.AppendLine("    TVWL012T T4");
                    sb.AppendLine("WHERE EXISTS");
                    sb.AppendLine("    (");
                    sb.AppendLine("    SELECT ");
                    sb.AppendLine("        CD_RYUI");
                    sb.AppendLine("    FROM");
                    sb.AppendLine("        (");
                    sb.AppendLine("        SELECT");
                    sb.AppendLine("            T1.CD_RYUI");
                    sb.AppendLine("            , T1.CD_KAISYA");
                    sb.AppendLine("            , T1.CD_TENPO");
                    sb.AppendLine("            , T1.CD_VCL");
                    sb.AppendLine("            , T1.CD_CSTMR");
                    sb.AppendLine("            , T1.CD_KOTEI");
                    sb.AppendLine("            , T1.MJ_RYUUI");
                    sb.AppendLine("            , T1.DT_SAKUSEI");
                    sb.AppendLine("            , T1.DT_KOSIN");
                    sb.AppendLine("            , T1.CD_SKSISYA");
                    sb.AppendLine("            , T1.CD_KSNSYA");
                    sb.AppendLine("            , T1.CD_SKSIKINO");
                    sb.AppendLine("            , T1.CD_KSNKINO");
                    sb.AppendLine("            , T1.CD_RYUUI");
                    sb.AppendLine("            , T1.CD_ORIGRYUI");
                    sb.AppendLine("            , T1.KB_COPY ");
                    sb.AppendLine("        FROM");
                    sb.AppendLine("            TVWL012T T1");
                    sb.AppendLine("        LEFT JOIN");
                    sb.AppendLine("            (");
                    sb.AppendLine("            SELECT ");
                    sb.AppendLine("                CD_RYUI");
                    sb.AppendLine("                , CD_KAISYA");
                    sb.AppendLine("                , CD_TENPO");
                    sb.AppendLine("                , CD_VCL");
                    sb.AppendLine("                , CD_CSTMR");
                    sb.AppendLine("                , CD_KOTEI");
                    sb.AppendLine("                , MJ_RYUUI");
                    sb.AppendLine("                , DT_SAKUSEI");
                    sb.AppendLine("                , DT_KOSIN");
                    sb.AppendLine("                , CD_SKSISYA");
                    sb.AppendLine("                , CD_KSNSYA");
                    sb.AppendLine("                , CD_SKSIKINO");
                    sb.AppendLine("                , CD_KSNKINO");
                    sb.AppendLine("                , CD_RYUUI");
                    sb.AppendLine("                , CD_ORIGRYUI");
                    sb.AppendLine("                , KB_COPY ");
                    sb.AppendLine("            FROM");
                    sb.AppendLine("                TVWL012T ");
                    sb.AppendLine("            WHERE");
                    sb.AppendLine("                CD_ORIGRYUI IS NULL");
                    sb.AppendLine("                AND KB_COPY = :ORIG");
                    sb.AppendLine("                AND CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("                AND CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("            ) T2");
                    sb.AppendLine("        ON");
                    sb.AppendLine("            (");
                    sb.AppendLine("            T1.CD_ORIGRYUI = T2.CD_RYUI");
                    sb.AppendLine("            )");
                    sb.AppendLine("        WHERE");
                    sb.AppendLine("            T1.KB_COPY = :COPY");
                    sb.AppendLine("            AND T1.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("            AND T1.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("            AND T2.CD_RYUI IS NULL");
                    sb.AppendLine("        ) T5");
                    sb.AppendLine("    WHERE T4.CD_RYUI = T5.CD_RYUI");
                    sb.AppendLine("    )");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);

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
        /// ご用命リストの複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        public List<TVWL021TDTO> GetOrigTVWL021T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT CD_GYMELIST ");
                sb.AppendLine("  FROM TVWL021T ");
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

                List<TVWL021TDTO> list = new List<TVWL021TDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TVWL021TDTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// ご用命リストのマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        public int ReservationMergeTVWL021T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("MERGE INTO TVWL021T T1");
                    sb.AppendLine("USING(");
                    sb.AppendLine("    SELECT");
                    sb.AppendLine("        T2.CD_GYMELIST");
                    sb.AppendLine("        , T2.CD_YOYAKU");
                    sb.AppendLine("        , T2.CD_RTUKE");
                    sb.AppendLine("        , T2.CD_KAISYA");
                    sb.AppendLine("        , T2.CD_TENPO");
                    sb.AppendLine("        , T2.CD_CSTMR");
                    sb.AppendLine("        , T2.CD_VCL");
                    sb.AppendLine("        , T2.CD_GOYOMEI");
                    sb.AppendLine("        , T2.MJ_VALUE");
                    sb.AppendLine("        , T2.CD_STATUS");
                    sb.AppendLine("        , T2.DT_SAKUSEI");
                    sb.AppendLine("        , T2.DT_KOSIN");
                    sb.AppendLine("        , T2.CD_SKSISYA");
                    sb.AppendLine("        , T2.CD_KSNSYA");
                    sb.AppendLine("        , T2.CD_SKSIKINO");
                    sb.AppendLine("        , T2.CD_KSNKINO");
                    sb.AppendLine("        , T2.DT_YOYAKU");
                    sb.AppendLine("        , T2.TM_YOTEI");
                    sb.AppendLine("        , T2.KB_GOYOMEI");
                    sb.AppendLine("        , T2.KB_DELRESERVE");
                    sb.AppendLine("        , T2.CD_ORIGGYMELIST");
                    sb.AppendLine("        , T2.KB_COPY ");
                    sb.AppendLine("        , T3.CD_YOYAKU AS T3_CD_YOYAKU");
                    sb.AppendLine("        , T4.CD_YOYAKU AS T4_CD_YOYAKU");
                    sb.AppendLine("    FROM TVWL021T T2");
                    sb.AppendLine("        LEFT JOIN TVWL101T T3");
                    sb.AppendLine("            ON(");
                    sb.AppendLine("                T2.CD_YOYAKU = T3.CD_YOYAKU");
                    sb.AppendLine("                AND T2.CD_KAISYA = T3.CD_KAISYA");
                    sb.AppendLine("                AND T2.CD_TENPO = T3.CD_TENPO");
                    sb.AppendLine("            )");
                    sb.AppendLine("        LEFT JOIN TVWL101T T4");
                    sb.AppendLine("            ON(");
                    sb.AppendLine("                T3.CD_YOYAKU = T4.CD_ORIGYOYAKU");
                    sb.AppendLine("                AND T4.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("                AND T4.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("            )");
                    sb.AppendLine("    WHERE");
                    sb.AppendLine("       T2.CD_KAISYA = :CD_FROMKAISYA ");
                    sb.AppendLine("       AND T2.CD_TENPO = :CD_FROMTENPO ");
                    sb.AppendLine("       AND T2.DT_KOSIN >= :DT_LASTUPDATE ");
                    sb.AppendLine("       AND T2.KB_COPY = :ORIG");
                    sb.AppendLine("    )T5");
                    sb.AppendLine("    ON(");
                    sb.AppendLine("        T1.CD_ORIGGYMELIST = T5.CD_GYMELIST  ");
                    sb.AppendLine("        AND T1.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("        AND T1.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("        AND T1.KB_COPY = :COPY");
                    sb.AppendLine("    )");
                    sb.AppendLine("WHEN MATCHED THEN ");
                    sb.AppendLine("UPDATE SET ");
                    sb.AppendLine("    T1.CD_CSTMR = T5.CD_CSTMR");
                    sb.AppendLine("    , T1.CD_VCL = T5.CD_VCL");
                    sb.AppendLine("    , T1.CD_GOYOMEI = T5.CD_GOYOMEI");
                    sb.AppendLine("    , T1.MJ_VALUE = T5.MJ_VALUE");
                    sb.AppendLine("    , T1.CD_STATUS = T5.CD_STATUS");
                    sb.AppendLine("    , T1.DT_KOSIN = SYSDATE");
                    sb.AppendLine("    , T1.CD_KSNSYA = T5.CD_KSNSYA");
                    sb.AppendLine("    , T1.CD_KSNKINO = :CD_KSNKINO");
                    sb.AppendLine("    , T1.DT_YOYAKU = T5.DT_YOYAKU");
                    sb.AppendLine("    , T1.TM_YOTEI = T5.TM_YOTEI");
                    sb.AppendLine("    , T1.KB_GOYOMEI = T5.KB_GOYOMEI");
                    sb.AppendLine("    , T1.KB_DELRESERVE = T5.KB_DELRESERVE");
                    sb.AppendLine("WHEN NOT MATCHED THEN ");
                    sb.AppendLine("INSERT ");
                    sb.AppendLine("    (CD_GYMELIST");
                    sb.AppendLine("    , CD_YOYAKU");
                    sb.AppendLine("    , CD_KAISYA");
                    sb.AppendLine("    , CD_TENPO");
                    sb.AppendLine("    , CD_CSTMR");
                    sb.AppendLine("    , CD_VCL");
                    sb.AppendLine("    , CD_GOYOMEI");
                    sb.AppendLine("    , MJ_VALUE");
                    sb.AppendLine("    , CD_STATUS");
                    sb.AppendLine("    , DT_SAKUSEI");
                    sb.AppendLine("    , DT_KOSIN");
                    sb.AppendLine("    , CD_SKSISYA");
                    sb.AppendLine("    , CD_KSNSYA");
                    sb.AppendLine("    , CD_SKSIKINO");
                    sb.AppendLine("    , CD_KSNKINO");
                    sb.AppendLine("    , DT_YOYAKU");
                    sb.AppendLine("    , TM_YOTEI");
                    sb.AppendLine("    , KB_GOYOMEI");
                    sb.AppendLine("    , KB_DELRESERVE");
                    sb.AppendLine("    , CD_ORIGGYMELIST");
                    sb.AppendLine("    , KB_COPY )");
                    sb.AppendLine("VALUES");
                    sb.AppendLine("    (TVWL021S.nextval");
                    sb.AppendLine("    , T5.T4_CD_YOYAKU");
                    sb.AppendLine("    , :CD_TOKAISYA");
                    sb.AppendLine("    , :CD_TOTENPO");
                    sb.AppendLine("    , T5.CD_CSTMR");
                    sb.AppendLine("    , T5.CD_VCL");
                    sb.AppendLine("    , T5.CD_GOYOMEI");
                    sb.AppendLine("    , T5.MJ_VALUE");
                    sb.AppendLine("    , T5.CD_STATUS");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , T5.CD_SKSISYA");
                    sb.AppendLine("    , T5.CD_KSNSYA");
                    sb.AppendLine("    , :CD_SKSIKINO");
                    sb.AppendLine("    , :CD_KSNKINO");
                    sb.AppendLine("    , T5.DT_YOYAKU");
                    sb.AppendLine("    , T5.TM_YOTEI");
                    sb.AppendLine("    , T5.KB_GOYOMEI");
                    sb.AppendLine("    , T5.KB_DELRESERVE");
                    sb.AppendLine("    , T5.CD_GYMELIST");
                    sb.AppendLine("    , :COPY )");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":DT_LASTUPDATE", dtLastUpdate);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);


                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL021T Merge Error", ex);
            }
        }

        /// <summary>
        /// ご用命リスト_予約時の複製元取得
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        public List<TVWL042TDTO> GetOrigTVWL042T(DbTransaction tx, string cdFromKaisya, string cdFromTenpo, DateTime dtLastUpdate)
        {
            using (DbCommand command = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                //複製元を取得
                sb.AppendLine(" SELECT CD_VCL,CD_CSTMR ");
                sb.AppendLine("  FROM TVWL042T ");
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

                List<TVWL042TDTO> list = new List<TVWL042TDTO>();
                CommonUtil.SetDTOListValueFromDataTable<TVWL042TDTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// ご用命リスト_予約時のマージ
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <returns>処理件数</returns>
        public int ReservationMergeTVWL042T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime dtLastUpdate)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("MERGE INTO TVWL042T T1");
                    sb.AppendLine("USING(");
                    sb.AppendLine("    SELECT");
                    sb.AppendLine("         CD_KAISYA");
                    sb.AppendLine("        , CD_TENPO");
                    sb.AppendLine("        , CD_VCL");
                    sb.AppendLine("        , CD_CSTMR");
                    sb.AppendLine("        , DT_YOYAKU");
                    sb.AppendLine("        , TM_YOTEI");
                    sb.AppendLine("        , MJ_SNTAGYME");
                    sb.AppendLine("        , DT_SAKUSEI");
                    sb.AppendLine("        , DT_KOSIN");
                    sb.AppendLine("        , CD_SKSISYA");
                    sb.AppendLine("        , CD_KSNSYA");
                    sb.AppendLine("        , CD_SKSIKINO");
                    sb.AppendLine("        , CD_KSNKINO");
                    sb.AppendLine("        , KB_COPY ");
                    sb.AppendLine("    FROM TVWL042T");
                    sb.AppendLine("    WHERE");
                    sb.AppendLine("        CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("        AND CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("        AND DT_KOSIN >= :DT_LASTUPDATE");
                    sb.AppendLine("        AND KB_COPY = :ORIG");
                    sb.AppendLine("    ) T2");
                    sb.AppendLine("    ON(");
                    sb.AppendLine("        T1.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("        AND T1.CD_TENPO = :CD_TOTENPO");
                    sb.AppendLine("        AND T1.CD_VCL = T2.CD_VCL");
                    sb.AppendLine("        AND T1.CD_CSTMR = T2.CD_CSTMR");
                    sb.AppendLine("        AND T1.DT_YOYAKU = T2.DT_YOYAKU");
                    sb.AppendLine("        AND T1.TM_YOTEI = T2.TM_YOTEI");
                    sb.AppendLine("        AND T1.KB_COPY = :COPY ");
                    sb.AppendLine("    )");
                    sb.AppendLine("WHEN MATCHED THEN ");
                    sb.AppendLine("UPDATE SET");
                    sb.AppendLine("     MJ_SNTAGYME = T2.MJ_SNTAGYME");
                    sb.AppendLine("    , DT_KOSIN = SYSDATE");
                    sb.AppendLine("    , CD_KSNSYA = T2.CD_KSNSYA");
                    sb.AppendLine("    , CD_KSNKINO = :CD_KSNKINO");
                    sb.AppendLine("WHEN NOT MATCHED THEN ");
                    sb.AppendLine("INSERT");
                    sb.AppendLine("    (CD_KAISYA");
                    sb.AppendLine("    , CD_TENPO");
                    sb.AppendLine("    , CD_VCL");
                    sb.AppendLine("    , CD_CSTMR");
                    sb.AppendLine("    , DT_YOYAKU");
                    sb.AppendLine("    , TM_YOTEI");
                    sb.AppendLine("    , MJ_SNTAGYME");
                    sb.AppendLine("    , DT_SAKUSEI");
                    sb.AppendLine("    , DT_KOSIN");
                    sb.AppendLine("    , CD_SKSISYA");
                    sb.AppendLine("    , CD_KSNSYA");
                    sb.AppendLine("    , CD_SKSIKINO");
                    sb.AppendLine("    , CD_KSNKINO");
                    sb.AppendLine("    , KB_COPY )");
                    sb.AppendLine("VALUES");
                    sb.AppendLine("    (:CD_TOKAISYA");
                    sb.AppendLine("    , :CD_TOTENPO");
                    sb.AppendLine("    , T2.CD_VCL");
                    sb.AppendLine("    , T2.CD_CSTMR");
                    sb.AppendLine("    , T2.DT_YOYAKU");
                    sb.AppendLine("    , T2.TM_YOTEI");
                    sb.AppendLine("    , T2.MJ_SNTAGYME");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , SYSDATE");
                    sb.AppendLine("    , T2.CD_SKSISYA");
                    sb.AppendLine("    , T2.CD_KSNSYA");
                    sb.AppendLine("    , :CD_SKSIKINO");
                    sb.AppendLine("    , :CD_KSNKINO");
                    sb.AppendLine("    , :COPY )");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_SKSIKINO", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":DT_LASTUPDATE", dtLastUpdate);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);


                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);

                    return ret;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL042T Merge Error", ex);
            }
        }

        /// <summary>
        /// ご用命リスト_予約時DB複製データ削除
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <returns>処理件数</returns>
        public int DeleteCopyTVWL042T(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //削除対象(複製先のみが存在するデータ)を取得
                    sb.AppendLine("DELETE ");
                    sb.AppendLine("FROM ");
                    sb.AppendLine("    TVWL042T T4");
                    sb.AppendLine("WHERE EXISTS");
                    sb.AppendLine("    (SELECT ");
                    sb.AppendLine("        CD_KAISYA");
                    sb.AppendLine("        , CD_TENPO");
                    sb.AppendLine("        , CD_VCL");
                    sb.AppendLine("        , CD_CSTMR");
                    sb.AppendLine("        , DT_YOYAKU");
                    sb.AppendLine("        , TM_YOTEI");
                    sb.AppendLine("    FROM");
                    sb.AppendLine("        (SELECT");
                    sb.AppendLine("             T1.CD_KAISYA");
                    sb.AppendLine("            , T1.CD_TENPO");
                    sb.AppendLine("            , T1.CD_VCL");
                    sb.AppendLine("            , T1.CD_CSTMR");
                    sb.AppendLine("            , T1.DT_YOYAKU");
                    sb.AppendLine("            , T1.TM_YOTEI");
                    sb.AppendLine("            , T1.MJ_SNTAGYME");
                    sb.AppendLine("            , T1.DT_SAKUSEI");
                    sb.AppendLine("            , T1.DT_KOSIN");
                    sb.AppendLine("            , T1.CD_SKSISYA");
                    sb.AppendLine("            , T1.CD_KSNSYA");
                    sb.AppendLine("            , T1.CD_SKSIKINO");
                    sb.AppendLine("            , T1.CD_KSNKINO");
                    sb.AppendLine("            , T1.KB_COPY ");
                    sb.AppendLine("        FROM");
                    sb.AppendLine("            TVWL042T T1");
                    sb.AppendLine("        LEFT JOIN");
                    sb.AppendLine("            (SELECT");
                    sb.AppendLine("                CD_KAISYA");
                    sb.AppendLine("                , CD_TENPO");
                    sb.AppendLine("                , CD_VCL");
                    sb.AppendLine("                , CD_CSTMR");
                    sb.AppendLine("                , DT_YOYAKU");
                    sb.AppendLine("                , TM_YOTEI");
                    sb.AppendLine("                , MJ_SNTAGYME");
                    sb.AppendLine("                , DT_SAKUSEI");
                    sb.AppendLine("                , DT_KOSIN");
                    sb.AppendLine("                , CD_SKSISYA");
                    sb.AppendLine("                , CD_KSNSYA");
                    sb.AppendLine("                , CD_SKSIKINO");
                    sb.AppendLine("                , CD_KSNKINO");
                    sb.AppendLine("                , KB_COPY ");
                    sb.AppendLine("            FROM");
                    sb.AppendLine("                TVWL042T");
                    sb.AppendLine("            WHERE");
                    sb.AppendLine("                KB_COPY = :ORIG");
                    sb.AppendLine("                AND CD_KAISYA = :CD_FROMKAISYA");
                    sb.AppendLine("                AND CD_TENPO = :CD_FROMTENPO");
                    sb.AppendLine("            ) T2");
                    sb.AppendLine("        ON(");
                    sb.AppendLine("            T1.CD_VCL=  T2.CD_VCL");
                    sb.AppendLine("            AND T1.CD_CSTMR=  T2.CD_CSTMR");
                    sb.AppendLine("            AND T1.DT_YOYAKU=  T2.DT_YOYAKU");
                    sb.AppendLine("            AND T1.TM_YOTEI=  T2.TM_YOTEI");
                    sb.AppendLine("        )");
                    sb.AppendLine("        WHERE ");
                    sb.AppendLine("            T1.KB_COPY = :COPY");
                    sb.AppendLine("            AND T1.CD_KAISYA = :CD_TOKAISYA");
                    sb.AppendLine("            AND T1.CD_TENPO=  :CD_TOTENPO");
                    sb.AppendLine("            AND T2.CD_KAISYA IS NULL");
                    sb.AppendLine("        ) T5");
                    sb.AppendLine("    WHERE ");
                    sb.AppendLine("        T4.CD_KAISYA = T5.CD_KAISYA");
                    sb.AppendLine("        AND T4.CD_TENPO = T5.CD_TENPO");
                    sb.AppendLine("        AND T4.CD_VCL = T5.CD_VCL");
                    sb.AppendLine("        AND T4.CD_CSTMR = T5.CD_CSTMR");
                    sb.AppendLine("        AND T4.DT_YOYAKU = T5.DT_YOYAKU");
                    sb.AppendLine("        AND T4.TM_YOTEI = T5.TM_YOTEI");
                    sb.AppendLine("    )");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":ORIG", L0Constant.TVWL101TConst.KB_COPY.ORIG);
                    command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);
                    return ret;
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL042T Delete Error", ex);

            }
        }

        /// <summary>
        /// 予約複製バッチ(BC9L10112)最終動作時刻を更新
        /// </summary>
        /// <param name="tx">トランザクション</param>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先会社コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="newDtLastUpdate">今回バッチ起動時刻</param>
        /// <returns>処理件数</returns>
        public int UpdateDtLastUpdateTVWL120M(DbTransaction tx, string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, DateTime newDtLastUpdate)
        {
            try
            {
                int ret;
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    StringBuilder sb = new StringBuilder();

                    //最終動作時刻を更新
                    sb.AppendLine("UPDATE TVWL120M ");
                    sb.AppendLine("SET");
                    sb.AppendLine("    DT_LASTUPDATE = :DT_LASTUPDATE");
                    sb.AppendLine("    , DT_KOSIN = SYSDATE");
                    sb.AppendLine("    , CD_KSNSYA = :CD_KSNSYA");
                    sb.AppendLine("    , CD_KSNKINO = :CD_KSNKINO ");
                    sb.AppendLine("WHERE");
                    sb.AppendLine("    CD_FROMKAISYA = :CD_FROMKAISYA ");
                    sb.AppendLine("    AND CD_TOKAISYA = :CD_TOKAISYA ");
                    sb.AppendLine("    AND CD_FROMTENPO = :CD_FROMTENPO ");
                    sb.AppendLine("    AND CD_TOTENPO = :CD_TOTENPO");

                    command.CommandText = sb.ToString();
                    command.Add(":CD_FROMKAISYA", cdFromKaisya);
                    command.Add(":CD_FROMTENPO", cdFromTenpo);
                    command.Add(":CD_TOKAISYA", cdToKaisya);
                    command.Add(":CD_TOTENPO", cdToTenpo);
                    command.Add(":CD_KSNSYA", this.ProgramId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    command.Add(":DT_LASTUPDATE", newDtLastUpdate);

                    command.Transaction = tx;
                    ret = this.ExecuteNonQuery(command);
                    return ret;
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException("TVWL120M Update Error", ex);

            }
        }
    }
}
