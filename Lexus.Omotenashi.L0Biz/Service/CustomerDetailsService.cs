using System;
using System.Linq;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Configuration;
using System.Collections.Generic;
using System.Text;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class CustomerDetailsService : BaseService<L0ServiceContext, L0DbAccessContext>, ICustomerDetailsService
    {
        public CustomerDetailsService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// お客様情報を読み込みます。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <param name="rttCd"></param>
        /// <returns></returns>
        public CustomerDetailsPersonModel LoadCustomerDetailsPerson(string cdKaisya, string cdTenpo, decimal? cdVcl, decimal? cdCstmr, decimal? rttCd, DateTime? date = null)
        {
            var data = new CustomerDetailsPersonModel();
            data.CdKaisya = cdKaisya;
            data.Holder.CdKaisya = cdKaisya;
            data.User.CdKaisya = cdKaisya;
            data.Holder.CdStaffTen = cdTenpo;
            data.User.CdStaffTen = cdTenpo;
            data.CdVcl = cdVcl.HasValue ? cdVcl.Value : 0;
            data.CdRtt = rttCd.HasValue ? rttCd.Value : 0;

            if (date == null)
            {
                date = DateTime.Now;
            }

            if (cdCstmr.HasValue && cdCstmr != 0)
            {
                // 名義人情報取得
                // ※ 更新時に全データをAPIに渡す必要があるため、画面部品に関係無いデータも全て取得
                var holder = this.DbContext.CustomerDetails.GetCustomer(cdCstmr.Value);
                if (holder != null)
                {
                    data.Holder = new CustomerDetailsPersonInfoModel(holder);
                    data.User = new CustomerDetailsPersonInfoModel(holder);

                    if (!string.IsNullOrWhiteSpace(holder.MjSkaoimg))
                    {
                        string facePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
                        data.KaoImgPath = facePicPath + holder.MjSkaoimg.Replace('\\', '/');
                    }

                    if (!string.IsNullOrEmpty(holder.CdStaff))
                    {
                        var dto = this.DbContext.CustomerDetails.GetStaffPair(cdKaisya, holder.CdStaff);
                        if (dto != null)
                        {
                            data.Staff = new CustomerDetailsPersonStaffModel(dto);
                        }
                    }
                }

                if (cdVcl.HasValue && cdVcl != 0)
                {
                    // 使用者情報取得
                    // ※ 更新時に全データをAPIに渡す必要があるため、画面部品に関係無いデータも全て取得
                    var userId = this.DbContext.CustomerDetails.GetUserCstmrCd(cdVcl.Value, cdCstmr.Value);
                    if (userId != 0)
                    {
                        var user = this.DbContext.CustomerDetails.GetCustomer(userId);
                        if (user != null)
                        {
                            data.User = new CustomerDetailsPersonInfoModel(user);
                            if (!string.IsNullOrWhiteSpace(user.MjSkaoimg))
                            {
                                string facePicPath = ConfigurationManager.AppSettings["FacePicturePath"];
                                data.KaoImgPath = facePicPath + user.MjSkaoimg.Replace('\\', '/');
                            }
                        }
                    }

                    // 販売店舗取得
                    data.KjHanTenpoMei = this.DbContext.CustomerDetails.GetHanbaiTenpoName(cdVcl.Value, cdCstmr.Value);

                    // 担当サービス取得
                    data.Service = this.DbContext.CustomerDetails.GetServiceName(cdVcl.Value, cdCstmr.Value, date.Value);
                }
            }

            if (cdCstmr == null || cdCstmr == 0 || string.IsNullOrEmpty(data.Holder.CdDcstmr))
            {
                var staffList = this.DbContext.CustomerDetails.GetStaffPairList(cdKaisya, cdTenpo);
                foreach (var staffDto in staffList)
                {
                    data.StaffList.Add(new CustomerDetailsPersonStaffModel(staffDto));
                }
            }

            return data;
        }

        /// <summary>
        /// お客様情報の他タブ情報を読み込みます。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <returns></returns>
        public CustomerDetailsPersonModel LoadCustomerDetailsPersonOtherTab(string cdKaisya, string cdTenpo, decimal? cdVcl, decimal? cdCstmr)
        {
            var data = new CustomerDetailsPersonModel();
            data.CdKaisya = cdKaisya;
            data.Holder.CdKaisya = cdKaisya;
            data.User.CdKaisya = cdKaisya;
            data.Holder.CdStaffTen = cdTenpo;
            data.User.CdStaffTen = cdTenpo;
            data.CdVcl = cdVcl.HasValue ? cdVcl.Value : 0;

            if (cdCstmr.HasValue && cdCstmr != 0)
            {
                // 名義人情報取得
                var holder = this.DbContext.CustomerDetails.GetCustomer(cdCstmr.Value);
                if (holder != null)
                {
                    // 家族情報取得
                    if (!string.IsNullOrWhiteSpace(holder.CdDcstmr))
                    {
                        var dto = this.DbContext.CustomerDetails.GetCustomerBirthday(cdKaisya, holder.CdDcstmr);
                        var birthday = FormatBirthday(dto);
                        if (birthday != null)
                        {
                            var anniversary = new CustomerDetailsPersonAnniversaryModel();
                            anniversary.Name = holder.KjOkyakum;
                            anniversary.Relation = "本人";
                            anniversary.Event = "誕生日";
                            anniversary.Date = birthday;
                            data.Anniversaries.Add(anniversary);
                        }

                        var list = this.DbContext.CustomerDetails.GetCustomerFamilyBirthday(cdKaisya, holder.CdDcstmr, (birthday == null));
                        foreach (var family in list)
                        {
                            var familyBirthday = FormatBirthday(family);
                            if (familyBirthday != null)
                            {
                                var anniversary = new CustomerDetailsPersonAnniversaryModel();
                                anniversary.Name = family.KjSeimei;
                                anniversary.Relation = family.MjZokugara;
                                anniversary.Event = "誕生日";
                                anniversary.Date = familyBirthday;
                                data.Anniversaries.Add(anniversary);
                            }
                        }
                    }
                }
            }

            return data;
        }

        /// <summary>
        /// 誕生日を yyyy/MM/dd 形式に整形します。
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private string FormatBirthday(FamilyBirthdayDTO dto)
        {
            if (dto != null && dto.DdSeinen != null)
            {
                var ymd = dto.DdSeinen.Trim();
                if (ymd.Length == 8 && ymd != "00000000")
                {
                    return string.Format("{0}/{1}/{2}",
                        ymd.Substring(0, 4), ymd.Substring(4, 2), ymd.Substring(6, 2));
                }
            }
            return null;
        }

        /// <summary>
        /// 来店者情報を保存します。
        /// </summary>
        /// <param name="person"></param>
        public void CommitCustomerDetailsPerson(CustomerDetailsPersonModel person)
        {
            var holder = person.Holder.GetOmotenashiKokyakuModel();
            var user = person.User.GetOmotenashiKokyakuModel();

            if (holder.CdCstmr == 0)
            {
                // 新規登録
                if (IsSameName(holder, user) || IsEmptyName(user))
                {
                    user = null;
                }
            }
            else
            {
                // 更新
                if (holder.CdCstmr == user.CdCstmr)
                {
                    // 更新前は名義人と利用者が同一
                    if (IsSameName(holder, user) || IsEmptyName(user))
                    {
                        user = null;
                    }
                    else
                    {
                        // 利用者の名前が名義人から変更されたので、顧客IDを採番して新規登録
                        user = person.User.GetNewUserOmotenashiKokyakuModel();
                    }
                }
                else
                {
                    // 更新前は名義人と利用者が別
                    // ※ 利用者の削除は考慮していないので、名義人と同一名を入力してもそのままとする
                }
            }

            ServiceContext.OmotenashiKokyakuService.CreateUpdate(holder, user);

            if (person.CdVcl != 0)
            {
                // 予約の顧客情報を更新
                DbContext.CustomerDetails.UpdateReservationPerson(person.CdVcl, holder.CdCstmr, person.DtYoyaku);
            }

            if (person.CdRtt != 0)
            {
                // 来店通知の顧客情報を更新
                ServiceContext.NotifyVisitInfomationService.UpdateCstmr(person.CdRtt, holder, user);
            }

            // 採番された顧客IDを呼び出し元に戻す
            person.Holder.CdCstmr = holder.CdCstmr;
            person.User.CdCstmr = holder.CdCstmr;
            if (user != null)
            {
                person.User.CdCstmr = user.CdCstmr;
            }

            if (person.CdVcl != 0)
            {
                ServiceContext.OmotenashiKokyakuService.CreateUpdateRelation(person.CdVcl, person.Holder.CdCstmr.Value, person.User.CdCstmr);
            }
        }

        /// <summary>
        /// 名義人と利用者が同じ名前か判定します。
        /// </summary>
        /// <param name="holder">名義人</param>
        /// <param name="user">利用者</param>
        /// <returns>同じ名前の場合は true</returns>
        public bool IsSameName(OmotenashiKokyakuModel holder, OmotenashiKokyakuModel user)
        {
            return (holder.KnOkyakuse == user.KnOkyakuse
                && holder.KnOkyakume == user.KnOkyakume
                && holder.KjOkyakum == user.KjOkyakum);
        }

        /// <summary>
        /// 名前が未入力か判定します。
        /// </summary>
        /// <param name="user">利用者</param>
        /// <returns>未入力の場合は true</returns>
        public bool IsEmptyName(OmotenashiKokyakuModel user)
        {
            return (string.IsNullOrEmpty(user.KnOkyakuse)
                && string.IsNullOrEmpty(user.KnOkyakume)
                && string.IsNullOrEmpty(user.KjOkyakum));
        }

        /// <summary>
        /// おもてなし_車両基本を読み込む
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>車両情報クラス</returns>
        public CustomerDetailsCarModel LoadCustomerDetailsCar(decimal cdVcl, decimal cdCstmr)
        {

            var data = new CustomerDetailsCarModel();
            if (cdVcl == 0)
            {
                return null;
            }

            // おもてなし_車両基本を取得する
            // ※更新時に全データをAPIに渡す必要があるため、画面部品に関係無いデータも全て取得
            var car = this.DbContext.CustomerDetails.GetCustomerDetailsCar(cdVcl, cdCstmr);
            if (car == null) 
            {
                return null;
            }
            else 
            {
                data.CdVcl = car.CdVcl;
                data.CdCstmr = car.CdCstmr;
                data.CdKaisya = car.CdKaisya;
                data.CdNoRikusi = car.CdNoRikusi;
                data.KjRikusiM = car.KjRikusiM;
                data.KbNoSyasyu = car.KbNoSyasyu;
                data.CdNoGyotai = car.CdNoGyotai;
                data.CdNoGyotaiD = car.CdNoGyotaiD;
                data.NoNoSeiri = car.NoNoSeiri;
                data.MjSyamei = car.MjSyamei;
                data.MjColor = car.MjColor;
                data.DdSyotoro = car.DdSyotoro;
                data.CdHankaisy = car.CdHankaisy;
                data.CdHantenpo = car.CdHantenpo;
                data.MjFrameKat = car.MjFrameKat;
                data.NoFrame = car.NoFrame;
                data.KbSyutoku = car.KbSyutoku;
            }

            // 利用者情報取得
            var kekka = this.DbContext.CustomerDetails.GetUserCstmrCd(cdVcl, cdCstmr);
            if (kekka != 0)
            {
                data.CdRiyousya = kekka;
            }
            else
            {
                //取得できなかった場合は、「利用者 = 名義人」とする。
                data.CdRiyousya = data.CdCstmr;
            }

            return data;

        }

        /// <summary>
        /// おもてなし_車両基本と顧客関連性を保存する
        /// </summary>
        /// <param name="car">車両情報クラス</param>
        public void CommitCustomerDetailsCar(CustomerDetailsCarModel car)
        {
            CheckCustomerDetailsCar(car);

            OmotenashiSyaryoModel Syaryo = new OmotenashiSyaryoModel();
            Syaryo.CdVcl = car.CdVcl;
            Syaryo.CdCstmr = car.CdCstmr;
            Syaryo.CdKaisya = car.CdKaisya ?? string.Empty;
            Syaryo.CdNorikusi = car.CdNoRikusi ?? string.Empty;
            Syaryo.KjRikusim = car.KjRikusiM ?? string.Empty;
            Syaryo.KbNosyasyu = car.KbNoSyasyu ?? string.Empty;
            Syaryo.CdNogyotai = car.CdNoGyotai ?? string.Empty;
            Syaryo.CdNogyotaid = car.CdNoGyotaiD ?? string.Empty;
            Syaryo.NoNoseiri = car.NoNoSeiri ?? string.Empty;
            Syaryo.MjSyamei = car.MjSyamei ?? string.Empty;
            Syaryo.MjColor = car.MjColor ?? string.Empty;
            DateTime date;
            if (DateTime.TryParse(car.DdSyotoro, out date))
            {
                Syaryo.DdSyotoro = date;
            }
            else
            {
                Syaryo.DdSyotoro = null;
            }
            Syaryo.CdHankaisy = car.CdHankaisy ?? string.Empty;
            Syaryo.CdHantenpo = car.CdHantenpo ?? string.Empty;
            Syaryo.MjFramekat = car.MjFrameKat ?? string.Empty;
            Syaryo.NoFrame = car.NoFrame ?? string.Empty;
            Syaryo.KbSyutoku = car.KbSyutoku ?? string.Empty;

            // おもてなし_車両基本
            this.ServiceContext.OmotenashiSyaryoService.CreateUpdate(Syaryo);
            car.CdVcl = Syaryo.CdVcl;

            // 顧客関連性
            this.ServiceContext.OmotenashiKokyakuService.CreateUpdateRelation(Syaryo.CdVcl, Syaryo.CdCstmr, car.CdRiyousya);

            // 予約の車両情報を更新
            if (car.CdVcl != 0 && car.CdCstmr != 0)
            {
                this.DbContext.CustomerDetails.UpdateReservationCar(car.CdVcl, car.CdCstmr, car.DtYoyaku);
            }

            // 来店通知の車両情報を更新
            if (car.CdRtt != 0)
            {
                this.ServiceContext.NotifyVisitInfomationService.UpdateVcl(car.CdRtt, Syaryo);
            }
        }

        /// <summary>
        /// 入力された車両情報のチェックを行う。
        /// </summary>
        /// <param name="car"></param>
        private void CheckCustomerDetailsCar(CustomerDetailsCarModel car)
        {
            if (Encoding.GetEncoding("Shift_JIS").GetByteCount(car.KjRikusiM) > 8)
            {
                throw new ArgumentException("陸支名は全角4文字以内で入力してください");
            }

            if (Encoding.GetEncoding("Shift_JIS").GetByteCount(car.CdNoGyotaiD) > 3)
            {
                throw new ArgumentException("業態コードは3バイト以内で入力してください");
            }

            if (Encoding.GetEncoding("Shift_JIS").GetByteCount(car.MjSyamei) > 20)
            {
                throw new ArgumentException("車名は全角10文字、半角20文字以内で入力してください");
            }
        }

        /// <summary>
        /// eケア情報を読み込みます。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns></returns>
        public CustomerDetailsECareListModel LoadCustomerDetailsECare(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr)
        {
            var data = new CustomerDetailsECareListModel();
            data.ECareList = ServiceContext.ECareService.GetECareList(cdKaisya, cdTenpo, cdVcl, cdCstmr);
            return data;
        }

        public void CommitCustomerDetailsECare(CustomerDetailsECareListModel ecar)
        {
        }

        /// <summary>
        /// 新規作成した予約情報
        /// </summary>
        private const string NEW_ROW_FLAG = "1";

        /// <summary>
        /// おもてなしで作成した予約情報
        /// </summary>
        private const string LYOYAKU_OMOTENASHI = "1";

        /// <summary>
        /// 予約の無い来店で来店目的を入力するために作成した予約情報（来店予約リストDBには登録しない）
        /// </summary>
        private const string LYOYAKU_MOKUTEKI_ONLY = "M";

        /// <summary>
        /// 商品車整備の入出庫区分
        /// </summary>
        private const string NYUSYUKKO_SYOHINSYASEIBI = "15";

        /// <summary>
        /// 引渡納車の入出庫区分
        /// </summary>
        private const string NYUSYUKKO_HIKITORINOSYA = "21";

        /// <summary>
        /// 納車の入出庫区分
        /// </summary>
        private const string NYUSYUKKO_NOSYA = "22";

        /// <summary>
        /// 来店予定のステータス
        /// </summary>
        private const string STATUS_RAITEN_YOTEI = "01";

        /// <summary>
        /// 予約時間入力表示間隔のデフォルト値
        /// </summary>
        private const int RESERVATION_TIME_INTERVAL_DEFAULT = 15;

        /// <summary>
        /// 予約時間入力表示間隔の設定値マスタ業務ブロックコード
        /// </summary>
        private const string RESERVATION_TIME_INTERVAL_BLOCK_CD = "L01";

        /// <summary>
        /// 予約時間入力表示間隔の設定値マスタ設定値コード
        /// </summary>
        private const string RESERVATION_TIME_INTERVAL_SETTING_CD = "0002";

        /// <summary>
        /// 予約情報を読み込みます。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public CustomerDetailsReservationListModel LoadCustomerDetailsReservation(string cdKaisya, string cdTenpo, decimal? cdYoyaku, decimal? cdRtt)
        {
            var data = new CustomerDetailsReservationListModel();
            data.CdKaisya = cdKaisya;
            data.CdTenpo = cdTenpo;

            var mokutekiList = DbContext.CustomerDetails.GetMokutekiList(cdKaisya, cdTenpo);
            foreach (var mokuteki in mokutekiList)
            {
                data.MokutekiList.Add(new CustomerDetailsReservationMokutekiModel(mokuteki));
            }
            var nyusyukkoMaster = DbContext.CustomerDetails.GetNyusyukkoMaster(cdKaisya, cdTenpo);

            if (cdYoyaku.HasValue && cdYoyaku != 0 &&
                !(cdRtt.HasValue && cdRtt != 0))
            {
                // 指定された予約IDの予約情報読み込み
                data.CdYoyaku = cdYoyaku.Value;
                var dto = DbContext.CustomerDetails.GetReservation(cdYoyaku.Value);
                if (dto != null)
                {
                    data.ReserveList.Add(new CustomerDetailsReservationModel(dto, nyusyukkoMaster));
                }
            }
            else if (cdRtt.HasValue && cdRtt != 0)
            {
                // 来店通知IDに紐づく予約情報読み込み
                data.CdRtt = cdRtt.Value;
                var ukestCd = DbContext.CustomerDetails.GetRaitenUkestCd(cdRtt.Value);
                var list = DbContext.CustomerDetails.GetReservationList(cdRtt.Value);
                foreach (var dto in list)
                {
                    if (dto.CdNyushukko != NYUSYUKKO_SYOHINSYASEIBI &&
                        dto.CdNyushukko != NYUSYUKKO_HIKITORINOSYA &&
                        dto.CdNyushukko != NYUSYUKKO_NOSYA)
                    {
                        data.ReserveList.Add(new CustomerDetailsReservationModel(dto, nyusyukkoMaster, ukestCd));
                    }
                }
                if (data.ReserveList.Count == 0)
                {
                    // 予約の無い来店通知の来店目的入力用
                    var dto = DbContext.CustomerDetails.GetRaitenMokuteki(cdRtt.Value);
                    if (dto != null)
                    {
                        var reserve = new CustomerDetailsReservationModel();
                        reserve.KbLYoyaku = LYOYAKU_MOKUTEKI_ONLY;
                        reserve.Checked = false;
                        reserve.CdMokuteki = dto.CdMokuteki;
                        reserve.MjMokuP = dto.MjMokup;
                        reserve.MjMem = dto.MjMem;
                        data.ReserveList.Add(reserve);
                    }
                }
            }
            else
            {
                // 新規予約入力
                var reserve = new CustomerDetailsReservationModel();
                reserve.CdYoyaku = DbContext.CustomerDetails.GetYoyakuId();
                reserve.KbNewRow = NEW_ROW_FLAG;
                reserve.KbLYoyaku = LYOYAKU_OMOTENASHI;
                reserve.CdKaisya = cdKaisya;
                reserve.CdTenpo = cdTenpo;
                reserve.DtYoyaku = DateTime.Now.ToString("yyyyMMdd");
                reserve.CdStatus = STATUS_RAITEN_YOTEI;
                reserve.Checked = true;
                data.ReserveList.Add(reserve);
            }

            // 予約時間入力表示間隔を設定
            data.TimeInterval = RESERVATION_TIME_INTERVAL_DEFAULT;
            var sm = ServiceContext.SettingMaster.GetSettingMaster(cdKaisya, cdTenpo,
                RESERVATION_TIME_INTERVAL_BLOCK_CD, RESERVATION_TIME_INTERVAL_SETTING_CD);
            if (sm != null)
            {
                int interval;
                if (int.TryParse(sm.SettingValue, out interval))
                {
                    data.TimeInterval = interval;
                }
            }

            return data;
        }

        /// <summary>
        /// 予約情報を保存します。
        /// </summary>
        /// <param name="reservation"></param>
        public void CommitCustomerDetailsReservation(CustomerDetailsReservationListModel reservation)
        {
            foreach (var reserve in reservation.ReserveList)
            {
                if (reserve.KbLYoyaku == LYOYAKU_OMOTENASHI)
                {
                    if (reserve.CdYoyaku == 0 || reserve.KbNewRow == NEW_ROW_FLAG)
                    {
                        CreateReservation(reserve);
                    }
                    else
                    {
                        UpdateReservation(reserve);
                    }
                    if (IsCarWashReserve(reservation.MokutekiList, reserve.CdMokuteki, reserve.TmYotei))
                    {
                        DbContext.CustomerDetails.UpdateReservationWorkEnd(
                            reserve.CdYoyaku, reserve.DdSgyoed ?? string.Empty, reserve.TmSgyoed ?? string.Empty);
                    }
                }
            }

            if (reservation.CdRtt > 0)
            {
                var list = new List<ReservationModel>();
                foreach (var reserve in reservation.ReserveList)
                {
                    if (reserve.Checked)
                    {
                        ServiceContext.ReservationsCustomer.Visit(reserve.CdYoyaku, reservation.CdRtt);
                        if (reserve.KbLYoyaku != LYOYAKU_MOKUTEKI_ONLY)
                        {
                            list.Add(reserve.GetReservationModel());
                        }
                    }
                    else if (reserve.CdRtt != 0)
                    {
                        ServiceContext.ReservationsCustomer.VisitCancel(reserve.CdYoyaku);
                    }

                    if (IsCarWashReserve(reservation.MokutekiList, reserve.OriginalCdMokuteki, reserve.OriginalTmYotei) &&
                        !IsCarWashReserve(reservation.MokutekiList, reserve.CdMokuteki, reserve.TmYotei))
                    {
                        CancelCarWash(reserve.CdKaisya, reserve.CdTenpo, reserve.CdYoyaku, reserve.CdVcl);
                    }
                }

                if (list.Count > 0)
                {
                    // 来店通知の予約情報を更新
                    ServiceContext.NotifyVisitInfomationService.UpdateYotei(
                        reservation.CdRtt, list);
                }

                if (reservation.ReserveList.Count == 1 &&
                    reservation.ReserveList[0].KbLYoyaku == LYOYAKU_MOKUTEKI_ONLY)
                {
                    // 来店通知の目的を更新
                    ServiceContext.NotifyVisitInfomationService.UpdateMokuteki(
                        reservation.CdRtt,
                        reservation.ReserveList[0].MjMokuP,
                        reservation.ReserveList[0].CdMokuteki,
                        reservation.ReserveList[0].MjMem);
                }
            }
        }

        /// <summary>
        /// 予約情報を作成します。
        /// </summary>
        /// <param name="reserve"></param>
        public void CreateReservation(CustomerDetailsReservationModel reserve)
        {
            if (reserve.CdUserCstmr == reserve.CdCstmr)
            {
                reserve.CdUserCstmr = 0;
            }
            if (reserve.CdYoyaku == 0)
            {
                reserve.CdYoyaku = DbContext.CustomerDetails.GetYoyakuId();
            }
            ReservationDTO dto = reserve.GetReservationDTO();

            // 誕生日フラグの設定
            dto.KbExtbirth = "0";
            var yoyakuDate = DateTime.Parse(string.Format("{0}/{1}/{2}",
                dto.DtYoyaku.Substring(0, 4), dto.DtYoyaku.Substring(4, 2), dto.DtYoyaku.Substring(6, 2)));
            var cstmr = this.DbContext.CustomerDetails.GetCustomer(reserve.CdCstmr);
            if (cstmr != null && !string.IsNullOrWhiteSpace(cstmr.CdDcstmr))
            {
                var birth = this.DbContext.CustomerDetails.GetCustomerBirthday(cstmr.CdKaisya, cstmr.CdDcstmr);
                if (birth != null && IsBirthdayWithinOneWeek(birth, yoyakuDate))
                {
                    dto.KbExtbirth = "1";
                }
                else
                {
                    var list = this.DbContext.CustomerDetails.GetCustomerFamilyBirthday(cstmr.CdKaisya, cstmr.CdDcstmr, true);
                    foreach (var fbirth in list)
                    {
                        if (IsBirthdayWithinOneWeek(fbirth, yoyakuDate))
                        {
                            dto.KbExtbirth = "1";
                            break;
                        }
                    }
                }
            }

            // eケアフラグの設定
            DateTime date = yoyakuDate.AddMonths(-6);
            DateTime lastDate = DbContext.CustomerDetails.GetLastEnterTheShedDate(reserve.CdVcl, reserve.CdCstmr);
            if (date < lastDate)
            {
                date = lastDate;
            }
            var eCareList = ServiceContext.ECareService.GetECareList(reserve.CdKaisya, reserve.CdTenpo, reserve.CdVcl, reserve.CdCstmr);
            if (eCareList.Count == 0)
            {
                dto.KbExtecare = "0";
            }
            else
            {
                dto.KbExtecare = "1";
            }

            // ○特フラグの設定
            if (string.IsNullOrEmpty(cstmr.KjKyayobi1) && string.IsNullOrEmpty(cstmr.KjKyayobi2))
            {
                dto.KbExtvip = "0";
            }
            else
            {
                dto.KbExtvip = "1";
            }

            DbContext.CustomerDetails.CreateReservation(dto, reserve.CdUserCstmr);
            
        }

        /// <summary>
        /// 誕生日が予約日から一週間以内か判定します。
        /// </summary>
        /// <param name="birthday"></param>
        /// <param name="yoyaku"></param>
        /// <returns></returns>
        private bool IsBirthdayWithinOneWeek(FamilyBirthdayDTO birthday, DateTime yoyaku)
        {
            DateTime date;
            if (DateTime.TryParse(FormatBirthday(birthday), out date))
            {
                DateTime check = new DateTime(yoyaku.Year, date.Month, date.Day);
                if (yoyaku.Month == 1 && check.Month == 12)
                {
                    check = check.AddYears(-1);
                }
                else if (yoyaku.Month == 12 && check.Month == 1)
                {
                    check = check.AddYears(1);
                }
                DateTime begin = yoyaku.AddDays(-7);
                DateTime end = yoyaku.AddDays(7);
                if (begin <= check && check <= end)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 予約情報を更新します。
        /// </summary>
        /// <param name="reserve"></param>
        private void UpdateReservation(CustomerDetailsReservationModel reserve)
        {
            ReservationDTO dto = reserve.GetReservationDTO();
            DbContext.CustomerDetails.UpdateReservation(dto);
        }

        /// <summary>
        /// 洗車予約を行うか判定します。
        /// </summary>
        /// <param name="mokutekiList"></param>
        /// <param name="mokutekiCd"></param>
        /// <param name="yoyakuTime"></param>
        /// <returns></returns>
        private bool IsCarWashReserve(List<CustomerDetailsReservationMokutekiModel> mokutekiList, string mokutekiCd, string yoyakuTime)
        {
            if (string.IsNullOrEmpty(yoyakuTime) || yoyakuTime == "0000")
            {
                return false;
            }

            foreach (var mokuteki in mokutekiList)
            {
                if (mokuteki.CdMokuteki == mokutekiCd)
                {
                    return (mokuteki.KbMokuteki == "2");
                }
            }

            return false;
        }

        /// <summary>
        /// 洗車を予約します。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="yoyakuId"></param>
        /// <param name="vclCd"></param>
        /// <param name="yoyakuDate"></param>
        /// <param name="yoyakuTime"></param>
        public string ReserveCarWash(string kaisyaCd, string tenpoCd, decimal yoyakuId, decimal vclCd, string yoyakuDate, string yoyakuTime)
        {
            string s = string.Format("{0}/{1}/{2} {3}:{4}",
                yoyakuDate.Substring(0, 4), yoyakuDate.Substring(4, 2), yoyakuDate.Substring(6, 2),
                yoyakuTime.Substring(0, 2), yoyakuTime.Substring(2, 2));
            DateTime dt = DateTime.Parse(s);
            var info = ServiceContext.VehicleWash.SetReservDetail(kaisyaCd, tenpoCd, vclCd, yoyakuId, dt);
            if (info == null)
            {
                // 洗車予約に失敗
                Log.Error("VehicleWash.SetReservWash return null.");
                throw new InvalidOperationException("空き枠が存在しない");
            }
            if (info.Result != 0)
            {
                // 洗車予約に失敗
                string msg = string.Format("VehicleWash.SetReservWash result: {0}", info.Result);
                Log.Error(msg);
                throw new InvalidOperationException("空き枠が存在しない");
            }
            string date = info.WashEndTime.ToString("yyyyMMdd");
            string time = info.WashEndTime.ToString("HHmm");
            DbContext.CustomerDetails.UpdateReservationWorkEnd(yoyakuId, date, time);
            return date + time;
        }

        /// <summary>
        /// 洗車予約をキャンセルします。
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="yoyakuId"></param>
        /// <param name="vclCd"></param>
        public void CancelCarWash(string kaisyaCd, string tenpoCd, decimal yoyakuId, decimal vclCd)
        {
            try
            {
                int count = ServiceContext.VehicleWash.SetReservWashCancel(kaisyaCd, tenpoCd, "1", vclCd, yoyakuId, null);
                if (count != 1)
                {
                    // 洗車予約のキャンセルに失敗
                    string msg = string.Format("VehicleWash.SetReservWashCancel count: {0}", count);
                    Log.Error(msg);
                }
                DbContext.CustomerDetails.UpdateReservationWorkEnd(yoyakuId, string.Empty, string.Empty);
            }
            catch (ApplicationException ex)
            {
                Log.Error(ex.Message);
                if (ex.Message.IndexOf("DB Update Err (AC9L30914 SetReservWashCancel") != -1)
                {
                    // 現状ではキャンセル件数が 0 件でエラーが投げられるので、
                    // 無視する
                }
                else
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// ToDoリストを読み込みます。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdTodoId">ToDoリストID</param>
        /// <returns></returns>
        public CustomerDetailsTodoListModel LoadCustomerDetailsTodoList(string cdKaisya, string cdTenpo, decimal? cdTodoId)
        {
            var data = new CustomerDetailsTodoListModel();

            var staffList = DbContext.CustomerDetails.GetStaffList(cdKaisya, cdTenpo);
            foreach (var staffDto in staffList)
            {
                data.StaffList.Add(new CustomerDetailsTodoStaffModel(staffDto));
            }

            if (cdTodoId.HasValue)
            {
                var todoList = DbContext.CustomerDetails.GetTodoList(cdTodoId.Value);
                foreach (var todoDto in todoList)
                {
                    data.TodoList.Add(new CustomerDetailsTodoModel(todoDto));
                }
            }

            return data;
        }

        /// <summary>
        /// ToDoリストを保存します。
        /// </summary>
        /// <param name="todoList">ToDoリスト</param>
        public void CommitCustomerDetailsTodoList(CustomerDetailsTodoListModel todoList)
        {
            if (todoList.CdYoyaku.HasValue && todoList.CdYoyaku != 0 &&
                todoList.CdRtt.HasValue && todoList.CdRtt != 0)
            {
                if (!DbContext.CustomerDetails.IsConnected(todoList.CdYoyaku.Value, todoList.CdRtt.Value))
                {
                    // 予約と来店通知の関連付けが解除されたので、ここでは来店通知に対する更新を行わない
                    todoList.CdRtt = 0;
                }
            }

            for (var i = todoList.TodoList.Count - 1; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(todoList.TodoList[i].MjNaiyo))
                {
                    todoList.TodoList.RemoveAt(i);
                }
            }
            if (todoList.TodoList.Count == 0)
            {
                if (todoList.CdTodoId.HasValue && todoList.CdTodoId != 0)
                {
                    this.DbContext.CustomerDetails.DeleteTodoList(todoList.CdTodoId.Value);
                }
                if (todoList.CdYoyaku.HasValue && todoList.CdYoyaku != 0)
                {
                    this.DbContext.CustomerDetails.UpdateReservationListTodoId(todoList.CdYoyaku.Value, null);
                }
                if (todoList.CdRtt.HasValue && todoList.CdRtt != 0)
                {
                    this.DbContext.CustomerDetails.UpdateRaitenTsuchiListTodoId(todoList.CdRtt.Value, 0);
                }
            }
            else
            {
                if (!todoList.CdTodoId.HasValue || todoList.CdTodoId == 0)
                {
                    todoList.CdTodoId = this.DbContext.CustomerDetails.GetTodoId();
                }
                else
                {
                    foreach (string kotei in CustomerDetailsTodoProc.All)
                    {
                        int count = todoList.TodoList.Count(todo => todo.CdKotei == kotei);
                        this.DbContext.CustomerDetails.DeleteUnnecessaryTodoList(
                            todoList.CdTodoId.Value, kotei, string.Format("{0:00}", count));
                    }
                }
                foreach (string kotei in CustomerDetailsTodoProc.All)
                {
                    foreach (var item in todoList.TodoList
                        .Where(todo => todo.CdKotei == kotei)
                        .Select((todo, index) => new {Todo = todo, Rnban = index+1})) 
                    {
                        if (item.Rnban > 99)
                        {
                            throw new OverflowException(
                                string.Format("工程{0}のToDo項目数が99を超えている{1}", kotei, item.Rnban));
                        }
                        var dto = new TodoDTO();
                        dto.CdTodoid = todoList.CdTodoId.Value;
                        dto.CdKotei = item.Todo.CdKotei;
                        dto.CdRnban = string.Format("{0:00}", item.Rnban);
                        dto.MjNaiyo = item.Todo.MjNaiyo;
                        dto.MjTuti = item.Todo.MjTuti;
                        dto.CdSyain = item.Todo.CdSyain;
                        dto.CdSksisya = this.UserId;
                        dto.CdSksikino = this.ProgramId;
                        this.DbContext.CustomerDetails.UpdateTodoList(dto);
                    }
                }
                if (todoList.CdYoyaku.HasValue && todoList.CdYoyaku != 0)
                {
                    this.DbContext.CustomerDetails.UpdateReservationListTodoId(todoList.CdYoyaku.Value, todoList.CdTodoId.Value);
                }
                if (todoList.CdRtt.HasValue && todoList.CdRtt != 0)
                {
                    this.DbContext.CustomerDetails.UpdateRaitenTsuchiListTodoId(todoList.CdRtt.Value, todoList.CdTodoId.Value);
                }
            }
        }

        /// <summary>
        /// 留意事項を読み込みます。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="date">対象日</param>
        /// <returns></returns>
        public CustomerDetailsCautionListModel LoadCustomerDetailsCautionList(string cdKaisya, string cdTenpo, decimal? cdVcl, decimal? cdCstmr, DateTime date)
        {
            var data = new CustomerDetailsCautionListModel();

            if (cdVcl.HasValue && cdVcl.Value != 0 && cdCstmr.HasValue && cdCstmr.Value != 0)
            {
                var cationList = DbContext.CustomerDetails.GetCautionList(cdKaisya, cdTenpo, cdVcl.Value, cdCstmr.Value);
                foreach (var cationDto in cationList)
                {
                    if (!string.IsNullOrEmpty(cationDto.MjRyuui))
                    {
                        foreach (var s in cationDto.MjRyuui.Split(','))
                        {
                            data.CautionList.Add(new CustomerDetailsCautionModel(cationDto, s));
                        }
                    }
                }

                data.MjZyuyoMem = DbContext.CustomerDetails.GetZyuyoMemo(cdKaisya, cdCstmr.Value);
                data.MjSmbMem = DbContext.CustomerDetails.GetSmbMemo(cdKaisya, cdVcl.Value, cdCstmr.Value, date);
            }

            return data;
        }

        /// <summary>
        /// 留意事項を保存します。
        /// </summary>
        /// <param name="cautionList"></param>
        public void CommitCustomerDetailsCautionList(CustomerDetailsCautionListModel cautionList)
        {
            var exists = "0";
            foreach (string kotei in CustomerDetailsCautionProc.All)
            {
                // 店舗個別の留意事項
                // ※現時点では画面で全店舗・個別店舗の選択が無いので、全データに店舗コードを設定して登録
                CautionDTO dto = new CautionDTO();
                dto.CdKaisya = cautionList.CdKaisya;
                dto.CdTenpo = cautionList.CdTenpo;
                dto.CdVcl = cautionList.CdVcl;
                dto.CdCstmr = cautionList.CdCstmr;
                dto.CdKotei = kotei;
                dto.MjRyuui = string.Join(",", cautionList.CautionList
                    .Where(caution => (caution.CdKotei == kotei) &&
                        !string.IsNullOrEmpty(caution.MjRyuui))
                    .Select(caution => caution.EscapeRyuui));
                if (string.IsNullOrEmpty(dto.MjRyuui))
                {
                    DbContext.CustomerDetails.DeleteCautionList(dto);
                }
                else
                {
                    DbContext.CustomerDetails.UpdateCautionList(dto);
                    exists = "1";
                }

                // 全店舗共通の留意事項
                // ※現時点では対応しない
                // 　読み込み時に店舗コードnullでも店舗コードを設定して登録するので
                // 　データの整合性を取る(重複データを作成させない)ため店舗コードnullのデータを削除する
                dto.CdTenpo = string.Empty;
                DbContext.CustomerDetails.DeleteCautionList(dto);
            }
            if (cautionList.CdCstmr != 0)
            {
                ServiceContext.NotifyVisitInfomationService.UpdateRyuui(
                    cautionList.CdKaisya, cautionList.CdTenpo, cautionList.CdCstmr, exists);
            }
        }
    }
}
