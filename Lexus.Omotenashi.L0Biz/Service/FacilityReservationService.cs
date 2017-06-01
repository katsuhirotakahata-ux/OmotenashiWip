using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 施設予約処理クラス
    /// </summary>
    public class FacilityReservationService : BaseService<L0ServiceContext, L0DbAccessContext>, IFacilityReservationService
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public FacilityReservationService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 施設リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的分類</param>
        /// <param name="dtYoyaku">取得日</param>
        /// <returns>施設リスト</returns>
        public List<FacilityModel> GetFacilityList(string cdKaisya, string cdTenpo, string cdMokuteki, string dtYoyaku)
        {
            // 取得日がなければ当日と判断する
            if (string.IsNullOrEmpty(dtYoyaku))
            {
                dtYoyaku = DateTime.Now.ToString("yyyyMMdd");
            }

            // 施設区分を取得
            string kbSisetu = GetSisetuKubun(cdMokuteki);

            var list = DbContext.FacilityReservation.GetFacilityList(cdKaisya, cdTenpo, kbSisetu, dtYoyaku);
            return list.Select(dto => new FacilityModel(dto)).ToList();
        }

        /// <summary>
        /// 指定された予約IDの施設予約リストを取得します。
        /// </summary>
        /// <param name="cdMokuteki">来店目的分類</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>施設予約リスト</returns>
        public List<FacilityReservationModel> GetFacilityReservationList(string cdMokuteki, decimal cdYoyaku, decimal cdRtt = 0)
        {
            decimal mokutekiYoyaku = DbContext.FacilityReservation.GetMokutekiYoyakuId(cdMokuteki, cdYoyaku, cdRtt);
            var list = DbContext.FacilityReservation.GetFacilityReservationList(mokutekiYoyaku);
            return list.Select(dto => new FacilityReservationModel(dto)).ToList();
        }

        /// <summary>
        /// 指定された予約ID以外の施設予約リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的分類</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="dtYoyaku">取得日</param>
        /// <returns>施設予約リスト</returns>
        public List<FacilityReservationModel> GetFacilityOtherReservationList(string cdKaisya, string cdTenpo, string cdMokuteki, decimal cdYoyaku, string dtYoyaku, decimal cdRtt = 0)
        {
            // 取得日がなければ当日と判断する
            if (string.IsNullOrEmpty(dtYoyaku))
            {
                dtYoyaku = DateTime.Now.ToString("yyyyMMdd");
            }

            // 施設区分を取得
            string kbSisetu = GetSisetuKubun(cdMokuteki);

            decimal mokutekiYoyaku = DbContext.FacilityReservation.GetMokutekiYoyakuId(cdMokuteki, cdYoyaku, cdRtt);
            var list = DbContext.FacilityReservation.GetFacilityOtherReservationList(cdKaisya, cdTenpo, kbSisetu,mokutekiYoyaku, dtYoyaku);
            return list.Select(dto => new FacilityReservationModel(dto)).ToList();
        }

        /// <summary>
        /// 指定した施設の予約が重複しているか確認します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdMokuteki">来店目的分類</param>
        /// <param name="reserve">施設予約情報</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>重複していなければ "OK" 。それ以外の場合はエラーメッセージ</returns>
        public string CheckFacilityReservation(string cdKaisya, string cdTenpo, string cdMokuteki, FacilityReservationModel reserve, decimal cdRtt = 0)
        {
            DateTime kaisiDate = GetDate(reserve.DdKaisi);
            DateTime syuryoDate = GetDate(reserve.DdSyuryo);
            DateTime date = new DateTime(Math.Min(kaisiDate.Ticks, syuryoDate.Ticks));
            DateTime maxDate = new DateTime(Math.Max(kaisiDate.Ticks, syuryoDate.Ticks));
            while (date <= maxDate)
            {
                string ymd = date.ToString("yyyyMMdd");
                var list = GetFacilityOtherReservationList(cdKaisya, cdTenpo, cdMokuteki, reserve.YoyakuId, ymd, cdRtt);
                foreach (var item in list)
                {
                    if (IsDuplicate(reserve, item))
                    {
                        return "他の予約と予約時間が重複しています";
                    }
                }
                date = date.AddDays(1);
            }

            return "OK";
        }

        /// <summary>
        /// 施設予約情報の取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDd">予約日</param>
        /// <param name="yoyakuCdList">予約IDリスト</param>
        /// <returns></returns>s
        public List<ReservationInfoModel> GetReservationInfo(string kaisyaCd, string tenpoCd, DateTime? yoyakuDd, decimal[] yoyakuCdList)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(kaisyaCd))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            if (String.IsNullOrEmpty(tenpoCd))
                throw new ArgumentException("Argment Err (tenpoCd)");

            if (yoyakuDd == null && (yoyakuCdList == null || yoyakuCdList.Length == 0))
                throw new ArgumentException("Argment Err (yoyakuDd||rttCd||yoyakuCd)");

            DataTable dto = DbContext.FacilityReservation.GetReservationInfo(kaisyaCd, tenpoCd, yoyakuDd, yoyakuCdList);

            List<ReservationInfoModel> reservationInfoModelList = new List<ReservationInfoModel>();
            if (dto != null && dto.Rows.Count > 0) {
                foreach (DataRow item in dto.Rows)
                {
                    ReservationInfoModel reservationInfoModel = new ReservationInfoModel(item);
                    reservationInfoModelList.Add(reservationInfoModel);
                }
            }
            return reservationInfoModelList;
        }

        /// <summary>
        /// yyyyMMdd形式の文字列から日付けを取得します。
        /// </summary>
        /// <param name="ymd"></param>
        /// <returns></returns>
        private DateTime GetDate(string ymd)
        {
            if (ymd == null || ymd.Length < 8)
            {
                return DateTime.Now.Date;
            }
            string s = string.Format("{0}/{1}/{2}",
                ymd.Substring(0, 4), ymd.Substring(4, 2), ymd.Substring(6, 2));
            DateTime date;
            if (DateTime.TryParse(s, out date) == false)
            {
                return DateTime.Now.Date;
            }
            return date;
        }

        /// <summary>
        /// yyyyMMdd, HHmm形式の文字列から日時を取得します。
        /// </summary>
        /// <param name="ymd"></param>
        /// <param name="hm"></param>
        /// <returns></returns>
        private DateTime GetDateTime(string ymd, string hm)
        {
            if (ymd == null || ymd.Length < 8 || hm == null || hm.Length < 4)
            {
                return DateTime.MinValue;
            }
            string s = string.Format("{0}/{1}/{2} {3}:{4}",
                ymd.Substring(0, 4), ymd.Substring(4, 2), ymd.Substring(6, 2),
                hm.Substring(0, 2), hm.Substring(2, 2));
            DateTime date;
            if (DateTime.TryParse(s, out date) == false)
            {
                return DateTime.MinValue;
            }
            return date;
        }

        /// <summary>
        /// 予約の施設・日時が重複しているか判定します。
        /// </summary>
        /// <param name="r1"></param>
        /// <param name="r2"></param>
        /// <returns>施設・日時が重複している場合は true</returns>
        private bool IsDuplicate(FacilityReservationModel r1, FacilityReservationModel r2)
        {
            if (r1.FacilityId != r2.FacilityId)
            {
                return false;
            }

            long st1 = GetDateTime(r1.DdKaisi, r1.TmKaisi).Ticks;
            long ed1 = GetDateTime(r1.DdSyuryo, r1.TmSyuryo).Ticks;
            long min1 = Math.Min(st1, ed1);
            long max1 = Math.Max(st1, ed1);

            long st2 = GetDateTime(r2.DdKaisi, r2.TmKaisi).Ticks;
            long ed2 = GetDateTime(r2.DdSyuryo, r2.TmSyuryo).Ticks;
            long min2 = Math.Min(st2, ed2);
            long max2 = Math.Max(st2, ed2);

            if (min1 < max2 && min2 < max1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 施設区分を取得します。
        /// </summary>
        /// <param name="cdMokuteki">来店目的分類</param>
        /// <returns>施設区分</returns>
        private string GetSisetuKubun(string cdMokuteki)
        {
            if (cdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.TestDrive)
            {
                return L1Constant.TVWL110MConst.KB_SISETU.TestDrive;
            }
            else if (cdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.Delivery)
            {
                return L1Constant.TVWL110MConst.KB_SISETU.Delivery;
            }
            else if (cdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.UseLounge)
            {
                return L1Constant.TVWL110MConst.KB_SISETU.UseLounge;
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
