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
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L1DbAccess
{
    class UpdReservationRepository : BaseRepository, IUpdReservationRepository
    {
        #region 定数
        /// <summary>
        /// ストール予約明細DB定数
        /// </summary>
        public static class TBSA005GConst
        {
            /// <summary>
            /// 実績ステータス
            /// </summary>
            public static class CD_JISEKIST
            {
                /// <summary>
                /// 未入庫
                /// </summary>
                public const string NoGoodsReceipt = "00";

                /// <summary>
                /// 未入庫(未来店)
                /// </summary>
                public const string NoGoodsReceiptNoVisit = "01";

                /// <summary>
                /// 仮置き
                /// </summary>
                public const string TemporarilyPlaced = "02";

                /// <summary>
                /// 移管
                /// </summary>
                public const string Transfer = "03";

                /// <summary>
                /// 外注
                /// </summary>
                public const string Outsourcing = "04";

                /// <summary>
                /// 引取中
                /// </summary>
                public const string TakingOver = "05";

                /// <summary>
                /// 作業待ち
                /// </summary>
                public const string AwaitingWork = "06";

                // バッチで使う定数は上記のみのため、他の定数は現時点では定義しない
            }
        }
        #endregion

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
        /// <returns></returns>
        public void UpdReservation(ReservationDTO dto)
        {
            //if (string.IsNullOrEmpty(dto.CdOkyaku))
            //{
            //    // CdOkyakuがnullの場合、テーブルに書き込まず、ログ記録
            //    string logcontents = string.Format("DT_YOYAKU:{0},CD_SMBYOYAKU:{1},TM_YOTEI:{2},,CD_NORIKUSI:{3},KJ_RIKUSIM:{4},KB_NOSYASYU:{5},CD_NOGYOTAI:{6},NO_NOSEIRI:{7},MJ_SYAMEI:{8},KJ_COLOR:{9},CD_COLOR:{10},KJ_SYARYOPOINT:{11},CD_MOKUTEKI:{12},MJ_MOKUA:{13},MJ_MOKUP:{14}",
            //        dto.DtYoyaku, dto.CdSmbyoyaku, dto.TmYotei, dto.CdNorikusi, dto.KjRikusim, dto.KbNosyasyu, dto.CdNogyotai, dto.NoNoseiri, dto.MjSyamei, dto.KjColor, dto.CdColor, dto.KjSyaryopoint, dto.CdMokuteki, dto.MjMokua, dto.MjMokup);

            //    Log.Info(string.Format("CD_OKYAKU is null. {0}", logcontents));

            //    return;
            //}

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
                        sb.AppendLine(" :CD_HANBAITEN AS CD_HANBAITEN,");
                        sb.AppendLine(" :CD_KAISYA AS CD_KAISYA,");
                        sb.AppendLine(" :CD_TENPO AS CD_TENPO,");
                        sb.AppendLine(" :CD_OKYAKU AS CD_OKYAKU,");
                        sb.AppendLine(" :DT_YOYAKU AS DT_YOYAKU,");
                        sb.AppendLine(" :CD_SMBYOYAKU AS CD_SMBYOYAKU,");
                        sb.AppendLine(" :CD_YOYKMSAI AS CD_YOYKMSAI,");
                        sb.AppendLine(" :TM_YOTEI AS TM_YOTEI,");
                        sb.AppendLine(" :KN_OKYAKUSE AS KN_OKYAKUSE,");
                        sb.AppendLine(" :KN_OKYAKUME AS KN_OKYAKUME,");
                        sb.AppendLine(" :KJ_OKYAKUM1 AS KJ_OKYAKUM1,");
                        sb.AppendLine(" :KJ_OKYAKUM2 AS KJ_OKYAKUM2,");
                        sb.AppendLine(" :CD_NORIKUSI AS CD_NORIKUSI,");
                        sb.AppendLine(" :KJ_RIKUSIM AS KJ_RIKUSIM,");
                        sb.AppendLine(" :KB_NOSYASYU AS KB_NOSYASYU,");
                        sb.AppendLine(" :CD_NOGYOTAI AS CD_NOGYOTAI,");
                        sb.AppendLine(" :CD_NOGYOTAID AS CD_NOGYOTAID,");
                        sb.AppendLine(" :NO_NOSEIRI AS NO_NOSEIRI,");
                        // 2018/08/30 おもてなし-969対応 ken.takeuchi START
                        sb.AppendLine(" :MJ_MEM AS MJ_MEM,");
                        // 2018/08/30 おもてなし-969対応 ken.takeuchi END

                        // 代車
                        sb.AppendLine(" :CD_DNORIKUSI AS CD_DNORIKUSI,");
                        sb.AppendLine(" :KJ_DRIKUSIM AS KJ_DRIKUSIM,");
                        sb.AppendLine(" :KB_DNOSYASYU AS KB_DNOSYASYU,");
                        sb.AppendLine(" :CD_DNOGYOTAI AS CD_DNOGYOTAI,");
                        sb.AppendLine(" :CD_DNOGYOTAID AS CD_DNOGYOTAID,");
                        sb.AppendLine(" :NO_DNOSEIRI AS NO_DNOSEIRI,");

                        sb.AppendLine(" :MJ_SYAMEI AS MJ_SYAMEI,");
                        sb.AppendLine(" :KJ_COLOR AS KJ_COLOR,");
                        sb.AppendLine(" :CD_COLOR AS CD_COLOR,");
                        sb.AppendLine(" :CD_MOKUTEKI AS CD_MOKUTEKI,");
                        sb.AppendLine(" :MJ_MOKUA AS MJ_MOKUA,");
                        sb.AppendLine(" :MJ_MOKUP AS MJ_MOKUP,");
                        sb.AppendLine(" :CD_NYUSYUKKO AS CD_NYUSYUKKO,");
                        sb.AppendLine(" :MJ_DAISYAME AS MJ_DAISYAME,");
                        sb.AppendLine(" :KJ_BUNRUI AS KJ_BUNRUI,");
                        sb.AppendLine(" :KJ_HANTENPO AS KJ_HANTENPO,");
                        sb.AppendLine(" :KJ_TANTO AS KJ_TANTO,");
                        sb.AppendLine(" :KJ_MEKA AS KJ_MEKA,");
                        sb.AppendLine(" :DD_SYKNMANR AS DD_SYKNMANR,");
                        sb.AppendLine(" :DD_SYODOTOR AS DD_SYODOTOR,");
                        sb.AppendLine(" :NU_SOUKOUKM AS NU_SOUKOUKM,");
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
                        sb.AppendLine(" :MJ_SNTAGYME AS MJ_SNTAGYME,");
                        sb.AppendLine(" :DD_SGYOED AS DD_SGYOED,");
                        sb.AppendLine(" :TM_SGYOED AS TM_SGYOED,");
                        sb.AppendLine(" :DT_SAKUSEI AS DT_SAKUSEI,");
                        sb.AppendLine(" :DT_KOSIN AS DT_KOSIN,");
                        sb.AppendLine(" :CD_SKSIKINO AS CD_SKSIKINO,");
                        sb.AppendLine(" :CD_KSNKINO AS CD_KSNKINO,");
                        sb.AppendLine(" :DD_SGYOST AS DD_SGYOST,");
                        sb.AppendLine(" :TM_SGYOST AS TM_SGYOST,");
                        sb.AppendLine(" :CD_JISEKIST AS CD_JISEKIST,");
                        sb.AppendLine(" :DT_SYUKOYT AS DT_SYUKOYT,");
                        sb.AppendLine(" :KB_SENSHA AS KB_SENSHA,");
                        sb.AppendLine(" :KB_TOROKMOT AS KB_TOROKMOT");
                        sb.AppendLine("  FROM DUAL) SMB ");
                        sb.AppendLine("  ON (TVWL101T.CD_HANBAITEN = SMB.CD_HANBAITEN ");
                        sb.AppendLine("  and TVWL101T.CD_KAISYA = SMB.CD_KAISYA ");
                        sb.AppendLine("  and TVWL101T.CD_TENPO = SMB.CD_TENPO ");                     
                        sb.AppendLine("  and TVWL101T.CD_SMBYOYAKU = SMB.CD_SMBYOYAKU ");
                        sb.AppendLine("  and TVWL101T.CD_YOYKMSAI = SMB.CD_YOYKMSAI ");
                        sb.AppendLine("  and TVWL101T.KB_TOROKMOT = SMB.KB_TOROKMOT ");
                        sb.AppendLine("  ) ");
                        sb.AppendLine("  WHEN MATCHED THEN");
                        sb.AppendLine("  UPDATE SET");
                        sb.AppendLine("  TVWL101T.CD_OKYAKU = SMB.CD_OKYAKU,");
                        sb.AppendLine("  TVWL101T.DT_YOYAKU = SMB.DT_YOYAKU,");
                        sb.AppendLine("  TVWL101T.TM_YOTEI = SMB.TM_YOTEI,");
                        sb.AppendLine("  TVWL101T.KN_OKYAKUSE = SMB.KN_OKYAKUSE,");
                        sb.AppendLine("  TVWL101T.KN_OKYAKUME = SMB.KN_OKYAKUME,");
                        sb.AppendLine("  TVWL101T.KJ_OKYAKUM1 = SMB.KJ_OKYAKUM1,");
                        sb.AppendLine("  TVWL101T.KJ_OKYAKUM2 = SMB.KJ_OKYAKUM2,");
                        sb.AppendLine("  TVWL101T.CD_NORIKUSI = SMB.CD_NORIKUSI,");
                        sb.AppendLine("  TVWL101T.KJ_RIKUSIM = SMB.KJ_RIKUSIM,");
                        sb.AppendLine("  TVWL101T.KB_NOSYASYU = SMB.KB_NOSYASYU,");
                        sb.AppendLine("  TVWL101T.CD_NOGYOTAI = SMB.CD_NOGYOTAI,");
                        sb.AppendLine("  TVWL101T.CD_NOGYOTAID = SMB.CD_NOGYOTAID,");
                        sb.AppendLine("  TVWL101T.NO_NOSEIRI = SMB.NO_NOSEIRI,");
                        sb.AppendLine("  TVWL101T.MJ_SYAMEI = SMB.MJ_SYAMEI,");
                        sb.AppendLine("  TVWL101T.KJ_COLOR = SMB.KJ_COLOR,");
                        sb.AppendLine("  TVWL101T.CD_COLOR = SMB.CD_COLOR,");
                        sb.AppendLine("  TVWL101T.CD_MOKUTEKI = SMB.CD_MOKUTEKI,");
                        sb.AppendLine("  TVWL101T.MJ_MOKUA = SMB.MJ_MOKUA,");
                        sb.AppendLine("  TVWL101T.MJ_MOKUP = SMB.MJ_MOKUP,");
                        sb.AppendLine("  TVWL101T.CD_NYUSYUKKO = SMB.CD_NYUSYUKKO,");
                        sb.AppendLine("  TVWL101T.MJ_DAISYAME = SMB.MJ_DAISYAME,");
                        sb.AppendLine("  TVWL101T.KJ_BUNRUI = SMB.KJ_BUNRUI,");
                        sb.AppendLine("  TVWL101T.KJ_HANTENPO = SMB.KJ_HANTENPO,");
                        sb.AppendLine("  TVWL101T.KJ_TANTO = SMB.KJ_TANTO,");
                        sb.AppendLine("  TVWL101T.KJ_MEKA = SMB.KJ_MEKA,");
                        sb.AppendLine("  TVWL101T.DD_SYKNMANR = SMB.DD_SYKNMANR,");
                        sb.AppendLine("  TVWL101T.DD_SYODOTOR = SMB.DD_SYODOTOR,");
                        sb.AppendLine("  TVWL101T.NU_SOUKOUKM = SMB.NU_SOUKOUKM,");
                        sb.AppendLine("  TVWL101T.MJ_SIYOSYA = SUBSTRB(SMB.MJ_SIYOSYA, 0, 60),");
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
                        sb.AppendLine("  TVWL101T.MJ_SNTAGYME = SMB.MJ_SNTAGYME,");
                        sb.AppendLine("  TVWL101T.DD_SGYOED= SMB.DD_SGYOED,");
                        sb.AppendLine("  TVWL101T.TM_SGYOED= SMB.TM_SGYOED,");
                        sb.AppendLine("  TVWL101T.KB_DELETE= '0',");
                        sb.AppendLine("  TVWL101T.DT_KOSIN = SMB.DT_KOSIN,");
                        sb.AppendLine("  TVWL101T.CD_KSNKINO = SMB.CD_KSNKINO,");
                        // 2018/08/30 おもてなし-969対応 ken.takeuchi START
                        sb.AppendLine("  TVWL101T.MJ_MEM = SMB.MJ_MEM,");
                        // 2018/08/30 おもてなし-969対応 ken.takeuchi END

                        // 代車
                        sb.AppendLine("  TVWL101T.CD_DNORIKUSI = SMB.CD_DNORIKUSI,");
                        sb.AppendLine("  TVWL101T.KJ_DRIKUSIM = SMB.KJ_DRIKUSIM,");
                        sb.AppendLine("  TVWL101T.KB_DNOSYASYU = SMB.KB_DNOSYASYU,");
                        sb.AppendLine("  TVWL101T.CD_DNOGYOTAI = SMB.CD_DNOGYOTAI,");
                        sb.AppendLine("  TVWL101T.CD_DNOGYOTAID = SMB.CD_DNOGYOTAID,");
                        sb.AppendLine("  TVWL101T.NO_DNOSEIRI = SMB.NO_DNOSEIRI,");

                        sb.AppendLine("  TVWL101T.DD_SGYOST = SMB.DD_SGYOST,");
                        sb.AppendLine("  TVWL101T.TM_SGYOST = SMB.TM_SGYOST,");
                        sb.AppendLine("  TVWL101T.CD_JISEKIST_PREV = (");
                        sb.AppendLine("      CASE SMB.CD_JISEKIST");
                        sb.AppendLine("          WHEN TVWL101T.CD_JISEKIST");
                        sb.AppendLine("                 THEN TVWL101T.CD_JISEKIST_PREV");
                        sb.AppendLine("          ELSE TVWL101T.CD_JISEKIST ");
                        sb.AppendLine("          END ");
                        sb.AppendLine("  ), ");
                        sb.AppendLine("  TVWL101T.CD_JISEKIST = SMB.CD_JISEKIST,");
                        sb.AppendLine("  TVWL101T.DT_SYUKOYT = SMB.DT_SYUKOYT, ");
                        sb.AppendLine("  TVWL101T.KB_SENSHA = SMB.KB_SENSHA ");
                        sb.AppendLine("  WHEN NOT MATCHED THEN");
                        sb.AppendLine("  INSERT");
                        sb.AppendLine(" (CD_HANBAITEN,");
                        sb.AppendLine(" CD_KAISYA,");
                        sb.AppendLine(" CD_TENPO,");
                        sb.AppendLine(" CD_OKYAKU,");
                        sb.AppendLine(" DT_YOYAKU,");
                        sb.AppendLine(" CD_YOYAKU,");
                        sb.AppendLine(" CD_SMBYOYAKU,");
                        sb.AppendLine(" CD_YOYKMSAI,");
                        sb.AppendLine(" TM_YOTEI,");
                        sb.AppendLine(" KN_OKYAKUSE,");
                        sb.AppendLine(" KN_OKYAKUME,");
                        sb.AppendLine(" KJ_OKYAKUM1,");
                        sb.AppendLine(" KJ_OKYAKUM2,");
                        sb.AppendLine(" CD_NORIKUSI,");
                        sb.AppendLine(" KJ_RIKUSIM,");
                        sb.AppendLine(" KB_NOSYASYU,");
                        sb.AppendLine(" CD_NOGYOTAI,");
                        sb.AppendLine(" CD_NOGYOTAID,");
                        sb.AppendLine(" NO_NOSEIRI,");

                        sb.AppendLine(" MJ_SYAMEI,");
                        sb.AppendLine(" KJ_COLOR,");
                        sb.AppendLine(" CD_COLOR,");
                        sb.AppendLine(" CD_MOKUTEKI,");
                        sb.AppendLine(" MJ_MOKUA,");
                        sb.AppendLine(" MJ_MOKUP,");
                        sb.AppendLine(" CD_NYUSYUKKO,");
                        sb.AppendLine(" MJ_DAISYAME,");
                        sb.AppendLine(" KJ_BUNRUI,");
                        sb.AppendLine(" KJ_HANTENPO,");
                        sb.AppendLine(" KJ_TANTO,");
                        sb.AppendLine(" KJ_MEKA,");
                        sb.AppendLine(" DD_SYKNMANR,");
                        sb.AppendLine(" DD_SYODOTOR,");
                        sb.AppendLine(" NU_SOUKOUKM,");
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
                        sb.AppendLine(" MJ_SNTAGYME,");
                        sb.AppendLine(" DD_SGYOED,");
                        sb.AppendLine(" TM_SGYOED,");
                        sb.AppendLine(" KB_DELETE,");
                        sb.AppendLine(" DT_SAKUSEI,");
                        sb.AppendLine(" DT_KOSIN,");
                        sb.AppendLine(" CD_SKSIKINO,");
                        sb.AppendLine(" CD_KSNKINO, ");
                        // 2018/08/30 おもてなし-969対応 ken.takeuchi START
                        sb.AppendLine(" MJ_MEM, ");
                        // 2018/08/30 おもてなし-969対応 ken.takeuchi END

                        // 代車
                        sb.AppendLine(" CD_DNORIKUSI, ");
                        sb.AppendLine(" KJ_DRIKUSIM, ");
                        sb.AppendLine(" KB_DNOSYASYU, ");
                        sb.AppendLine(" CD_DNOGYOTAI, ");
                        sb.AppendLine(" CD_DNOGYOTAID, ");
                        sb.AppendLine(" NO_DNOSEIRI, ");

                        sb.AppendLine(" DD_SGYOST, ");
                        sb.AppendLine(" TM_SGYOST,  ");
                        sb.AppendLine(" CD_JISEKIST_PREV,  ");
                        sb.AppendLine(" CD_JISEKIST, ");
                        sb.AppendLine(" DT_SYUKOYT, ");
                        sb.AppendLine(" KB_SENSHA, ");
                        sb.AppendLine(" KB_TOROKMOT ) ");
                        sb.AppendLine("  VALUES");
                        sb.AppendLine(" (:CD_HANBAITEN,");
                        sb.AppendLine(" SMB.CD_KAISYA,");
                        sb.AppendLine(" SMB.CD_TENPO,");
                        sb.AppendLine(" SMB.CD_OKYAKU,");
                        sb.AppendLine(" SMB.DT_YOYAKU,");
                        sb.AppendLine(" TVWL101S.nextval,");   //主キー値はsequenceから取得
                        sb.AppendLine(" SMB.CD_SMBYOYAKU,");
                        sb.AppendLine(" SMB.CD_YOYKMSAI,");
                        sb.AppendLine(" SMB.TM_YOTEI,");
                        sb.AppendLine(" SMB.KN_OKYAKUSE,");
                        sb.AppendLine(" SMB.KN_OKYAKUME,");
                        sb.AppendLine(" SMB.KJ_OKYAKUM1,");
                        sb.AppendLine(" SMB.KJ_OKYAKUM2,");
                        sb.AppendLine(" SMB.CD_NORIKUSI,");
                        sb.AppendLine(" SMB.KJ_RIKUSIM,");
                        sb.AppendLine(" SMB.KB_NOSYASYU,");
                        sb.AppendLine(" SMB.CD_NOGYOTAI,");
                        sb.AppendLine(" SMB.CD_NOGYOTAID,");
                        sb.AppendLine(" SMB.NO_NOSEIRI,");
                        sb.AppendLine(" SMB.MJ_SYAMEI,");
                        sb.AppendLine(" SMB.KJ_COLOR,");
                        sb.AppendLine(" SMB.CD_COLOR,");
                        sb.AppendLine(" SMB.CD_MOKUTEKI,");
                        sb.AppendLine(" SMB.MJ_MOKUA,");
                        sb.AppendLine(" SMB.MJ_MOKUP,");
                        sb.AppendLine(" SMB.CD_NYUSYUKKO,");
                        sb.AppendLine(" SMB.MJ_DAISYAME,");
                        sb.AppendLine(" SMB.KJ_BUNRUI,");
                        sb.AppendLine(" SMB.KJ_HANTENPO,");
                        sb.AppendLine(" SMB.KJ_TANTO,");
                        sb.AppendLine(" SMB.KJ_MEKA,");
                        sb.AppendLine(" SMB.DD_SYKNMANR,");
                        sb.AppendLine(" SMB.DD_SYODOTOR,");
                        sb.AppendLine(" SMB.NU_SOUKOUKM,");
                        sb.AppendLine(" SUBSTRB(SMB.MJ_SIYOSYA, 0, 60),");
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
                        sb.AppendLine(" SMB.MJ_SNTAGYME,");
                        sb.AppendLine(" SMB.DD_SGYOED,");
                        sb.AppendLine(" SMB.TM_SGYOED,");
                        sb.AppendLine(" '0',");
                        sb.AppendLine(" SMB.DT_SAKUSEI,");
                        sb.AppendLine(" SMB.DT_KOSIN,");
                        sb.AppendLine(" SMB.CD_SKSIKINO,");
                        sb.AppendLine(" SMB.CD_KSNKINO, ");
                        // 2018/08/30 おもてなし-969対応 ken.takeuchi START
                        sb.AppendLine(" SMB.MJ_MEM, ");
                        // 2018/08/30 おもてなし-969対応 ken.takeuchi END

                        // 代車
                        sb.AppendLine(" SMB.CD_DNORIKUSI, ");
                        sb.AppendLine(" SMB.KJ_DRIKUSIM, ");
                        sb.AppendLine(" SMB.KB_DNOSYASYU, ");
                        sb.AppendLine(" SMB.CD_DNOGYOTAI, ");
                        sb.AppendLine(" SMB.CD_DNOGYOTAID, ");
                        sb.AppendLine(" SMB.NO_DNOSEIRI, ");

                        sb.AppendLine(" SMB.DD_SGYOST,");
                        sb.AppendLine(" SMB.TM_SGYOST, ");
                        sb.AppendLine(" NULL, ");
                        sb.AppendLine(" SMB.CD_JISEKIST, ");
                        sb.AppendLine(" SMB.DT_SYUKOYT, ");
                        sb.AppendLine(" SMB.KB_SENSHA, ");
                        sb.AppendLine(" SMB.KB_TOROKMOT ) ");
                        command.CommandText = sb.ToString();

                        //パラメータ構築
                        command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                        command.Add(":CD_KAISYA", dto.CdKaisya ?? string.Empty);
                        command.Add(":CD_TENPO", dto.CdTenpo ?? string.Empty);
                        command.Add(":CD_OKYAKU", dto.CdOkyaku ?? string.Empty);
                        command.Add(":DT_YOYAKU", dto.DtYoyaku ?? "99999999");
                        command.Add(":CD_SMBYOYAKU", dto.CdSmbyoyaku ?? string.Empty);
                        command.Add(":CD_YOYKMSAI", dto.CdSmbyoyakuMsai ?? string.Empty);

                        if (string.IsNullOrWhiteSpace(dto.TmYotei))
                        {
                            command.Add(":TM_YOTEI", "0000");
                        }
                        else
                        {
                            command.Add(":TM_YOTEI", dto.TmYotei);
                        }

                        command.Add(":KN_OKYAKUSE", dto.KnOkyakuse ?? string.Empty);
                        command.Add(":KN_OKYAKUME", dto.KnOkyakume ?? string.Empty);
                        command.Add(":KJ_OKYAKUM1", dto.KjOkyakum1 ?? string.Empty);
                        command.Add(":KJ_OKYAKUM2", dto.KjOkyakum2 ?? string.Empty);
                        command.Add(":CD_NORIKUSI", dto.CdNorikusi ?? string.Empty);
                        command.Add(":KJ_RIKUSIM", dto.KjRikusim ?? string.Empty);
                        command.Add(":KB_NOSYASYU", dto.KbNosyasyu ?? string.Empty);
                        command.Add(":CD_NOGYOTAI", dto.CdNogyotai ?? string.Empty);
                        command.Add(":CD_NOGYOTAID", dto.CdNogyotaid ?? string.Empty);
                        command.Add(":NO_NOSEIRI", dto.NoNoseiri ?? string.Empty);

                        // 2018/08/30 おもてなし-969対応 ken.takeuchi START
                        command.Add(":MJ_MEM", dto.MjMem ?? string.Empty);
                        // 2018/08/30 おもてなし-969対応 ken.takeuchi END

                        // 代車
                        command.Add(":CD_DNORIKUSI", dto.CdDNorikusi ?? string.Empty);
                        command.Add(":KJ_DRIKUSIM", dto.KjDRikusim ?? string.Empty);
                        command.Add(":KB_DNOSYASYU", dto.KbDNosyasyu ?? string.Empty);
                        command.Add(":CD_DNOGYOTAI", dto.CdDNogyotai ?? string.Empty);
                        command.Add(":CD_DNOGYOTAID", dto.CdDNogyotaid ?? string.Empty);
                        command.Add(":NO_DNOSEIRI", dto.NoDNoseiri ?? string.Empty);

                        command.Add(":MJ_SYAMEI", dto.MjSyamei ?? string.Empty);
                        command.Add(":KJ_COLOR", dto.KjColor ?? string.Empty);
                        command.Add(":CD_COLOR", dto.CdColor ?? string.Empty);
                        command.Add(":CD_MOKUTEKI", dto.CdMokuteki ?? string.Empty);
                        command.Add(":MJ_MOKUA", dto.MjMokua ?? string.Empty);
                        command.Add(":MJ_MOKUP", dto.MjMokup ?? string.Empty);
                        command.Add(":CD_NYUSYUKKO", dto.CdNyushukko ?? string.Empty);
                        command.Add(":MJ_DAISYAME", dto.MjDaisyame ?? string.Empty);
                        command.Add(":KJ_BUNRUI", dto.KjBunrui ?? string.Empty);
                        command.Add(":KJ_HANTENPO", dto.KjHantenpo ?? string.Empty);
                        command.Add(":KJ_TANTO", dto.KjTanto ?? string.Empty);
                        command.Add(":KJ_MEKA", dto.StallKjSyainmei ?? string.Empty);
                        command.Add(":DD_SYKNMANR", dto.DdSyknmanr);
                        command.Add(":DD_SYODOTOR", dto.DdSyodotor);
                        command.Add(":NU_SOUKOUKM", dto.NuSokoukm ?? string.Empty);
                        command.Add(":MJ_SIYOSYA", dto.MjSiyosya ?? string.Empty);
                        command.Add(":CD_STATUS", dto.CdStatus ?? string.Empty);
                        command.Add(":CD_VCL", dto.CdVcl ?? string.Empty);
                        command.Add(":CD_CSTMR", dto.CdCstmr ?? string.Empty);
                        command.Add(":CD_TODOID", dto.CdTodoid ?? string.Empty);
                        command.Add(":CD_TNTSC", dto.CdTntsc ?? string.Empty);
                        command.Add(":NO_TEL", dto.NoTel ?? string.Empty);
                        command.Add(":DD_HKYOTEI", dto.DdHkyotei ?? string.Empty);
                        command.Add(":TM_HKYOTEI", dto.TmHkyotei ?? string.Empty);
                        command.Add(":KB_EXTBIRTH", dto.KbExtbirth ?? "0");
                        command.Add(":KB_EXTECARE", dto.KbExtecare ?? "0");
                        command.Add(":KB_EXTVIP", dto.KbExtvip ?? "0");
                        command.Add(":MJ_SNTAGYME", dto.MjSntagyme ?? string.Empty);
                        command.Add(":DD_SGYOED", dto.DD_SGYOED ?? string.Empty);
                        command.Add(":TM_SGYOED", dto.TM_SGYOED ?? string.Empty);
                        command.Add(":DT_SAKUSEI", strNow);
                        command.Add(":DT_KOSIN", strNow);
                        command.Add(":CD_SKSIKINO", this.ProgramId);
                        command.Add(":CD_KSNKINO", this.ProgramId);
                        command.Add(":DD_SGYOST", dto.DdSgyost ?? string.Empty);
                        command.Add(":TM_SGYOST", dto.TmSgyost ?? string.Empty);
                        command.Add(":CD_JISEKIST", dto.CdJisekiSt ?? string.Empty);
                        command.Add(":DT_SYUKOYT", dto.DtSyukoyt);
                        command.Add(":KB_SENSHA", dto.KbSensha ?? string.Empty);
                        command.Add(":KB_TOROKMOT", dto.KbTorokmot ?? string.Empty);

                        // SQL発行
                        int ret = this.ExecuteNonQuery(command);
                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        // 例外処理のメッセージをログ出力
                        Log.Error(string.Format("OracleErr. message{0},CdSmbyoyaku:{1}", ex.Message, dto.CdSmbyoyaku));
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dto">更新対象のリスト</param>
        /// <returns></returns>
        public void UpdateReservationFlags(ReservationDTO dto)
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

                        // 
                        // 
                        sb.AppendLine("  UPDATE TVWL101T SET");
                        sb.AppendLine("  TVWL101T.KB_EXTBIRTH = :KB_EXTBIRTH");
                        sb.AppendLine(" ,TVWL101T.KB_EXTECARE = :KB_EXTECARE");
                        sb.AppendLine(" ,TVWL101T.KB_EXTVIP = :KB_EXTVIP");
                        sb.AppendLine(" ,TVWL101T.DT_KOSIN = :DT_KOSIN");
                        sb.AppendLine(" ,TVWL101T.CD_KSNKINO = :CD_KSNKINO");

                        sb.AppendLine("  WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN ");
                        sb.AppendLine("  AND TVWL101T.CD_YOYAKU = :CD_YOYAKU ");
                        command.CommandText = sb.ToString();

                        //パラメータ構築
                        command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                        command.Add(":CD_YOYAKU", dto.CdYoyaku);
                        command.Add(":KB_EXTBIRTH", dto.KbExtbirth);
                        command.Add(":KB_EXTECARE", dto.KbExtecare);
                        command.Add(":KB_EXTVIP", dto.KbExtvip);
                        command.Add(":DT_KOSIN", strNow);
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

        /// <summary>
        /// 担当者名の変更
        /// </summary>
        /// <param name="dto">更新対象のリスト</param>
        /// <returns></returns>
        public void UpdateReservationTBAZ006M(ReservationCheckTantoDTO dto)
        {
            // 担当ＳＣ
            int surnameLength = 0;
            var CdTntsc = string.Empty;
            var KjTanto = string.Empty;
            if (!string.IsNullOrEmpty(dto.KJ_SYAINMEI_NEW))
            {
                CdTntsc = dto.CD_STAFF_NEW;
                surnameLength = dto.KJ_SYAINMEI_NEW.IndexOf("　");
                if (surnameLength > 0)
                {
                    KjTanto = dto.KJ_SYAINMEI_NEW.Substring(0, surnameLength);
                }
                else
                {
                    KjTanto = dto.KJ_SYAINMEI_NEW;
                }
            }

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

                        // 
                        // 
                        sb.AppendLine("  UPDATE TVWL101T SET");
                        sb.AppendLine("  TVWL101T.CD_TNTSC = :CD_TNTSC");
                        sb.AppendLine(" ,TVWL101T.KJ_TANTO = :KJ_TANTO");
                        sb.AppendLine(" ,TVWL101T.DT_KOSIN = :DT_KOSIN");
                        sb.AppendLine(" ,TVWL101T.CD_KSNKINO = :CD_KSNKINO");
                        sb.AppendLine("  WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN ");
                        sb.AppendLine("  AND TVWL101T.CD_YOYAKU = :CD_YOYAKU ");
                        command.CommandText = sb.ToString();

                        //パラメータ構築
                        command.Add(":CD_TNTSC", CdTntsc);
                        command.Add(":KJ_TANTO", KjTanto);
                        command.Add(":DT_KOSIN", strNow);
                        command.Add(":CD_KSNKINO", this.ProgramId);
                        command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                        command.Add(":CD_YOYAKU", dto.CdYoyaku);

                        // SQL発行
                        int ret = this.ExecuteNonQuery(command);

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        // 例外処理のメッセージをログ出力
                        Log.Error(string.Format("OracleErr. message{0},CdYoyaku:{1}", ex.Message, dto.CdYoyaku));
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }

        /// <summary>
        /// 当日メカの変更
        /// </summary>
        /// <param name="dto">更新対象のリスト</param>
        /// <returns></returns>
        public void UpdateReservationMeka(ReservationCheckMekaDTO dto)
        {
            int surnameLength = 0;
            // 担当サービス
            // エンジニア単位
            var StallKjSyainmei = string.Empty;
            if (!string.IsNullOrEmpty(dto.STALL_SYAINM_NEW))
            {
                surnameLength = dto.STALL_SYAINM_NEW.IndexOf("　");
                if (surnameLength > 0)
                {
                    StallKjSyainmei = dto.STALL_SYAINM_NEW.Substring(0, surnameLength);
                }
                else
                {
                    StallKjSyainmei = dto.STALL_SYAINM_NEW;
                }
            }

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

                        // 
                        // 
                        sb.AppendLine("  UPDATE TVWL101T SET");
                        sb.AppendLine("  TVWL101T.KJ_MEKA = :STALL_SYAINM");
                        sb.AppendLine(" ,TVWL101T.DT_KOSIN = :DT_KOSIN");
                        sb.AppendLine(" ,TVWL101T.CD_KSNKINO = :CD_KSNKINO");
                        sb.AppendLine("  WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN ");
                        sb.AppendLine("  AND TVWL101T.CD_YOYAKU = :CD_YOYAKU ");
                        command.CommandText = sb.ToString();

                        //パラメータ構築
                        command.Add(":STALL_SYAINM", StallKjSyainmei);
                        command.Add(":DT_KOSIN", strNow);
                        command.Add(":CD_KSNKINO", this.ProgramId);
                        command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                        command.Add(":CD_YOYAKU", dto.CdYoyaku);

                        // SQL発行
                        int ret = this.ExecuteNonQuery(command);
                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        // 例外処理のメッセージをログ出力
                        Log.Error(string.Format("OracleErr. message{0},CdYoyaku:{1}", ex.Message, dto.CdYoyaku));
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }

        /// <summary>
        /// 来店予定DBから論理削除(削除フラグに"1"をセット)
        /// </summary>
        /// <param name="kaisya">会社コード</param>
        /// <param name="tenpo">店舗コード</param>
        /// <param name="smbyoyaku">SMB予約ID</param>
        /// <returns></returns>
        public void DeleteReservation(string kaisya, string tenpo, string smbyoyaku)
        {
            if (string.IsNullOrEmpty(kaisya) || string.IsNullOrEmpty(tenpo) || string.IsNullOrEmpty(smbyoyaku))
            {
                return;
            }

            string yoyakuid1 = smbyoyaku.PadLeft(10, '0');
            string yoyakuid2 = "9" + smbyoyaku.PadLeft(9, '0');
            string inclause = "'" + yoyakuid1 + "','" + yoyakuid2 + "'";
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

                        sb.AppendLine("  UPDATE TVWL101T");
                        sb.AppendLine("  SET TVWL101T.KB_DELETE = '1' ");
                        sb.AppendLine("    , DT_KOSIN = SYSDATE");
                        sb.AppendLine("    , CD_KSNSYA = :CD_KSNSYA");
                        sb.AppendLine("    , CD_KSNKINO = :CD_KSNKINO");
                        sb.AppendLine("  WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN ");
                        sb.AppendLine("  AND TVWL101T.CD_KAISYA = :CD_KAISYA ");
                        sb.AppendLine("  AND TVWL101T.CD_TENPO = :CD_TENPO ");
                        sb.AppendLine("  AND TVWL101T.CD_SMBYOYAKU IN (" + inclause + ")");
                        command.CommandText = sb.ToString();

                        //パラメータ構築
                        command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                        command.Add(":CD_KAISYA", kaisya);
                        command.Add(":CD_TENPO", tenpo);
                        command.Add(":CD_KSNSYA", this.ProgramId);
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
                        Log.Error(string.Format("OracleErr. message{0},SmbYoyaku:{1}", ex.Message, smbyoyaku));
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }

        /// <summary>
        /// ご用命を削除します。
        /// </summary>
        /// <param name="kaisya">会社コード</param>
        /// <param name="tenpo">店舗コード</param>
        /// <param name="yoyakuId">予約ID</param>
        public void DeleteGoyomei(string kaisya, string tenpo, string yoyakuId)
        {
            if (string.IsNullOrEmpty(kaisya) || string.IsNullOrEmpty(tenpo) || string.IsNullOrEmpty(yoyakuId))
            {
                return;
            }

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

                        sb.AppendLine("  DELETE FROM TVWL021T");
                        sb.AppendLine("  WHERE TVWL021T.CD_HANBAITEN = :CD_HANBAITEN ");
                        sb.AppendLine("  AND TVWL021T.CD_KAISYA = :CD_KAISYA ");
                        sb.AppendLine("  AND TVWL021T.CD_TENPO = :CD_TENPO ");
                        sb.AppendLine("  AND TVWL021T.CD_YOYAKU = :CD_YOYAKU ");
                        sb.AppendLine("  AND TRIM(TVWL021T.CD_SKSIKINO) = :CD_KSNKINO ");
                        command.CommandText = sb.ToString();

                        //パラメータ構築
                        command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                        command.Add(":CD_KAISYA", kaisya);
                        command.Add(":CD_TENPO", tenpo);
                        command.Add(":CD_YOYAKU", yoyakuId);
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
                        Log.Error(string.Format("OracleErr. message{0},YoyakuId:{1}", ex.Message, yoyakuId));
                        throw;
                    }
                }
            }
            finally
            {
                this.Connection.Close();
            }
        }

        /// <summary>
        /// サービス飛び込みとの紐付けをします
        /// </summary>
        /// <param name="dto">更新対象のリスト</param>
        public void SetWalkInService(ReservationDTO dto)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("UPDATE TVWL225T");
            sb.AppendLine("  SET CD_YOYAKU = :CD_YOYAKU");
            sb.AppendLine("    , CD_UMOKUTEKI = :CD_UMOKUTEKI");
            sb.AppendLine("    , MJ_UMOKUTEKI = :MJ_UMOKUTEKI");
            sb.AppendLine("    , DT_KOSIN = SYSDATE");
            sb.AppendLine("    , CD_KSNSYA = :CD_KSNSYA");
            sb.AppendLine("    , CD_KSNKINO = :CD_KSNKINO");
            sb.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("AND CD_RTT = :CD_RTT");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", dto.CdYoyaku);
            command.Add(":CD_UMOKUTEKI", dto.CdMokuteki);
            command.Add(":MJ_UMOKUTEKI", dto.MjMokup);
            command.Add(":CD_KSNSYA", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_RTT", dto.CdRtt);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店予定のステータスを更新します
        /// </summary>
        /// <param name="dto">更新対象のリスト</param>
        public void UpdateReservationStatus(ReservationDTO dto)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("UPDATE TVWL101T");
            sb.AppendLine("  SET CD_STATUS = :CD_STATUS");
            sb.AppendLine("    , CD_RTT = :CD_RTT");
            sb.AppendLine("    , DT_KOSIN = SYSDATE");
            sb.AppendLine("    , CD_KSNSYA = :CD_KSNSYA");
            sb.AppendLine("    , CD_KSNKINO = :CD_KSNKINO");
            sb.AppendLine("WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("AND CD_YOYAKU = :CD_YOYAKU");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_STATUS", dto.CdStatus);
            command.Add(":CD_RTT", dto.CdRtt);
            command.Add(":CD_KSNSYA", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_YOYAKU", dto.CdYoyaku);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店予定リストDBから、指定された来店通知の、指定された来店目的を削除します。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdMokuteki">来店目的コード</param>
        public void DeleteReservationByVisitPurpose(string cdRtt, string cdMokuteki)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" UPDATE TVWL101T ");
            sb.AppendLine("   SET ");
            sb.AppendLine("       KB_DELETE = :KB_DELETE");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND CD_RTT = :CD_RTT");
            sb.AppendLine(" AND   CD_MOKUTEKI = :CD_MOKUTEKI");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.Delete);
            command.Add(":CD_RTT", cdRtt);
            command.Add(":CD_MOKUTEKI", cdMokuteki);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知DBの予約IDを更新します。
        /// </summary>
        /// <param name="cdRtt">更新対象の来店通知を示す来店通知ID</param>
        /// <param name="cdYoyaku">更新後の予約ID</param>
        /// <remarks>
        /// サービス飛込みによって、来店通知 と 来店予定 のひも付けが変わった場合等
        /// 来店通知に対して、予約IDをひもづける際に利用します。
        /// </remarks>
        public void UpdateVisitReservation(string cdRtt, string cdYoyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" UPDATE TVWL225T ");
            sb.AppendLine("   SET ");
            sb.AppendLine("       FG_YOTEI = :FG_YOTEI ");
            sb.AppendLine("     , CD_YOYAKU = :CD_YOYAKU ");
            sb.AppendLine("     , DT_KOSIN = SYSDATE ");
            sb.AppendLine("     , CD_KSNSYA = :CD_KSNSYA ");
            sb.AppendLine("     , CD_KSNKINO = :CD_KSNKINO ");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND CD_RTT = :CD_RTT ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":FG_YOTEI", L2Constant.TVWL225TConst.FG_YOTEI.On);
            command.Add(":CD_YOYAKU", cdYoyaku);
            command.Add(":CD_KSNSYA", this.ProgramId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_RTT", cdRtt);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// ステータスコードを取得する
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public string GetStatus(ReservationDTO dto)
        {
            DbCommand command = this.Connection.CreateCommand();            
            StringBuilder sb = new StringBuilder();

            //ステータスコード取得
            sb.AppendLine("SELECT CD_STATUS");
            sb.AppendLine("  FROM TVWL101T");
            sb.AppendLine("  WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND TVWL101T.CD_SMBYOYAKU = :CD_SMBYOYAKU");
            sb.AppendLine("  AND TVWL101T.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND TVWL101T.CD_TENPO = :CD_TENPO");
            sb.AppendLine("  AND TVWL101T.DT_YOYAKU = :DT_YOYAKU");

            //パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_SMBYOYAKU", dto.CdSmbyoyaku ?? string.Empty);
            command.Add(":CD_KAISYA", dto.CdKaisya ?? string.Empty);
            command.Add(":CD_TENPO", dto.CdTenpo ?? string.Empty);
            command.Add(":DT_YOYAKU", dto.DtYoyaku ?? string.Empty);

            command.CommandText = sb.ToString();

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0].Field<string>(0);
            }

            return string.Empty;
        }

        /// <summary>
        /// 来店予定削除の作成処理
        /// </summary>
        /// <param name="dto">おもてなし_来店予定削除DTO</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL117T(GetReservationBatchDTO dto)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" INSERT  ");
                    sql.AppendLine("   INTO TVWL117T ( ");
                    sql.AppendLine("        CD_HANBAITEN ");
                    sql.AppendLine("      , CD_KAISYA ");
                    sql.AppendLine("      , CD_TENPO ");
                    sql.AppendLine("      , DT_YOYAKU ");
                    sql.AppendLine("      , CD_SMBYOYAKU ");
                    sql.AppendLine("      , DT_SAKUSEI ");
                    sql.AppendLine("      , CD_SKSISYA ");
                    sql.AppendLine("      , CD_SKSIKINO ");
                    sql.AppendLine(" ) ");
                    sql.AppendLine(" VALUES ( ");
                    sql.AppendLine("        :CD_HANBAITEN ");
                    sql.AppendLine("      , :CD_KAISYA ");
                    sql.AppendLine("      , :CD_TENPO ");
                    sql.AppendLine("      , :DT_YOYAKU ");
                    sql.AppendLine("      , :CD_SMBYOYAKU ");
                    sql.AppendLine("      , SYSDATE ");
                    sql.AppendLine("      , :CD_SKSISYA ");
                    sql.AppendLine("      , :CD_SKSIKINO ");
                    sql.AppendLine(" ) ");

                    command.CommandText = sql.ToString();

                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", dto.CdKaisya);
                    command.Add(":CD_TENPO", dto.CDTENPO.PadRight(3));
                    command.Add(":DT_YOYAKU", dto.DDYOTEI);
                    command.Add(":CD_SMBYOYAKU", dto.CDRAITENID.PadLeft(10, '0'));
                    command.Add(":CD_SKSISYA", this.UserId);
                    command.Add(":CD_SKSIKINO", this.ProgramId);

                    ret = this.ExecuteNonQuery(command);

                    // 処理件数をログ出力
                    Log.Info(string.Format("InsertTVWL117T. INSERT INTO TVWL117T count:{0} ", ret));

                }
            }
            catch (Exception ex)
            {
                // 例外処理のメッセージをログ出力
                Log.Error(string.Format("OracleErr. message{0},Function:{1}", ex.Message, "InsertTVWL117T"));

            }

            return ret;
        }

        /// <summary>
        /// 来店予定リストDBから、最新状況に合わせるため、指定された来店予定を削除します。
        /// </summary>
        public void DeleteReservationByLatestData()
        {
            try
            {
                DateTime strNow = DateTime.Now;
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(" UPDATE TVWL101T ");
                sb.AppendLine("   SET ");
                sb.AppendLine("       KB_DELETE = :KB_DELETE");
                sb.AppendLine("       ,DT_KOSIN = :DT_KOSIN");
                sb.AppendLine(" WHERE TVWL101T.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND NOT EXISTS (");
                sb.AppendLine(" 	SELECT *");
                sb.AppendLine("		FROM TVWL117T T2");
                sb.AppendLine("		WHERE TVWL101T.CD_HANBAITEN = T2.CD_HANBAITEN");
                sb.AppendLine("		AND TVWL101T.CD_KAISYA = T2.CD_KAISYA");
                sb.AppendLine(" 	AND TVWL101T.CD_TENPO = T2.CD_TENPO");
                sb.AppendLine(" 	AND TVWL101T.DT_YOYAKU = T2.DT_YOYAKU");
                sb.AppendLine(" 	AND TVWL101T.CD_SMBYOYAKU = T2.CD_SMBYOYAKU");
                sb.AppendLine(" 	)");
                sb.AppendLine("  AND TVWL101T.DT_YOYAKU >= TO_CHAR(SYSDATE,'YYYYMMDD')");
                sb.AppendLine("  AND TVWL101T.KB_TOROKMOT = '03'");
                sb.AppendLine("  AND TVWL101T.KB_DELETE <> '1'");
                sb.AppendLine("  AND TVWL101T.KB_COPY <> '1'");

                DbCommand command = this.Connection.CreateCommand();
                command.CommandText = sb.ToString();
                command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.Delete);
                command.Add(":DT_KOSIN", strNow);
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);

                int retcnt = this.ExecuteNonQuery(command);

                // 処理件数をログ出力
                Log.Info(string.Format("DeleteReservationByLatestData. UPDATE TVWL101T count:{0} ", retcnt));

            }
            catch (Exception ex)
            {
                // 例外処理のメッセージをログ出力
                Log.Error(string.Format("OracleErr. message{0},Function:{1}", ex.Message, "DeleteReservationByLatestData"));
            }


        }

        /// <summary>
        /// 来店予定削除DBテーブルの全件削除
        /// </summary>
        public void DeleteTVWL117T()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(" DELETE FROM TVWL117T ");
                sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN ");

                DbCommand command = this.Connection.CreateCommand();
                command.CommandText = sb.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);

                int retcnt = this.ExecuteNonQuery(command);

                // 処理件数をログ出力
                Log.Info(string.Format("DeleteTVWL117T. DELETE FROM TVWL117T count:{0} ", retcnt));
            }
            catch (Exception ex)
            {
                // 例外処理のメッセージをログ出力
                Log.Error(string.Format("OracleErr. message{0},Function:{1}", ex.Message, "DeleteTVWL117T"));
            }
        
        }


        #endregion
    }
}