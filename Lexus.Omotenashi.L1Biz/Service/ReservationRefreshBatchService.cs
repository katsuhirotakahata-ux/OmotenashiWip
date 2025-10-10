using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L1Biz.Service.Interface;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.Common.Util;
using System.Globalization;
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualBasic;

namespace Lexus.Omotenashi.L1Biz.Service
{
    public class ReservationRefreshBatchService : BaseService<L1ServiceContext, L1DbAccessContext>, IReservationRefreshBatchService
    {
        #region 定数定義
        // プログラムID定数
        const string strProgramId = "BC9L10104";

        // 店舗コードの項目長定義
        const int tenpoItemLength = 3;

        #endregion

        public ReservationRefreshBatchService(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 来店予定DBの洗い替え
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <param name="strCurrentDate">処理日</param>
        public void ReservationRefresh(string strKaisya, string strTenpo, string strCurrentDate = null)
        {
            // 設定ファイルに処理日指定が無い場合、処理当日を設定
            if (string.IsNullOrEmpty(strCurrentDate))
            {
                strCurrentDate = DateTime.Now.ToString("yyyyMMdd");
            }

            // 取得対象更新日、コンソール出力
            Console.WriteLine("TargetRange:{0} ~ ", strCurrentDate);
            // 取得対象更新日、ログ出力
            Log.Info(string.Format("TargetRange:{0} ~ ", strCurrentDate));

            // 来店予定DBを抽出（処理日以降）
            var yoyakuList = this.DbContext.ReservationRefreshBatch.ReservationRefresh(strKaisya, strTenpo, strCurrentDate);

            // 抽出件数をコンソール出力
            Console.WriteLine("ReservationRefresh. count:{0} ", yoyakuList.Count);
            // 抽出件数をログ出力
            Log.Info(string.Format("ReservationRefresh. count:{0} ", yoyakuList.Count));

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Writing data started...", DateTime.Now);

            // 項目編集してDBに書き込む
            foreach (GetReservationBatchDTO dto in yoyakuList)
            {
                EditDetails(dto);
            }

            Console.WriteLine("GetReservationBatch. count:{0} ", yoyakuList.Count);
            Log.Info(string.Format("GetReservationBatch. count:{0} ", yoyakuList.Count));
        }

        /// <summary>
        /// 項目の編集・移送
        /// </summary>
        /// <param name="dto">GetReservationBatchDTO</param>
        private void EditDetails(GetReservationBatchDTO dto)
        {
            ReservationDTO update = new ReservationDTO();

            // おもてなし予約ID
            update.CdYoyaku = dto.NOYOYAKUID;

            // 本人と家族の生年月日から誕生日フラグを設定する
            if (IsBirthdayRecent(dto))
            {
                update.KbExtbirth = "1";
            }
            else
            {
                update.KbExtbirth = "0";
            }

            // eケアフラグ
            if (IsApplyEcare(dto))
            {
                update.KbExtecare = "1";
            }
            else
            {
                update.KbExtecare = "0";
            }

            if (string.IsNullOrWhiteSpace(dto.KBKYAYOBI1) &&
                string.IsNullOrWhiteSpace(dto.KBKYAYOBI2))
            {
                update.KbExtvip = "0";
            }
            else
            {
                update.KbExtvip = "1";
            }

            // おもてなし「来店予定リストＤＢ」更新呼び出し
            this.DbContext.Updreservation.UpdateReservationFlags(update);

        }

        /// <summary>
        /// 使用者または家族の誕生日が来店予定日の直近であるかどうか
        /// </summary>
        /// <param name="dto">GetReservationBatchDTO</param>
        /// <returns></returns>
        private bool IsBirthdayRecent(GetReservationBatchDTO dto)
        {
            //来店予定日が未設定の場合は判定不可のためfalse
            if (string.IsNullOrEmpty(dto.DDYOTEI) || dto.DDYOTEI.Length < 8)
            {
                return false;
            }

            //本人の誕生日を判定
            if (dto.DDSEINEN != null && InRegion(dto.DDSEINEN, dto.DDYOTEI))
            {
                return true;
            }

            //おもてなし-UT664 DEL START
            //家族の誕生日を判定
            //if (dto.FMLBTHS == null)
            //{
            //    return false;
            //}
            //foreach (var bday in dto.FMLBTHS)
            //{
            //    if (InRegion(bday, dto.DDYOTEI))
            //    {
            //        return true;
            //    }
            //}
            //おもてなし-UT664 DEL END

            return false;
        }

        /// <summary>
        /// 直近の前後7日間かどうか判定する
        /// </summary>
        /// <param name="dts">日付を表す8桁文字列</param>
        /// <param name="yoteibi">来店予定年月日</param>
        /// <returns></returns>
        private bool InRegion(string dts, string yoteibi)
        {
            //誕生日が未設定の場合は判定不可のためfalse
            if (string.IsNullOrEmpty(dts) || dts.Length < 8)
            {
                return false;
            }

            int beforeDays = -7;
            int afterDays = 7;

            //現在日時をDatetime変換
            string formattedToday = string.Format("{0}/{1}/{2}", yoteibi.Substring(0, 4), yoteibi.Substring(4, 2), yoteibi.Substring(6, 2));
            DateTime dtToday;
            if (!DateTime.TryParse(formattedToday, out dtToday))
            {
                return false;
            }

            //対象の生年月日を現在年で生成
            string formatted = string.Format("2000/{0}/{1}", dts.Substring(4, 2), dts.Substring(6, 2));
            DateTime dtBirthday;
            if (!DateTime.TryParse(formatted, out dtBirthday))
            {
                return false;
            }
            DateTime dtWork = new DateTime(dtToday.Year, dtBirthday.Month, 1);
            dtBirthday = dtWork.AddDays(dtBirthday.Day - 1);

            //年またぎ調整
            if (dtToday.Month == 1 && dtBirthday.Month == 12)
            {
                dtBirthday = dtBirthday.AddYears(-1);
            }
            else if (dtToday.Month == 12 && dtBirthday.Month == 1)
            {
                dtBirthday = dtBirthday.AddYears(1);
            }

            DateTime begind = dtToday.AddDays(beforeDays);
            DateTime endd = dtToday.AddDays(afterDays);

            if (dtBirthday >= begind && dtBirthday <= endd)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// eケアに該当するかどうか
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        private bool IsApplyEcare(GetReservationBatchDTO dto)
        {
            if (dto.CDVCL.HasValue && dto.CDCSTMR.HasValue)
            {
                L0ServiceContext l0Context = new L0ServiceContext(strProgramId, this.ServiceContext.HanbaitenCd);
                var list = l0Context.ECareService.GetECareList(dto.CdKaisya, dto.CDTENPO, dto.CDVCL.Value, dto.CDCSTMR.Value);
                if (list.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}