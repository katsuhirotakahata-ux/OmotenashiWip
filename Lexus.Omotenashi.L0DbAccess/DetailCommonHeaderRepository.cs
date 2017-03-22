using System.Text;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 詳細画面共通ヘッダ情報リポジトリクラス
    /// </summary>
    class DetailCommonHeaderRepository : BaseRepository, IDetailCommonHeaderRepository
    {
        #region 定数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context">DBAccessContext</param>
        public DetailCommonHeaderRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// おもてなし_顧客基本、おもてなし_車両基本を元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="vclCd">車両コード</param>
        /// <param name="cstmrCd">顧客コード</param>
        /// <returns>ヘッダー情報（おもてなし）</returns>
        public DetailCommonHeaderDTO GetOmotenashiInfo(decimal vclCd, decimal cstmrCd)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            DetailCommonHeaderDTO dto = new DetailCommonHeaderDTO();

            sb.AppendLine("SELECT");
            sb.AppendLine("  LOCALTIMESTAMP DT_KENTI,");
            sb.AppendLine("  T11.CD_VCL,");
            sb.AppendLine("  T11.CD_CSTMR,");
            sb.AppendLine("  T11.KJ_RIKUSIM,");
            sb.AppendLine("  T11.KB_NOSYASYU,");
            sb.AppendLine("  T11.CD_NOGYOTAID,");
            sb.AppendLine("  T11.NO_NOSEIRI,");
            sb.AppendLine("  T11.MJ_SYAMEI,");
            sb.AppendLine("  T11.MJ_COLOR,");
            sb.AppendLine("  T10.KN_OKYAKUSE,");
            sb.AppendLine("  T10.KN_OKYAKUME,");
            sb.AppendLine("  T10.KJ_OKYAKUM,");
            sb.AppendLine("  T10.KJ_KYAYOBI1,");
            sb.AppendLine("  T10.KJ_KYAYOBI2,");
            sb.AppendLine("--  V224.STAFF,");
            sb.AppendLine("  M201.KJ_TENTANMS");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL011T T11 /* おもてなし_車両基本 */");
            sb.AppendLine("    INNER JOIN TVWL013T T13 /* 顧客関連性 */");
            sb.AppendLine("      ON T11.CD_VCL = T13.CD_VCL AND T11.CD_CSTMR = T13.CD_CSTMR");
            sb.AppendLine("    INNER JOIN TVWL010T T10 /* おもてなし_顧客基本 */");
            sb.AppendLine("      ON T13.CD_KANRENCSTMR = T10.CD_CSTMR");
            sb.AppendLine("    LEFT OUTER JOIN TVWL224V V224 /* スタッフマスタView */");
            sb.AppendLine("      ON T10.CD_STAFF = V224.CD_SYAIN");
            sb.AppendLine("    LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */");
            sb.AppendLine("      ON T10.CD_KAISYA = M201.CD_KAISYA AND T10.CD_STAFFTEN = M201.CD_TENPO");
            sb.AppendLine("WHERE");
            sb.AppendLine("      T11.CD_VCL = :CD_VCL");
            sb.AppendLine("  AND T11.CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("  AND T13.KB_ZOKUGARA = :KB_ZOKUGARA");

            command.CommandText = sb.ToString();
            command.Add(":CD_VCL", vclCd);
            command.Add(":CD_CSTMR", cstmrCd);
            command.Add(":KB_ZOKUGARA", "0"); // ご本人
            this.Fill(dt, command);

            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            // 前回来店情報を取得
            dto = GetLastRaitenInfo(dto);

            return dto;
        }

        /// <summary>
        /// 来店通知を元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>ヘッダー情報（来店通知）</returns>
        public DetailCommonHeaderDTO GetRaitenInfo(decimal rttCd)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            DetailCommonHeaderDTO dto = new DetailCommonHeaderDTO();

            sb.AppendLine("SELECT");
            sb.AppendLine("  T225.CD_KAISYA,");
            sb.AppendLine("  T225.CD_TENPO,");
            sb.AppendLine("  T225.DT_KENTI,");
            sb.AppendLine("  T225.KJ_RIKUSIM,");
            sb.AppendLine("  T225.KB_NOSYASYU,");
            sb.AppendLine("  T225.CD_NOGYOTAI,");
            sb.AppendLine("  T225.NO_NOSEIRI,");
            sb.AppendLine("  T225.CD_CSTMR,");
            sb.AppendLine("  T225.KN_OKYAKUSE,");
            sb.AppendLine("  T225.KN_OKYAKUME,");
            sb.AppendLine("  T225.KJ_OKYAKUM,");
            sb.AppendLine("  T225.CD_VCL,");
            sb.AppendLine("  T225.MJ_SYASYU,");
            sb.AppendLine("  T225.MJ_COLOR,");
            sb.AppendLine("  T225.CD_TODOID,");
            sb.AppendLine("  T225.FG_TANJYOBI,");
            sb.AppendLine("  T225.FG_EKEA,");
            sb.AppendLine("  T225.MJ_SNTAGYME,");
            sb.AppendLine("  T10.KJ_KYAYOBI1,");
            sb.AppendLine("  T10.KJ_KYAYOBI2,");
            sb.AppendLine("--  V224.STAFF,");
            sb.AppendLine("  M201.KJ_TENTANMS,");
            sb.AppendLine("  T101.MJ_DAISYAME");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL225T T225 /* 来店通知 */");
            sb.AppendLine("    INNER JOIN TVWL010T T10 /* おもてなし_顧客基本 */");
            sb.AppendLine("      ON T225.CD_CSTMR = T10.CD_CSTMR");
            sb.AppendLine("    LEFT OUTER JOIN TVWL224V V224 /* スタッフマスタView */");
            sb.AppendLine("      ON T10.CD_STAFF = V224.CD_SYAIN");
            sb.AppendLine("    LEFT OUTER JOIN TBV0201M@AI21J M201 /* 共通店舗DB */");
            sb.AppendLine("      ON T10.CD_KAISYA = M201.CD_KAISYA AND T10.CD_STAFFTEN = M201.CD_TENPO");
            sb.AppendLine("    LEFT OUTER JOIN TVWL101T T101 /* 来店予定リスト */");
            sb.AppendLine("      ON T225.CD_RTT = T101.CD_RTT");
            sb.AppendLine("WHERE");
            sb.AppendLine("    T225.CD_RTT = :CD_RTT");

            command.CommandText = sb.ToString();
            command.Add(":CD_RTT", rttCd);
            this.Fill(dt, command);

            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            // 前回来店情報を取得
            dto = GetLastRaitenInfo(dto);

            return dto;
        }

        /// <summary>
        /// 来店予定リストを元にしたヘッダー情報を取得する
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>ヘッダー情報（来店予定リスト）</returns>
        public DetailCommonHeaderDTO GetRaitenYoteiInfo(decimal yoyakuCd)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            DetailCommonHeaderDTO dto = new DetailCommonHeaderDTO();

            // 別名は来店通知の項目名に合わせている
            sb.AppendLine("SELECT");
            sb.AppendLine("  T101.CD_KAISYA,");
            sb.AppendLine("  T101.CD_TENPO,");
            sb.AppendLine("  TO_TIMESTAMP(T101.DT_YOYAKU || T101.TM_YOTEI, 'YYYYMMDDHH24MISS') DT_KENTI,");
            sb.AppendLine("  T101.KJ_RIKUSIM,");
            sb.AppendLine("  T101.KB_NOSYASYU,");
            sb.AppendLine("  T101.CD_NOGYOTAID,");
            sb.AppendLine("  T101.NO_NOSEIRI,");
            sb.AppendLine("  T101.KN_OKYAKUSE,");
            sb.AppendLine("  T101.KN_OKYAKUME,");
            sb.AppendLine("  T101.KJ_OKYAKUM1 || '　' || T101.KJ_OKYAKUM2 KJ_OKYAKUM,");
            sb.AppendLine("  T101.MJ_SYAMEI,");
            sb.AppendLine("  T101.KJ_COLOR,");
            sb.AppendLine("  T101.MJ_DAISYAME,");
            sb.AppendLine("  T101.CD_VCL,");
            sb.AppendLine("  T101.CD_CSTMR,");
            sb.AppendLine("  T101.CD_TODOID,");
            sb.AppendLine("  T101.KB_EXTBIRTH FG_TANJYOBI,");
            sb.AppendLine("  T101.KB_EXTECARE FG_EKEA,");
            sb.AppendLine("  T10.KJ_KYAYOBI1,");
            sb.AppendLine("  T10.KJ_KYAYOBI2,");
            sb.AppendLine("--  V224.STAFF,");
            sb.AppendLine("  M201.KJ_TENTANMS,");
            sb.AppendLine("  T225.MJ_SNTAGYME");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL101T T101 /* 来店予定リスト */");
            sb.AppendLine("    INNER JOIN TVWL010T T10 /* おもてなし_顧客基本 */");
            sb.AppendLine("      ON T101.CD_CSTMR = T10.CD_CSTMR");
            sb.AppendLine("      LEFT OUTER JOIN TVWL224V V224 /* スタッフマスタView */");
            sb.AppendLine("        ON T10.CD_STAFF = V224.CD_SYAIN");
            sb.AppendLine("      LEFT JOIN TBV0201M@AI21J M201 /* 共通店舗DB */");
            sb.AppendLine("        ON T10.CD_KAISYA = M201.CD_KAISYA AND T10.CD_STAFFTEN = M201.CD_TENPO");
            sb.AppendLine("    LEFT JOIN TVWL225T T225 /* 来店通知 */");
            sb.AppendLine("      ON T101.CD_RTT = T225.CD_RTT");
            sb.AppendLine("WHERE");
            sb.AppendLine("    T101.CD_RTT = :CD_YOYAKU");

            command.CommandText = sb.ToString();
            command.Add(":CD_YOYAKU", yoyakuCd);
            this.Fill(dt, command);

            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            
            // 前回来店情報を取得
            dto = GetLastRaitenInfo(dto);

            return dto;
        }

        /// <summary>
        /// 前回来店情報を取得する
        /// </summary>
        /// <param name="dto">結果を格納するDTO</param>
        /// <param name="vclCd">車両コード</param>
        /// <param name="cstmrCd">顧客コード</param>
        /// <param name="referenceTime">基準日時</param>
        /// <returns>前回来店情報</returns>
        private DetailCommonHeaderDTO GetLastRaitenInfo(DetailCommonHeaderDTO dto)
        {
            StringBuilder sb = new StringBuilder();
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            sb.AppendLine("SELECT");
            sb.AppendLine("  T225.DT_UKETSIKE,");
            sb.AppendLine("  T225.MJ_UMOKUTEKI");
            sb.AppendLine("FROM");
            sb.AppendLine("  (");
            sb.AppendLine("    SELECT");
            sb.AppendLine("      MAX(CD_RTT) AS CD_RTT");
            sb.AppendLine("    FROM");
            sb.AppendLine("      TVWL225T /* 来店通知 */");
            sb.AppendLine("    WHERE");
            sb.AppendLine("          DT_UKETSIKE < :DT_UKETSIKE");
            sb.AppendLine("      AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("      AND CD_VCL = :CD_VCL");
            sb.AppendLine("      AND CD_UKEST = :CD_UKEST");
            sb.AppendLine("  ) A");
            sb.AppendLine("    INNER JOIN TVWL225T T225 /* 来店通知 */");
            sb.AppendLine("      ON T225.CD_RTT = A.CD_RTT");

            command.CommandText = sb.ToString();
            command.Add(":DT_UKETSIKE", dto.DtKenti);
            command.Add(":CD_CSTMR", dto.CdCstmr);
            command.Add(":CD_VCL", dto.CdVcl);
            command.Add(":CD_UKEST", L2Constant.TVWL225TConst.CD_UKEST.ReceptionComplete); // 受付完了
            this.Fill(dt, command);

            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        #endregion
    }
}
