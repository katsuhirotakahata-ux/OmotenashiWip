using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L2DbAccess.Interface;
using Lexus.Omotenashi.L2DbAccess.DTO;

namespace Lexus.Omotenashi.L2DbAccess
{
    /// <summary>
    /// 来店通知APIデータアクセスクラスのInterface
    /// </summary>
    class NotifyVisitRepository : BaseRepository, INotifyVisitRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public NotifyVisitRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 来店通知テーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL225T(TVWL225TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL225T(");
            sb.AppendLine("  CD_RTT");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , DT_KENTI");
            sb.AppendLine("  , DT_UKETSIKE");
            sb.AppendLine("  , KJ_RIKUSIM");
            sb.AppendLine("  , KB_NOSYASYU");
            sb.AppendLine("  , CD_NOGYOTAI");
            sb.AppendLine("  , NO_NOSEIRI");
            sb.AppendLine("  , CD_GCAMERA");
            sb.AppendLine("  , KB_SYASYU");
            sb.AppendLine("  , KB_INOUT");
            sb.AppendLine("  , MJ_VCLPICNM");
            sb.AppendLine("  , KB_RTT");
            sb.AppendLine("  , CD_CSTMR");
            sb.AppendLine("  , KB_ONAJI");
            sb.AppendLine("  , KN_MEIGISEI");
            sb.AppendLine("  , KN_MEIGIMEI");
            sb.AppendLine("  , KJ_MEIGISEI");
            sb.AppendLine("  , KJ_MEIGIMEI");
            sb.AppendLine("  , KN_SIYOSEI");
            sb.AppendLine("  , KN_SIYOMEI");
            sb.AppendLine("  , KJ_SIYOSEI");
            sb.AppendLine("  , KJ_SIYOMEI");
            sb.AppendLine("  , KJ_TANSCMEI");
            sb.AppendLine("  , KJ_TANSCPMEI");
            sb.AppendLine("  , KJ_KYYOBIT1");
            sb.AppendLine("  , KJ_KYAYOBI1");
            sb.AppendLine("  , KJ_KYYOBIT2");
            sb.AppendLine("  , KJ_KYAYOBI2");
            sb.AppendLine("  , CD_VCL");
            sb.AppendLine("  , MJ_SYASYU");
            sb.AppendLine("  , MJ_COLOR");
            sb.AppendLine("  , DT_SHODO");
            sb.AppendLine("  , MJ_KONYUTENPO");
            sb.AppendLine("  , FG_NEW");
            sb.AppendLine("  , FG_YOTEI");
            sb.AppendLine("  , FG_TOHO");
            sb.AppendLine("  , CD_YOYAKU");
            sb.AppendLine("  , CD_TODOID");
            sb.AppendLine("  , FG_RYUUI");
            sb.AppendLine("  , FG_TOKUBETU");
            sb.AppendLine("  , FG_TANJYOBI");
            sb.AppendLine("  , FG_EKEA");
            sb.AppendLine("  , CD_UKEST");
            sb.AppendLine("  , DT_WEL");
            sb.AppendLine("  , CD_WELST");
            sb.AppendLine("  , MJ_WELST");
            sb.AppendLine("  , CD_UKESYA");
            sb.AppendLine("  , CD_MOKUTEKI");
            sb.AppendLine("  , MJ_MOKUTEKI");
            sb.AppendLine("  , KB_MATIAZUKARI");
            sb.AppendLine("  , DD_MODORI");
            sb.AppendLine("  , TM_MODORI");
            sb.AppendLine("  , MJ_SNTAGYME");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_RTT");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :CD_TENPO");
            sb.AppendLine("  , :DT_KENTI");
            sb.AppendLine("  , :DT_UKETSIKE");
            sb.AppendLine("  , :KJ_RIKUSIM");
            sb.AppendLine("  , :KB_NOSYASYU");
            sb.AppendLine("  , :CD_NOGYOTAI");
            sb.AppendLine("  , :NO_NOSEIRI");
            sb.AppendLine("  , :CD_GCAMERA");
            sb.AppendLine("  , :KB_SYASYU");
            sb.AppendLine("  , :KB_INOUT");
            sb.AppendLine("  , :MJ_VCLPICNM");
            sb.AppendLine("  , :KB_RTT");
            sb.AppendLine("  , :CD_CSTMR");
            sb.AppendLine("  , :KB_ONAJI");
            sb.AppendLine("  , :KN_MEIGISEI");
            sb.AppendLine("  , :KN_MEIGIMEI");
            sb.AppendLine("  , :KJ_MEIGISEI");
            sb.AppendLine("  , :KJ_MEIGIMEI");
            sb.AppendLine("  , :KN_SIYOSEI");
            sb.AppendLine("  , :KN_SIYOMEI");
            sb.AppendLine("  , :KJ_SIYOSEI");
            sb.AppendLine("  , :KJ_SIYOMEI");
            sb.AppendLine("  , (");
            sb.AppendLine("SELECT");
            sb.AppendLine("  T1.KJ_SYAINMEI");
            sb.AppendLine("FROM");
            sb.AppendLine("  TBV0214M@AI21J T1");
            sb.AppendLine("WHERE");
            sb.AppendLine("  T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND T1.CD_SYAIN = :KJ_TANSCMEI)");
            sb.AppendLine("  , (");
            sb.AppendLine("SELECT");
            sb.AppendLine("  T2.KJ_SYAINMEI");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL222M T1");
            sb.AppendLine("  LEFT JOIN TBV0214M@AI21J T2");
            sb.AppendLine("    ON T1.CD_PEASYAIN = T2.CD_SYAIN");
            sb.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA");
            sb.AppendLine("WHERE");
            sb.AppendLine("  T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND T1.CD_TENPO = :CD_TENPO");
            sb.AppendLine("  AND T1.CD_SYAIN = :KJ_TANSCPMEI)");
            sb.AppendLine("  , :KJ_KYYOBIT1");
            sb.AppendLine("  , :KJ_KYAYOBI1");
            sb.AppendLine("  , :KJ_KYYOBIT2");
            sb.AppendLine("  , :KJ_KYAYOBI2");
            sb.AppendLine("  , :CD_VCL");
            sb.AppendLine("  , :MJ_SYASYU");
            sb.AppendLine("  , :MJ_COLOR");
            sb.AppendLine("  , :DT_SHODO");
            sb.AppendLine("  , :MJ_KONYUTENPO");
            sb.AppendLine("  , :FG_NEW");
            sb.AppendLine("  , :FG_YOTEI");
            sb.AppendLine("  , :FG_TOHO");
            sb.AppendLine("  , :CD_YOYAKU");
            sb.AppendLine("  , :CD_TODOID");
            sb.AppendLine("  , :FG_RYUUI");
            sb.AppendLine("  , :FG_TOKUBETU");
            sb.AppendLine("  , :FG_TANJYOBI");
            sb.AppendLine("  , :FG_EKEA");
            sb.AppendLine("  , :CD_UKEST");
            sb.AppendLine("  , :DT_WEL");
            sb.AppendLine("  , :CD_WELST");
            sb.AppendLine("  , :MJ_WELST");
            sb.AppendLine("  , :CD_UKESYA");
            sb.AppendLine("  , :CD_MOKUTEKI");
            sb.AppendLine("  , :MJ_MOKUTEKI");
            sb.AppendLine("  , :KB_MATIAZUKARI");
            sb.AppendLine("  , :DD_MODORI");
            sb.AppendLine("  , :TM_MODORI");
            sb.AppendLine("  , :MJ_SNTAGYME");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");
            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_RTT", ChangeNulltoDBNull(dto.CdRtt));// 来店通知ID
            command.Add(":CD_KAISYA", ChangeNulltoDBNull(dto.CdKaisya));// 会社コード
            command.Add(":CD_TENPO", ChangeNulltoDBNull(dto.CdTenpo));// 店舗コード
            command.Add(":DT_KENTI", ChangeNulltoDBNull(dto.DtKenti));// 検知日時
            command.Add(":DT_UKETSIKE", ChangeNulltoDBNull(dto.DtUketsike));// 受付日時
            command.Add(":KJ_RIKUSIM", ChangeNulltoDBNull(dto.KjRikusim));// 登録ＮＯ陸支名称
            command.Add(":KB_NOSYASYU", ChangeNulltoDBNull(dto.KbNosyasyu));// 登録ＮＯ車種区分
            command.Add(":CD_NOGYOTAI", ChangeNulltoDBNull(dto.CdNogyotai));// 登録ＮＯ業態コード(表示)
            command.Add(":NO_NOSEIRI", ChangeNulltoDBNull(dto.NoNoseiri));// 登録ＮＯ整理番号
            command.Add(":CD_GCAMERA", ChangeNulltoDBNull(dto.CdGcamera));// ゲートカメラコード
            command.Add(":KB_SYASYU", ChangeNulltoDBNull(dto.KbSyasyu));// 車種区分
            command.Add(":KB_INOUT", ChangeNulltoDBNull(dto.KbInout));// 入出区分
            command.Add(":MJ_VCLPICNM", ChangeNulltoDBNull(dto.MjVclpicnm));// 車両画像ファイル名
            command.Add(":KB_RTT", ChangeNulltoDBNull(dto.KbRtt));// 通知区分
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(dto.CdCstmr));// 顧客ID
            command.Add(":KB_ONAJI", ChangeNulltoDBNull(dto.KbOnaji));// 名義人同一フラグ
            command.Add(":KN_MEIGISEI", ChangeNulltoDBNull(dto.KnMeigisei));// 名義人カナ姓
            command.Add(":KN_MEIGIMEI", ChangeNulltoDBNull(dto.KnMeigimei));// 名義人カナ名
            command.Add(":KJ_MEIGISEI", ChangeNulltoDBNull(dto.KjMeigisei));// 名義人漢字姓
            command.Add(":KJ_MEIGIMEI", ChangeNulltoDBNull(dto.KjMeigimei));// 名義人漢字名
            command.Add(":KN_SIYOSEI", ChangeNulltoDBNull(dto.KnSiyosei));// 使用者カナ姓
            command.Add(":KN_SIYOMEI", ChangeNulltoDBNull(dto.KnSiyomei));// 使用者カナ名
            command.Add(":KJ_SIYOSEI", ChangeNulltoDBNull(dto.KjSiyosei));// 使用者漢字姓
            command.Add(":KJ_SIYOMEI", ChangeNulltoDBNull(dto.KjSiyomei));// 使用者漢字名
            command.Add(":KJ_TANSCMEI", ChangeNulltoDBNull(dto.KjTanscmei));// 担当SC名
            command.Add(":KJ_TANSCPMEI", ChangeNulltoDBNull(dto.KjTanscpmei));// 担当SCペア名
            command.Add(":KJ_KYYOBIT1", ChangeNulltoDBNull(dto.KjKyyobit1));// 顧客予備区分タイトル1
            command.Add(":KJ_KYAYOBI1", ChangeNulltoDBNull(dto.KjKyayobi1));// 顧客予備区分値1
            command.Add(":KJ_KYYOBIT2", ChangeNulltoDBNull(dto.KjKyyobit2));// 顧客予備区分タイトル2
            command.Add(":KJ_KYAYOBI2", ChangeNulltoDBNull(dto.KjKyayobi2));// 顧客予備区分値2
            command.Add(":CD_VCL", ChangeNulltoDBNull(dto.CdVcl));// 車両ID
            command.Add(":MJ_SYASYU", ChangeNulltoDBNull(dto.MjSyasyu));// 車名
            command.Add(":MJ_COLOR", ChangeNulltoDBNull(dto.MjColor));// カラー名称
            command.Add(":DT_SHODO", ChangeNulltoDBNull(dto.DtShodo));// 初度登録日
            command.Add(":MJ_KONYUTENPO", ChangeNulltoDBNull(dto.MjKonyutenpo));// 購入店舗
            command.Add(":FG_NEW", ChangeNulltoDBNull(dto.FgNew));// 新規フラグ
            command.Add(":FG_YOTEI", ChangeNulltoDBNull(dto.FgYotei));// 来店予定有フラグ
            command.Add(":FG_TOHO", ChangeNulltoDBNull(dto.FgToho));// 徒歩来店フラグ
            command.Add(":CD_YOYAKU", ChangeNulltoDBNull(dto.CdYoyaku));// 予約ID
            command.Add(":CD_TODOID", ChangeNulltoDBNull(dto.CdTodoid));// ToDoリストID
            command.Add(":FG_RYUUI", ChangeNulltoDBNull(dto.FgRyuui));// 留意事項有無フラグ
            command.Add(":FG_TOKUBETU", ChangeNulltoDBNull(dto.FgTokubetu));// 特別関係有無フラグ
            command.Add(":FG_TANJYOBI", ChangeNulltoDBNull(dto.FgTanjyobi));// 誕生日フラグ
            command.Add(":FG_EKEA", ChangeNulltoDBNull(dto.FgEkea));// eケア有無フラグ
            command.Add(":CD_UKEST", ChangeNulltoDBNull(dto.CdUkest));// 受付ステータス
            command.Add(":DT_WEL", ChangeNulltoDBNull(dto.DtWel));// お出迎え応答日時
            command.Add(":CD_WELST", ChangeNulltoDBNull(dto.CdWelst));// お出迎えスタッフコード
            command.Add(":MJ_WELST", ChangeNulltoDBNull(dto.MjWelst));// お出迎えスタッフ名称
            command.Add(":CD_UKESYA", ChangeNulltoDBNull(dto.CdUkesya));// 受付ユーザーID
            command.Add(":CD_MOKUTEKI", ChangeNulltoDBNull(dto.CdMokuteki));// 受付時来店目的コード
            command.Add(":MJ_MOKUTEKI", ChangeNulltoDBNull(dto.MjMokuteki));// 受付時来店目的名称
            command.Add(":KB_MATIAZUKARI", ChangeNulltoDBNull(dto.KbMatiazukari));// 受付時待ち預かり区分
            command.Add(":DD_MODORI", ChangeNulltoDBNull(dto.DdModori));// 受付時戻り予定日
            command.Add(":TM_MODORI", ChangeNulltoDBNull(dto.TmModori));// 受付時戻り予定時間
            command.Add(":MJ_SNTAGYME", ChangeNulltoDBNull(dto.MjSntagyme));// 受付時その他ご用命
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));// データ作成日時
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));// テータ更新日時
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));// データ作成ユーザーID
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));// データ更新ユーザーID
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));// データ作成アプリＩＤ
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));// データ更新アプリＩＤ

            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 顧客基本テーブル作成処理
        /// </summary>
        /// <param name="dto">顧客基本テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int MergeTVWL010T(TVWL010TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TVWL010T");
            sb.AppendLine("USING DUAL");
            sb.AppendLine("ON (TVWL010T.CD_CSTMR = :CD_CSTMR)");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("  UPDATE");
            sb.AppendLine("     SET KN_OKYAKUSE   = :KN_OKYAKUSE,");
            sb.AppendLine("         KN_OKYAKUME   = :KN_OKYAKUME,");
            sb.AppendLine("         KJ_OKYAKUSE   = :KJ_OKYAKUSE,");
            sb.AppendLine("         KJ_OKYAKUME   = :KJ_OKYAKUME,");
            sb.AppendLine("         CD_TNTSC   = :CD_TNTSC,");
            sb.AppendLine("         NO_TEL     = :NO_TEL,");
            sb.AppendLine("         DT_KOSIN   = :DT_KOSIN,");
            sb.AppendLine("         CD_KSNSYA  = :CD_KSNSYA,");
            sb.AppendLine("         CD_KSNKINO = :CD_KSNKINO");
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("INSERT (");
            sb.AppendLine("  CD_CSTMR");
            sb.AppendLine("  , CD_DCSTMR");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , KN_OKYAKUSE");
            sb.AppendLine("  , KN_OKYAKUME");
            sb.AppendLine("  , KJ_OKYAKUSE");
            sb.AppendLine("  , KJ_OKYAKUME");
            sb.AppendLine("  , CD_TNTSC");
            sb.AppendLine("  , NO_TEL");
            sb.AppendLine("  , KJ_KYYOBIT1");
            sb.AppendLine("  , KJ_KYAYOBI1");
            sb.AppendLine("  , KJ_KYYOBIT2");
            sb.AppendLine("  , KJ_KYAYOBI2");
            sb.AppendLine("  , CD_KAOTOROKU");
            sb.AppendLine("  , MJ_SKAOIMG");
            sb.AppendLine("  , MJ_LKAOIMG");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_CSTMR");
            sb.AppendLine("  , :CD_DCSTMR");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :KN_OKYAKUSE");
            sb.AppendLine("  , :KN_OKYAKUME");
            sb.AppendLine("  , :KJ_OKYAKUSE");
            sb.AppendLine("  , :KJ_OKYAKUME");
            sb.AppendLine("  , :CD_TNTSC");
            sb.AppendLine("  , :NO_TEL");
            sb.AppendLine("  , :KJ_KYYOBIT1");
            sb.AppendLine("  , :KJ_KYAYOBI1");
            sb.AppendLine("  , :KJ_KYYOBIT2");
            sb.AppendLine("  , :KJ_KYAYOBI2");
            sb.AppendLine("  , :CD_KAOTOROKU");
            sb.AppendLine("  , :MJ_SKAOIMG");
            sb.AppendLine("  , :MJ_LKAOIMG");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");


            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(dto.CdCstmr));        // 顧客ID
            command.Add(":CD_DCSTMR", ChangeNulltoDBNull(dto.CdDcstmr));        // 基幹顧客ID
            command.Add(":CD_KAISYA", ChangeNulltoDBNull(dto.CdKaisya));        // 会社コード
            command.Add(":KN_OKYAKUSE", ChangeNulltoDBNull(dto.KnOkyakuse));        // お客様カナ姓
            command.Add(":KN_OKYAKUME", ChangeNulltoDBNull(dto.KnOkyakume));        // お客様カナ名
            command.Add(":KJ_OKYAKUSE", ChangeNulltoDBNull(dto.KjOkyakuse));        // お客様漢字姓
            command.Add(":KJ_OKYAKUME", ChangeNulltoDBNull(dto.KjOkyakume));        // お客様漢字名
            command.Add(":CD_TNTSC", ChangeNulltoDBNull(dto.CdTntsc));        // 担当SCコード
            command.Add(":NO_TEL", ChangeNulltoDBNull(dto.NoTel));        // 電話番号
            command.Add(":KJ_KYYOBIT1", ChangeNulltoDBNull(dto.KjKyyobit1));        // 顧客予備区分タイトル1
            command.Add(":KJ_KYAYOBI1", ChangeNulltoDBNull(dto.KjKyayobi1));        // 顧客予備区分値1
            command.Add(":KJ_KYYOBIT2", ChangeNulltoDBNull(dto.KjKyyobit2));        // 顧客予備区分タイトル2
            command.Add(":KJ_KYAYOBI2", ChangeNulltoDBNull(dto.KjKyayobi2));        // 顧客予備区分値2
            command.Add(":CD_KAOTOROKU", ChangeNulltoDBNull(dto.CdKaotoroku));        // 顔登録ID
            command.Add(":MJ_SKAOIMG", ChangeNulltoDBNull(dto.MjSkaoimg));        // 顔画像(S)パス
            command.Add(":MJ_LKAOIMG", ChangeNulltoDBNull(dto.MjLkaoimg));        // 顔画像(L)パス
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));        // データ作成日時
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));        // テータ更新日時
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));        // データ作成ユーザーID
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));        // データ更新ユーザーID
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));        // データ作成アプリＩＤ
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));        // データ更新アプリＩＤ
            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 車両基本テーブル作成処理
        /// </summary>
        /// <param name="dto">車両基本テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int MergeTVWL011T(TVWL011TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TVWL011T");
            sb.AppendLine("USING DUAL");
            sb.AppendLine("ON (TVWL011T.CD_VCL = :CD_VCL)");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("  UPDATE");
            sb.AppendLine("     SET MJ_SYAMEI     = :MJ_SYAMEI,");
            sb.AppendLine("         MJ_COLOR      = :MJ_COLOR,");
            sb.AppendLine("         DD_SYOTORO    = :DD_SYOTORO,");
            sb.AppendLine("         MJ_KONYUTENPO = :MJ_KONYUTENPO,");
            sb.AppendLine("         DT_KOSIN      = :DT_KOSIN,");
            sb.AppendLine("         CD_KSNSYA     = :CD_KSNSYA,");
            sb.AppendLine("         CD_KSNKINO    = :CD_KSNKINO");
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("INSERT (");
            sb.AppendLine("  CD_VCL");
            sb.AppendLine("  , CD_CSTMR");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_NORIKUSI");
            sb.AppendLine("  , KJ_RIKUSIM");
            sb.AppendLine("  , KB_NOSYASYU");
            sb.AppendLine("  , CD_NOGYOTAI");
            sb.AppendLine("  , CD_NOGYOTAID");
            sb.AppendLine("  , NO_NOSEIRI");
            sb.AppendLine("  , MJ_SYAMEI");
            sb.AppendLine("  , MJ_COLOR");
            sb.AppendLine("  , DD_SYOTORO");
            sb.AppendLine("  , MJ_KONYUTENPO");
            sb.AppendLine("  , KJ_MEIGIME1");
            sb.AppendLine("  , KJ_MEIGIME2");
            sb.AppendLine("  , MJ_SIYOSYA");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_VCL");
            sb.AppendLine("  , :CD_CSTMR");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :CD_NORIKUSI");
            sb.AppendLine("  , :KJ_RIKUSIM");
            sb.AppendLine("  , :KB_NOSYASYU");
            sb.AppendLine("  , :CD_NOGYOTAI");
            sb.AppendLine("  , :CD_NOGYOTAID");
            sb.AppendLine("  , :NO_NOSEIRI");
            sb.AppendLine("  , :MJ_SYAMEI");
            sb.AppendLine("  , :MJ_COLOR");
            sb.AppendLine("  , :DD_SYOTORO");
            sb.AppendLine("  , :MJ_KONYUTENPO");
            sb.AppendLine("  , :KJ_MEIGIME1");
            sb.AppendLine("  , :KJ_MEIGIME2");
            sb.AppendLine("  , :MJ_SIYOSYA");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_VCL", ChangeNulltoDBNull(dto.CdVcl));        // 車両ID
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(dto.CdCstmr));        // 顧客ID
            command.Add(":CD_KAISYA", ChangeNulltoDBNull(dto.CdKaisya));        // 会社コード
            command.Add(":CD_NORIKUSI", ChangeNulltoDBNull(dto.CdNorikusi));        // 登録ＮＯ陸支コード
            command.Add(":KJ_RIKUSIM", ChangeNulltoDBNull(dto.KjRikusim));        // 登録ＮＯ陸支名称
            command.Add(":KB_NOSYASYU", ChangeNulltoDBNull(dto.KbNosyasyu));        // 登録ＮＯ車種区分
            command.Add(":CD_NOGYOTAI", ChangeNulltoDBNull(dto.CdNogyotai));        // 登録ＮＯ業態コード
            command.Add(":CD_NOGYOTAID", ChangeNulltoDBNull(dto.CdNogyotaid));        // 登録ＮＯ業態コード(表示)
            command.Add(":NO_NOSEIRI", ChangeNulltoDBNull(dto.NoNoseiri));        // 登録ＮＯ整理番号
            command.Add(":MJ_SYAMEI", ChangeNulltoDBNull(dto.MjSyamei));        // 車名
            command.Add(":MJ_COLOR", ChangeNulltoDBNull(dto.MjColor));        // カラー名称
            command.Add(":DD_SYOTORO", ChangeNulltoDBNull(dto.DdSyotoro));        // 初度登録年月日
            command.Add(":MJ_KONYUTENPO", ChangeNulltoDBNull(dto.MjKonyutenpo));        // 購入店舗
            command.Add(":KJ_MEIGIME1", ChangeNulltoDBNull(dto.KjMeigime1));        // 名義人名漢字１
            command.Add(":KJ_MEIGIME2", ChangeNulltoDBNull(dto.KjMeigime2));        // 名義人名漢字2
            command.Add(":MJ_SIYOSYA", ChangeNulltoDBNull(dto.MjSiyosya));        // 使用者名
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));        // データ作成日時
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));        // テータ更新日時
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));        // データ作成ユーザーID
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));        // データ更新ユーザーID
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));        // データ作成アプリＩＤ
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));        // データ更新アプリＩＤ

            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知_eケアテーブル作成処理
        /// </summary>
        /// <param name="dto">来店通知_顧客テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int InsertTVWL205T(TVWL205TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL205T(");
            sb.AppendLine("  CD_RTT");
            sb.AppendLine("  , CD_ECARE");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , MJ_MEISYO");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("  :CD_RTT");
            sb.AppendLine("  , :CD_ECARE");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :CD_TENPO");
            sb.AppendLine("  , :MJ_MEISYO");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_RTT", dto.CdRtt);
            command.Add(":CD_ECARE", dto.CdEcare);
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_TENPO", dto.CdTenpo);
            command.Add(":MJ_MEISYO", dto.MjMeisyo);
            command.Add(":DT_SAKUSEI", dto.DtSakusei);
            command.Add(":DT_KOSIN", dto.DtKosin);
            command.Add(":CD_SKSISYA", dto.CdSksisya);
            command.Add(":CD_KSNSYA", dto.CdKsnsya);
            command.Add(":CD_SKSIKINO", dto.CdSksikino);
            command.Add(":CD_KSNKINO", dto.CdKsnkino);

            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// スタッフ情報を取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="CdSyain">社員コード</param>
        /// <returns>スタッフ情報</returns>
        public DataTable GetMailAddress(string CdKaisya, string CdTenpo, string CdSyain)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  CD_KAISYA");
            sql.AppendLine("  , CD_TENPO");
            sql.AppendLine("  , CD_SYAIN");
            sql.AppendLine("  , MJ_MAIL");
            sql.AppendLine("  , CD_PEASYAIN");
            sql.AppendLine("  , DT_SAKUSEI");
            sql.AppendLine("  , DT_KOSIN");
            sql.AppendLine("  , CD_SKSISYA");
            sql.AppendLine("  , CD_KSNSYA");
            sql.AppendLine("  , CD_SKSIKINO");
            sql.AppendLine("  , CD_KSNKINO");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL222M");
            sql.AppendLine("WHERE");
            sql.AppendLine("  CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  and CD_TENPO = :CD_TENPO");
            sql.AppendLine("  and CD_SYAIN = :CD_SYAIN");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_KAISYA", ChangeNulltoDBNull(CdKaisya));
            command.Add(":CD_TENPO", ChangeNulltoDBNull(CdTenpo));
            command.Add(":CD_SYAIN", ChangeNulltoDBNull(CdSyain));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// nullをDBNullに変換して返す
        /// </summary>
        /// <param name="value">object</param>
        /// <returns>object</returns>
        private object ChangeNulltoDBNull(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }
            return value;
        }

        #endregion
    }
}
