using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Globalization;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L0DbAccess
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
        public NotifyVisitRepository(BaseDbAccessContext context)
            : base(context)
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

            if (tx != null)
            {
                command.Transaction = tx;
            }

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL225T(");
            sb.AppendLine("    CD_HANBAITEN");
            sb.AppendLine("  , CD_RTT");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , DT_KENTI");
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
            sb.AppendLine("  , KN_OKYAKUSE");
            sb.AppendLine("  , KN_OKYAKUME");
            sb.AppendLine("  , KJ_OKYAKUM");
            sb.AppendLine("  , KN_SIYOSEI");
            sb.AppendLine("  , KN_SIYOMEI");
            sb.AppendLine("  , KJ_SIYOM");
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
            sb.AppendLine("  , FG_YOYAKU");
            sb.AppendLine("  , MJ_RTMOKUTEKI");
            sb.AppendLine("  , CD_TODOID");
            sb.AppendLine("  , FG_RYUUI");
            sb.AppendLine("  , FG_TOKUBETU");
            sb.AppendLine("  , FG_TANJYOBI");
            sb.AppendLine("  , FG_EKEA");
            sb.AppendLine("  , CD_UKEST");
            sb.AppendLine("  , MJ_SNTAGYME");
            sb.AppendLine("  , FG_SRAITEN");
            sb.AppendLine("  , DT_ZRAITEN");
            sb.AppendLine("  , FG_RUIJIYOYAKU");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine("  , CD_UMOKUTEKI");
            sb.AppendLine("  , MJ_UMOKUTEKI");
            sb.AppendLine("  , KB_UMATIGAISYUTU");
            sb.AppendLine("  , DD_UMODORI");
            sb.AppendLine("  , TM_UMODORI");
            sb.AppendLine("  , DD_SGYOED");
            sb.AppendLine("  , TM_SGYOED");
            sb.AppendLine("  , NO_WASH");
            sb.AppendLine("  , KB_WASHMOTO");
            sb.AppendLine("  , MJ_MEM");
            sb.AppendLine("  , DD_MIRAIYOTEI");
            sb.AppendLine("  , TM_MIRAIYOTEI");
            sb.AppendLine("  , MJ_MIRAIYOTEI");
            sb.AppendLine("  , FG_KYUKEIGAISYUTU");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("    :CD_HANBAITEN");
            sb.AppendLine("  , :CD_RTT");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :CD_TENPO");
            sb.AppendLine("  , :DT_KENTI");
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
            sb.AppendLine("  , :KN_OKYAKUSE");
            sb.AppendLine("  , :KN_OKYAKUME");
            sb.AppendLine("  , :KJ_OKYAKUM");
            sb.AppendLine("  , :KN_SIYOSEI");
            sb.AppendLine("  , :KN_SIYOMEI");
            sb.AppendLine("  , :KJ_SIYOM");
            sb.AppendLine("  , :KJ_TANSCMEI");
            sb.AppendLine("  , :KJ_TANSCPMEI");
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
            sb.AppendLine("  , :FG_YOYAKU");
            sb.AppendLine("  , :MJ_RTMOKUTEKI");
            sb.AppendLine("  , :CD_TODOID");
            sb.AppendLine("  , :FG_RYUUI");
            sb.AppendLine("  , :FG_TOKUBETU");
            sb.AppendLine("  , :FG_TANJYOBI");
            sb.AppendLine("  , :FG_EKEA");
            sb.AppendLine("  , :CD_UKEST");
            sb.AppendLine("  , :MJ_SNTAGYME");
            sb.AppendLine("  , :FG_SRAITEN");
            sb.AppendLine("  , :DT_ZRAITEN");
            sb.AppendLine("  , :FG_RUIJIYOYAKU");
            sb.AppendLine("  , SYSDATE");
            sb.AppendLine("  , SYSDATE");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine("  , :CD_UMOKUTEKI");
            sb.AppendLine("  , :MJ_UMOKUTEKI");
            sb.AppendLine("  , :KB_UMATIGAISYUTU");
            sb.AppendLine("  , :DD_UMODORI");
            sb.AppendLine("  , :TM_UMODORI");
            sb.AppendLine("  , :DD_SGYOED");
            sb.AppendLine("  , :TM_SGYOED");
            sb.AppendLine("  , :NO_WASH");
            sb.AppendLine("  , :KB_WASHMOTO");
            sb.AppendLine("  , :MJ_MEM");
            sb.AppendLine("  , :DD_MIRAIYOTEI");
            sb.AppendLine("  , :TM_MIRAIYOTEI");
            sb.AppendLine("  , :MJ_MIRAIYOTEI");
            sb.AppendLine("  , :FG_KYUKEIGAISYUTU");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", ChangeNulltoDBNull(this.HanbaitenCd));// 販売店コード
            command.Add(":CD_RTT", ChangeNulltoDBNull(dto.CdRtt));// 来店通知ID
            command.Add(":CD_KAISYA", ChangeNulltoDBNull(dto.CdKaisya));// 会社コード
            command.Add(":CD_TENPO", ChangeNulltoDBNull(dto.CdTenpo));// 店舗コード
            command.Add(":DT_KENTI", ChangeNulltoDBNull(dto.DtKenti));// 検知日時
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
            command.Add(":KB_ONAJI", ChangeNulltoDBNull(dto.KbOnaji));// お客様名同一フラグ
            command.Add(":KN_OKYAKUSE", ChangeNulltoDBNull(dto.KnOkyakuse));// お客様カナ姓
            command.Add(":KN_OKYAKUME", ChangeNulltoDBNull(dto.KnOkyakume));// お客様カナ名
            command.Add(":KJ_OKYAKUM", ChangeNulltoDBNull(dto.KjOkyakum));// お客さま名漢字
            command.Add(":KN_SIYOSEI", ChangeNulltoDBNull(dto.KnSiyosei));// 使用者名カナ姓
            command.Add(":KN_SIYOMEI", ChangeNulltoDBNull(dto.KnSiyomei));// 使用者名カナ名
            command.Add(":KJ_SIYOM", ChangeNulltoDBNull(dto.KjSiyom));// 使用者名漢字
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
            command.Add(":MJ_KONYUTENPO", ChangeNulltoDBNull(dto.MjKonyutenpo));// 購入店舗名
            command.Add(":FG_NEW", ChangeNulltoDBNull(dto.FgNew));// 新規フラグ
            command.Add(":FG_YOTEI", ChangeNulltoDBNull(dto.FgYotei));// 来店予定有フラグ
            command.Add(":FG_TOHO", ChangeNulltoDBNull(dto.FgToho));// 徒歩来店フラグ
            command.Add(":CD_YOYAKU", ChangeNulltoDBNull(dto.CdYoyaku));// 予約ID
            command.Add(":FG_YOYAKU", ChangeNulltoDBNull(dto.FgYoyaku));// 複数予約フラグ
            command.Add(":MJ_RTMOKUTEKI", ChangeNulltoDBNull(dto.MjRtmokuteki));// 来店通知来店目的名称
            command.Add(":CD_TODOID", ChangeNulltoDBNull(dto.CdTodoid));// ToDoリストID
            command.Add(":FG_RYUUI", ChangeNulltoDBNull(dto.FgRyuui));// 留意事項有無フラグ
            command.Add(":FG_TOKUBETU", ChangeNulltoDBNull(dto.FgTokubetu));// 特別関係有無フラグ
            command.Add(":FG_TANJYOBI", ChangeNulltoDBNull(dto.FgTanjyobi));// 誕生日フラグ
            command.Add(":FG_EKEA", ChangeNulltoDBNull(dto.FgEkea));// eケア有無フラグ
            command.Add(":CD_UKEST", ChangeNulltoDBNull(dto.CdUkest));// 受付ステータス
            command.Add(":MJ_SNTAGYME", ChangeNulltoDBNull(dto.MjSntagyme));// 受付時その他ご用命
            command.Add(":FG_SRAITEN", ChangeNulltoDBNull(dto.FgSraiten));// 再来店フラグ
            command.Add(":DT_ZRAITEN", ChangeNulltoDBNull(dto.DtZraiten));// 前回来店日時
            command.Add(":FG_RUIJIYOYAKU", ChangeNulltoDBNull(dto.FgRuijiyoyaku));// 類似予約有無フラグ
            command.Add(":DD_SGYOED", ChangeNulltoDBNull(dto.DdSgyoed));// 作業終了年月日
            command.Add(":TM_SGYOED", ChangeNulltoDBNull(dto.TmSgyoed));// 作業終了時間
            command.Add(":CD_UMOKUTEKI", ChangeNulltoDBNull(dto.CdUmokuteki));// 受付時来店目的コード
            command.Add(":MJ_UMOKUTEKI", ChangeNulltoDBNull(dto.MjUmokuteki));// 受付時来店目的名称
            command.Add(":KB_UMATIGAISYUTU", ChangeNulltoDBNull(dto.KbUmatigaisyutu));// 受付時待ち外出区分
            command.Add(":FG_KYUKEIGAISYUTU", ChangeNulltoDBNull(dto.FgKyukeigaisyutu));// 休憩外出フラグ
            command.Add(":DD_UMODORI", ChangeNulltoDBNull(dto.DdUmodori));// 受付時戻り予定日
            command.Add(":TM_UMODORI", ChangeNulltoDBNull(dto.TmUmodori));// 受付時戻り予定時間
            command.Add(":NO_WASH", ChangeNulltoDBNull(dto.NoWash));// 洗車No
            command.Add(":KB_WASHMOTO", ChangeNulltoDBNull(dto.KbUmatigaisyutu));// 洗車予約取得元区分
            command.Add(":MJ_MEM", ChangeNulltoDBNull(dto.MjMem));// メモ
            command.Add(":DD_MIRAIYOTEI", ChangeNulltoDBNull(dto.DdMiraiyotei));// 未来来店予定日
            command.Add(":TM_MIRAIYOTEI", ChangeNulltoDBNull(dto.TmMiraiyotei));// 未来来店予定時
            command.Add(":MJ_MIRAIYOTEI", ChangeNulltoDBNull(dto.MjMiraiyotei));// 未来来店予定目的
            command.Add(":CD_SKSISYA", this.ProgramId);// データ作成ユーザーID
            command.Add(":CD_KSNSYA", this.ProgramId);// データ更新ユーザーID
            command.Add(":CD_SKSIKINO", this.ProgramId);// データ作成アプリＩＤ
            command.Add(":CD_KSNKINO", this.ProgramId);// データ更新アプリＩＤ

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
            sb.AppendLine("ON (TVWL010T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("    AND TVWL010T.CD_CSTMR = :CD_CSTMR)");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("  UPDATE");
            sb.AppendLine("SET");
            sb.AppendLine("   KN_OKYAKUSE = :KN_OKYAKUSE");
            sb.AppendLine("  , KN_OKYAKUME = :KN_OKYAKUME");
            sb.AppendLine("  , KJ_OKYAKUM = :KJ_OKYAKUM");
            sb.AppendLine("  , CD_STAFFTEN = :CD_STAFFTEN");
            sb.AppendLine("  , CD_STAFF = :CD_STAFF");
            sb.AppendLine("  , NO_TEL = :NO_TEL");
            sb.AppendLine("  , NO_KEITAI = :NO_KEITAI");
            sb.AppendLine("  , KB_SEX = :KB_SEX");
            sb.AppendLine("  , KJ_KYYOBIT1 = :KJ_KYYOBIT1");
            sb.AppendLine("  , KJ_KYAYOBI1 = :KJ_KYAYOBI1");
            sb.AppendLine("  , KJ_KYYOBIT2 = :KJ_KYYOBIT2");
            sb.AppendLine("  , KJ_KYAYOBI2 = :KJ_KYAYOBI2");
            sb.AppendLine("  , DT_KOSIN = :DT_KOSIN");
            sb.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
            sb.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
            sb.AppendLine("  , CD_DCSTMR = :CD_DCSTMR");
            sb.AppendLine("  , KB_TEMP = :KB_TEMP");
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("INSERT");
            sb.AppendLine("(");
            sb.AppendLine("    CD_HANBAITEN");
            sb.AppendLine("  , CD_CSTMR");
            sb.AppendLine("  , CD_DCSTMR");
            sb.AppendLine("  , CD_KAISYA");
            sb.AppendLine("  , KN_OKYAKUSE");
            sb.AppendLine("  , KN_OKYAKUME");
            sb.AppendLine("  , KJ_OKYAKUM");
            sb.AppendLine("  , CD_STAFFTEN");
            sb.AppendLine("  , CD_STAFF");
            sb.AppendLine("  , NO_TEL");
            sb.AppendLine("  , NO_KEITAI");
            sb.AppendLine("  , KB_SEX");
            sb.AppendLine("  , KJ_KYYOBIT1");
            sb.AppendLine("  , KJ_KYAYOBI1");
            sb.AppendLine("  , KJ_KYYOBIT2");
            sb.AppendLine("  , KJ_KYAYOBI2");
            sb.AppendLine("  , CD_KAOTOROKU");
            sb.AppendLine("  , MJ_SKAOIMG");
            sb.AppendLine("  , MJ_LKAOIMG");
            sb.AppendLine("  , MJ_RTMEMO");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine("  , KB_TEMP");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("    :CD_HANBAITEN");
            sb.AppendLine("  , :CD_CSTMR");
            sb.AppendLine("  , :CD_DCSTMR");
            sb.AppendLine("  , :CD_KAISYA");
            sb.AppendLine("  , :KN_OKYAKUSE");
            sb.AppendLine("  , :KN_OKYAKUME");
            sb.AppendLine("  , :KJ_OKYAKUM");
            sb.AppendLine("  , :CD_STAFFTEN");
            sb.AppendLine("  , :CD_STAFF");
            sb.AppendLine("  , :NO_TEL");
            sb.AppendLine("  , :NO_KEITAI");
            sb.AppendLine("  , :KB_SEX");
            sb.AppendLine("  , :KJ_KYYOBIT1");
            sb.AppendLine("  , :KJ_KYAYOBI1");
            sb.AppendLine("  , :KJ_KYYOBIT2");
            sb.AppendLine("  , :KJ_KYAYOBI2");
            sb.AppendLine("  , :CD_KAOTOROKU");
            sb.AppendLine("  , :MJ_SKAOIMG");
            sb.AppendLine("  , :MJ_LKAOIMG");
            sb.AppendLine("  , :MJ_RTMEMO");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine("  , :KB_TEMP");
            sb.AppendLine(")");



            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", ChangeNulltoDBNull(this.HanbaitenCd)); // 販売店コード 
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(dto.CdCstmr));        // 顧客ID 
            command.Add(":CD_DCSTMR", ChangeNulltoDBNull(dto.CdDcstmr));        // 基幹顧客ID 
            command.Add(":CD_KAISYA", ChangeNulltoDBNull(dto.CdKaisya));        // 会社コード 
            command.Add(":KN_OKYAKUSE", ChangeNulltoDBNull(dto.KnOkyakuse));        // お客様カナ姓 
            command.Add(":KN_OKYAKUME", ChangeNulltoDBNull(dto.KnOkyakume));        // お客様カナ名 
            command.Add(":KJ_OKYAKUM", ChangeNulltoDBNull(dto.KjOkyakum));        // お客さま名漢字 
            command.Add(":CD_STAFFTEN", ChangeNulltoDBNull(dto.CdStafften));        // 担当店舗コード 
            command.Add(":CD_STAFF", ChangeNulltoDBNull(dto.CdStaff));        // 担当スタッフコード 
            command.Add(":NO_TEL", ChangeNulltoDBNull(dto.NoTel));        // 電話番号 
            command.Add(":NO_KEITAI", ChangeNulltoDBNull(dto.NoKeitai));        // 携帯電話番号 
            command.Add(":KB_SEX", ChangeNulltoDBNull(dto.KbSex));        // 性別 
            command.Add(":KJ_KYYOBIT1", ChangeNulltoDBNull(dto.KjKyyobit1));        // 顧客予備区分タイトル1 
            command.Add(":KJ_KYAYOBI1", ChangeNulltoDBNull(dto.KjKyayobi1));        // 顧客予備区分値1 
            command.Add(":KJ_KYYOBIT2", ChangeNulltoDBNull(dto.KjKyyobit2));        // 顧客予備区分タイトル2 
            command.Add(":KJ_KYAYOBI2", ChangeNulltoDBNull(dto.KjKyayobi2));        // 顧客予備区分値2 
            command.Add(":CD_KAOTOROKU", ChangeNulltoDBNull(dto.CdKaotoroku));        // 顔登録ID 
            command.Add(":MJ_SKAOIMG", ChangeNulltoDBNull(dto.MjSkaoimg));        // 顔画像(S)パス 
            command.Add(":MJ_LKAOIMG", ChangeNulltoDBNull(dto.MjLkaoimg));        // 顔画像(L)パス 
            command.Add(":MJ_RTMEMO", ChangeNulltoDBNull(dto.MjRtmemo));        // 来店者メモ 
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));        // データ作成日時 
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));        // テータ更新日時 
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));        // データ作成ユーザーID 
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));        // データ更新ユーザーID 
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));        // データ作成アプリＩＤ 
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));        // データ更新アプリＩＤ 
            if (!string.IsNullOrEmpty(dto.KbTemp))
            {
                command.Add(":KB_TEMP", dto.KbTemp);        // 仮フラグ
            }
            else
            {
                command.Add(":KB_TEMP", L0Constant.TVWL101TConst.KB_TEMP.DEFAULT);        // 仮フラグ

            }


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
            sb.AppendLine("ON (TVWL011T.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("    AND TVWL011T.CD_VCL = :CD_VCL)");
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("  UPDATE");
            sb.AppendLine("SET");
            sb.AppendLine("   MJ_SYAMEI = :MJ_SYAMEI");
            sb.AppendLine("  , MJ_COLOR = :MJ_COLOR");
            sb.AppendLine("  , DD_SYOTORO = :DD_SYOTORO");
            sb.AppendLine("  , CD_HANKAISY = :CD_HANKAISY");
            sb.AppendLine("  , CD_HANTENPO = :CD_HANTENPO");
            sb.AppendLine("  , MJ_FRAMEKAT = :MJ_FRAMEKAT");
            sb.AppendLine("  , NO_FRAME = :NO_FRAME");
            sb.AppendLine("  , DT_KOSIN = :DT_KOSIN");
            sb.AppendLine("  , CD_KSNSYA = :CD_KSNSYA");
            sb.AppendLine("  , CD_KSNKINO = :CD_KSNKINO");
            sb.AppendLine("  , KB_SYRYSKBT = :KB_SYRYSKBT");
            sb.AppendLine("  , CD_NORIKUSI = :CD_NORIKUSI");
            sb.AppendLine("  , KB_TEMP = :KB_TEMP");
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("INSERT (");
            sb.AppendLine("    CD_HANBAITEN");
            sb.AppendLine("  , CD_VCL");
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
            sb.AppendLine("  , CD_HANKAISY");
            sb.AppendLine("  , CD_HANTENPO");
            sb.AppendLine("  , MJ_FRAMEKAT");
            sb.AppendLine("  , NO_FRAME");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine("  , KB_SYUTOKU");
            sb.AppendLine("  , KB_SYRYSKBT");
            sb.AppendLine("  , KB_TEMP");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("    :CD_HANBAITEN");
            sb.AppendLine("  , :CD_VCL");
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
            sb.AppendLine("  , :CD_HANKAISY");
            sb.AppendLine("  , :CD_HANTENPO");
            sb.AppendLine("  , :MJ_FRAMEKAT");
            sb.AppendLine("  , :NO_FRAME");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine("  , :KB_SYUTOKU");
            sb.AppendLine("  , :KB_SYRYSKBT");
            sb.AppendLine("  , :KB_TEMP");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", ChangeNulltoDBNull(this.HanbaitenCd)); // 販売店コード 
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
            command.Add(":CD_HANKAISY", ChangeNulltoDBNull(dto.CdHankaisy));        // 販売会社 
            command.Add(":CD_HANTENPO", ChangeNulltoDBNull(dto.CdHantenpo));        // 販売店舗コード 
            command.Add(":MJ_FRAMEKAT", ChangeNulltoDBNull(dto.MjFramekat));        // フレーム型式 
            command.Add(":KB_SYRYSKBT", ChangeNulltoDBNull(dto.KbSyryskbt));        // 車両識別区分 

            if (!string.IsNullOrEmpty(dto.NoFrame))
            {
                dto.NoFrame = dto.NoFrame.PadLeft(9, ' ');
            }
            command.Add(":NO_FRAME", ChangeNulltoDBNull(dto.NoFrame));        // フレームＮＯ 
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));        // データ作成日時 
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));        // テータ更新日時 
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));        // データ作成ユーザーID 
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));        // データ更新ユーザーID 
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));        // データ作成アプリＩＤ 
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));        // データ更新アプリＩＤ 
            command.Add(":KB_SYUTOKU", ChangeNulltoDBNull(dto.KbSyutoku));        // データ取得先区分 
            if (!string.IsNullOrEmpty(dto.KbTemp))
            {
                command.Add(":KB_TEMP", dto.KbTemp);        // 仮フラグ
            }
            else
            {
                command.Add(":KB_TEMP", L0Constant.TVWL101TConst.KB_TEMP.DEFAULT);        // 仮フラグ

            }

            return this.ExecuteNonQuery(command);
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

        /// <summary>
        /// お客様名同一フラグ判定
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        public decimal GetCdkanrencstmr(decimal CdVcl, decimal CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(" SELECT CD_KANRENCSTMR ");
            sb.AppendLine(" FROM");
            sb.AppendLine("   TVWL013T ");
            sb.AppendLine(" WHERE");
            sb.AppendLine("       CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("   AND CD_VCL = :CD_VCL ");
            sb.AppendLine("   AND CD_CSTMR = :CD_CSTMR ");
            sb.AppendLine("   AND KB_ZOKUGARA = '0' ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", ChangeNulltoDBNull(CdVcl));
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(CdCstmr));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 0)
            {
                return 0;
            }
            else
            {
                return Convert.ToDecimal(dt.Rows[0]["CD_KANRENCSTMR"]);
            }
        }

        /// <summary>
        /// 複製先予約を取得
        /// </summary>
        /// <param name="CdYoyaku">予約ID</param>
        /// <returns></returns>
        public DataTable GetCopyReservation(decimal CdYoyaku)
        {
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.Append("SELECT ");
            sb.Append("    CD_YOYAKU ");
            sb.Append("    , CD_KAISYA ");
            sb.Append("    , CD_TENPO ");
            sb.Append("    , DT_YOYAKU ");
            sb.Append("    , TM_YOTEI ");
            sb.Append("    , CD_NORIKUSI ");
            sb.Append("    , KJ_RIKUSIM ");
            sb.Append("    , KB_NOSYASYU ");
            sb.Append("    , CD_NOGYOTAI ");
            sb.Append("    , CD_NOGYOTAID ");
            sb.Append("    , NO_NOSEIRI ");
            sb.Append("    , CD_VCL ");
            sb.Append("    , CD_CSTMR ");
            sb.Append("    , CD_RTT ");
            sb.Append("    , CD_ORIGYOYAKU ");
            sb.Append("    , KB_COPY ");
            sb.Append("    , KB_TEMP ");
            sb.Append("FROM ");
            sb.Append("    TVWL101T ");
            sb.Append("WHERE ");
            sb.Append("    CD_HANBAITEN = :CD_HANBAITEN ");
            sb.Append("    AND CD_ORIGYOYAKU = :CD_ORIGYOYAKU ");
            sb.Append("    AND KB_COPY = :COPY ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_ORIGYOYAKU",CdYoyaku);
            command.Add(":COPY", L0Constant.TVWL101TConst.KB_COPY.COPY);

            // 実行
            this.Fill(dt, command);

            return dt;
        }


        /// <summary>
        /// 使用者名取得
        /// </summary>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        public DataTable GetSiyosyaMe(decimal CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(" SELECT KN_OKYAKUSE ");
            sb.AppendLine("      , KN_OKYAKUME ");
            sb.AppendLine("      , KJ_OKYAKUM ");
            sb.AppendLine(" FROM");
            sb.AppendLine("   TVWL010T ");
            sb.AppendLine(" WHERE");
            sb.AppendLine("   CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("   AND CD_CSTMR = :CD_CSTMR ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(CdCstmr));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// スタッフ名取得
        /// </summary>
        /// <param name="CdStaff">担当スタッフコード</param>
        /// <returns></returns>
        public string GetStaffMe(string kaisyaCd, string tenpoCd, string CdStaff)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(" SELECT KJ_SYAINMEI ");
            sb.AppendLine(" FROM");
            sb.AppendLine("   TVWL224V ");
            sb.AppendLine(" WHERE");
            sb.AppendLine("   CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA ");
            //sb.AppendLine("  AND CD_TENPO = :CD_TENPO ");
            sb.AppendLine("  AND CD_SYAIN = :CD_SYAIN ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            //command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_SYAIN", ChangeNulltoDBNull(CdStaff));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 0)
            {
                return "";
            }
            else
            {
                return dt.Rows[0]["KJ_SYAINMEI"].ToString();
            }
        }

        /// <summary>
        /// スタッフ名取得
        /// </summary>
        /// <param name="CdStaff">担当スタッフコード</param>
        /// <returns></returns>
        public string GetPStaffMe(string kaisyaCd, string tenpoCd, string CdStaff)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("  T2.KJ_SYAINMEI");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL224V T1");
            sb.AppendLine("  INNER JOIN TVWL224V T2");
            sb.AppendLine("    ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
            sb.AppendLine("    AND T1.CD_PEASYAIN = T2.CD_SYAIN");
            sb.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA");
            //sb.AppendLine("    AND T1.CD_TENPO = T2.CD_TENPO");
            sb.AppendLine("WHERE T1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("    AND T1.CD_SYAIN = :CD_SYAIN");
            sb.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA");
            //sb.AppendLine("    AND T1.CD_TENPO = :CD_TENPO");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            //command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_SYAIN", ChangeNulltoDBNull(CdStaff));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 0)
            {
                return "";
            }
            else
            {
                return dt.Rows[0]["KJ_SYAINMEI"].ToString();
            }
        }

        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        public string GetFgRyuui(string kaisyaCd, string tenpoCd, decimal CdVcl, decimal CdCstmr,string[] CdKotei)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(" SELECT LISTAGG(MJ_RYUUI,',') WITHIN GROUP(order by CD_RYUI) MJ_RYUUI ");
            sb.AppendLine(" FROM");
            sb.AppendLine("   TVWL012T ");
            sb.AppendLine(" WHERE");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("  AND CD_VCL = :CD_VCL ");
            sb.AppendLine("  AND CD_CSTMR = :CD_CSTMR ");
            sb.AppendLine("  AND CD_KAISYA = :CD_KAISYA ");
            //sb.AppendLine("  AND CD_TENPO = :CD_TENPO ");
            if (CdKotei != null && CdKotei.Length > 0)
            {
                sb.AppendLine("  AND CD_KOTEI IN('" + string.Join("','", CdKotei) + "')");
            }
            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL",  ChangeNulltoDBNull(CdVcl));
            command.Add(":CD_CSTMR",  ChangeNulltoDBNull(CdCstmr));
            command.Add(":CD_KAISYA", kaisyaCd);
            //command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if(dt.Rows.Count == 0){
                return "";
            }else{
                return dt.Rows[0]["MJ_RYUUI"].ToString();
            }
        }

        /// <summary>
        /// 購入店舗名
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <returns></returns>
        public string GetMjKonyutenpo(decimal CdVcl, decimal CdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("     SELECT M201.KJ_TENTANMS ");
            sb.AppendLine("      FROM");
            sb.AppendLine("           TVWL011T T011 ");
            sb.AppendLine(" LEFT JOIN TBV0200M M200 ");
            sb.AppendLine("        ON ");
            sb.AppendLine("           T011.CD_HANBAITEN = M200.CD_HANBAITEN ");
            sb.AppendLine("       AND T011.CD_KAISYA = M200.CD_KAISYA ");
            sb.AppendLine("       AND T011.CD_HANKAISY = M200.CD_HANBAITN ");
            sb.AppendLine(" LEFT JOIN TBV0201M M201 ");
            sb.AppendLine("        ON ");
            sb.AppendLine("           M201.CD_HANBAITEN = M200.CD_HANBAITEN ");
            sb.AppendLine("       AND M201.CD_KAISYA = M200.CD_KAISYA ");
            sb.AppendLine("       AND M201.CD_TENPO = T011.CD_HANTENPO ");
            sb.AppendLine("     WHERE ");
            sb.AppendLine("           T011.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("       AND T011.CD_VCL = :CD_VCL ");
            sb.AppendLine("       AND T011.CD_CSTMR = :CD_CSTMR ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL",  ChangeNulltoDBNull(CdVcl));
            command.Add(":CD_CSTMR",  ChangeNulltoDBNull(CdCstmr));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 0)
            {
                return "";
            }
            else
            {
                return dt.Rows[0]["KJ_TENTANMS"].ToString();
            }
        }

        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="CdDcstmr">基幹顧客ID</param>
        /// <returns></returns>
        public string GetFgTanjyobi(string kaisyaCd, string CdDcstmr) {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine(" SELECT T2.CD_KAISYA ");
            sb.AppendLine("      , T2.DD_SEINEN ");
            sb.AppendLine("   FROM  ");
            sb.AppendLine(" ( ");
            //sb.AppendLine("     SELECT T1.CD_KAISYA ");
            //sb.AppendLine("          , T1.DD_SEINEN ");
            //sb.AppendLine("       FROM TBAZ016M@AI21J T1 ");
            //sb.AppendLine("      WHERE T1.CD_KAISYA = :CD_KAISYA ");
            //sb.AppendLine("        AND T1.CD_OKYAKU = :CD_OKYAKU ");
            //sb.AppendLine("        AND TRIM(T1.DD_SEINEN) IS NOT NULL ");
            //sb.AppendLine("        AND T1.DD_SEINEN != '00000000' ");
            //sb.AppendLine("     UNION ALL ");
            //sb.AppendLine("     SELECT T1.CD_KAISYA ");
            //sb.AppendLine("          , T1.DD_SEINEN ");
            //sb.AppendLine("       FROM TBTEC10G@AI21J T1 ");
            //sb.AppendLine("      WHERE T1.CD_KAISYA = :CD_KAISYA ");
            //sb.AppendLine("        AND T1.CD_OKYAKU = :CD_OKYAKU ");
            //sb.AppendLine("        AND TRIM(T1.DD_SEINEN) IS NOT NULL ");
            //sb.AppendLine("        AND T1.DD_SEINEN != '00000000' ");
            //sb.AppendLine("     UNION ALL ");
            sb.AppendLine("     SELECT T1.CD_HANBAITEN ");
            sb.AppendLine("          , T1.CD_KAISYA ");
            sb.AppendLine("          , T1.DD_SEINEN ");
            sb.AppendLine("       FROM TBAZ001M T1 ");
            sb.AppendLine("      WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("        AND T1.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("        AND T1.CD_OKYAKU = :CD_OKYAKU ");
            sb.AppendLine("        AND TRIM(T1.DD_SEINEN) IS NOT NULL ");
            sb.AppendLine("        AND T1.DD_SEINEN != '00000000' ");
            sb.AppendLine("     UNION ALL ");
            sb.AppendLine("     SELECT T1.CD_HANBAITEN ");
            sb.AppendLine("          , T1.CD_KAISYA ");
            sb.AppendLine("          , T1.DD_SEINEN ");
            sb.AppendLine("       FROM TBTEC08G T1 ");
            sb.AppendLine("      WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("        AND T1.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("        AND T1.CD_OKYAKU = :CD_OKYAKU ");
            sb.AppendLine("        AND TRIM(T1.DD_SEINEN) IS NOT NULL ");
            sb.AppendLine("        AND T1.DD_SEINEN != '00000000' ");
            sb.AppendLine(" ) T2 ");
            sb.AppendLine(" WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND (TO_CHAR(SYSDATE - 365, 'YYYY') || SUBSTR(T2.DD_SEINEN,5) BETWEEN TO_CHAR(SYSDATE - 7 , 'YYYYMMDD') AND TO_CHAR(SYSDATE + 7 , 'YYYYMMDD') ");
            sb.AppendLine("        OR  ");
            sb.AppendLine("        TO_CHAR(SYSDATE, 'YYYY') || SUBSTR(T2.DD_SEINEN,5) BETWEEN TO_CHAR(SYSDATE - 7 , 'YYYYMMDD') AND TO_CHAR(SYSDATE + 7 , 'YYYYMMDD') ");
            sb.AppendLine("        OR  ");
            sb.AppendLine("        TO_CHAR(SYSDATE + 365, 'YYYY') || SUBSTR(T2.DD_SEINEN,5) BETWEEN TO_CHAR(SYSDATE - 7 , 'YYYYMMDD') AND TO_CHAR(SYSDATE + 7 , 'YYYYMMDD') ");
            sb.AppendLine("       ) "); 

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_OKYAKU",  ChangeNulltoDBNull(CdDcstmr));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 0)
            {
                return "0";
            }
            else
            {
                return "1";
            }
        }

        /// <summary>
        /// 入出庫区分
        /// </summary>
        /// <param name="CdNyusyukko">入出庫区分</param>
        /// <returns></returns>
        public string GetCdNyusyukko(string kaisyaCd, string tenpoCd, string CdNyusyukko)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("    SELECT T1.MJ_NYUSYUKKO ");
            sb.AppendLine("      FROM ");
            sb.AppendLine("           TVWL105M T1 ");
            sb.AppendLine("     WHERE ");
            sb.AppendLine("           T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("       AND T1.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("       AND T1.CD_TENPO = :CD_TENPO ");
            sb.AppendLine("       AND T1.CD_NYUSYUKKO = :CD_NYUSYUKKO ");
          
            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_NYUSYUKKO", ChangeNulltoDBNull(CdNyusyukko));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 0)
            {
                return "";
            }
            else
            {
                return dt.Rows[0]["MJ_NYUSYUKKO"].ToString();
            }
        }

        /// <summary>
        /// 販売店コード
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="hanbaitnCd">販売店コード</param>
        /// <param name="lexhanCd">レクサス販売店コード</param>
        public void GetHanbaitenCode(string kaisyaCd, string tenpoCd,ref string hanbaitnCd,ref string lexhanCd)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("  T1.CD_HANBAITEN");
            sb.AppendLine("  , T2.CD_LEXHAN");
            sb.AppendLine("FROM");
            sb.AppendLine("  TBV0200M T1");
            sb.AppendLine("  LEFT JOIN TBV0201M T2");
            sb.AppendLine("    ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
            sb.AppendLine("    AND T1.CD_KAISYA = T2.CD_KAISYA");
            sb.AppendLine("    AND T2.CD_TENPO = :CD_TENPO");
            sb.AppendLine("WHERE");
            sb.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count != 0)
            {
                hanbaitnCd = dt.Rows[0]["CD_HANBAITEN"].ToString();
                lexhanCd = dt.Rows[0]["CD_LEXHAN"].ToString();
            }
        }

        /// <summary>
        /// メールマスタ取得
        /// </summary>
        /// <returns></returns>
        public DataTable GetMailSettingMaster(string kaisyaCd, string tenpoCd) {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("    SELECT T1.MJ_SETTING1 ");
            sb.AppendLine("          ,T1.MJ_SETTING2 ");
            sb.AppendLine("          ,T1.MJ_SETTING3 ");
            sb.AppendLine("          ,T1.MJ_SETTING4 ");
            sb.AppendLine("          ,T1.MJ_SETTING5 ");
            sb.AppendLine("          ,T1.MJ_SETTING6 ");
            sb.AppendLine("      FROM ");
            sb.AppendLine("           TVWL005M T1 ");
            sb.AppendLine("     WHERE ");
            sb.AppendLine("           T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("       AND T1.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("       AND T1.CD_TENPO = :CD_TENPO ");
            sb.AppendLine("       AND T1.CD_MAIL = '1' ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;

        }

        /// <summary>
        /// メール文面マスタ取得
        /// </summary>
        /// <returns></returns>
        public DataTable GetMailSettingBMMaster(string kaisyaCd, string tenpoCd,string blockCd,string mailCd) {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("    SELECT T1.MJ_SUBJECT ");
            sb.AppendLine("          ,T1.MJ_BODY ");
            sb.AppendLine("          ,T1.MJ_FROM ");
            sb.AppendLine("          ,T1.MJ_REPLYTO ");
            sb.AppendLine("      FROM ");
            sb.AppendLine("           TVWL006M T1 ");
            sb.AppendLine("     WHERE ");
            sb.AppendLine("           T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("       AND T1.CD_KAISYA = :CD_KAISYA ");
            sb.AppendLine("       AND T1.CD_TENPO = :CD_TENPO ");
            sb.AppendLine("       AND T1.CD_GMBLOCK = :CD_GMBLOCK ");
            sb.AppendLine("       AND T1.CD_MAIL = :CD_MAIL ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_GMBLOCK", blockCd);
            command.Add(":CD_MAIL", mailCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        
        }

        /// <summary>
        /// メールaddress取得
        /// </summary>
        /// <returns></returns>
        public string GetMailAddress(string kaisyaCd, string tenpoCd, string CdStaff) {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("   MJ_MAIL");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL224V");
            sql.AppendLine("WHERE");
            sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  and CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  and CD_TENPO = :CD_TENPO");
            sql.AppendLine("  and CD_SYAIN = :CD_SYAIN");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_SYAIN",  ChangeNulltoDBNull(CdStaff));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 0)
            {
                return "";
            }
            else {
                return dt.Rows[0]["MJ_MAIL"].ToString();
            }
        }


        // TODO
        // L2と統合する必要有


        /// <summary>
        /// 顧客ID採番
        /// </summary>
        /// <returns>顧客ID</returns>
        public decimal GetCstmrCd(DbTransaction trans = null)
        {
            DbCommand command = this.Connection.CreateCommand();
            if (trans != null)
            {
                command.Transaction = trans;
            }

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TVWL010S.NEXTVAL AS CD_CSTMR ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal cstmrCd = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    cstmrCd = Convert.ToDecimal(dt.Rows[0]["CD_CSTMR"]);
                }
                catch (Exception)
                {
                    cstmrCd = 0;
                }
            }

            return cstmrCd;
        }

        /// <summary>
        /// 車両ID採番
        /// </summary>
        /// <returns>車両ID</returns>
        public decimal GetVclCd(DbTransaction trans = null)
        {
            DbCommand command = this.Connection.CreateCommand();
            if (trans != null)
            {
                command.Transaction = trans;
            }

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TVWL011S.NEXTVAL AS CD_VCL ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal vclCd = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    vclCd = Convert.ToDecimal(dt.Rows[0]["CD_VCL"]);
                }
                catch (Exception)
                {
                    vclCd = 0;
                }
            }

            return vclCd;
        }

        /// <summary>
        /// 来店通知物理削除
        /// </summary>
        /// <param name="dto">車両基本テーブルDTO</param>
        /// <param name="tx">トランザクション</param>
        /// <returns>処理結果</returns>
        public int DeleteRaitenTuti(decimal CdRtt, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.Append("DELETE ");
            sb.Append("FROM ");
            sb.Append("    TVWL225T ");
            sb.Append("WHERE ");
            sb.Append("    CD_HANBAITEN = :CD_HANBAITEN ");
            sb.Append("AND CD_RTT = :CD_RTT ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", CdRtt);        // 来店通知ID 


            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 複製先来店通知取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="DtKenti">検知日時</param>
        /// <param name="KjRikusim">陸支</param>
        /// <param name="KbNosyasyu">車種区分</param>
        /// <param name="CdNogyotai">業態コード</param>
        /// <param name="NoNoseiri">整理No</param>
        /// <returns></returns>
        public DataTable GetCopyRaitenTuti(string CdKaisya, string CdTenpo, DateTime DtKenti, string KjRikusim, string KbNosyasyu, string CdNogyotai, string NoNoseiri)
        {
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();
            try { 
            // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.Append("SELECT ");
                sb.Append("    CD_RTT ");
                sb.Append("    , CD_KAISYA ");
                sb.Append("    , CD_TENPO ");
                sb.Append("    , DT_KENTI ");
                sb.Append("    , DT_UKETSIKE ");
                sb.Append("    , KJ_RIKUSIM ");
                sb.Append("    , KB_NOSYASYU ");
                sb.Append("    , CD_NOGYOTAI ");
                sb.Append("    , NO_NOSEIRI ");
                sb.Append("    , CD_GCAMERA ");
                sb.Append("    , KB_SYASYU ");
                sb.Append("    , KB_INOUT ");
                sb.Append("    , MJ_VCLPICNM ");
                sb.Append("    , KB_RTT ");
                sb.Append("    , CD_CSTMR ");
                sb.Append("    , KB_ONAJI ");
                sb.Append("    , KN_OKYAKUSE ");
                sb.Append("    , KN_OKYAKUME ");
                sb.Append("    , KJ_OKYAKUM ");
                sb.Append("    , KN_SIYOSEI ");
                sb.Append("    , KN_SIYOMEI ");
                sb.Append("    , KJ_SIYOM ");
                sb.Append("    , KJ_TANSCMEI ");
                sb.Append("    , KJ_TANSCPMEI ");
                sb.Append("    , KJ_KYYOBIT1 ");
                sb.Append("    , KJ_KYAYOBI1 ");
                sb.Append("    , KJ_KYYOBIT2 ");
                sb.Append("    , KJ_KYAYOBI2 ");
                sb.Append("    , CD_VCL ");
                sb.Append("    , MJ_SYASYU ");
                sb.Append("    , MJ_COLOR ");
                sb.Append("    , DT_SHODO ");
                sb.Append("    , MJ_KONYUTENPO ");
                sb.Append("    , FG_NEW ");
                sb.Append("    , FG_YOTEI ");
                sb.Append("    , FG_TOHO ");
                sb.Append("    , CD_YOYAKU ");
                sb.Append("    , FG_YOYAKU ");
                sb.Append("    , MJ_RTMOKUTEKI ");
                sb.Append("    , CD_TODOID ");
                sb.Append("    , FG_RYUUI ");
                sb.Append("    , FG_TOKUBETU ");
                sb.Append("    , FG_TANJYOBI ");
                sb.Append("    , FG_EKEA ");
                sb.Append("    , CD_UKEST ");
                sb.Append("    , DT_WEL ");
                sb.Append("    , CD_WELST ");
                sb.Append("    , MJ_WELST ");
                sb.Append("    , CD_UKESYA ");
                sb.Append("    , CD_UMOKUTEKI ");
                sb.Append("    , MJ_UMOKUTEKI ");
                sb.Append("    , KB_UMATIGAISYUTU ");
                sb.Append("    , DD_UMODORI ");
                sb.Append("    , TM_UMODORI ");
                sb.Append("    , MJ_SNTAGYME ");
                sb.Append("    , CD_OUTAISC ");
                sb.Append("    , FG_SRAITEN ");
                sb.Append("    , DT_ZRAITEN ");
                sb.Append("    , DT_SAKUSEI ");
                sb.Append("    , DT_KOSIN ");
                sb.Append("    , CD_SKSISYA ");
                sb.Append("    , CD_KSNSYA ");
                sb.Append("    , CD_SKSIKINO ");
                sb.Append("    , CD_KSNKINO ");
                sb.Append("    , MJ_MEM ");
                sb.Append("    , DD_SGYOED ");
                sb.Append("    , TM_SGYOED ");
                sb.Append("    , NO_WASH ");
                sb.Append("    , KB_WASHMOTO ");
                sb.Append("    , FG_RUIJIYOYAKU ");
                sb.Append("    , KB_KYAKUZOKUSEI ");
                sb.Append("    , CD_TFLOOR ");
                sb.Append("    , DT_TAITEN ");
                sb.Append("    , CD_TAREA ");
                sb.Append("    , DD_HKYOTEI ");
                sb.Append("    , TM_HKYOTEI ");
                sb.Append("    , DT_GMODORI ");
                sb.Append("    , DD_MIRAIYOTEI ");
                sb.Append("    , TM_MIRAIYOTEI ");
                sb.Append("    , MJ_MIRAIYOTEI ");
                sb.Append("    , FG_KYUKEIGAISYUTU ");
                sb.Append("FROM ");
                sb.Append("    TVWL225T ");
                sb.Append("WHERE ");
                sb.Append("    CD_HANBAITEN = :CD_HANBAITEN ");
                sb.Append("    AND CD_KAISYA = :CD_KAISYA ");
                sb.Append("    AND CD_TENPO = :CD_TENPO ");

                //車番はnullならnullで検索をする
                //陸支名称
                if (String.IsNullOrEmpty(KjRikusim))
                {
                    sb.Append("    AND KJ_RIKUSIM IS NULL ");
                }
                else
                {
                    sb.Append("    AND RTRIM(KJ_RIKUSIM,' 　') = RTRIM(:KJ_RIKUSIM,' 　') ");
                    command.Add(":KJ_RIKUSIM", KjRikusim);
                }

                //車種区分
                if (String.IsNullOrEmpty(KbNosyasyu))
                {
                    sb.Append("    AND KB_NOSYASYU IS NULL ");
                }
                else
                {
                    sb.Append("    AND KB_NOSYASYU = :KB_NOSYASYU ");
                    command.Add(":KB_NOSYASYU", KbNosyasyu);
                }

                //業態コード
                if (String.IsNullOrEmpty(CdNogyotai))
                {
                    sb.Append("    AND CD_NOGYOTAI IS NULL ");
                }
                else
                {
                    sb.Append("    AND CD_NOGYOTAI = :CD_NOGYOTAI ");
                    command.Add(":CD_NOGYOTAI", CdNogyotai);
                }

                //整理No
                if (String.IsNullOrEmpty(NoNoseiri))
                {
                    sb.Append("    AND NO_NOSEIRI IS NULL ");
                }
                else
                {
                    sb.Append("    AND NO_NOSEIRI = :NO_NOSEIRI ");
                    command.Add(":NO_NOSEIRI", NoNoseiri);
                }

                sb.Append("    AND DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sb.Append("    AND KB_RTT <> :KB_RTT ");
                sb.Append("    AND CD_UKEST IN ('00', '10', '20', '30', '93') ");

                command.CommandText = sb.ToString();
                DateTime st = DtKenti.Date;
                DateTime ed = DtKenti.Date.AddDays(1).AddSeconds(-1);
                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", CdKaisya.PadRight(2));       
                command.Add(":CD_TENPO", CdTenpo.PadRight(3));
                command.Add(":DT_KENTI_ST", st);
                command.Add(":DT_KENTI_ED", ed);

                command.Add(":KB_RTT", L2Constant.TVWL225TConst.KB_RTT.NotNotificationTarget);

                this.Fill(dt, command);
            }
            catch (Exception)
            {
                Log.Error("GetCopyRaitenTuti Error");
                throw;
            }

            return dt;
        }

        /// <summary>
        /// 予約IDから複製先来店通知取得
        /// </summary>
        /// <param name="CdKaisya">会社コード</param>
        /// <param name="CdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="dtKenti">検知日時</param>
        /// <returns></returns>
        public DataTable GetCopyRaitenTutiFromYoyaku(string CdKaisya, string CdTenpo, decimal cdYoyaku, DateTime dtKenti)
        {
            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();
            try
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();
                sb.Append("SELECT ");
                sb.Append("    CD_RTT ");
                sb.Append("    , CD_KAISYA ");
                sb.Append("    , CD_TENPO ");
                sb.Append("    , DT_KENTI ");
                sb.Append("    , DT_UKETSIKE ");
                sb.Append("    , KJ_RIKUSIM ");
                sb.Append("    , KB_NOSYASYU ");
                sb.Append("    , CD_NOGYOTAI ");
                sb.Append("    , NO_NOSEIRI ");
                sb.Append("    , CD_GCAMERA ");
                sb.Append("    , KB_SYASYU ");
                sb.Append("    , KB_INOUT ");
                sb.Append("    , MJ_VCLPICNM ");
                sb.Append("    , KB_RTT ");
                sb.Append("    , CD_CSTMR ");
                sb.Append("    , KB_ONAJI ");
                sb.Append("    , KN_OKYAKUSE ");
                sb.Append("    , KN_OKYAKUME ");
                sb.Append("    , KJ_OKYAKUM ");
                sb.Append("    , KN_SIYOSEI ");
                sb.Append("    , KN_SIYOMEI ");
                sb.Append("    , KJ_SIYOM ");
                sb.Append("    , KJ_TANSCMEI ");
                sb.Append("    , KJ_TANSCPMEI ");
                sb.Append("    , KJ_KYYOBIT1 ");
                sb.Append("    , KJ_KYAYOBI1 ");
                sb.Append("    , KJ_KYYOBIT2 ");
                sb.Append("    , KJ_KYAYOBI2 ");
                sb.Append("    , CD_VCL ");
                sb.Append("    , MJ_SYASYU ");
                sb.Append("    , MJ_COLOR ");
                sb.Append("    , DT_SHODO ");
                sb.Append("    , MJ_KONYUTENPO ");
                sb.Append("    , FG_NEW ");
                sb.Append("    , FG_YOTEI ");
                sb.Append("    , FG_TOHO ");
                sb.Append("    , CD_YOYAKU ");
                sb.Append("    , FG_YOYAKU ");
                sb.Append("    , MJ_RTMOKUTEKI ");
                sb.Append("    , CD_TODOID ");
                sb.Append("    , FG_RYUUI ");
                sb.Append("    , FG_TOKUBETU ");
                sb.Append("    , FG_TANJYOBI ");
                sb.Append("    , FG_EKEA ");
                sb.Append("    , CD_UKEST ");
                sb.Append("    , DT_WEL ");
                sb.Append("    , CD_WELST ");
                sb.Append("    , MJ_WELST ");
                sb.Append("    , CD_UKESYA ");
                sb.Append("    , CD_UMOKUTEKI ");
                sb.Append("    , MJ_UMOKUTEKI ");
                sb.Append("    , KB_UMATIGAISYUTU ");
                sb.Append("    , DD_UMODORI ");
                sb.Append("    , TM_UMODORI ");
                sb.Append("    , MJ_SNTAGYME ");
                sb.Append("    , CD_OUTAISC ");
                sb.Append("    , FG_SRAITEN ");
                sb.Append("    , DT_ZRAITEN ");
                sb.Append("    , DT_SAKUSEI ");
                sb.Append("    , DT_KOSIN ");
                sb.Append("    , CD_SKSISYA ");
                sb.Append("    , CD_KSNSYA ");
                sb.Append("    , CD_SKSIKINO ");
                sb.Append("    , CD_KSNKINO ");
                sb.Append("    , MJ_MEM ");
                sb.Append("    , DD_SGYOED ");
                sb.Append("    , TM_SGYOED ");
                sb.Append("    , NO_WASH ");
                sb.Append("    , KB_WASHMOTO ");
                sb.Append("    , FG_RUIJIYOYAKU ");
                sb.Append("    , KB_KYAKUZOKUSEI ");
                sb.Append("    , CD_TFLOOR ");
                sb.Append("    , DT_TAITEN ");
                sb.Append("    , CD_TAREA ");
                sb.Append("    , DD_HKYOTEI ");
                sb.Append("    , TM_HKYOTEI ");
                sb.Append("    , DT_GMODORI ");
                sb.Append("    , DD_MIRAIYOTEI ");
                sb.Append("    , TM_MIRAIYOTEI ");
                sb.Append("    , MJ_MIRAIYOTEI ");
                sb.Append("    , FG_KYUKEIGAISYUTU ");
                sb.Append("FROM ");
                sb.Append("    TVWL225T ");
                sb.Append("WHERE ");
                sb.Append("    CD_HANBAITEN = :CD_HANBAITEN ");
                sb.Append("    AND CD_KAISYA = :CD_KAISYA ");
                sb.Append("    AND CD_TENPO = :CD_TENPO ");
                sb.Append("    AND DT_KENTI BETWEEN :DT_KENTI_ST AND :DT_KENTI_ED ");
                sb.Append("    AND CD_YOYAKU = :CD_YOYAKU ");
                sb.Append("    AND CD_UKEST IN ('00', '10', '20') ");
                sb.Append("    AND KB_RTT <> :KB_RTT ");

                command.CommandText = sb.ToString();
                DateTime st = dtKenti.Date;
                DateTime ed = dtKenti.Date.AddDays(1).AddSeconds(-1);
                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", CdKaisya.PadRight(2));
                command.Add(":CD_TENPO", CdTenpo.PadRight(3));
                command.Add(":DT_KENTI_ST", st);
                command.Add(":DT_KENTI_ED", ed);
                command.Add(":CD_YOYAKU", cdYoyaku);


                command.Add(":KB_RTT", L2Constant.TVWL225TConst.KB_RTT.NotNotificationTarget);

                this.Fill(dt, command);
            }
            catch (Exception)
            {
                Log.Error("GetCopyRaitenTuti Error");
                throw;
            }

            return dt;
        }


        /// <summary>
        /// 申し送りリスト紐づけ解除/// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <param name="tx">トランザクション</param>
        /// <returns></returns>
        public int UpdateTVWL022T(string CdKaisya, string CdTenpo, decimal CdRtt, decimal CdVcl, decimal CdCstmr, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.Append("UPDATE TVWL022T ");
            sb.Append("SET ");
            sb.Append("    CD_RTT = NULL ");
            sb.Append("    , DT_KOSIN = SYSDATE ");
            sb.Append("    , CD_KSNSYA = :CD_KSNSYA ");
            sb.Append("    , CD_KSNKINO = :CD_KSNKINO ");
            sb.Append("WHERE ");
            sb.Append("    CD_HANBAITEN = :CD_HANBAITEN ");
            sb.Append("    AND CD_KAISYA = :CD_KAISYA ");
            sb.Append("    AND CD_TENPO = :CD_TENPO ");
            sb.Append("    AND CD_RTT = :CD_RTT ");
            sb.Append("    AND CD_VCL = :CD_VCL ");
            sb.Append("    AND CD_CSTMR = :CD_CSTMR ");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KSNSYA", this.ProgramId);        // 更新ユーザID 
            command.Add(":CD_KSNKINO", this.ProgramId);        // 更新機能ID 
            command.Add(":CD_KAISYA", CdKaisya);        // 会社コード 
            command.Add(":CD_TENPO", CdTenpo);        // 店舗コード
            command.Add(":CD_RTT", CdRtt);        // 来店通知ID 
            command.Add(":CD_VCL", CdVcl);        // 店舗コード
            command.Add(":CD_CSTMR", CdCstmr);        // 来店通知ID 



            return this.ExecuteNonQuery(command);
        }


        /// <summary>
        /// 顧客予備区分のタイトルと値名称の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdCstmr"></param>
        /// <param name="MjBlockid"></param>
        /// <param name="MjKubunid"></param>
        /// <returns></returns>
        public DataTable GetCustomersYobiKbn(string kaisyaCd, string CdCstmr, bool ai21kbn,
            string MjBlockid1, string MjKubunid1, string column1
            , string MjBlockid2, string MjKubunid2, string column2)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT T1.CD_KAISYA");
            if (!string.IsNullOrEmpty(column1))
            {
                sb.AppendLine("  , T2.MJ_KUBUNMEI AS KJ_KYYOBIT1");
                sb.AppendLine("  , T2.MJ_KUBUNNAI AS KJ_KYAYOBI1");
            }
            if (!string.IsNullOrEmpty(column2))
            {
                sb.AppendLine("  , T3.MJ_KUBUNMEI AS KJ_KYYOBIT2");
                sb.AppendLine("  , T3.MJ_KUBUNNAI AS KJ_KYAYOBI2");
            }
            sb.AppendLine("FROM");
            if (ai21kbn)
            {
                sb.AppendLine("  TBAZ015M T1");
            }
            else
            {
                sb.AppendLine("  TBTEC13G T1");
            }
            if (!string.IsNullOrEmpty(column1))
            {
                sb.AppendLine("  LEFT JOIN TBV0231M T2");
                sb.AppendLine("    ON T2.CD_HANBAITEN = T1.CD_HANBAITEN");
                sb.AppendLine("    AND T2.CD_KAISYA = T1.CD_KAISYA");
                sb.AppendLine("    AND T1." + column1 + " = T2.CD_KUBUN");
                sb.AppendLine("  AND T2.MJ_BLOCKID = :MJ_BLOCKID1");
                sb.AppendLine("  AND T2.MJ_KUBUNID = :MJ_KUBUNID1");
                command.Add(":MJ_BLOCKID1", MjBlockid1);
                command.Add(":MJ_KUBUNID1", MjKubunid1);
            }
            if (!string.IsNullOrEmpty(column2))
            {
                sb.AppendLine("  LEFT JOIN TBV0231M T3");
                sb.AppendLine("    ON T3.CD_HANBAITEN = T1.CD_HANBAITEN");
                sb.AppendLine("    AND T3.CD_KAISYA = T1.CD_KAISYA");
                sb.AppendLine("    AND T1." + column2 + " = T3.CD_KUBUN");
                sb.AppendLine("  AND T3.MJ_BLOCKID = :MJ_BLOCKID2");
                sb.AppendLine("  AND T3.MJ_KUBUNID = :MJ_KUBUNID2");
                command.Add(":MJ_BLOCKID2", MjBlockid2);
                command.Add(":MJ_KUBUNID2", MjKubunid2);
            }
            sb.AppendLine("WHERE");
            sb.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND T1.CD_OKYAKU = :CD_OKYAKU");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_OKYAKU", CdCstmr);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 車両予備区分のタイトルと値名称の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdCstmr"></param>
        /// <param name="MjBlockid"></param>
        /// <param name="MjKubunid"></param>
        /// <returns></returns>
        public DataTable GetCarYobiKbn(string kaisyaCd, string CdCstmr, string CdNorikusi, string KbNosyasyu, string CdNogyotai, string NoNoseiri, bool ai21kbn,
            string MjBlockid1, string MjKubunid1, string column1
            , string MjBlockid2, string MjKubunid2, string column2)
        {
            try
            {
                DbCommand command = this.Connection.CreateCommand();

                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("SELECT T1.CD_KAISYA");
                if (!string.IsNullOrEmpty(column1))
                {
                    sb.AppendLine("  , T2.MJ_KUBUNMEI AS KJ_KYYOBIT1");
                    sb.AppendLine("  , T2.MJ_KUBUNNAI AS KJ_KYAYOBI1");
                }
                if (!string.IsNullOrEmpty(column2))
                {
                    sb.AppendLine("  , T3.MJ_KUBUNMEI AS KJ_KYYOBIT2");
                    sb.AppendLine("  , T3.MJ_KUBUNNAI AS KJ_KYAYOBI2");
                }
                sb.AppendLine("FROM");
                if (ai21kbn)
                {
                    sb.AppendLine("  TBAZ020M T1");
                }
                else
                {
                    sb.AppendLine("  TBTEC12G T1");
                }
                if (!string.IsNullOrEmpty(column1))
                {
                    sb.AppendLine("  LEFT JOIN TBV0231M T2");
                    sb.AppendLine("    ON T2.CD_HANBAITEN = T1.CD_HANBAITEN");
                    sb.AppendLine("    AND T2.CD_KAISYA = T1.CD_KAISYA");
                    sb.AppendLine("    AND T1." + column1 + " = T2.CD_KUBUN");
                    sb.AppendLine("  AND T2.MJ_BLOCKID = :MJ_BLOCKID1");
                    sb.AppendLine("  AND T2.MJ_KUBUNID = :MJ_KUBUNID1");
                    command.Add(":MJ_BLOCKID1", MjBlockid1);
                    command.Add(":MJ_KUBUNID1", MjKubunid1);
                }
                if (!string.IsNullOrEmpty(column2))
                {
                    sb.AppendLine("  LEFT JOIN TBV0231M T3");
                    sb.AppendLine("    ON T3.CD_HANBAITEN = T1.CD_HANBAITEN");
                    sb.AppendLine("    AND T3.CD_KAISYA = T1.CD_KAISYA");
                    sb.AppendLine("    AND T1." + column2 + " = T3.CD_KUBUN");
                    sb.AppendLine("  AND T3.MJ_BLOCKID = :MJ_BLOCKID2");
                    sb.AppendLine("  AND T3.MJ_KUBUNID = :MJ_KUBUNID2");
                    command.Add(":MJ_BLOCKID2", MjBlockid2);
                    command.Add(":MJ_KUBUNID2", MjKubunid2);
                }
                sb.AppendLine("WHERE");
                sb.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
                sb.AppendLine("  AND T1.CD_OKYAKU = :CD_OKYAKU");
                sb.AppendLine("  AND TRIM(T1.CD_NORIKUSI) = TRIM(:CD_NORIKUSI)");
                sb.AppendLine("  AND TRIM(T1.KB_NOSYASYU) = TRIM(:KB_NOSYASYU)");
                sb.AppendLine("  AND TRIM(T1.CD_NOGYOTAI) = TRIM(:CD_NOGYOTAI)");
                sb.AppendLine("  AND TRIM(T1.NO_NOSEIRI) = TRIM(:NO_NOSEIRI)");

                command.CommandText = sb.ToString();

                // パラメータ構築
				command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_OKYAKU", CdCstmr);
                command.Add(":CD_NORIKUSI", CdNorikusi);
                command.Add(":KB_NOSYASYU", KbNosyasyu);
                command.Add(":CD_NOGYOTAI", CdNogyotai);
                command.Add(":NO_NOSEIRI", NoNoseiri);

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                return dt;
            }
            catch (Exception)
            {
                // UT-758,761 調査用対応
                string param = string.Format("(param:kaisyaCd:[{0}] , CdCstmr:[{1}], CdNorikusi:[{2}], KbNosyasyu:[{3}], CdNogyotai:[{4}], NoNoseiri:[{5}], ai21kbn:[{6}], MjBlockid1:[{7}], MjKubunid1:[{8}], column1:[{9}], MjBlockid2:[{10}], MjKubunid2:[{11}] , column2:[{12}])",
                     kaisyaCd, CdCstmr, CdNorikusi, KbNosyasyu, CdNogyotai, NoNoseiri, ai21kbn, MjBlockid1, MjKubunid1, column1, MjBlockid2, MjKubunid2, column2);
                Log.Error(string.Format("NotifyVisitRepository.GetCarYobiKbn {0}", param));

                throw;
            }
        }

        /// <summary>
        /// 顧客関連性を登録
        /// </summary>
        /// <param name="dto">顧客関連性DTO</param>
        /// <returns></returns>
        public int SetRenkeiCustomerInfo(TVWL013TDTO dto, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("INSERT");
            sb.AppendLine("INTO TVWL013T(");
            sb.AppendLine("    CD_HANBAITEN");
            sb.AppendLine("  , CD_VCL");
            sb.AppendLine("  , CD_CSTMR");
            sb.AppendLine("  , CD_KANRENCSTMR");
            sb.AppendLine("  , KB_ZOKUGARA");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine(")");
            sb.AppendLine("VALUES (");
            sb.AppendLine("    :CD_HANBAITEN");
            sb.AppendLine("  , :CD_VCL");
            sb.AppendLine("  , :CD_CSTMR");
            sb.AppendLine("  , :CD_KANRENCSTMR");
            sb.AppendLine("  , :KB_ZOKUGARA");
            sb.AppendLine("  , :DT_SAKUSEI");
            sb.AppendLine("  , :DT_KOSIN");
            sb.AppendLine("  , :CD_SKSISYA");
            sb.AppendLine("  , :CD_KSNSYA");
            sb.AppendLine("  , :CD_SKSIKINO");
            sb.AppendLine("  , :CD_KSNKINO");
            sb.AppendLine(")");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", ChangeNulltoDBNull(this.HanbaitenCd)); // 販売店コード 
            command.Add(":CD_VCL", ChangeNulltoDBNull(dto.CdVcl));        // 車両ID 
            command.Add(":CD_CSTMR", ChangeNulltoDBNull(dto.CdCstmr));        // 顧客ID 
            command.Add(":CD_KANRENCSTMR", ChangeNulltoDBNull(dto.CdKanrencstmr));        // 関連顧客ID 
            command.Add(":KB_ZOKUGARA", ChangeNulltoDBNull(dto.KbZokugara));        // 続柄区分 
            command.Add(":DT_SAKUSEI", ChangeNulltoDBNull(dto.DtSakusei));        // データ作成日時 
            command.Add(":DT_KOSIN", ChangeNulltoDBNull(dto.DtKosin));        // テータ更新日時 
            command.Add(":CD_SKSISYA", ChangeNulltoDBNull(dto.CdSksisya));        // データ作成ユーザーID 
            command.Add(":CD_KSNSYA", ChangeNulltoDBNull(dto.CdKsnsya));        // データ更新ユーザーID 
            command.Add(":CD_SKSIKINO", ChangeNulltoDBNull(dto.CdSksikino));        // データ作成アプリＩＤ 
            command.Add(":CD_KSNKINO", ChangeNulltoDBNull(dto.CdKsnkino));        // データ更新アプリＩＤ 

            // 実行
            return this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 陸支名称DB存在チェック
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns></returns>
        public int GetRikush(string rikush)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_RIKUSI");
            sql.AppendLine("  FROM TBV0213M");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine(" AND RTRIM(KJ_RIKUSIM,' 　') = RTRIM(:KJ_RIKUSIM,' 　')");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":KJ_RIKUSIM", rikush);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt.Rows.Count;
        }

        /// <summary>
        /// 陸支名称DBの陸支コードの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns></returns>
        public string GetRikush(string kaisyaCd, string rikush, DbTransaction tx)
        {
            DbCommand command = this.Connection.CreateCommand();
            command.Transaction = tx;

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_RIKUSI");
            sql.AppendLine("  FROM TBV0213M");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND RTRIM(KJ_RIKUSIM,' 　') = RTRIM(:KJ_RIKUSIM,' 　')");
            sql.AppendLine("  AND CD_KAISYA = :CD_KAISYA ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":KJ_RIKUSIM", rikush);
            command.Add(":CD_KAISYA", kaisyaCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            string cdRukusi = "";
            if (dt.Rows.Count > 0) 
            {
                try
                {
                    cdRukusi = dt.Rows[0]["CD_RIKUSI"].ToString().Trim();
                }
                catch (Exception)
                {                    
                    cdRukusi = "";
                }
            }

            return cdRukusi;
        }

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        /// <returns>来店通知ID</returns>
        public decimal GetRttCd(DbTransaction trans = null)
        {
            DbCommand command = this.Connection.CreateCommand();
            if (trans != null)
            {
                command.Transaction = trans;
            }

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT TVWL225S.NEXTVAL AS CD_RTT ");
            sql.AppendLine("  FROM DUAL ");

            command.CommandText = sql.ToString();

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal rttCd = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    rttCd = Convert.ToDecimal(dt.Rows[0]["CD_RTT"]);
                }
                catch (Exception)
                {
                    rttCd = 0;
                }
            }

            return rttCd;
        }

        /// <summary>
        /// 来店通知IDを取得
        /// </summary>
        /// <returns>来店通知ID</returns>
        public decimal GetCdRttFromCdVclCdCstmr(string CdKaisya, string TempoCd,decimal? OutCdVcl,decimal? OutCdCstmr,DbTransaction trans = null)
        {
            DbCommand command = this.Connection.CreateCommand();
            if (trans != null)
            {
                command.Transaction = trans;
            }

            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine("SELECT DISTINCT CD_RTT, ");
            sql.AppendLine("  DT_KENTI ");
            sql.AppendLine("FROM TVWL225T ");
            sql.AppendLine("WHERE ");
            sql.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("  and CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("  and CD_TENPO = :CD_TENPO");
            sql.AppendLine("  and CD_VCL = :CD_VCL ");
            sql.AppendLine("  and CD_CSTMR = :CD_CSTMR");
            sql.AppendLine("ORDER BY");
            sql.AppendLine("  DT_KENTI DESC");

            command.CommandText = sql.ToString();
            
            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CdKaisya);
            command.Add(":CD_TENPO", TempoCd);
            command.Add(":CD_VCL", OutCdVcl);
            command.Add(":CD_CSTMR", OutCdCstmr);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            decimal rttCd = 0;

            if (dt.Rows.Count > 0)
            {
                try
                {
                    rttCd = Convert.ToDecimal(dt.Rows[0]["CD_RTT"]);
                }
                catch (Exception)
                {
                    rttCd = 0;
                }
            }

            return rttCd;
        }



        /// <summary>
        /// ゲートカメラマスタ情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdGcamera"></param>
        /// <returns></returns>
        public string GetGetoCameraMaster(string kaisyaCd, string tenpoCd, string cdGcamera)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("  CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , CD_GCAMERA");
            sb.AppendLine("  , MJ_GCAMERANM");
            sb.AppendLine("  , CD_GETO");
            sb.AppendLine("  , NO_DISPODR");
            sb.AppendLine("  , CD_PAREA");
            sb.AppendLine("  , DT_SAKUSEI");
            sb.AppendLine("  , DT_KOSIN");
            sb.AppendLine("  , CD_SKSISYA");
            sb.AppendLine("  , CD_KSNSYA");
            sb.AppendLine("  , CD_SKSIKINO");
            sb.AppendLine("  , CD_KSNKINO");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL201M");
            sb.AppendLine("WHERE");
            sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  and CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  and CD_TENPO = :CD_TENPO");
            sb.AppendLine("  and TRIM(CD_GCAMERA) = :CD_GCAMERA");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("  CD_KAISYA");
            sb.AppendLine("  , CD_TENPO");
            sb.AppendLine("  , CD_GCAMERA");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_GCAMERA", cdGcamera);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var ret = string.Empty;
            if (dt != null && dt.Rows.Count != 0)
            {
                ret = dt.Rows[0]["CD_GETO"].ToString();
            }
            return ret;
        }

        /// <summary>
        /// 顧客関連情報取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdKanrencstmr">関連顧客ID</param>
        /// <returns></returns>
        public int GetRenKeiInfo(decimal CdVcl, decimal CdCstmr, decimal CdKanrencstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("SELECT");
            sb.AppendLine("  CD_VCL");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL013T");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_VCL = :CD_VCL");
            sb.AppendLine("  AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("  AND CD_KANRENCSTMR = :CD_KANRENCSTMR");

            command.CommandText = sb.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", CdVcl);
            command.Add(":CD_CSTMR", CdCstmr);
            command.Add(":CD_KANRENCSTMR", CdKanrencstmr);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt.Rows.Count;
        }

        /// <summary>
        /// 未来目的取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="addMonth">未来予約を取得する対象にする月数</param>
        /// <returns>未来予約情報</returns>
        public DataTable GetMiraiYotei(string cdKaisya, string cdTenpo, decimal cdCstmr, decimal cdVcl, int addMonth)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT T1.DT_YOYAKU ");
            sql.AppendLine("      , T1.TM_YOTEI ");
            sql.AppendLine("      , LISTAGG(T1.MJ_MOKUP,'/') WITHIN GROUP(ORDER BY M.KB_MOKUTEKI, TO_NUMBER(T1.CD_MOKUTEKI) ,T1.CD_YOYAKU) MJ_MOKUTEKI_YDAY ");
            sql.AppendLine("   FROM TVWL101T T1 ");
            sql.AppendLine("  INNER JOIN ( ");
            sql.AppendLine("         SELECT T2.CD_HANBAITEN ");
            sql.AppendLine("              , T2.CD_KAISYA ");
            sql.AppendLine("              , T2.CD_TENPO ");
            sql.AppendLine("              , T2.CD_VCL ");
            sql.AppendLine("              , T2.CD_CSTMR ");
            sql.AppendLine("              , MIN(T2.DT_YOYAKU) DT_YOYAKU ");
            sql.AppendLine("              , MIN(T2.TM_YOTEI) KEEP(DENSE_RANK FIRST ORDER BY T2.DT_YOYAKU) TM_YOTEI ");
            sql.AppendLine("           FROM TVWL101T T2 ");
            sql.AppendLine("          WHERE T2.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("            AND T2.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("            AND T2.CD_TENPO = :CD_TENPO ");
            sql.AppendLine("            AND T2.CD_CSTMR = :CD_CSTMR ");
            sql.AppendLine("            AND T2.CD_VCL = :CD_VCL ");
            sql.AppendLine("            AND T2.DT_YOYAKU BETWEEN TO_CHAR(SYSDATE + 1,'YYYYMMDD') AND TO_CHAR(ADD_MONTHS(SYSDATE, :ADD_MONTH),'YYYYMMDD') ");
            sql.AppendLine("            AND T2.KB_DELETE = '0' ");
            sql.AppendLine("          GROUP BY ");
            sql.AppendLine("                T2.CD_HANBAITEN ");
            sql.AppendLine("              , T2.CD_KAISYA ");
            sql.AppendLine("              , T2.CD_TENPO ");
            sql.AppendLine("              , T2.CD_VCL ");
            sql.AppendLine("              , T2.CD_CSTMR ");
            sql.AppendLine("      ) T3 ");
            sql.AppendLine("     ON T1.CD_HANBAITEN = T3.CD_HANBAITEN ");
            sql.AppendLine("    AND T1.CD_KAISYA = T3.CD_KAISYA ");
            sql.AppendLine("    AND T1.CD_TENPO = T3.CD_TENPO ");
            sql.AppendLine("    AND T1.CD_VCL = T3.CD_VCL ");
            sql.AppendLine("    AND T1.CD_CSTMR = T3.CD_CSTMR ");
            sql.AppendLine("    AND T1.DT_YOYAKU = T3.DT_YOYAKU ");
            sql.AppendLine("    AND T1.TM_YOTEI = T3.TM_YOTEI ");
            sql.AppendLine("   LEFT JOIN TVWL221M M ");
            sql.AppendLine("     ON T1.CD_HANBAITEN   = M.CD_HANBAITEN  ");
            sql.AppendLine("    AND T1.CD_KAISYA   = M.CD_KAISYA  ");
            sql.AppendLine("    AND T1.CD_TENPO    = M.CD_TENPO ");
            sql.AppendLine("    AND T1.CD_MOKUTEKI = M.CD_MOKUTEKI ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
            sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
            sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
            sql.AppendLine("    AND T1.KB_DELETE = '0' ");
            sql.AppendLine("  GROUP BY ");
            sql.AppendLine("        T1.CD_KAISYA ");
            sql.AppendLine("      , T1.CD_TENPO ");
            sql.AppendLine("      , T1.CD_VCL ");
            sql.AppendLine("      , T1.CD_CSTMR ");
            sql.AppendLine("      , T1.DT_YOYAKU ");
            sql.AppendLine("      , T1.TM_YOTEI ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_TENPO", cdTenpo);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":ADD_MONTH", addMonth);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 受信ナンバーからAi21の車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForAi21j(string kaisyaCd, string tenpoCd, string rikusimKj,
            string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // 登録NO陸支名称(右全角スペース埋め)
            string keyRikusimKj = (rikusimKj + "　　　").Substring(0, 4);
            // 登録NO車種区分(右半角スペース埋め)
            string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
            // 登録NO業態コード(半角カナ変換)
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                Microsoft.VisualBasic.VbStrConv.Katakana |
                Microsoft.VisualBasic.VbStrConv.Narrow,
                0x411);
            // 登録NO整理番号(左0埋め)
            string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT ");
            sql.AppendLine("   T04.CD_HANBAITEN ");
            sql.AppendLine("   , VHC.CD_KAISYA ");
            sql.AppendLine("   , VHC.ID_CSTMR AS CD_DCSTMR ");
            sql.AppendLine("   , VHC.CD_NORIKUSI ");
            sql.AppendLine("   , VHC.KB_NOSYASYU ");
            sql.AppendLine("   , VHC.CD_NOGYOTAI ");
            sql.AppendLine("   , VHC.NO_NOSEIRI ");
            sql.AppendLine("   , VHC.DD_SYOTORO ");
            sql.AppendLine("   , VHC.MJ_SYAMEI ");
            sql.AppendLine("   , VHC.MJ_FRAMEKAT ");
            sql.AppendLine("   , VHC.NO_FRAME ");
            sql.AppendLine("   , VHC.CD_COLOR AS MJ_COLOR ");
            sql.AppendLine("   , P008.CD_STAFF ");
            sql.AppendLine("   , P008.CD_STAFFTEN ");
            sql.AppendLine("   , T04.NO_TEL ");
            sql.AppendLine("   , T08.NO_KEITAI ");
            sql.AppendLine("   , T08.KB_SEIBETU AS KB_SEX ");
            sql.AppendLine("   , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("   , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE ");
            sql.AppendLine("   , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME ");
            sql.AppendLine("   , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1 ");
            sql.AppendLine("   , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2 ");
            sql.AppendLine("   , M018.CD_HANKAISY AS CD_HANKAISY ");
            sql.AppendLine("   , M018.CD_HANTENPO AS CD_HANTENPO ");
            sql.AppendLine("   , M018.KB_SYRYSKBT AS KB_SYRYSKBT ");
            sql.AppendLine("   , M018.MJ_SIYOSYA ");
            sql.AppendLine("  FROM ");
            sql.AppendLine("   (  ");
            sql.AppendLine("         SELECT ");
            sql.AppendLine("           T05.CD_HANBAITEN ");
            sql.AppendLine("           , T05.CD_KAISYA ");
            sql.AppendLine("           , P044.KJ_RIKUSIM ");
            sql.AppendLine("           , T05.CD_NORIKUSI ");
            sql.AppendLine("           , T05.KB_NOSYASYU ");
            sql.AppendLine("           , T05.CD_NOGYOTAI ");
            sql.AppendLine("           , T05.NO_NOSEIRI ");
            sql.AppendLine("           , T05.CD_OKYAKU AS ID_CSTMR ");
            sql.AppendLine("           , T05.MJ_SYAMEI ");
            sql.AppendLine("           , T05.CD_COLOR ");
            sql.AppendLine("           , T05.MJ_FRAMEKAT ");
            sql.AppendLine("           , T05.NO_FRAME ");
            sql.AppendLine("           , T05.DD_SYODOTOR AS DD_SYOTORO  ");
            sql.AppendLine("         FROM ");
            sql.AppendLine("           TBAZ017M T05  /*車両基本ＤＢ*/ ");
            sql.AppendLine("           INNER JOIN TBV0213M P044 /*陸支コードDB*/ ");
            sql.AppendLine("             ON P044.CD_HANBAITEN = T05.CD_HANBAITEN  ");
            sql.AppendLine("             AND P044.CD_RIKUSI = T05.CD_NORIKUSI  ");
            sql.AppendLine("             AND P044.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("         WHERE ");
            sql.AppendLine("           T05.CD_HANBAITEN = :CD_HANBAITEN  ");
            sql.AppendLine("           AND T05.CD_KAISYA = :CD_KAISYA  ");
            sql.AppendLine("           AND P044.KJ_RIKUSIM = :KJ_RIKUSIM  ");
            sql.AppendLine("           AND T05.KB_NOSYASYU = :KB_NOSYASYU  ");
            sql.AppendLine("           AND T05.CD_NOGYOTAI = :CD_NOGYOTAI  ");
            sql.AppendLine("           AND T05.NO_NOSEIRI = :NO_NOSEIRI ");
            sql.AppendLine("   ) VHC  ");
            sql.AppendLine("   LEFT JOIN TBAZ000M T04 /* 顧客基本ＤＢ */ ");
            sql.AppendLine("     ON T04.CD_HANBAITEN = VHC.CD_HANBAITEN  ");
            sql.AppendLine("     AND T04.CD_KAISYA = VHC.CD_KAISYA  ");
            sql.AppendLine("     AND T04.CD_OKYAKU = VHC.ID_CSTMR  ");
            sql.AppendLine("   LEFT JOIN  ");
            sql.AppendLine("      ( ");
            sql.AppendLine("         SELECT T.CD_HANBAITEN  ");
            sql.AppendLine("              , T.CD_KAISYA  ");
            sql.AppendLine("              , T.CD_OKYAKU  ");
            sql.AppendLine("              , T.CD_STAFFTEN ");
            sql.AppendLine("              , T.CD_STAFF ");
            sql.AppendLine("           FROM  ");
            sql.AppendLine("           ( ");
            sql.AppendLine("            SELECT UT.CD_HANBAITEN  ");
            sql.AppendLine("                 , UT.CD_KAISYA  ");
            sql.AppendLine("                 , UT.CD_OKYAKU  ");
            sql.AppendLine("                 , UT.CD_STAFFTEN , UT.CD_STAFF  ");
            sql.AppendLine("                 , ROW_NUMBER() OVER ( ");
            sql.AppendLine("                     PARTITION BY UT.CD_KAISYA  ");
            sql.AppendLine("                                 , UT.CD_OKYAKU  ");
            sql.AppendLine("                         ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_STAFFTEN THEN 0  ");
            sql.AppendLine("                                       ELSE 1  ");
            sql.AppendLine("                                  END  ");
            sql.AppendLine("                                 ,CASE WHEN UT.KB_TANTOBUN = '3' THEN 2 --ＤＵＯ担当");
            sql.AppendLine("                                       WHEN UT.KB_TANTOBUN = '5' THEN 3 --レクサス担当");
            sql.AppendLine("                                       WHEN UT.KB_TANTOBUN = '1' THEN 4 --主担当");
            sql.AppendLine("                                       WHEN UT.KB_TANTOBUN = '4' THEN 5 --Ｕ－Ｃａｒ担当");
            sql.AppendLine("                                       WHEN UT.KB_TANTOBUN = '2' THEN 6 --サブ担当");
            sql.AppendLine("                                       ELSE 7  ");
            sql.AppendLine("                                  END  ");
            sql.AppendLine("                   ) PICK ");
            sql.AppendLine("              FROM TBAZ006M UT ");
            sql.AppendLine("             WHERE UT.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("             AND UT.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("           ) T ");
            sql.AppendLine("          WHERE T.PICK = 1 ");
            sql.AppendLine("       ) P008 ");
            sql.AppendLine("      ON  T04.CD_HANBAITEN = P008.CD_HANBAITEN ");
            sql.AppendLine("     AND  T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("     AND  T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("   LEFT JOIN TBV0214M M2141 /* 社員DB */ ");
            sql.AppendLine("     ON P008.CD_HANBAITEN = M2141.CD_HANBAITEN  ");
            sql.AppendLine("     AND P008.CD_KAISYA = M2141.CD_KAISYA  ");
            sql.AppendLine("     AND P008.CD_STAFF = M2141.CD_SYAIN  ");
            sql.AppendLine("   LEFT JOIN TBAZ001M T08 /* 顧客付加ＤＢ */ ");
            sql.AppendLine("   ON VHC.CD_HANBAITEN = T08.CD_HANBAITEN ");
            sql.AppendLine("   AND VHC.ID_CSTMR = T08.CD_OKYAKU ");
            sql.AppendLine("   AND VHC.CD_KAISYA = T08.CD_KAISYA ");
            sql.AppendLine("  LEFT JOIN TBAZ018M M018 /* 車両付加DB */ ");
            sql.AppendLine("     ON VHC.CD_HANBAITEN = M018.CD_HANBAITEN ");
            sql.AppendLine("     AND VHC.CD_KAISYA = M018.CD_KAISYA ");
            sql.AppendLine("     AND VHC.ID_CSTMR = M018.CD_OKYAKU ");
            sql.AppendLine("     AND VHC.CD_NORIKUSI = M018.CD_NORIKUSI ");
            sql.AppendLine("     AND VHC.KB_NOSYASYU = M018.KB_NOSYASYU ");
            sql.AppendLine("     AND VHC.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
            sql.AppendLine("     AND VHC.NO_NOSEIRI = M018.NO_NOSEIRI ");
            sql.AppendLine("  LEFT JOIN TBV0201M M201 /* 共通店舗DB */ ");
            sql.AppendLine("     ON M018.CD_HANBAITEN = M201.CD_HANBAITEN ");
            sql.AppendLine("     AND M018.CD_KAISYA = M201.CD_KAISYA ");
            sql.AppendLine("     AND M018.CD_HANTENPO = M201.CD_TENPO ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_STAFFTEN", tenpoCd);
            command.Add(":KJ_RIKUSIM", keyRikusimKj);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            command.Add(":NO_NOSEIRI", keyNoSeiriNo);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 受信ナンバーからi-CROP-Jの車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForICJ(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // 登録NO陸支名称(右全角スペース埋め)
            string keyRikusimKj = (rikusimKj + "　　　").Substring(0, 4);
            // 登録NO車種区分(右半角スペース埋め)
            string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
            // 登録NO業態コード(半角カナ変換)
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                        Microsoft.VisualBasic.VbStrConv.Katakana |
                        Microsoft.VisualBasic.VbStrConv.Narrow,
                        0x411);
            // 登録NO整理番号(左0埋め)
            string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("  SELECT VHC.CD_HANBAITEN");
            sql.AppendLine("       , VHC.CD_KAISYA ");
            sql.AppendLine("       , VHC.ID_CSTMR AS CD_DCSTMR ");
            sql.AppendLine("       , VHC.CD_NORIKUSI ");
            sql.AppendLine("       , VHC.KB_NOSYASYU ");
            sql.AppendLine("       , VHC.CD_NOGYOTAI ");
            sql.AppendLine("       , VHC.NO_NOSEIRI ");
            sql.AppendLine("       , CASE WHEN TRIM(VHC.DD_SYOTORO) IS NULL THEN NULL ");
            sql.AppendLine("              ELSE TO_DATE(VHC.DD_SYOTORO,'YYYYMMDD') ");
            sql.AppendLine("         END AS DD_SYOTORO ");
            sql.AppendLine("       , VHC.MJ_SYAMEI ");
            sql.AppendLine("       , VHC.MJ_FRAMEKAT ");
            sql.AppendLine("       , VHC.NO_FRAME ");
            sql.AppendLine("       , VHC.CD_COLOR AS MJ_COLOR ");
            sql.AppendLine("       , NVL(P008.CD_STAFFTEN, T08.CD_JTTENPO) AS CD_STAFFTEN ");
            sql.AppendLine("       , NVL(P008.CD_STAFF, T08.CD_JTSTAFF) AS CD_STAFF ");
            sql.AppendLine("       , T04.NO_TEL ");
            sql.AppendLine("       , NVL(T008.NO_KEITAI, T08.NO_KEITAI) AS NO_KEITAI ");
            sql.AppendLine("       , T08.KB_SEIBETU AS KB_SEX ");
            sql.AppendLine("       , LTRIM(RTRIM(T04.KJ_OKYAKUM1,' 　'),' 　') || LTRIM(RTRIM(T04.KJ_OKYAKUM2,' 　'),' 　') AS KJ_OKYAKUM  ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUSE) AS KN_OKYAKUSE ");
            sql.AppendLine("       , TRIM(T04.KN_OKYAKUME) AS KN_OKYAKUME ");
            sql.AppendLine("       , TRIM(T04.KJ_OKYAKUM1) AS KJ_OKYAKUM1 ");
            sql.AppendLine("       , TRIM(T04.KJ_OKYAKUM2) AS KJ_OKYAKUM2 ");
            sql.AppendLine("       , M201.KJ_TENTANMS AS MJ_KONYUTENPO ");
            sql.AppendLine("    FROM ");
            sql.AppendLine("    (  ");
            sql.AppendLine("     SELECT T05.CD_HANBAITEN ");
            sql.AppendLine("          , T05.CD_KAISYA ");
            sql.AppendLine("          , P044.KJ_RIKUSIM ");
            sql.AppendLine("          , T05.CD_NORIKUSI ");
            sql.AppendLine("          , T05.KB_NOSYASYU ");
            sql.AppendLine("          , T05.CD_NOGYOTAI ");
            sql.AppendLine("          , T05.NO_NOSEIRI ");
            sql.AppendLine("          , T05.CD_OKYAKU AS ID_CSTMR ");
            sql.AppendLine("          , T05.MJ_SYAMEI ");
            sql.AppendLine("          , T05.CD_COLOR ");
            sql.AppendLine("          , T05.MJ_FRAMEKAT ");
            sql.AppendLine("          , T05.NO_FRAME ");
            sql.AppendLine("          , T05.DD_SYOTORO  ");
            sql.AppendLine("          , T05.DT_KOSIN  ");
            sql.AppendLine("       FROM TBTEC05G T05  /*車両管理ＤＢ*/ ");
            sql.AppendLine("      INNER JOIN TBV0213M P044 /*陸支コードDB*/ ");
            sql.AppendLine("         ON P044.CD_HANBAITEN = T05.CD_HANBAITEN ");
            sql.AppendLine("        AND P044.CD_RIKUSI = T05.CD_NORIKUSI ");
            sql.AppendLine("        AND P044.CD_KAISYA = T05.CD_KAISYA  ");
            sql.AppendLine("      WHERE T05.CD_HANBAITEN = :CD_HANBAITEN  ");
            sql.AppendLine("        AND T05.CD_KAISYA = :CD_KAISYA  ");
            sql.AppendLine("        AND P044.KJ_RIKUSIM = :KJ_RIKUSIM  ");
            sql.AppendLine("        AND T05.KB_NOSYASYU = :KB_NOSYASYU  ");
            sql.AppendLine("        AND T05.CD_NOGYOTAI = :CD_NOGYOTAI  ");
            sql.AppendLine("        AND T05.NO_NOSEIRI = :NO_NOSEIRI ");
            sql.AppendLine("    ) VHC  ");
            sql.AppendLine("    LEFT JOIN TBTEC04G T04 /* 顧客管理ＤＢ */ ");
            sql.AppendLine("      ON T04.CD_HANBAITEN = VHC.CD_HANBAITEN  ");
            sql.AppendLine("     AND T04.CD_KAISYA = VHC.CD_KAISYA  ");
            sql.AppendLine("     AND T04.CD_OKYAKU = VHC.ID_CSTMR  ");
            sql.AppendLine("    LEFT JOIN TBTEC08G T08 /* Ｊ顧客付加ＤＢ */ ");
            sql.AppendLine("      ON VHC.CD_HANBAITEN = T08.CD_HANBAITEN ");
            sql.AppendLine("     AND VHC.ID_CSTMR = T08.CD_OKYAKU ");
            sql.AppendLine("     AND VHC.CD_KAISYA = T08.CD_KAISYA ");
            sql.AppendLine("    LEFT JOIN TBV0214M M2142 /* 社員DB */  ");
            sql.AppendLine("      ON T08.CD_HANBAITEN = M2142.CD_HANBAITEN  ");
            sql.AppendLine("     AND T08.CD_JTSTAFF = M2142.CD_SYAIN  ");
            sql.AppendLine("     AND T08.CD_KAISYA = M2142.CD_KAISYA  ");
            sql.AppendLine("    LEFT JOIN ");
            sql.AppendLine("       (  ");
            sql.AppendLine("         SELECT T.CD_HANBAITEN   ");
            sql.AppendLine("              , T.CD_KAISYA   ");
            sql.AppendLine("              , T.CD_OKYAKU   ");
            sql.AppendLine("              , T.CD_STAFFTEN  ");
            sql.AppendLine("              , T.CD_STAFF  ");
            sql.AppendLine("           FROM   ");
            sql.AppendLine("           (  ");
            sql.AppendLine("            SELECT UT.CD_HANBAITEN   ");
            sql.AppendLine("                 , UT.CD_KAISYA   ");
            sql.AppendLine("                 , UT.CD_OKYAKU   ");
            sql.AppendLine("                 , UT.CD_STAFFTEN , UT.CD_STAFF   ");
            sql.AppendLine("                 , ROW_NUMBER() OVER (  ");
            sql.AppendLine("                     PARTITION BY UT.CD_KAISYA   ");
            sql.AppendLine("                                 , UT.CD_OKYAKU   ");
            sql.AppendLine("                         ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_STAFFTEN  THEN 0   ");
            sql.AppendLine("                                       ELSE 0   ");
            sql.AppendLine("                                  END   ");
            sql.AppendLine("                                , CASE WHEN UT.KB_TANTOBUN = '5'  THEN '0'   ");
            sql.AppendLine("                                       ELSE UT.KB_TANTOBUN    ");
            sql.AppendLine("                                  END   ");
            sql.AppendLine("                                , UT.KB_TANTOBUN   ");
            sql.AppendLine("                   ) PICK  ");
            sql.AppendLine("              FROM TBAZ006M UT  ");
            sql.AppendLine("             WHERE UT.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("             AND UT.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("           ) T  ");
            sql.AppendLine("          WHERE T.PICK = 1  ");
            sql.AppendLine("       ) P008  /* 顧客担当DB */ ");
            sql.AppendLine("      ON T04.CD_HANBAITEN = P008.CD_HANBAITEN ");
            sql.AppendLine("     AND T04.CD_KAISYA = P008.CD_KAISYA ");
            sql.AppendLine("     AND T04.CD_OKYAKU = P008.CD_OKYAKU ");
            sql.AppendLine("    LEFT JOIN TBV0214M M2142I /* 社員DB */  ");
            sql.AppendLine("      ON P008.CD_HANBAITEN = M2142I.CD_HANBAITEN  ");
            sql.AppendLine("     AND P008.CD_STAFF = M2142I.CD_SYAIN  ");
            sql.AppendLine("     AND P008.CD_KAISYA = M2142I.CD_KAISYA  ");
            sql.AppendLine("    LEFT JOIN TBAZ001M T008 /* 顧客付加ＤＢ */ ");
            sql.AppendLine("      ON T04.CD_HANBAITEN = T008.CD_HANBAITEN ");
            sql.AppendLine("     AND T04.CD_OKYAKU = T008.CD_OKYAKU ");
            sql.AppendLine("     AND T04.CD_KAISYA = T008.CD_KAISYA ");
            sql.AppendLine("    LEFT JOIN TBAZ018M M018 /* 車両付加DB */ ");
            sql.AppendLine("      ON VHC.CD_HANBAITEN = M018.CD_HANBAITEN ");
            sql.AppendLine("     AND VHC.CD_KAISYA = M018.CD_KAISYA ");
            sql.AppendLine("     AND VHC.ID_CSTMR = M018.CD_OKYAKU ");
            sql.AppendLine("     AND VHC.CD_NORIKUSI = M018.CD_NORIKUSI ");
            sql.AppendLine("     AND VHC.KB_NOSYASYU = M018.KB_NOSYASYU ");
            sql.AppendLine("     AND VHC.CD_NOGYOTAI = M018.CD_NOGYOTAI ");
            sql.AppendLine("     AND VHC.NO_NOSEIRI = M018.NO_NOSEIRI ");
            sql.AppendLine("    LEFT JOIN TBV0201M M201 /* 共通店舗DB */ ");
            sql.AppendLine("      ON M018.CD_HANBAITEN = M201.CD_HANBAITEN ");
            sql.AppendLine("     AND M018.CD_KAISYA = M201.CD_KAISYA ");
            sql.AppendLine("     AND M018.CD_HANTENPO = M201.CD_TENPO ");

            // i-CROP-Jの自店舗の情報を優先
            // i-CROP-Jに自店舗の情報がなければ、一番新しい情報を表示
            sql.AppendLine("   ORDER BY ");
            sql.AppendLine("         CASE WHEN P008.CD_STAFFTEN = :CD_STAFFTEN  THEN 0 ");
            sql.AppendLine("              ELSE 1 ");
            sql.AppendLine("         END ");
            sql.AppendLine("       , VHC.DT_KOSIN DESC ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":KJ_RIKUSIM", keyRikusimKj);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            command.Add(":CD_NOGYOTAI", keyNoGyotaiCd);
            command.Add(":NO_NOSEIRI", keyNoSeiriNo);
            command.Add(":CD_STAFFTEN", tenpoCd);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 受信ナンバーからおもてなし_顧客基本とおもてなし_車両基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // 登録NO車種区分(右半角スペース埋め)
            string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
            // 登録NO整理番号(左0埋め)
            string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.*");
            sql.AppendLine("  , T2.*");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL011T T1");
            sql.AppendLine("  INNER JOIN TVWL010T T2");
            sql.AppendLine("    ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
            sql.AppendLine("   AND T1.CD_CSTMR = T2.CD_CSTMR");
            sql.AppendLine("WHERE");
            sql.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND TRIM(T1.CD_KAISYA) = :CD_KAISYA");
            sql.AppendLine("  AND TRIM(T2.CD_KAISYA) = :CD_KAISYA");
            sql.AppendLine("  AND TRIM(T1.KJ_RIKUSIM) = :KJ_RIKUSIM");
            sql.AppendLine("  AND T1.KB_NOSYASYU = :KB_NOSYASYU");
            sql.AppendLine("  AND TRIM(T1.CD_NOGYOTAID) = :CD_NOGYOTAID");
            sql.AppendLine("  AND TRIM(T1.NO_NOSEIRI) = :NO_NOSEIRI");
            sql.AppendLine("ORDER BY T1.DT_SAKUSEI DESC");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            //command.Add(":CD_TENPO", tenpoCd);
            command.Add(":KJ_RIKUSIM", rikusimKj);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            command.Add(":CD_NOGYOTAID", noGyotaiCd);
            command.Add(":NO_NOSEIRI", keyNoSeiriNo);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }


        #endregion
    }
}
