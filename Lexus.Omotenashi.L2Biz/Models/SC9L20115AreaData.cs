using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L2Biz.Models
{
    /// <summary>
    /// SC9L20115のチップ情報を保持するクラス
    /// </summary>
    public class SC9L20115AreaData : BaseModel
    {
        #region 公開プロパティ

        /// <summary>
        /// 表示エリアタイプ
        /// </summary>
        public string dispAreaType { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        public string kaisyaCode { get; set; }

        /// <summary>
        /// 会社店舗コード
        /// </summary>
        public string tenpoCode { get; set; }

        /// <summary>
        /// ウォッチお出迎え機能有効フラグ
        /// </summary>
        public string IsEnableWatchWelcome { get; set; }

        /// <summary>
        /// 来店目的未設定機能有効フラグ
        /// </summary>
        public string IsEnableVisitPurposeNotSet { get; set; }

        /// <summary>
        /// 来店通知情報リスト
        /// </summary>
        public List<SC9L20115VisitChipData> VisitChipList { get; set; }

        /// <summary>
        /// 来店目的マスタリスト
        /// </summary>
        public List<TVWL206MDTO> RaitenMokutekiList { get; set; }

        /// <summary>
        /// 重要メモ表示区分
        /// </summary>
        public string ZyuyoFlg { get; set; }
        #endregion

        #region 公開メソッド

        /// <summary>
        /// 検知時間を取得
        /// </summary>
        /// <param name="item"></param>
        /// <returns>検知時間</returns>
        public string GetKentiTime(SC9L20115VisitChipData item) 
        {
            if (string.IsNullOrWhiteSpace(item.MjGCameranm))
            {
                return GetDisplayValueOfTime(item.DtKenti);
            }

            return GetDisplayValueOfTime(item.DtKenti) + " (" + item.MjGCameranm + ")";
        }

        /// <summary>
        /// 名義人カナを取得
        /// </summary>
        /// <param name="item">来店通知チップ情報クラス</param>
        public string GetMiegiKana(SC9L20115VisitChipData item)
        {
            // 新規客の場合
            if (L2Constant.TVWL225TConst.FG_NEW.New.Equals(item.FgNew))
            {
                // 表示無し
                return string.Empty;
            }

            return GetKokyakuMei(item.KnOkyakuse, item.KnOkyakume);
        }

        /// <summary>
        /// 名義人漢字を取得
        /// </summary>
        /// <param name="item">来店通知チップ情報クラス</param>
        public string GetMiegiMei(SC9L20115VisitChipData item)
        {
            return item.KjOkyakum;
        }

        /// <summary>
        /// 使用者カナを取得
        /// </summary>
        /// <param name="item">来店通知チップ情報クラス</param>
        public string GetSiyosyaKana(SC9L20115VisitChipData item)
        {
            // 新規客の場合
            if (L2Constant.TVWL225TConst.FG_NEW.New.Equals(item.FgNew))
            {
                // 表示無し
                return string.Empty;
            }

            // お客様名が同じ場合
            if (L2Constant.TVWL225TConst.KB_ONAJI.Same.Equals(item.KbOnaji))
            {
                // 表示無し
                return string.Empty;
            }

            return GetKokyakuMei(item.KnSiyosei, item.KnSiyomei);
        }

        /// <summary>
        /// 使用者漢字を取得
        /// </summary>
        /// <param name="item">来店通知チップ情報クラス</param>
        public string GetSiyosyaMei(SC9L20115VisitChipData item)
        {
            // 新規客の場合
            if (L2Constant.TVWL225TConst.FG_NEW.New.Equals(item.FgNew))
            {
                // 表示無し
                return string.Empty;
            }

            // お客様名が同じ場合
            if (L2Constant.TVWL225TConst.KB_ONAJI.Same.Equals(item.KbOnaji))
            {
                // 表示無し
                return string.Empty;
            }

            return item.KjSiyom;
        }

        /// <summary>
        /// 特記事項を取得
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public string GetNotices(SC9L20115VisitChipData item)
        {
            if (string.IsNullOrWhiteSpace(item.KjKyayobi1) && string.IsNullOrWhiteSpace(item.KjKyayobi2))
            {
                return string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(item.KjKyayobi1) && !string.IsNullOrWhiteSpace(item.KjKyayobi2))
            {
                return item.KjKyayobi1.Trim() + "/" + item.KjKyayobi2.Trim();
            }

            return item.KjKyayobi1 + item.KjKyayobi2;
        }

        /// <summary>
        /// SC名を取得
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public string GetScName(SC9L20115VisitChipData item)
        {
            if (string.IsNullOrWhiteSpace(item.MjWtanto))
            {
                return string.Empty;
            }

            return GetStaffNameOfSei(item.MjWtanto);
        }

        /// <summary>
        /// TS名を取得
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public string GetTsName(SC9L20115VisitChipData item)
        {
            if (string.IsNullOrWhiteSpace(item.KjMeka))
            {
                return string.Empty;
            }

            return GetStaffNameOfSei(item.KjMeka);
        }

        /// <summary>
        /// SC名を取得
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public string GetColorName(SC9L20115VisitChipData item)
        {
            if (string.IsNullOrWhiteSpace(item.MjColor))
            {
                return string.Empty;
            }
            return "(" + item.MjColor + ")";
        }

        /// <summary>
        /// 顧客名①を取得
        /// </summary>
        /// <param name="item">来店通知チップ情報クラス</param>
        /// <returns>名義人欄表示名</returns>
        public string GetOkyakuMei1(SC9L20115VisitChipData item) 
        {
            // 新規客の場合
            if (L2Constant.TVWL225TConst.FG_NEW.New.Equals(item.FgNew))
            {
                // 表示無し
                return string.Empty;
            }

            // お客様名が同じ場合
            if (L2Constant.TVWL225TConst.KB_ONAJI.Same.Equals(item.KbOnaji))
            {
                // 表示無し
                return string.Empty;
            }

            return GetKokyakuMei(item.KnOkyakuse, item.KnOkyakume);
        }

        /// <summary>
        /// 顧客名②を取得
        /// </summary>
        /// <param name="item">来店通知チップ情報クラス</param>
        /// <returns>名義人欄表示名</returns>
        public string GetOkyakuMei2(SC9L20115VisitChipData item)
        {
            // 新規客の場合
            if (L2Constant.TVWL225TConst.FG_NEW.New.Equals(item.FgNew))
            {
                // 固定文言表示
                return "新規お客様";
            }

            // 名義人と使用者が同じ場合
            if (L2Constant.TVWL225TConst.KB_ONAJI.Same.Equals(item.KbOnaji))
            {
                // 名義人名を返却
                return GetKokyakuMei(item.KnOkyakuse, item.KnOkyakume);
            }

            // 使用者名を返却
            return GetKokyakuMei(item.KnSiyosei, item.KnSiyomei);
        }

        /// <summary>
        /// 来店チップのStyleClass名を取得
        /// </summary>
        /// <param name="areaType">エリアタイプ</param>
        /// <returns></returns>
        public string GetVisitChipClassName(string areaType)
        {
            return areaType.Equals("00") ? "visitChipInner visitChipDrop" : "visitChipInner";
        }

        /// <summary>
        /// 顧客名のStyleClass名を取得
        /// </summary>
        /// <param name="KbOnaji">名義人同一フラグ</param>
        /// <returns></returns>
        public string GetCstNameClassName(string KbOnaji)
        {
            if (KbOnaji.Equals("0"))
            {
                return "visCstInfoArea visCstName-Company";
            } 
            else
            {
                return "visCstInfoArea";
            }
        }

        /// <summary>
        /// 引取予定日時を表示用に「mm/dd hh：㎜」形式で取得
        /// </summary>
        /// <param name="item">来店通知チップ情報クラス</param>
        /// <returns>加工後の引取予定日時</returns>
        public string GetHikitoriDateTime(SC9L20115VisitChipData item)
        {
            string[] cdMokutekiList = item.CdUmokutekiAll.Split(',');
            if (cdMokutekiList == null || cdMokutekiList.Length == 0)
            {
                return string.Empty;
            }
            
            // サービス及びP利用が含まれない場合
            if (!cdMokutekiList.Contains(L2Constant.TVWL221MConst.CD_MOKUTEKI.Service) &&
                !cdMokutekiList.Contains(L2Constant.TVWL221MConst.CD_MOKUTEKI.UseParking))
            {
                return string.Empty;
            }

            DateTime? dt1 = null;
            DateTime? dt2 = null;

            // サービス
            if (cdMokutekiList.Contains(L2Constant.TVWL221MConst.CD_MOKUTEKI.Service))
            {
                // 出庫予定日時が設定されている場合
                if (item.DtSyukoyt != null)
                {
                    dt1 = item.DtSyukoyt;
                }

                // 戻り予定日時が設定されている場合
                if (!string.IsNullOrWhiteSpace(item.DdUmodori) && !string.IsNullOrWhiteSpace(item.TmUmodori))
                {
                    dt2 = DateTime.ParseExact(item.DdUmodori + item.TmUmodori, "yyyyMMddHHmm", null);
                }
            }
            // P利用
            else if (cdMokutekiList.Contains(L2Constant.TVWL221MConst.CD_MOKUTEKI.UseParking))
            {
                // 引取予定日が設定されている場合
                if (!string.IsNullOrWhiteSpace(item.DdHkyotei) && !string.IsNullOrWhiteSpace(item.TmHkyotei))
                {
                    dt1 = DateTime.ParseExact(item.DdHkyotei + item.TmHkyotei, "yyyyMMddHHmm", null);
                }

                // 戻り予定日時が設定されている場合
                if (!string.IsNullOrWhiteSpace(item.DdUmodori) && !string.IsNullOrWhiteSpace(item.TmUmodori))
                {
                    dt2 = DateTime.ParseExact(item.DdUmodori + item.TmUmodori, "yyyyMMddHHmm", null);
                }
            }

            // 共に指定されている場合
            if (dt1 != null && dt2 != null)
            {
                return GetDisplayValueOfDateTime(dt1 < dt2 ? dt2 : dt1);
            }
            if (dt1 != null && dt2 == null)
            {
                return GetDisplayValueOfDateTime(dt1);
            }
            else if (dt1 == null && dt2 != null)
            {
                return GetDisplayValueOfDateTime(dt2);
            }
            else
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// 引取予定日時を表示用に「mm/dd」形式で取得
        /// </summary>
        /// <param name="target">引取予定日時</param>
        /// <returns>加工後の引取予定日時</returns>
        public string GetHikitoriDate(string target)
        {
            // 設定値がない場合の表示値
            string defaultHikitoriDate = string.Empty;

            if (string.IsNullOrWhiteSpace(target))
            {
                return defaultHikitoriDate;
            }

            DateTime mDate;
            if (!DateTime.TryParseExact(target, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out mDate)) 
            {
                // 正しい形式に変換できなかった場合
                return defaultHikitoriDate;
            }

            return GetDisplayValueOfDay(mDate);
        }

        /// <summary>
        /// 引取予定日時を表示用に「hh：㎜」形式で取得
        /// </summary>
        /// <param name="target">引取予定日時</param>
        /// <returns>加工後の引取予定日時</returns>
        public string GetHikitoriTime(string target)
        {
            if (string.IsNullOrWhiteSpace(target))
            {
                return string.Empty;
            }

            DateTime mTime;
            if (!DateTime.TryParseExact(target, "HHmm", null, System.Globalization.DateTimeStyles.None, out mTime))
            {
                // 正しい形式に変換できなかった場合
                return string.Empty;
            }

            string ret = GetDisplayValueOfTime(mTime);

            if (ret.Equals("00:00"))
            {
                return string.Empty;
            }

            return ret;
        }

        /// <summary>
        /// ナンバー読取り失敗時文字列
        /// </summary>
        public string ReadingFailureStr { get; set; }

        /// <summary>
        /// ナンバー読取り失敗時スタイル
        /// </summary>
        /// <param name="str">ナンバー</param>
        /// <param name="rfStr">ナンバー読取り失敗時文字列</param>
        /// <returns>ナンバー読取り失敗時スタイル</returns>
        public string GetReadingFailureClass(string str)
        {
            var className = "";
            if (!string.IsNullOrEmpty(str) && str.IndexOf(this.ReadingFailureStr) != -1)
            {
                className = "unfinished";
            }
            return className;
        }

        /// <summary>
        /// 未来の来店予定情報を取得ナンバー読取り失敗時スタイル
        /// </summary>
        /// <param name="item">来店通知チップ情報クラス</param>
        /// <returns>未来の来店予定情報</returns>
        public string GetFutureVisitInfo(SC9L20115VisitChipData item)
        {
            if (string.IsNullOrWhiteSpace(item.DdMiraiYotei) && string.IsNullOrWhiteSpace(item.MjMiraiYotei))
            {
                return string.Empty;
            }

            var yoteiDate = string.Empty;
            DateTime mDate;
            if (DateTime.TryParseExact(item.DdMiraiYotei, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out mDate))
            {
                yoteiDate = GetDisplayValueOfDay(mDate);
            }
            return yoteiDate + " " + item.MjMiraiYotei;
        }
        #endregion
    }
}
