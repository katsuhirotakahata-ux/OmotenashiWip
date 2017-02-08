using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models.SC9L30302;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30302;
using Lexus.Omotenashi.L3DbAccess.DTO.Transaction;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30302Service _SC9L30302 = null;

        public ISC9L30302Service SC9L30302
        {
            get { return _SC9L30302 ?? (_SC9L30302 = new SC9L30302Service((L3ServiceContext)this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    /// <summary>
    /// 店内エリア
    /// </summary>
    /// <remarks>
    /// JavaScript側のオブジェクトにそのまま変換するために
    /// プロパティの先頭文字を小文字にしています。
    /// </remarks>
    public class Area
    {
        /// <summary>
        /// エリアコード
        /// </summary>
        public string areaCd { get; set; }
        /// <summary>
        /// エリア名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 座席数
        /// </summary>
        public int max { get; set; }
        /// <summary>
        /// 現在使用席数
        /// </summary>
        public int count { get; set; }
        /// <summary>
        /// 店内エリア区分
        /// </summary>
        public string category { get; set; }
        /// <summary>
        /// 表示区画番号
        /// </summary>
        public IList<int> dispAreaNo { get; set; }
        /// <summary>
        /// 表示行数
        /// </summary>
        public int rowSpan { get; set; }
        /// <summary>
        /// 表示列数
        /// </summary>
        public int columnSpan { get; set; }
        /// <summary>
        /// カメラID
        /// </summary>
        public string cameraCd { get; set; }
        /// <summary>
        /// 満席フラグ
        /// </summary>
        public string kbManseki { get; set; }
        /// <summary>
        /// 空き席数表示形式区分
        /// </summary>
        public string seatAvailableCategory { get; set; }
        /// <summary>
        /// 読み込み中フラグ
        /// </summary>
        public bool isLoading { get; set; }
        /// <summary>
        /// エリア内の来店者リスト
        /// </summary>
        public IList<Visitor> visitors { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public Area()
        {
            this.dispAreaNo = new List<int>();
        }
    }

    /// <summary>
    /// 来店者
    /// </summary>
    /// <remarks>
    /// JavaScript側のオブジェクトにそのまま変換するために
    /// プロパティの先頭文字を小文字にしています。
    /// </remarks>
    public class Visitor
    {
        /// <summary>
        /// 来店通知ID
        /// </summary>
        public decimal id { get; set; }
        /// <summary>
        /// チップNo
        /// </summary>
        public decimal chipNo { get; set; }
        /// <summary>
        /// チップ区分(1:親・2:子)
        /// </summary>
        public string chipType { get; set; }
        /// <summary>
        /// 顧客ID
        /// </summary>
        public decimal cstmrId { get; set; }
        /// <summary>
        /// お客様名同一フラグ
        /// </summary>
        public string same { get; set; }
        /// <summary>
        /// カナ名
        /// </summary>
        public string kanaMei { get; set; }
        /// <summary>
        /// カナ姓
        /// </summary>
        public string kanaSei { get; set; }
        /// <summary>
        /// 使用者カナ名
        /// </summary>
        public string userMei { get; set; }
        /// <summary>
        /// 使用者カナ姓
        /// </summary>
        public string userSei { get; set; }
        /// <summary>
        /// 入場日時
        /// </summary>
        public DateTime entryDate { get; set; }
        /// <summary>
        /// 待ち外出区分
        /// </summary>
        public string kbOutsideDate { get; set; }
        /// <summary>
        /// 退場予定日時
        /// </summary>
        public DateTime? outsideDate { get; set; }
        /// <summary>
        /// 引渡予定日時
        /// </summary>
        public DateTime? hkDate { get; set; }
        /// <summary>
        /// 車両ID
        /// </summary>
        public decimal idVehicle { get; set; }
        /// <summary>
        /// 車両ステータス
        /// </summary>
        public string vehicleStatus { get; set; }
        /// <summary>
        /// 車両
        /// </summary>
        public string vehicle { get; set; }
        /// <summary>
        /// 色
        /// </summary>
        public string color { get; set; }
        /// <summary>
        /// 整理番号(4桁)
        /// </summary>
        public string number { get; set; }
        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string uketukeStatus { get; set; }
        /// <summary>
        /// 来店目的コード
        /// </summary>
        public string purposeCode { get; set; }
        /// <summary>
        /// 来店目的
        /// </summary>
        public string purpose { get; set; }
        /// <summary>
        /// 作業状況
        /// </summary>
        public string statusCode { get; set; }
        /// <summary>
        /// テーブルNo
        /// </summary>
        public string tableNo { get; set; }
        /// <summary>
        /// 応対SC社員コード
        /// </summary>
        public string scId { get; set; }
        /// <summary>
        /// 応対SC社員名
        /// </summary>
        public string scName { get; set; }
        /// <summary>
        /// 呈茶指示区分
        /// </summary>
        public string teaServing { get; set; }
        /// <summary>
        /// 呈茶不要区分
        /// </summary>
        public string teaRequire { get; set; }
        /// <summary>
        /// 顔写真画像ファイル名
        /// </summary>
        public string facePix { get; set; }
        /// <summary>
        /// 次回呈茶日時
        /// </summary>
        public DateTime? nextTeicyaDate { get; set; }
        /// <summary>
        /// 特記事項
        /// </summary>
        public string reports { get; set; }
        /// <summary>
        /// 留意事項
        /// </summary>
        public string notes { get; set; }
        /// <summary>
        /// 来店メモ
        /// </summary>
        public string memo { get; set; }
        /// <summary>
        /// TODO ID
        /// </summary>
        public decimal? todo { get; set; }
        /// <summary>
        /// 特記事項有無フラグ
        /// </summary>
        public string reportsFlag {get; set; }
        /// <summary>
        /// 留意事項有無フラグ
        /// </summary>
        public string notesFlag { get; set; }
        /// <summary>
        /// 誕生日フラグ
        /// </summary>
        public string birthdayFlag { get; set; }
        /// <summary>
        /// 新規フラグ
        /// </summary>
        public string newFlag { get; set; }
        /// <summary>
        /// 予定遅延報告確認フラグ
        /// </summary>
        public string isConfirmDelay { get; set; }
        /// <summary>
        /// 作業完了報告確認フラグ
        /// </summary>
        public string isConfirmComplete { get; set; }
        /// <summary>
        /// 退店済フラグ
        /// </summary>
        public bool isTaiten { get; set; }
        /// <summary>
        /// 警告明滅フラグ
        /// </summary>
        public bool isAlert { get; set; }

        /// <summary>
        /// 同伴者画像パスリスト
        /// </summary>
        public IList<string> companionImages { get; set; }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public Visitor()
        {
            companionImages = new List<string>();
        }
    }

    /// <summary>
    /// スタッフ社員情報
    /// </summary>
    /// <remarks>
    /// JavaScript側のオブジェクトにそのまま変換するために
    /// プロパティの先頭文字を小文字にしています。
    /// </remarks>
    public class Staff
    {
        /// <summary>
        /// 社員コード
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 社員名
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 区分
        /// </summary>
        public string category { get; set; }
        /// <summary>
        /// 詳細
        /// </summary>
        public string detail { get; set; }
        /// <summary>
        /// 終了予定時刻
        /// </summary>
        public string end { get; set; }
    }

    /// <summary>
    /// 店内エリアテーブル情報
    /// </summary>
    /// <remarks>
    /// JavaScript側のオブジェクトにそのまま変換するために
    /// プロパティの先頭文字を小文字にしています。
    /// </remarks>
    public class Table
    {
        /// <summary>
        /// テーブル番号
        /// </summary>
        public string no { get; set; }
        /// <summary>
        /// テーブル着席可能人数
        /// </summary>
        public decimal people { get; set; }
    }

    public class SC9L30302Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30302Service
    {
        /// <summary>
        /// 機能ID
        /// </summary>
        public const string FUNC_ID = "SC9L30302";

        /// <summary>
        /// 紐付け設定
        /// </summary>
        public const string SC_REGIST = "0";
        /// <summary>
        /// 紐付け解除
        /// </summary>
        public const string SC_CANCEL = "1";

        /// <summary>
        /// 退店時の車両の処理
        /// </summary>
        public enum TaitenNousya 
        { 
            Popup = 1,             // ポップアップ選択
            Auto = 2,              // 自動納車
            None = 3               // 何も処理しない
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30302Service(L3ServiceContext context)
            : base(context)
        {
        }

        public IEnumerable<Visitor> GetVisitorInfo(CommonKey ck, decimal rttId, decimal chipNo)
        {
            return GetVisitorInfo(ck, new[] { new ChipKey(rttId, chipNo) });
        }

        /// <summary>
        /// 来店者情報取得
        /// </summary>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public IEnumerable<Visitor> GetVisitorInfo(CommonKey ck, IEnumerable<ChipKey> chipKeys)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var wrapper = new Func<DataRow, string, object, object>((row, colName, def) =>
            {
                if (row[colName] == DBNull.Value)
                {
                    return def;
                }
                else
                {
                    return row[colName];
                }
            });

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetVisitorInfo"));
            var dt = DbContext.SC9L30302.GetVisitorInfo(ck.KaisyaCd, ck.TenpoCd, chipKeys);

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-IsTeicyaHuyo"));
            var teicyaHuyoDict = DbContext.SC9L30302.IsTeicyaHuyo(ck.KaisyaCd, ck.TenpoCd);

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetNotes"));
            var notesCstmr = dt.AsEnumerable()
                .Where(row => wrapper(row, SC9L30302Repository.FG_RYUUI, "0").ToString() == "1");
            IDictionary<decimal, string> notesDict = new ConcurrentDictionary<decimal, string>();
            if (notesCstmr.Count() > 0) {
                notesDict = DbContext.SC9L30302.GetNotes(ck.KaisyaCd, ck.TenpoCd,
                    notesCstmr.Select(row => (decimal)wrapper(row, SC9L30302Repository.CD_CSTMR, 0m)));
            }

            foreach (DataRow row in dt.Rows.AsParallel())
            {
                var visitor = new Visitor();

                visitor.id = (decimal)wrapper(row, VisitorTenpoInfoT_DTO.CD_RTT, 0m);                                           // 来店通知ID
                visitor.chipNo = (decimal)wrapper(row, VisitorTenpoInfoT_DTO.NO_RAITEN_CHIP, 1m);                               // チップNo
                visitor.chipType = wrapper(row, VisitorTenpoInfoT_DTO.KB_RAITEN_CHIP, L3Constant.DB.KB_RCHIP.PARENT).ToString();// チップ区分
                visitor.tableNo = wrapper(row, VisitorTenpoInfoT_DTO.CD_TABLE_NO, string.Empty).ToString();                     // テーブルNo
                visitor.nextTeicyaDate = (DateTime)wrapper(row, VisitorTenpoInfoT_DTO.DT_NEXT_TEICYA, DateTime.MaxValue);       // 次回呈茶予定日時
                var chipKey = new ChipKey(visitor.id, visitor.chipNo);

                // 呈茶不要区分
                if (teicyaHuyoDict.ContainsKey(chipKey) && teicyaHuyoDict[chipKey])
                    visitor.teaRequire = L3Constant.DB.KB_THUYO.UN_NECESSARY;
                else
                    visitor.teaRequire = L3Constant.DB.KB_THUYO.NECESSARY;
                // 呈茶指示
                visitor.teaServing = wrapper(row, VisitorTenpoInfoT_DTO.KB_TEICYA_SIJI, L3Constant.DB.KB_TSIJI.NONE).ToString();
                if (visitor.teaRequire == L3Constant.DB.KB_THUYO.NECESSARY &&
                    visitor.teaServing == L3Constant.DB.KB_TSIJI.DOING)
                {
                    visitor.teaServing = L3Constant.DB.KB_TSIJI.DOING;
                }
                else
                {
                    visitor.teaServing = L3Constant.DB.KB_TSIJI.NONE;
                }
                
                visitor.cstmrId = (decimal)wrapper(row, SC9L30302Repository.CD_CSTMR, 0m);                                      // 顧客ID
                visitor.same = wrapper(row, SC9L30302Repository.KB_ONAJI, "1").ToString();                                      // お客様名同一フラグ
                visitor.kanaSei =
                    ChangeUtility.RemoveCompanyName(wrapper(row, SC9L30302Repository.KN_OKYAKUSE, string.Empty).ToString());    // お客様カナ姓
                visitor.kanaMei =
                    ChangeUtility.RemoveCompanyName(wrapper(row, SC9L30302Repository.KN_OKYAKUME, string.Empty).ToString());    // お客様カナ名
                visitor.userSei =
                    ChangeUtility.RemoveCompanyName(wrapper(row, SC9L30302Repository.KN_SIYOSEI, string.Empty).ToString());     // 使用者カナ姓
                visitor.userMei =
                    ChangeUtility.RemoveCompanyName(wrapper(row, SC9L30302Repository.KN_SIYOMEI, string.Empty).ToString());     // 使用者カナ名
                visitor.entryDate = ((DateTime)wrapper(row, SC9L30302Repository.DT_UKETSUKE, DateTime.Now));                    // 受付日時
                var date = wrapper(row, SC9L30302Repository.DD_MODORI, string.Empty).ToString();
                var time = wrapper(row, SC9L30302Repository.TM_MODORI, string.Empty).ToString();
                DateTime dateTime = DateTime.MaxValue;
                if (DateTime.TryParseExact(date + time, "yyyyMMddHHmm", new CultureInfo("ja-JP"), DateTimeStyles.None, out dateTime))
                    visitor.outsideDate = dateTime;
                else
                    visitor.outsideDate = null;

                visitor.idVehicle = (decimal)wrapper(row, SC9L30302Repository.CD_VCL, 0m);                                      // 車両ID
                visitor.vehicleStatus = wrapper(row, SC9L30302Repository.VEHICLE_ST, string.Empty).ToString();                  // 車両ステータス
                visitor.vehicle = Util.GetShortenVehicleModelName(
                    wrapper(row, SC9L30302Repository.MJ_SYASYU, string.Empty).ToString());                                      // 車種

                visitor.color = wrapper(row, SC9L30302Repository.MJ_COLOR, string.Empty).ToString();                            // 色
                visitor.number = wrapper(row, SC9L30302Repository.NO_NOSEIRI, string.Empty).ToString();                         // 整理番号
                visitor.statusCode = string.Empty;                                                                              // TODO: ステータスコード
                visitor.purposeCode = wrapper(row, SC9L30302Repository.CD_MOKUTEKI, "10").ToString();                           // 来店目的コード
                visitor.uketukeStatus = wrapper(row, SC9L30302Repository.UKETUKE_ST, string.Empty).ToString();                  // 受付ステータス
                if (row["MJ_UMOKUTEKI"] == DBNull.Value ||  wrapper(row, "UKETUKE_ST", string.Empty).ToString() != L3Constant.DB_L2.CD_UKEST.RECEPTION_COMPLETE)
                {
                    visitor.purpose = row["MJ_RTMOKUTEKI"].ToString().Split('/')[0];
                }
                else
                {
                    visitor.purpose = wrapper(row, SC9L30302Repository.MJ_MOKUTEKI, string.Empty).ToString();                       // 来店目的(受付)
                }
                // 顔画像パス
                if (row[SC9L30302Repository.MJ_SKAOIMG] == DBNull.Value)
                {
                    visitor.facePix = null;
                }
                else
                {
                    visitor.facePix = row[SC9L30302Repository.MJ_SKAOIMG].ToString().Replace("\\", "/");
                }
                visitor.reportsFlag = wrapper(row, SC9L30302Repository.FG_TOKUBETU, "0").ToString();                            // 特別事項有無フラグ  
                visitor.reports =
                    wrapper(row, SC9L30302Repository.KJ_KYYOBIT1, "繋がり度").ToString() +
                    wrapper(row, SC9L30302Repository.KJ_KYAYOBI1, string.Empty).ToString() +
                    "、" +
                    wrapper(row, SC9L30302Repository.KJ_KYYOBIT2, "重要度").ToString() +
                    wrapper(row, SC9L30302Repository.KJ_KYAYOBI2, string.Empty).ToString();
                visitor.notesFlag = wrapper(row, SC9L30302Repository.FG_RYUUI, "0").ToString();                                 // 留意事項有無フラグ 
                visitor.memo = wrapper(row, SC9L30302Repository.MJ_RTMEMO, string.Empty).ToString();                            // 来店者メモ
                visitor.scId = wrapper(row, SC9L30302Repository.CD_OUTAISC, string.Empty).ToString();                           // 応対スタッフ社員コード
                visitor.scName = wrapper(row, SC9L30302Repository.KJ_SYAINMEI, string.Empty).ToString();                        // 応対スタッフ社員名
                visitor.todo = (decimal?)wrapper(row, SC9L30302Repository.CD_TODOID, null);                                     // TODO ID
                visitor.birthdayFlag = wrapper(row, SC9L30302Repository.FG_TANJYOBI, "0").ToString();                           // 誕生日有無フラグ
                visitor.newFlag = wrapper(row, SC9L30302Repository.FG_NEW, "0").ToString();                                     // 新規フラグ
                visitor.isConfirmDelay = wrapper(row, "KB_YOTEI", "0").ToString();
                visitor.isConfirmComplete = wrapper(row, "KB_KANRYO", "0").ToString();
                visitor.isTaiten = false;
                visitor.kbOutsideDate = wrapper(row, SC9L30302Repository.KB_UMATIGAISYUTU, string.Empty).ToString();            // 待ち外出区分
                
                // 引渡予定日時
                if (row["DD_HKYOTEI"] != DBNull.Value && row["TM_HKYOTEI"] != DBNull.Value)
                {
                    var str = row["DD_HKYOTEI"].ToString() + row["TM_HKYOTEI"].ToString();
                    visitor.hkDate = DateTime.ParseExact(str, "yyyyMMddHHmm", new CultureInfo("ja-JP"));
                }
                else
                {
                    visitor.hkDate = null;
                }

                // 留意事項取得
                if (visitor.notesFlag == "1" && notesDict.ContainsKey(visitor.cstmrId))
                {
                    visitor.notes = notesDict[visitor.cstmrId];
                }

                yield return visitor;
            }
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public IEnumerable<Area> GetAllAreaData(CommonKey ck, string layoutId)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetAllAreaData"));
            var areaData = this.DbContext.SC9L30302.GetAreaData(ck.KaisyaCd, ck.TenpoCd, layoutId);

            var dict = CreateDict(areaData);
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetSettingMaster"));
            SettingMasterModel smm = l0context.SettingMaster.GetSettingMaster(ck.KaisyaCd, ck.TenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.ENABLE_CAMERA);

            foreach (var area in areaData.AsEnumerable())
            {
                // カメラ使用区分が存在しない、もしくは無効な場合は対応カメラIDを空に変更
                if (smm == null || smm.SettingValue.Trim() != "1")
                    dict[area["CD_TAREA"].ToString()].cameraCd = string.Empty;
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return JoinVisitorInfo(ck, dict);
        }

        /// <summary>
        /// エリア単位情報取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="areaCd"></param>
        public Area GetAreaData(CommonKey ck, string layoutId, string areaCd)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            if (Util.IsNullOrEmpty(areaCd))
            {
                Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
                return new Area();
            }

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetAreaData"));
            var areaData = this.DbContext.SC9L30302.GetAreaData(ck.KaisyaCd, ck.TenpoCd, layoutId, areaCd);

            var dict = CreateDict(areaData);
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetSettingMaster"));
            SettingMasterModel smm = l0context.SettingMaster.GetSettingMaster(ck.KaisyaCd, ck.TenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.ENABLE_CAMERA);

            // カメラ使用区分が存在しない、もしくは無効な場合は対応カメラIDを空に変更
            if ((smm == null || smm.SettingValue.Trim() != "1") && dict.ContainsKey(areaCd))
                dict[areaCd].cameraCd = string.Empty;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return JoinVisitorInfo(ck, dict).First();
        }

        /// <summary>
        /// 全エリア情報取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public IEnumerable<Area> GetAreaLayout(CommonKey ck, string layoutId)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // エリア情報取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetAllAreas"));
            var allAreas = this.DbContext.SC9L30302.GetAllAreas(ck.KaisyaCd, ck.TenpoCd, layoutId);

            var dict = CreateDict(allAreas);
            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetSettingMaster"));
            SettingMasterModel smm = l0context.SettingMaster.GetSettingMaster(ck.KaisyaCd, ck.TenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.ENABLE_CAMERA);

            // カメラ使用区分が存在しない、もしくは無効な場合は対応カメラIDを空に変更
            if (smm == null || smm.SettingValue.Trim() != "1")
            {
                foreach (var v in dict.Values)
                {
                    v.cameraCd = string.Empty;
                }
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return dict.Values;
        }

        /// <summary>
        /// スタッフスケジュール取得
        /// </summary>
        /// <param name="ck"></param>
        /// <returns></returns>
        public IEnumerable<Staff> GetStaffData(CommonKey ck)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var wrapper = new Func<DataRow, string, object, object>((row, colName, def) =>
            {
                if (row[colName] == DBNull.Value)
                {
                    return def;
                }
                else
                {
                    return row[colName];
                }
            });

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetStaffData"));
            var staffs = this.DbContext.SC9L30302.GetStaffData(ck.KaisyaCd, ck.TenpoCd);

            foreach (DataRow s in staffs.Rows)
            {
                var endDate = (DateTime)wrapper(s, StaffScheduleT_DTO.DT_SCHEDULE_END, DateTime.MinValue);
                var endStr = endDate == DateTime.MinValue ? string.Empty : endDate.ToString("HH:mm");

                yield return new Staff()
                {
                    id = wrapper(s, StaffScheduleT_DTO.CD_SYAIN, "").ToString(),
                    name = wrapper(s, "KJ_SYAINMEI", "").ToString(),
                    category = wrapper(s, StaffScheduleT_DTO.KB_SCHEDULE, "1").ToString().Trim(),
                    detail = wrapper(s, StaffScheduleT_DTO.MJ_SCHEDULE, "").ToString(),
                    end = endStr
                };
            }
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
        }

        /// <summary>
        /// 退店登録API呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="ro"></param>
        /// <returns></returns>
        public int RegistOutside(CommonKey ck, RegistOutside ro, RegistDeliveredCar ve, bool nousya)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            string param = string.Format("rtt:{0}, chipNo:{1}, cstmrId:{2}, idVehicle:{3}, delivery:{4}", ro.RttCd, ro.ChipNo, ro.CstmrCd, ve.VclCd, nousya);

            // 退店登録
            var ret = ServiceContext.visitorTenpoOut.Set(ck, ro);
            if (ret != ReturnCode.SUCCESS)
            {
                throw new ApplicationException(string.Format("Set Visitor TenpoOut Err " + param));
            }

            // 納車登録
            if (nousya == true && ve.VclCd != 0)
            {
                ret = ServiceContext.vehicleDelivery.Set(ck, ve);
                if (ret != ReturnCode.SUCCESS)
                    throw new ApplicationException(string.Format("Set Vehicle Delivery Err " + param));
            }

            // 通知送信
            if (ret == ReturnCode.SUCCESS)
            {
                // 退店通知
                ServiceContext.L3PushNotify.SendNotifyVisitorTenpoOut(FUNC_ID, ck, ro.RttCd, ro.ChipNo, ro.CstmrCd, ro.ExistKbn);

                // 納車通知
                if (nousya == true) 
                {
                    ServiceContext.L3PushNotify.SendNotifyVehicleDelivery(FUNC_ID, ck, ve.VclCd);
                }
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// 店内お客様位置登録API呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="va"></param>
        /// <returns></returns>
        public int MoveVisitor(CommonKey ck, VisitorAreaInfo va, string prevTAreaCd, decimal? vehicle)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));
            var ret = ServiceContext.VisitorAreaSetPosi.Set(ck, va);
            if (ret == ReturnCode.SUCCESS)
            {
                // 人エリア移動通知
                ServiceContext.L3PushNotify.SendNotifyVisitorPos(FUNC_ID, ck, va.RttCd, vehicle, va.ChipNo, prevTAreaCd, va.TAreaCd);
                Log.Info(LogUtil.CreateCommonMsg(FUNC_ID, UserId, "Visitor Move prevTArea[" + prevTAreaCd + "] -> nextTArea[" + va.TAreaCd + "]"));
                Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
                return ReturnCode.SUCCESS;
            }
            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ret;
        }

        /// <summary>
        /// スタッフスケジュール登録
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cdSyain"></param>
        /// <param name="category"></param>
        /// <returns></returns>
        private int RegistStaffSchedule(CommonKey ck, string cdSyain, string category)
        {
            var now = DateTime.Now;
            var dto = new StaffScheduleT_DTO(FUNC_ID, UserId);
            dto.CdKaisya = ck.KaisyaCd;
            dto.CdTenpo = ck.TenpoCd;
            dto.CdSyain = cdSyain.PadRight(6);
            dto.KbSchedule = category;
            dto.MjSchedule = string.Empty;
            dto.DtSchedule = now;
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, dto.TableName + "-GetMaxSeqNoStaffSchedule"));
            dto.NoSeq = DbContext.Visitor.GetMaxSeqNoStaffSchedule(FUNC_ID, ck.KaisyaCd, ck.TenpoCd, cdSyain.PadRight(6), now.Date, DbContext.TransactionHolder.Transaction) + 1;
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, dto.TableName + "-GetMaxSeqNoStaffSchedule"));
            dto.DtScheduleStart = now;
            dto.DtScheduleEnd = null;
            dto.DtSakusei = now;
            dto.DtKosin = now;

            DbContext.Visitor.InsertStaffSchedule(ck.KaisyaCd, ck.TenpoCd, dto);
            //DbContext.Insert<StaffScheduleT_DTO>(dto, false, DbContext.TransactionHolder.Transaction);


            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 担当SC紐づけAPI呼び出し
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="cs"></param>
        /// <returns></returns>
        public int SetStaffBindInfo(CommonKey ck, decimal rttCd, string syainCd, string oprKb)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            string ret = string.Empty;
            var context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 応対中の来店をカウントし、0件になった場合に出勤状況を出勤中に更新する
            var countAndUpdateSchedule = new Action<string>(s =>
            {
                // 応対中の客数をカウント
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-CountOutaiVisitor"));
                var visitorCnt = DbContext.SC9L30302.CountOutaiVisitor(ck.KaisyaCd, ck.TenpoCd, s);
                // 応対客が居なくなった場合はステータスを出勤中に更新
                if (visitorCnt == 0)
                {
                    RegistStaffSchedule(ck, s, L3Constant.DB.KB_SCHEDULE.OFFICE_IN);
                }
            });

            if (oprKb == SC_REGIST)
            {
                // 設定前の応対SC社員コードを保存
                Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetOutaiSyainCode"));
                var lastScCode = DbContext.SC9L30302.GetOutaiSyainCode(ck.KaisyaCd, ck.TenpoCd, rttCd);

                // 紐づけ
                ret = context.NotifyVisitInfomationService.UpdateOutaiSC(rttCd, syainCd);
                // ステータスを応対中に更新
                var staffData = GetStaffData(ck);
                if (staffData.Where(s => s.id == syainCd).Count() > 0)
                {
                    // 既に応対中で無い時のみ更新
                    if (staffData.Single(s => s.id == syainCd).category != L3Constant.DB.KB_SCHEDULE.SERVING)
                    {
                        RegistStaffSchedule(ck, syainCd, L3Constant.DB.KB_SCHEDULE.SERVING);
                    }
                }

                // 応対SCを上書きした場合は直前のスタッフに対応する来店を確認し出勤状況を更新する
                if (lastScCode != null)
                {
                    countAndUpdateSchedule(lastScCode);
                }
            }
            else if (oprKb == SC_CANCEL)
            {
                // 紐づけ解除
                ret = context.NotifyVisitInfomationService.UpdateOutaiSC(rttCd, null);

                // 紐づけ解除後にスタッフに紐づく来店を確認し出勤状況を更新する
                countAndUpdateSchedule(syainCd);
            }
            else
            {
                throw new ArgumentException("Argument Error (" + FUNC_ID + " OperationKbn)");
            }

            if (ret == "0")
            {
                var result = ServiceContext.L3PushNotify.SendNotifyVisitorSetSc(FUNC_ID, ck, rttCd);
                // SC在店設定変更通知
                ServiceContext.L3PushNotify.SendNotifyScScheduleSet(FUNC_ID, ck);

                Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
                return ReturnCode.SUCCESS;
            }
            else
            {
                throw new ApplicationException("Application Error (" + FUNC_ID + " Argument Error)");
            }
        }

        /// <summary>
        /// 満席フラグ設定
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="kbManseki"></param>
        /// <returns></returns>
        public int SetMansekiFlag(CommonKey ck, string areaCd, string kbManseki)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 入力チェック
            if (ck == null)
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG));
                throw new ArgumentException("CommonKey");
            }
            else if (Util.IsNullOrEmpty(ck.KaisyaCd) || ck.KaisyaCd.Length != 2)
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG));
                throw new ArgumentException("CommonKey.KaisyaCd");
            }
            else if (Util.IsNullOrEmpty(ck.TenpoCd) || ck.TenpoCd.Length != 3)
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG));
                throw new ArgumentException("CommonKey.TenpoCd");
            }
            else if (Util.IsNullOrEmpty(areaCd))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG));
                throw new ArgumentException("areaCd");
            }
            else if (Util.IsNullOrEmpty(kbManseki))
            {
                Log.Error(LogUtil.CreateArgErrMsg(FUNC_ID, UserId, ReturnCode.ERR_ARG));
                throw new ArgumentException("kbManseki");
            }

            var dto = new TenpoAreaM_DTO(FUNC_ID, UserId);

            int count = 0;
            count = DbContext.SC9L30302.SetMansekiFlag(ck.KaisyaCd, ck.TenpoCd, areaCd, kbManseki);

            if (count == 1) // 1件更新
            {
                ServiceContext.L3PushNotify.SendNotifyTenpoAreaFull(FUNC_ID, ck, areaCd);

                Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
                return ReturnCode.SUCCESS;
            }
            else
            {
                throw new ApplicationException();
            }
        }

        /// <summary>
        /// チップ統合
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="areaCd"></param>
        /// <returns></returns>
        public int MergeChip(CommonKey ck, int rttId, decimal chipNo, string areaCd)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var integration = "1";

            var l0context = new L0ServiceContext(FUNC_ID, ServiceContext);
            l0context.VisitorChipService.SetCopyChip(ck.KaisyaCd, ck.TenpoCd, rttId, -1, chipNo, integration, areaCd);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 指定チップの店内エリアコードを取得する
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <param name="includeOut"></param>
        /// <returns></returns>
        public IEnumerable<string> GetAreaCode(CommonKey ck, int rttId, bool includeOut)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetAreaCode"));
            return DbContext.SC9L30302.GetAreaCode(ck.KaisyaCd, ck.TenpoCd, rttId, includeOut);
        }

        /// <summary>
        /// TODOステータス設定(暫定)
        /// </summary>
        /// <param name="rttId"></param>
        /// <param name="category"></param>
        /// <returns></returns>
        public int SetTodoStatus(CommonKey ck, int rttId, string category)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            var dto = new TodoHistoryT_DTO(FUNC_ID, UserId);
            if (category == "1")
            {
                dto.KbYotei = "1";
                dto.KbKanryo = "1";
            }
            else
            {
                dto.KbYotei = "1";
                dto.KbKanryo = "0";
            }
            dto.CdKaisya = ck.KaisyaCd;
            dto.CdTenpo = ck.TenpoCd;
            dto.CdRtt = rttId;

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, dto.TableName + "-CountRow"));
            var count = DbContext.CountRow<TodoHistoryT_DTO>(dto, false, DbContext.TransactionHolder.Transaction);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, dto.TableName + "-CountRow"));

            if (count == 0) {
                DbContext.Insert<TodoHistoryT_DTO>(dto, false, DbContext.TransactionHolder.Transaction);
            }
            else {
                DbContext.Update<TodoHistoryT_DTO>(dto, false, DbContext.TransactionHolder.Transaction);
            }
            ServiceContext.L3PushNotify.SendNotifyTodo(FUNC_ID, ck, rttId);

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        public IEnumerable<string> GetCompanionImage(CommonKey ck, decimal rttId, decimal cstmrId)
        {
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetCompanionImages"));
            return DbContext.SC9L30302.GetCompanionImages(ck.KaisyaCd, ck.TenpoCd, rttId, cstmrId)
                .AsEnumerable()
                .Distinct()
                .OrderBy(row => row["KB_ZOKUGARA"])
                .Select(r =>
                {
                    if (r[SC9L30302Repository.MJ_SKAOIMG] == DBNull.Value)
                        return null;
                    else
                        return r[SC9L30302Repository.MJ_SKAOIMG].ToString().Replace("\\", "/");
                })
                .ToList();
        }

        /// <summary>
        /// レイアウト設定IDを取得
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public string GetLayoutId(CommonKey ck, string syainCd)
        {
            var layoutId = DbContext.SC9L30302.GetLayoutId(ck.KaisyaCd, ck.TenpoCd, syainCd);
            if (layoutId == null)
                return "0";
            else
                return layoutId;
        }

        /// <summary>
        /// 納車ポップアップを表示するか判定する
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public int GetVehicleNousyaStatus(CommonKey ck, decimal rtt, decimal? vcl)
        {
            // 車両IDがnullであればポップアップを表示しない
            if (vcl == null){
                return (int)TaitenNousya.None;
            }

            // 車両ステータスを取得する
            SC9L30302_vehicleDeliveryInfo_DTO dto = this.DbContext.SC9L30302.GetVehicleNousyaStatus(ck.KaisyaCd, rtt, (decimal)vcl);

            // 対象車両がなし、納車済
            if (dto.cdVcl == null || dto.dtDelivery != null || dto.fgToho == L3Constant.DB_L2.FG_TOHO.WALK){
                return (int)TaitenNousya.None;
            }

            // 引渡し予定時間が空の時
            if ((dto.ddUModori == null && dto.tmUModori == null) ||
                (dto.ddUModori != null && dto.tmUModori == null))
            {
                return (int)TaitenNousya.Popup; 
            }

            DateTime nTime = DateTime.Now;

            int iNowTime = int.Parse(nTime.ToString("yyyyMMdd"));
            int hkTime = int.Parse(dto.ddUModori);

            if (iNowTime >= hkTime)
            {
                return (int)TaitenNousya.Auto;
            }
            else 
            {
                return (int)TaitenNousya.None;
            }
        }

        /// <summary>
        /// 車両のステータスを取得する
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="veInfo"></param>
        /// <returns></returns>
        public List<SC9L30302_VehicleStatus> GetVehicleStatus(CommonKey ck, List<SC9L30302_VehicleInfo> veInfo) 
        {
            // Repository用に詰替
            List<SC9L30302_VehicleInfo_DTO> List = new List<SC9L30302_VehicleInfo_DTO>();
            for (int i = 0; i < veInfo.Count; i++) {
                SC9L30302_VehicleInfo_DTO dto = new SC9L30302_VehicleInfo_DTO();
                dto.rttid = veInfo[i].rttid;
                dto.idVehicle = veInfo[i].idVehicle;
                List.Add(dto);
            }

            List<SC9L30302_VehicleStatus> ret = new List<SC9L30302_VehicleStatus>();
            if (List.Count > 0) 
            {
                // 車両ステータス取得
                Log.Trace(ck.StopWatchProgress("GetVehicleStatus"));
                List<SC9L30302_VehicleStatus_DTO> result = this.DbContext.SC9L30302.GetVehicleStatus(ck.KaisyaCd, ck.TenpoCd, List);
                for (int i = 0; i < result.Count; i++)
                {
                    SC9L30302_VehicleStatus data = new SC9L30302_VehicleStatus();
                    data.SetDtoParameter(result[i]);
                    ret.Add(data);
                }
            }

            return ret;
        }

        #region 内部処理
        /// <summary>
        /// エリア情報に来店者情報を紐づけ
        /// </summary>
        /// <param name="ck"></param>
        /// <param name="dict"></param>
        /// <returns></returns>
        private IEnumerable<Area> JoinVisitorInfo(CommonKey ck, IDictionary<string, Area> dict)
        {
            // 来店者情報取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetAllVisitors"));
            var allVisitors = this.DbContext.SC9L30302.GetAllVisitors(ck.KaisyaCd, ck.TenpoCd);

            // 来店者が存在する場合はエリアに紐づける
            if (allVisitors.Count() > 0)
            {
                var visitors = GetVisitorInfo(ck, allVisitors.Select(row => new ChipKey(row.CdRtt, row.NoRchip))).ToList();
                foreach (SC9L30302Repository.Visitor_DTO row in allVisitors)
                {
                    var tarea = row.CdTArea;
                    if (dict.ContainsKey(tarea))
                    {
                        dict[tarea].visitors.Add(visitors.First(v => v.id == row.CdRtt && v.chipNo == row.NoRchip));
                    }
                }
                foreach (var kv in dict)
                {
                    switch (dict[kv.Key].category) 
                    {
                        case L3Constant.DB.KB_TAREA.RAITEN:
                            // 来店時は受け付け順
                            dict[kv.Key].visitors = new List<Visitor>(kv.Value.visitors.OrderByDescending(v => v.entryDate));
                            break;
                        case L3Constant.DB.KB_TAREA.TENPO_OUT:
                            // 外出時は外出順かつ引渡し予定時間 (表示順で並び替える nullは後ろ)
                            dict[kv.Key].visitors = new List<Visitor>(kv.Value.visitors.OrderBy(v => v.entryDate).OrderBy(v => ((v.uketukeStatus == "30" && v.kbOutsideDate == "2") ? v.outsideDate : null))
                                                                                       .OrderBy(v => ((v.uketukeStatus == "30" && v.kbOutsideDate == "2") ? v.outsideDate : null) == null)
                                                                                       );
                            break;
                        default:
                            dict[kv.Key].visitors = new List<Visitor>(kv.Value.visitors.OrderByDescending(v => v.teaServing));
                            break;
                    }


                }
            }
            return dict.Values;
        }

        /// <summary>
        /// 表示区画設定を整形
        /// </summary>
        /// <param name="dict"></param>
        private void FormatDisplayLayout(IDictionary<string, Area> dict)
        {
            foreach (var key in dict.Keys)
            {
                if (dict[key].category != L3Constant.DB.KB_TAREA.RAITEN && dict[key].category != L3Constant.DB.KB_TAREA.TENPO_OUT)
                {
                    // 以下のレイアウトを前提とする
                    // [ 0,  1,  2,  3]
                    // [ 4,  5,  6,  7]
                    // [ 8,  9, 10, 11]
                    var width = 4;
                    var height = 3;
                    List<List<bool>> map = new List<List<bool>>();
                    foreach (var i in Enumerable.Range(0, height))
                    {
                        var row = new List<bool>();
                        foreach (var j in Enumerable.Range(0, width))
                        {
                            row.Add(false);
                        }
                        map.Add(row);
                    }

                    dict[key].dispAreaNo.OrderBy(i => i);
                    var nums = dict[key].dispAreaNo;    // エリアの使用区画リストを取得
                    // 使用セルをマーク
                    foreach (var i in nums)
                    {
                        map[i / width][i % width] = true;
                    }

                    // 行内の使用セル数をカウント
                    var countUse = new Func<List<List<bool>>, int>(a =>
                    {
                        var max = 1;
                        foreach (var row in a)
                        {
                            var count = row.Count(b => b);
                            if (count > max)
                            {
                                max = count;
                            }
                        }
                        return max;
                    });

                    // 縦横切替
                    var pivot = new Func<List<List<bool>>, List<List<bool>>>(a =>
                    {
                        var result = new List<List<bool>>();
                        foreach (var i in Enumerable.Range(0, width))
                        {
                            var newRow = new List<bool>();
                            foreach (var j in Enumerable.Range(0, height))
                            {
                                newRow.Add(a[j][i]);
                            }
                            result.Add(newRow);
                        }
                        return result;
                    });

                    var columnSpan = countUse(map);
                    var rowSpan = countUse(pivot(map));

                    dict[key].rowSpan = rowSpan;
                    dict[key].columnSpan = columnSpan;
                }
                else
                {
                    // 来店と外出は固定サイズ
                    dict[key].rowSpan = 3;
                    dict[key].columnSpan = 1;
                }
            }
        }

        /// <summary>
        /// DBからの取得データを辞書に詰め替え
        /// </summary>
        /// <param name="areaInfo"></param>
        /// <returns></returns>
        private IDictionary<string, Area> CreateDict(DataTable areaInfo)
        {
            IDictionary<string, Area> dict = new ConcurrentDictionary<string, Area>();
            foreach (DataRow row in areaInfo.Rows)
            {
                var tarea = row[TenpoAreaM_DTO.CD_TAREA].ToString();
                if (!dict.ContainsKey(tarea))
                {
                    dict[tarea] = new Area()
                    {
                        areaCd = tarea,
                        name = row[TenpoAreaM_DTO.MJ_TANAME].ToString(),
                        category = row[TenpoAreaM_DTO.KB_TAREA].ToString(),
                        kbManseki = row[TenpoAreaM_DTO.KB_MANSEKI].ToString(),
                        seatAvailableCategory = row[TenpoAreaM_DTO.KB_DISPCAPA].ToString(),
                        visitors = new List<Visitor>()
                    };
                    dict[tarea].cameraCd = row[WebCameraM_DTO.CD_CAMERA].ToString();
                    if (row[VisitorDispAreaM_DTO.NO_DISPAREA] != DBNull.Value)
                    {
                        dict[tarea].dispAreaNo.Add(Decimal.ToInt32((decimal)row[VisitorDispAreaM_DTO.NO_DISPAREA]));
                    }
                }
                else
                {
                    if (row[VisitorDispAreaM_DTO.NO_DISPAREA] != DBNull.Value)
                    {
                        dict[tarea].dispAreaNo.Add(Decimal.ToInt32((decimal)row[VisitorDispAreaM_DTO.NO_DISPAREA]));
                    }
                }
            }

            // 表示区画設定を画面側で利用しやすい形に整形
            FormatDisplayLayout(dict);

            return dict;
        }
        #endregion 内部処理
    }
}
