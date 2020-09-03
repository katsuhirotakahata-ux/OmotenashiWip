using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L1Biz.Models;
using Lexus.Omotenashi.L1Biz.Service.Interface;
using Lexus.Omotenashi.L1Biz.SfApi;
using Lexus.Omotenashi.L1DbAccess;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.ServiceModel;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Lexus.Omotenashi.L1Biz.Service
{
    /// <summary>
    /// 各他システムからの来店予定情報をおもてなし予約情報に取込
    /// </summary>
    public class GetReservationBatchService : BaseService<L1ServiceContext, L1DbAccessContext>, IGetReservationBatchService
    {
        #region 定数定義

        /// <summary>
        ///  納車区分定数定義 : 待ち
        /// </summary>
        const string strMati = "0";
        /// <summary>
        ///  納車区分定数定義 : 納車引取
        /// </summary>
        const string strNobiki = "1";
        /// <summary>
        ///  納車区分定数定義 : 納車
        /// </summary>
        const string strNousya = "2";
        /// <summary>
        ///  納車区分定数定義 : 引取
        /// </summary>
        const string strHikitori = "3";
        /// <summary>
        ///  納車区分定数定義 : 預り
        /// </summary>
        const string strAzukari = "4";

        /// <summary>
        ///  入庫、引渡定数定義 : 入庫
        /// </summary>
        const string strNyuko = "1";
        /// <summary>
        ///  入庫、引渡定数定義 : 引渡
        /// </summary>
        const string strHikiwatasi = "2";

        /// <summary>
        /// 来店目的表示：洗車
        /// </summary>
        const string strCarwash = "洗車";
        /// <summary>
        ///  来店目的コード編集用定数 : 10=サービス
        /// </summary>
        const string strRaitenService = "10";
        /// <summary>
        ///  来店目的コード編集用定数 : 20=洗車
        /// </summary>
        const string strRaitenCarwash = "20";
        /// <summary>
        ///  来店目的コード編集用定数 : 99=その他
        /// </summary>
        const string strRaitenOther = "99";

        /// <summary>
        ///  店舗コードの項目長=3
        /// </summary>
        const int tenpoItemLength = 3;

        /// <summary>
        ///  SMB予約IDの項目長=10
        /// </summary>
        const int raitenIdItemLength = 10;

        /// <summary>
        ///  顧客分類編集用定義 : 新車
        /// </summary>
        const string strKubunSinsya = "1";
        /// <summary>
        ///  顧客分類編集用定義 : CPO
        /// </summary>
        const string strKubunCPO = "2";
        /// <summary>
        ///  顧客新旧区分：新
        /// </summary>
        const string strSinsya = "新";
        /// <summary>
        ///  顧客新旧区分：ＣＰＯ
        /// </summary>
        const string strCPO = "ＣＰＯ";

        /// <summary>
        /// 通知用来店目的の項目長=2
        /// </summary>
        const int svkategrLength = 2;

        /// <summary>
        /// 予約新規作成用予約ID定義
        /// </summary>
        const string strNewRaitenId = "9";
        /// <summary>
        /// 予約新規作成用予約IDの項目長=9
        /// </summary>
        const int newraitenIdItemLength = 9;

        /// <summary>
        ///  ステータス編集用定義
        /// </summary>
        const string strStatusRaitenyotei = "01";

        /// <summary>
        /// データ取得先区分定義
        /// </summary>
        const string strKbSyutokuKikan = "1";

        /// <summary>
        ///  J客来店目的無し時
        /// </summary>
        const string strMokutekiJkyaku = "J予定";

        /// <summary>
        ///  目的未入力時
        /// </summary>
        const string strMokutekiNone = "目的入力なし";

        /// <summary>
        /// ソースシステムコード：SMB
        /// </summary>
        const int SMB_CODE = 1;

        /// <summary>
        /// ソースシステムコード：現行ICJ
        /// </summary>
        const int ICJ_CODE = 2;

        /// <summary>
        /// ソースシステムコード：次期ICJ
        /// </summary>
        const int NEXT_ICJ_CODE = 3;

        /// <summary>
        /// ご用命区分「SMBメモ」
        /// </summary>
        const string SMB_MEMO = "1";

        /// <summary>
        /// ご用命区分「その他ご用命」
        /// </summary>
        const string OTHER_GOYOMEI = "2";

        /// <summary>
        /// 実績ステータス：作業中
        /// </summary>
        const int STATUS_WORKING = 7;

        /// <summary>
        /// CustomerInfoBoard、洗車ボードに通知するID
        /// </summary>
        const string TUTI_ID = "3300";

        /// <summary>
        /// お客様カナ姓の最大バイト数
        /// </summary>
        const int KN_SEI_BYTE_LEN = 30;

        /// <summary>
        /// 特別な陸支コード
        /// このコードの場合、陸支名称はコードと同じにする
        /// </summary>
        const string SPECIAL_NORIKUSI = "9999";

        /// <summary>
        /// ストール表示区分:ストール単位
        /// </summary>
        const string STALL_UNIT = "0";

        /// <summary>
        /// ストール表示区分:エンジニア単位
        /// </summary>
        const string ENGINEER_UNIT = "1";

        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public GetReservationBatchService(L1ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        ///  SMB予約を抽出し、項目編集後「来店予定リストＤＢ」にマージします
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <param name="strCurrentDate">処理日</param>
        public void GetSMBReservationBatch(string strKaisya, string strTenpo, string strCurrentDate = null)
        {

            // 最新更新日を取得
            var lstUpdateLatest = this.DbContext.LastestUpdate.GetLastestUpdate(strKaisya, strTenpo);
            string strLastestDatefrom = lstUpdateLatest.Where(s => s.CdSrcsys == 1).First().DtLastUpdatefrom;
            string strLastestDateto = lstUpdateLatest.Where(s => s.CdSrcsys == 1).First().DtLastUpdateto;

            // 設定ファイルに処理日指定が無い場合、処理当日を設定
            if (string.IsNullOrEmpty(strCurrentDate))
            {
                strCurrentDate = DateTime.Now.ToString("yyyyMMdd");
            }

            // 取得対象更新日、コンソール出力
            Console.WriteLine("TargetRange:{0} ~ {1}, CurrentDate:{2}", strLastestDatefrom, strLastestDateto, strCurrentDate);
            // 取得対象更新日、ログ出力
            Log.Info(string.Format("TargetRange:{0} ~ {1}, CurrentDate:{2}", strLastestDatefrom, strLastestDateto, strCurrentDate));

            //ストール予約DBの削除フラグから削除
            var delList = this.DbContext.GetReservationBatch.GetReservationDeletedTBSA001G(strKaisya, strTenpo, strCurrentDate, strLastestDatefrom, strLastestDateto);
            foreach (var dto in delList)
            {
                this.DbContext.Updreservation.DeleteReservation(dto.CdKaisya, dto.CdTenpo, dto.CdYoyaku);
                //入庫IDを作成し、格納
                string nyuukoId = dto.CdYoyaku.PadLeft(raitenIdItemLength, '0');
                //出庫IDを作成し、格納
                string shukkoId = strNewRaitenId + dto.CdYoyaku.PadLeft(newraitenIdItemLength, '0');
                //入庫ID、出庫IDを元におもてなし予約IDを作成し格納
                string omotenashiNyuukoId = this.DbContext.GetReservationBatch.GetYoyakuId(dto.CdKaisya, dto.CdTenpo, nyuukoId);
                string omotenashiShukkoId = this.DbContext.GetReservationBatch.GetYoyakuId(dto.CdKaisya, dto.CdTenpo, shukkoId);
                L0ServiceContext l0Context = new L0ServiceContext(this.ProgramId);

                //削除対象の予約IDが存在する場合
                if (omotenashiNyuukoId != null)
                {
                    this.DbContext.Updreservation.DeleteGoyomei(dto.CdKaisya, dto.CdTenpo, omotenashiNyuukoId);
                    //ご用命集約情報更新(予約ID)
                    l0Context.GoyomeiService.UpdateGoyomeiAggregation(dto.CdKaisya, dto.CdTenpo, Convert.ToDecimal(omotenashiNyuukoId));
                }
                if (omotenashiShukkoId != null)
                {
                    this.DbContext.Updreservation.DeleteGoyomei(dto.CdKaisya, dto.CdTenpo, omotenashiShukkoId);
                    //ご用命集約情報更新(予約ID)
                    l0Context.GoyomeiService.UpdateGoyomeiAggregation(dto.CdKaisya, dto.CdTenpo, Convert.ToDecimal(omotenashiShukkoId));
                }
            }

            // SMBを抽出（入庫出庫日が処理当日以降かつ、SMBの更新日が最新更新日自以降（最新更新日至まで）で検索）
            var Getlist = this.DbContext.GetReservationBatch.GetSMBReservationBatch(strKaisya, strTenpo, strCurrentDate, lstUpdateLatest);

            // 抽出件数をコンソール出力
            Console.WriteLine("GetReservationBatch. from SMB count:{0} ", Getlist.Count);

            // 抽出件数をログ出力
            Log.Info(string.Format("GetReservationBatch. from SMB count:{0} ", Getlist.Count));

            // 設定値マスタからサービス担当表示区分を取得
            bool displayServiceShain = IsDisplayServiceShain(strKaisya, strTenpo);

            // 設定値マスタから顧客予備区分情報を取得
            var yobiList = GetYobiKubunList(strKaisya, strTenpo);

            // 設定値マスタから取込対象外ストールNoを取得
            var stallNoList = GetOutStallNoList(strKaisya, strTenpo);

            // コード区分DBからコード区分情報を取得
            var codeKubunList = GetCodeKubunList(strKaisya, yobiList);

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Writing data started...", DateTime.Now);

            // 項目編集してDBに書き込む
            foreach (GetReservationBatchDTO dto in Getlist)
            {
                EditDetails(strCurrentDate, dto, yobiList, codeKubunList, displayServiceShain, stallNoList);
            }
            Console.WriteLine("GetReservationBatch. write count:{0} ", Getlist.Count);
            Log.Info(string.Format("GetReservationBatch. write count:{0} ", Getlist.Count));

            // 顧客担当DB変更による洗替
            LastestUpdateDTO tantoLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 4).First();
            var tantoList = this.DbContext.GetReservationBatch.GetReservationModifiedTBAZ006M(strKaisya, strTenpo, strCurrentDate, tantoLastUpdate.DtLastUpdatefrom, tantoLastUpdate.DtLastUpdateto);
            if (tantoList.Any())
            {
                // おもてなし顧客ID=nullは担当者更新の対象外とする
                foreach (var dto in tantoList.Where(a => !string.IsNullOrEmpty(a.CdCstmr)))
                {
                    // おもてなし顧客マスタの担当者を更新
                    RefreshTVWL010T(dto);

                    this.DbContext.Updreservation.UpdateReservationTBAZ006M(dto);
                }
                Console.WriteLine("  tanto modified. count:{0} ", tantoList.Count());
                Log.Info(string.Format("  tanto modified. count:{0} ", tantoList.Count()));
                string maxDate = tantoList.Max(a => a.DT_KOSIN_SMB);
                UpdateTheLatestDate(lstUpdateLatest.Where(s => s.CdSrcsys == 4).First(), maxDate, "tanto");
            }

            if (displayServiceShain)
            {
                // 当日メカ変更による洗替
                // SMBのストール表示区分を取得
                string smbUnit = DbContext.GetReservationBatch.GetSmbUnit(strKaisya, strTenpo);

                LastestUpdateDTO mekaLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 5).First();

                List<ReservationCheckMekaDTO> mekaList = new List<ReservationCheckMekaDTO>();
                if (ENGINEER_UNIT.Equals(smbUnit))
                {
                    // エンジニア単位
                    mekaList = this.DbContext.GetReservationBatch.GetReservationModifiedTBSA012G(strKaisya, strTenpo, strCurrentDate, mekaLastUpdate.DtLastUpdatefrom, mekaLastUpdate.DtLastUpdateto);
                }
                else if (STALL_UNIT.Equals(smbUnit))
                {
                    // ストール単位
                    mekaList = this.DbContext.GetReservationBatch.GetReservationModifiedTBSA011G(strKaisya, strTenpo, strCurrentDate, mekaLastUpdate.DtLastUpdatefrom, mekaLastUpdate.DtLastUpdateto);
                }

                if (mekaList.Any())
                {
                    var mekaDic = mekaList.ToLookup(a => a.CdYoyaku);
                    foreach (var rec in mekaDic)
                    {
                        var list = mekaDic[rec.Key];
                        // エンジニア計画DBを優先(スタッフストール割当ＤＢは後)
                        var item = list.OrderBy(a => a.NO_PRIO).FirstOrDefault();
                        this.DbContext.Updreservation.UpdateReservationMeka(item);
                    }
                    Console.WriteLine("  meka modified. count:{0} ", mekaDic.Count());
                    Log.Info(string.Format("  meka modified. count:{0} ", mekaDic.Count()));
                    string maxDate = mekaList.Max(a => a.DT_KOSIN_SMB);
                    UpdateTheLatestDate(lstUpdateLatest.Where(s => s.CdSrcsys == 5).First(), maxDate, "meka");
                }
            }

            // 処理対象の予約データが存在する場合
            if (Getlist.Any())
            {
                // 最新更新日を保存
                LastestUpdateDTO sysLatest = lstUpdateLatest.Where(s => s.CdSrcsys == 1).First();

                var sysMaxDt = Getlist.Max(a => a.DTKOSIN);
                if (string.IsNullOrEmpty(sysMaxDt))
                {
                    sysMaxDt = DateTime.Now.ToString();
                }
                DateTime? prev = ParseAsDateTime(sysLatest.DtLastUpdatefrom);
                DateTime? thisTime = ParseAsDateTime(sysMaxDt);

                // 前回更新日時が今回更新日時と同じ場合
                if (prev.HasValue && thisTime.HasValue && prev.Value >= thisTime.Value)
                {
                    // 今回更新日時を1秒インクリメントする
                    thisTime = thisTime.Value.AddSeconds(1);
                    sysMaxDt = thisTime.Value.ToString("yyyy/MM/dd HH:mm:ss");
                }
                sysLatest.DtLastUpdatefrom = sysMaxDt;

                // 最新更新日マスタを更新
                this.DbContext.UpdLastestUpdate.UpdLastestUpdate(sysLatest);

                // 最新更新日をコンソール、ログ出力
                Console.WriteLine("LastUpdate write:{0} ", sysLatest.DtLastUpdatefrom);
                Log.Info(string.Format("LastUpdate write:{0} ", sysLatest.DtLastUpdatefrom));


                // 通知
                L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ProgramId);
                l0ServiceContext.GeneralPurposeNotification.Notify(strKaisya, strTenpo, TUTI_ID);

                // ReservationBoardへのPush
                l0ServiceContext.SendNotifyUpdateReservationInfo.Update(strKaisya, strTenpo);
            }
        }

        /// <summary>
        ///  現行i-CROP-J予約を抽出し、項目編集後「来店予定リストＤＢ」にマージします
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <param name="strCurrentDate">処理日</param>
        public void GetGenkouICJReservationBatch(string strKaisya, string strTenpo, string strCurrentDate = null)
        {

            // 最新更新日を取得
            var lstUpdateLatest = this.DbContext.LastestUpdate.GetLastestUpdate(strKaisya, strTenpo);

            // 設定ファイルに処理日指定が無い場合、処理当日を設定
            if (string.IsNullOrEmpty(strCurrentDate))
            {
                strCurrentDate = DateTime.Now.ToString("yyyyMMdd");
            }

            // 現行i-CROP-jを抽出（入庫出庫日が処理当日以降かつ、現行i-CROP-jの更新日が最新更新日自以降（最新更新日至まで）で検索）
            var Getlist = this.DbContext.GetReservationBatch.GetGenkouICJReservationBatch(strKaisya, strTenpo, strCurrentDate, lstUpdateLatest);

            // 抽出件数をコンソール出力
            Console.WriteLine("GetReservationBatch. from 現行ICJ count:{0} ", Getlist.Count);

            // 抽出件数をログ出力
            Log.Info(string.Format("GetReservationBatch. from 現行ICJ count:{0} ", Getlist.Count));

            // 設定値マスタからサービス担当表示区分を取得
            //bool displayServiceShain = IsDisplayServiceShain(strKaisya, strTenpo);
            bool displayServiceShain = false;

            // 設定値マスタから顧客予備区分情報を取得
            var yobiList = GetYobiKubunList(strKaisya, strTenpo);

            // 設定値マスタから取込対象外ストールNoを取得
            //var stallNoList = GetOutStallNoList(strKaisya, strTenpo);
            var stallNoList = new List<int>();// 現行i-CROP-J予約にストールNoはありません、取得の処理をコメントアウト、リストを空に設定する

            // コード区分DBからコード区分情報を取得
            var codeKubunList = GetCodeKubunList(strKaisya, yobiList);

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Writing data started...", DateTime.Now);

            // 項目編集してDBに書き込む
            foreach (GetReservationBatchDTO dto in Getlist)
            {
                EditDetails(strCurrentDate, dto, yobiList, codeKubunList, displayServiceShain, stallNoList);
            }
            Console.WriteLine("GetReservationBatch. write count:{0} ", Getlist.Count);
            Log.Info(string.Format("GetReservationBatch. write count:{0} ", Getlist.Count));

            // 顧客担当DB変更による洗替
            LastestUpdateDTO tantoLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 4).First();
            var tantoList = this.DbContext.GetReservationBatch.GetReservationModifiedTBAZ006M(strKaisya, strTenpo, strCurrentDate, tantoLastUpdate.DtLastUpdatefrom, tantoLastUpdate.DtLastUpdateto);
            if (tantoList.Any())
            {
                // おもてなし顧客ID=nullは担当者更新の対象外とする
                foreach (var dto in tantoList.Where(a => !string.IsNullOrEmpty(a.CdCstmr)))
                {
                    // おもてなし顧客マスタの担当者を更新
                    RefreshTVWL010T(dto);

                    this.DbContext.Updreservation.UpdateReservationTBAZ006M(dto);
                }
                Console.WriteLine("  tanto modified. count:{0} ", tantoList.Count());
                Log.Info(string.Format("  tanto modified. count:{0} ", tantoList.Count()));
                string maxDate = tantoList.Max(a => a.DT_KOSIN_SMB);
                UpdateTheLatestDate(lstUpdateLatest.Where(s => s.CdSrcsys == 4).First(), maxDate, "tanto");
            }

            //if (displayServiceShain)
            //{
            //    // 当日メカ変更による洗替
            //    // SMBのストール表示区分を取得
            //    string smbUnit = DbContext.GetReservationBatch.GetSmbUnit(strKaisya, strTenpo);

            //    LastestUpdateDTO mekaLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 5).First();

            //    List<ReservationCheckMekaDTO> mekaList = new List<ReservationCheckMekaDTO>();
            //    if (ENGINEER_UNIT.Equals(smbUnit))
            //    {
            //        // エンジニア単位
            //        mekaList = this.DbContext.GetReservationBatch.GetReservationModifiedTBSA012G(strKaisya, strTenpo, strCurrentDate, mekaLastUpdate.DtLastUpdatefrom, mekaLastUpdate.DtLastUpdateto);
            //    }
            //    else if (STALL_UNIT.Equals(smbUnit))
            //    {
            //        // ストール単位
            //        mekaList = this.DbContext.GetReservationBatch.GetReservationModifiedTBSA011G(strKaisya, strTenpo, strCurrentDate, mekaLastUpdate.DtLastUpdatefrom, mekaLastUpdate.DtLastUpdateto);
            //    }

            //    if (mekaList.Any())
            //    {
            //        var mekaDic = mekaList.ToLookup(a => a.CdYoyaku);
            //        foreach (var rec in mekaDic)
            //        {
            //            var list = mekaDic[rec.Key];
            //            // エンジニア計画DBを優先(スタッフストール割当ＤＢは後)
            //            var item = list.OrderBy(a => a.NO_PRIO).FirstOrDefault();
            //            this.DbContext.Updreservation.UpdateReservationMeka(item);
            //        }
            //        Console.WriteLine("  meka modified. count:{0} ", mekaDic.Count());
            //        Log.Info(string.Format("  meka modified. count:{0} ", mekaDic.Count()));
            //        string maxDate = mekaList.Max(a => a.DT_KOSIN_SMB);
            //        UpdateTheLatestDate(lstUpdateLatest.Where(s => s.CdSrcsys == 5).First(), maxDate, "meka");
            //    }
            //}

            // 処理対象の予約データが存在する場合
            if (Getlist.Any())
            {
                // 最新更新日を保存
                LastestUpdateDTO sysLatest = lstUpdateLatest.Where(s => s.CdSrcsys == 2).First();

                var sysMaxDt = Getlist.Max(a => a.DTKOSIN);
                if (string.IsNullOrEmpty(sysMaxDt))
                {
                    sysMaxDt = DateTime.Now.ToString();
                }
                DateTime? prev = ParseAsDateTime(sysLatest.DtLastUpdatefrom);
                DateTime? thisTime = ParseAsDateTime(sysMaxDt);

                // 前回更新日時が今回更新日時と同じ場合
                if (prev.HasValue && thisTime.HasValue && prev.Value >= thisTime.Value)
                {
                    // 今回更新日時を1秒インクリメントする
                    thisTime = thisTime.Value.AddSeconds(1);
                    sysMaxDt = thisTime.Value.ToString("yyyy/MM/dd HH:mm:ss");
                }
                sysLatest.DtLastUpdatefrom = sysMaxDt;

                // 最新更新日マスタを更新
                this.DbContext.UpdLastestUpdate.UpdLastestUpdate(sysLatest);

                // 最新更新日をコンソール、ログ出力
                Console.WriteLine("LastUpdate write:{0} ", sysLatest.DtLastUpdatefrom);
                Log.Info(string.Format("LastUpdate write:{0} ", sysLatest.DtLastUpdatefrom));


                // 通知
                L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ProgramId);
                l0ServiceContext.GeneralPurposeNotification.Notify(strKaisya, strTenpo, TUTI_ID);

                // ReservationBoardへのPush
                l0ServiceContext.SendNotifyUpdateReservationInfo.Update(strKaisya, strTenpo);
            }
        }

        /// <summary>
        ///  次期i-CROP-J予約を抽出し、項目編集後「来店予定リストＤＢ」にマージします
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <param name="serverUrl">サーバURL</param>
        /// <param name="sessionId">セッションId</param>
        /// <param name="strCurrentDate">処理日</param>
        public void GetJikiICJReservationBatch(string strKaisya, string strTenpo, string serverUrl, string sessionId, string strCurrentDate = null)
        {
            // 最新更新日を取得
            var lstUpdateLatest = this.DbContext.LastestUpdate.GetLastestUpdate(strKaisya, strTenpo);
            LastestUpdateDTO nextIcjLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 6).First();
            //予約最新更新日自
            string dtLastUpdatefrom = nextIcjLastUpdate.DtLastUpdatefrom;
            if (!string.IsNullOrEmpty(dtLastUpdatefrom))
            {
                DateTime formatTime = DateTime.Parse(dtLastUpdatefrom);
                dtLastUpdatefrom = formatTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'");
            }
            //予約最新更新日至
            string dtLastUpdateto = nextIcjLastUpdate.DtLastUpdateto;
            if (!string.IsNullOrEmpty(dtLastUpdateto))
            {
                DateTime formatTime = DateTime.Parse(dtLastUpdateto);
                dtLastUpdateto = formatTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'");
            }
            // 設定ファイルに処理日指定が無い場合、処理当日を設定
            if (string.IsNullOrEmpty(strCurrentDate))
            {
                strCurrentDate = DateTime.Now.ToString("yyyy-MM-dd");
            }
            //納期CS以外来店情報抽出SQL
            string soql1 = @"SELECT 
                            Id
                            ,tcrm__ShujitsuFlg__c
                            ,tcrm__KatsudoKaishiBi__c
                            ,tcrm__KatsudoKaishiJikan__c
                            ,tcrm__KatsudoShuryoBi__c
                            ,tcrm__KatsudoShuryoJikan__c
                            ,tcrm__NyukoKubunMei__r.tcrm__KubunCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaCode__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoRikushiMeisho__r.tcrm__RikushiCode__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoShashuKubun__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoGyotaiCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanasei__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanamei__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji1__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji2__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoSeiriBango__c
                            ,tcrm__KatsudoStaff__r.tcrm__StaffCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c
                            ,tcrm__YoyakuID__c
                            ,LastModifiedDate
                            ,tcrm__Sharyo__r.tcrm__TorokuNoRikushiMeisho__r.Name
                            ,tcrm__KatsudoTenpo__r.Name
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoTanshukuMeisho__c
                            ,tcrm__KatsudoMeisho__c
                             FROM tcrm__T_T_TJKatsudoSesshokuMeisai__c
                             WHERE tcrm__Kenmei__c = '来店'
                               AND tcrm__CancelKatsudo__c = False
                               AND tcrm__HyojiTaishoFlg__c = True
                               AND tcrm__KatsudoNoShurui_DaiBunrui__c IN ('01','02','03','04','05')
                               AND tcrm__YoyakuID__c = null
                               AND tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c = '" + strKaisya.Trim() + @"'
                               AND tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c = '" + strTenpo.Trim() + @"'
                               AND LastModifiedDate >= " + dtLastUpdatefrom + @"
                               AND LastModifiedDate <= " + dtLastUpdateto + @"
                               AND tcrm__KatsudoKaishiBi__c > " + strCurrentDate;

            //納期CS来店情報抽出SQL
            string soql2 = @"SELECT 
                            Id
                            ,tcrm__ShujitsuFlg__c
                            ,tcrm__KatsudoKaishiBi__c
                            ,tcrm__KatsudoKaishiJikan__c
                            ,tcrm__KatsudoShuryoBi__c
                            ,tcrm__KatsudoShuryoJikan__c
                            ,tcrm__NyukoKubunMei__r.tcrm__KubunCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaCode__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoRikushiMeisho__r.tcrm__RikushiCode__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoShashuKubun__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoGyotaiCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanasei__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanamei__c
                            ,tcrm__NokiCs__r.tcrm__OkyakusamaMeiKana__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji1__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji2__c
                            ,tcrm__NokiCs__r.tcrm__OkyakusamaMeiKanji__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoSeiriBango__c
                            ,tcrm__KatsudoStaff__r.tcrm__StaffCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c
                            ,tcrm__YoyakuID__c
                            ,LastModifiedDate
                            ,tcrm__NokiCs__r.tcrm__TorokuNoRikushiMeisho__r.Name
                            ,tcrm__KatsudoTenpo__r.Name
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoTanshukuMeisho__c
                            ,tcrm__KatsudoMeisho__c
                              FROM tcrm__T_T_TJKatsudoSesshokuMeisai__c
                             WHERE tcrm__Kenmei__c LIKE '%来店%' 
                               AND tcrm__CancelKatsudo__c = False
                               AND tcrm__HyojiTaishoFlg__c = True
                               AND tcrm__KatsudoNoShurui_DaiBunrui__c IN ('06','07')
                               AND tcrm__YoyakuID__c = null
                               AND tcrm__NokiCs__c <> null
                               AND tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c = '" + strKaisya.Trim() + @"'
                               AND tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c = '" + strTenpo.Trim() + @"'
                               AND LastModifiedDate >= " + dtLastUpdatefrom + @"
                               AND LastModifiedDate <= " + dtLastUpdateto + @"
                               AND tcrm__KatsudoKaishiBi__c > " + strCurrentDate;


            List<GetJikiICJReservationBatchDTO> dtoList = new List<GetJikiICJReservationBatchDTO>();

            // SOAPクライアントを作成する
            SoapClient sc = new SoapClient("Soap", new EndpointAddress(new Uri(serverUrl)));

            SessionHeader sh = new SessionHeader();
            sh.sessionId = sessionId;

            QueryResult result = new QueryResult();

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            // SOAPクライアント.queryを呼び出す、納期CS以外来店の予約抽出
            sc.query(sh, null, null, null, null, soql1, out result);
            // 実施結果を判断
            if (result.done)
            {
                // 実行成功の場合
                if (result.size > 0)
                {
                    foreach (var item in result.records)
                    {
                        // 取得した次期i-CROP-J予約情報を次期i-CROP-J来店予定情報DTOへ設定する
                        GetJikiICJReservationBatchDTO dto = SetJikiICJDto(item.Any);
                        dtoList.Add(dto);
                    }
                }
            }
            else
            {
                // 実行失敗の場合
                throw new ArgumentException("SOAPクライアント.queryを呼び出しに失敗しました");
            }

            // SOAPクライアント.queryを呼び出す、納期CS以外来店の予約抽出
            result = new QueryResult();
            sc.query(sh, null, null, null, null, soql2, out result);
            // 実施結果を判断
            if (result.done)
            {
                // 実行成功の場合
                if (result.size > 0)
                {
                    foreach (var item in result.records)
                    {
                        // 取得した次期i-CROP-J予約情報を次期i-CROP-J来店予定情報DTOへ設定する
                        GetJikiICJReservationBatchDTO dto = SetJikiICJDto(item.Any);
                        dtoList.Add(dto);
                    }
                }
            }
            else
            {
                // 実行失敗の場合
                throw new ArgumentException("SOAPクライアント.queryを呼び出しに失敗しました");
            }

            // 次期i-CROP-J予約情報の項目変換、顧客車両情報抽出
            var Getlist = this.DbContext.GetReservationBatch.GetJikiICJReservationBatch(strKaisya, dtoList);

            // 抽出件数をコンソール出力
            Console.WriteLine("GetReservationBatch. from 次期ICJ count:{0} ", Getlist.Count);

            // 抽出件数をログ出力
            Log.Info(string.Format("GetReservationBatch. from 次期ICJ count:{0} ", Getlist.Count));

            // 設定値マスタからサービス担当表示区分を取得
            bool displayServiceShain = false;

            // 設定値マスタから顧客予備区分情報を取得
            var yobiList = GetYobiKubunList(strKaisya, strTenpo);

            // コード区分DBからコード区分情報を取得
            var codeKubunList = GetCodeKubunList(strKaisya, yobiList);

            // 次期i-CROP-J予約にストールNoはありません、取得の処理をコメントアウト、リストを空に設定する
            var stallNoList = new List<int>();

            // 項目編集してDBに書き込む
            foreach (GetReservationBatchDTO dto in Getlist)
            {
                EditDetails(strCurrentDate, dto, yobiList, codeKubunList, displayServiceShain, stallNoList);
            }
            Console.WriteLine("GetReservationBatch. write count:{0} ", Getlist.Count);
            Log.Info(string.Format("GetReservationBatch. write count:{0} ", Getlist.Count));

            // 顧客担当DB変更による洗替
            LastestUpdateDTO tantoLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 4).First();
            var tantoList = this.DbContext.GetReservationBatch.GetReservationModifiedTBAZ006M(strKaisya, strTenpo, strCurrentDate, tantoLastUpdate.DtLastUpdatefrom, tantoLastUpdate.DtLastUpdateto);
            if (tantoList.Any())
            {
                // おもてなし顧客ID=nullは担当者更新の対象外とする
                foreach (var dto in tantoList.Where(a => !string.IsNullOrEmpty(a.CdCstmr)))
                {
                    // おもてなし顧客マスタの担当者を更新
                    RefreshTVWL010T(dto);

                    this.DbContext.Updreservation.UpdateReservationTBAZ006M(dto);
                }
                Console.WriteLine("  tanto modified. count:{0} ", tantoList.Count());
                Log.Info(string.Format("  tanto modified. count:{0} ", tantoList.Count()));
                string maxDate = tantoList.Max(a => a.DT_KOSIN_SMB);
                UpdateTheLatestDate(lstUpdateLatest.Where(s => s.CdSrcsys == 4).First(), maxDate, "tanto");
            }

            // 処理対象の予約データが存在する場合
            if (Getlist.Any())
            {
                // 最新更新日を保存
                LastestUpdateDTO sysLatest = lstUpdateLatest.Where(s => s.CdSrcsys == 6).First();

                var sysMaxDt = Getlist.Max(a => a.DTKOSIN);
                if (string.IsNullOrEmpty(sysMaxDt))
                {
                    sysMaxDt = DateTime.Now.ToString();
                }
                DateTime? prev = ParseAsDateTime(sysLatest.DtLastUpdatefrom);
                DateTime? thisTime = ParseAsDateTime(sysMaxDt);

                // 前回更新日時が今回更新日時と同じ場合
                if (prev.HasValue && thisTime.HasValue && prev.Value >= thisTime.Value)
                {
                    // 今回更新日時を1秒インクリメントする
                    thisTime = thisTime.Value.AddSeconds(1);
                    sysMaxDt = thisTime.Value.ToString("yyyy/MM/dd HH:mm:ss");
                }
                sysLatest.DtLastUpdatefrom = sysMaxDt;

                // 最新更新日マスタを更新
                this.DbContext.UpdLastestUpdate.UpdLastestUpdate(sysLatest);

                // 最新更新日をコンソール、ログ出力
                Console.WriteLine("LastUpdate write:{0} ", sysLatest.DtLastUpdatefrom);
                Log.Info(string.Format("LastUpdate write:{0} ", sysLatest.DtLastUpdatefrom));


                // 通知
                L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ProgramId);
                l0ServiceContext.GeneralPurposeNotification.Notify(strKaisya, strTenpo, TUTI_ID);

                // ReservationBoardへのPush
                l0ServiceContext.SendNotifyUpdateReservationInfo.Update(strKaisya, strTenpo);
            }

        }

        /// <summary>
        /// 最終更新日マスタの更新
        /// </summary>
        /// <param name="sysLatest">最新更新日マスタの更新日時</param>
        /// <param name="maxDate">SMB予約の更新日時</param>
        /// <param name="title"></param>
        private void UpdateTheLatestDate(LastestUpdateDTO sysLatest, string maxDate, string title)
        {
            // SMB予約の更新日時を採取
            sysLatest.DtLastUpdatefrom = maxDate;

            // 最新更新日マスタを更新
            this.DbContext.UpdLastestUpdate.UpdLastestUpdate(sysLatest);

            // 最新更新日をコンソール、ログ出力
            Console.WriteLine("LastUpdate write:{1}:{0} ", sysLatest.DtLastUpdatefrom, title);
            Log.Info(string.Format("LastUpdate write:{1}:{0} ", sysLatest.DtLastUpdatefrom, title));
        }

        /// <summary>
        /// 項目の編集・移送
        /// </summary>
        /// <param name="strCurrentDate">処理日時</param>
        /// <param name="dto">GetReservationBatchDTO</param>
        /// <param name="yobiList">顧客予備区分リスト</param>
        /// <param name="codeKubunList">コード区分リスト</param>
        /// <param name="displayServiceShain">サービス担当をセットするかどうか</param>
        /// <param name="stallNoList">取込対象外ストールNoリスト</param>
        private void EditDetails(string strCurrentDate, GetReservationBatchDTO dto, List<YobiKubun> yobiList, List<CodeKubunDTO> codeKubunList, bool displayServiceShain, List<int> stallNoList)
        {
            // ストールNoチェック
            if (stallNoList.Contains(dto.NO_STALL))
            {
                // ストールNoが取込対象外の場合、処理を行わない
                return;
            }

            ReservationDTO update = new ReservationDTO();

            // 会社、店舗
            update.CdKaisya = dto.CdKaisya;
            update.CdTenpo = dto.CDTENPO.PadRight(tenpoItemLength);

            // お客様コード
            update.CdOkyaku = dto.CDOKYAKU ?? string.Empty;
            if (string.IsNullOrEmpty(update.CdOkyaku))
            {
                // 陸支コード"9999"の場合、陸支名称を"9999"に設定
                if (!string.IsNullOrEmpty(dto.CDNORIKUSI))
                {
                    if (SPECIAL_NORIKUSI.Equals(dto.CDNORIKUSI.Trim()))
                    {
                        dto.KJRIKUSIM = SPECIAL_NORIKUSI;
                    }
                }

                var omotenashiData = this.DbContext.GetReservationBatch.GetCarAndCostomerInfoForOmotenashi(
                    update.CdKaisya, update.CdTenpo, dto.KJRIKUSIM, dto.KBNOSYASYU, ConvertGyotaiCd(dto.CDNOGYOTAI ?? string.Empty), dto.NONOSEIRI);

                if (omotenashiData.Rows.Count > 0)
                {
                    dto.CDCSTMR = Decimal.Parse(omotenashiData.Rows[0]["CD_CSTMR"].ToString());
                    dto.CDVCL = Decimal.Parse(omotenashiData.Rows[0]["CD_VCL"].ToString());
                }
            }

            // 電話番号
            update.NoTel = dto.NOTEL ?? string.Empty;

            // SMB予約ID
            if (!string.IsNullOrEmpty(dto.CDRAITENID))
            {
                update.CdSmbyoyaku = dto.CDRAITENID.PadLeft(raitenIdItemLength, '0');
            }
            else {
                update.CdSmbyoyaku = this.DbContext.GetReservationBatch.GetCdSmbyoyaku(update.CdKaisya, update.CdTenpo, dto.CDCSTMOBJID);
            }

            // おもてなし_顧客基本
            CreateKokyaku(dto, yobiList, codeKubunList);
            update.CdCstmr = dto.CDCSTMR.HasValue ? dto.CDCSTMR.ToString() : string.Empty;

            // おもてなし_車両基本
            CreateSyaryo(dto);
            update.CdVcl = dto.CDVCL.HasValue ? dto.CDVCL.ToString() : string.Empty;

            // 顧客車両関連付
            CreateKokyakuSyaryoRelation(dto);

            // ToDoID
            update.CdTodoid = "";

            // 来店予定日、予定時間、引渡予定日、引渡時間の編集
            update.DtYoyaku = string.Empty;
            update.TmYotei = string.Empty;

            switch (dto.KBNOUSYA)
            {
                // 待ち
                case strMati:
                    update.DtYoyaku = dto.DDYOTEI;
                    update.TmYotei = dto.TMYOTEI;
                    // i-Crop-J の出庫予定年月日(DTSYUKOYT)がDateTime.MinValueの場合、DBではNULLにするため、ここでは空文字をセットする
                    update.DdHkyotei = dto.DTSYUKOYT == DateTime.MinValue ? string.Empty : dto.DTSYUKOYT.ToString("yyyyMMdd");
                    update.TmHkyotei = dto.DTSYUKOYT == DateTime.MinValue ? string.Empty : dto.DTSYUKOYT.ToString("HHmm");

                    break;

                // 引取納車
                case strNobiki:
                    update.DtYoyaku = dto.HDATE ?? dto.DTNYUUKOYT.ToString("yyyyMMdd");
                    update.TmYotei = dto.HTIME ?? dto.DTNYUUKOYT.ToString("HHmm");
                    update.DdHkyotei = dto.NEDATE ?? dto.DTSYUKOYT.ToString("yyyyMMdd");
                    update.TmHkyotei = dto.NETIME ?? dto.DTSYUKOYT.ToString("HHmm");
                    break;

                // 納車
                case strNousya:
                    update.DtYoyaku = dto.DDYOTEI;
                    update.TmYotei = dto.TMYOTEI;
                    update.DdHkyotei = dto.NEDATE ?? dto.DTSYUKOYT.ToString("yyyyMMdd");
                    update.TmHkyotei = dto.NETIME ?? dto.DTSYUKOYT.ToString("HHmm");
                    break;

                // 引取
                case strHikitori:
                    update.DtYoyaku = dto.HDATE ?? dto.DTNYUUKOYT.ToString("yyyyMMdd");
                    update.TmYotei = dto.HTIME ?? dto.DTNYUUKOYT.ToString("HHmm");
                    update.DdHkyotei = dto.DTSYUKOYT.ToString("yyyyMMdd");
                    update.TmHkyotei = dto.DTSYUKOYT.ToString("HHmm");
                    break;

                // 預り
                case strAzukari:
                    update.DtYoyaku = dto.DDYOTEI;
                    update.TmYotei = dto.TMYOTEI;
                    update.DdHkyotei = dto.DTSYUKOYT.ToString("yyyyMMdd");
                    update.TmHkyotei = dto.DTSYUKOYT.ToString("HHmm");
                    break;

                default:
                    update.DtYoyaku = dto.DDYOTEI;
                    update.TmYotei = dto.TMYOTEI;
                    update.DdHkyotei = dto.DTSYUKOYT.ToString("yyyyMMdd");
                    update.TmHkyotei = dto.DTSYUKOYT.ToString("HHmm");
                    break;
            }

            update.DdSgyost = dto.DDSIYOST;
            update.TmSgyost = dto.TMSIYOST;
            update.CdJisekiSt = dto.CD_JISEKIST;
            update.DtSyukoyt = dto.DTSYUKOYT;

            // お客様名カナ（ユーティリティを使用）
            update.KnOkyakuse = dto.KNOKYAKUSE ?? string.Empty;
            update.KnOkyakume = dto.KNOKYAKUME ?? string.Empty;
            if (!string.IsNullOrEmpty(dto.KNOKYAKUSE))
            {
                update.KnOkyakuse = ChangeUtility.ChangecompanyName(dto.KNOKYAKUSE);
            }
            if (!string.IsNullOrEmpty(dto.KNOKYAKUME))
            {
                update.KnOkyakume = ChangeUtility.ChangecompanyName(dto.KNOKYAKUME);
            }

            // お客様名漢字（ユーティリティを使用）
            update.KjOkyakum1 = dto.KJOKYAKUM1 ?? string.Empty;
            update.KjOkyakum2 = dto.KJOKYAKUM2 ?? string.Empty;
            if (!string.IsNullOrEmpty(dto.KJOKYAKUM1))
            {
                update.KjOkyakum1 = ChangeUtility.ChangecompanyName(dto.KJOKYAKUM1);
            }
            if (!string.IsNullOrEmpty(dto.KJOKYAKUM2))
            {
                update.KjOkyakum2 = ChangeUtility.ChangecompanyName(dto.KJOKYAKUM2);
            }

            //基本顧客ID無しの場合、ストール予約DBの一見顧客名を使用する ST No.2対応
            if (string.IsNullOrEmpty(dto.CDOKYAKU))
            {
                if (!string.IsNullOrEmpty(dto.MJICHKKKN))
                {
                    string mjIchkkkn = ChangeUtility.ChangecompanyName(dto.MJICHKKKN);
                    Encoding e = Encoding.GetEncoding("Shift_JIS");

                    if (e.GetByteCount(mjIchkkkn) > KN_SEI_BYTE_LEN)
                    {
                        update.KnOkyakuse = new String(mjIchkkkn.TakeWhile((c, i) => e.GetByteCount(mjIchkkkn.Substring(0, i + 1)) <= KN_SEI_BYTE_LEN).ToArray());
                        update.KnOkyakume = mjIchkkkn.Replace(update.KnOkyakuse, ""); // 30バイト分取得した残り
                    }
                    else
                    {
                        update.KnOkyakuse = mjIchkkkn;
                    }
                }

                if (!string.IsNullOrEmpty(dto.MJICHKKKJ))
                {
                    update.KjOkyakum1 = ChangeUtility.ChangecompanyName(dto.MJICHKKKJ);
                }
            }

            // 車両登録NO
            update.CdNorikusi = dto.CDNORIKUSI ?? string.Empty;
            update.KjRikusim = dto.KJRIKUSIM ?? string.Empty;
            update.KbNosyasyu = dto.KBNOSYASYU ?? string.Empty;
            update.CdNogyotai = dto.CDNOGYOTAI ?? string.Empty;
            update.CdNogyotaid = ConvertGyotaiCd(dto.CDNOGYOTAI ?? string.Empty);
            update.NoNoseiri = dto.NONOSEIRI ?? string.Empty;

            // 代車 車両登録NO
            update.CdDNorikusi = dto.CDDNORIKUSI ?? string.Empty;
            update.KjDRikusim = dto.KJDRIKUSIM ?? string.Empty;
            update.KbDNosyasyu = dto.KBDNOSYASYU ?? string.Empty;
            update.CdDNogyotai = dto.CDDNOGYOTAI ?? string.Empty;
            update.CdDNogyotaid = ConvertGyotaiCd(dto.CDDNOGYOTAI ?? string.Empty);
            update.NoDNoseiri = dto.NODNOSEIRI ?? string.Empty;

            // 車名
            update.MjSyamei = dto.MJSYAMEI ?? string.Empty;

            // 代車名
            update.MjDaisyame = dto.MJDAISYAME ?? string.Empty;

            // 車両色 （ユーティリティを使用）
            update.KjColor = string.Empty;
            update.CdColor = dto.CDCOLOR ?? string.Empty;
            if (!string.IsNullOrEmpty(update.CdColor))
            {
                update.KjColor = ChangeUtility.ChangeColorName(update.CdKaisya, update.CdColor);
            }

            // 顧客分類（新中区分）
            update.KjBunrui = string.Empty;
            if (!string.IsNullOrEmpty(dto.KBSINCYU))
            {
                if (dto.KBSINCYU == strKubunSinsya)
                {
                    update.KjBunrui = strSinsya;
                }
                else if (dto.KBSINCYU == strKubunCPO)
                {
                    update.KjBunrui = strCPO;
                }
            }

            // 購入店舗
            update.KjHantenpo = dto.KJTENTANMS ?? string.Empty;

            // 担当ＳＣ
            update.CdTntsc = dto.CDSTAFF ?? string.Empty;
            int surnameLength = 0;
            update.KjTanto = string.Empty;
            if (!string.IsNullOrEmpty(dto.KJSYAINMEI))
            {
                surnameLength = dto.KJSYAINMEI.IndexOf("　");
                if (surnameLength > 0)
                {
                    update.KjTanto = dto.KJSYAINMEI.Substring(0, surnameLength);
                }
                else
                {
                    update.KjTanto = dto.KJSYAINMEI;
                }
            }

            // 担当サービス
            // エンジニア単位
            update.StallKjSyainmei = string.Empty;
            // 担当SCの表示は店ごとに異なるため設定値マスタに従う
            if (displayServiceShain)
            {
                if (!string.IsNullOrEmpty(dto.STALLKJSYAINMEI))
                {
                    surnameLength = dto.STALLKJSYAINMEI.IndexOf("　");
                    if (surnameLength > 0)
                    {
                        update.StallKjSyainmei = dto.STALLKJSYAINMEI.Substring(0, surnameLength);
                    }
                    else
                    {
                        update.StallKjSyainmei = dto.STALLKJSYAINMEI;
                    }
                }

                // ストール単位
                else if (!string.IsNullOrEmpty(dto.STALLSYAINM))
                {
                    surnameLength = dto.STALLSYAINM.IndexOf("　");
                    if (surnameLength > 0)
                    {
                        update.StallKjSyainmei = dto.STALLSYAINM.Substring(0, surnameLength);
                    }
                    else
                    {
                        update.StallKjSyainmei = dto.STALLSYAINM;
                    }
                }
            }

            // 車検満了日
            if (!string.IsNullOrEmpty(dto.DDSYKNMANR))
            {
                update.DdSyknmanr = DateTime.Parse(dto.DDSYKNMANR);
            }

            // 初度登録日
            if (!string.IsNullOrEmpty(dto.DDSYODOTOR))
            {
                update.DdSyodotor = DateTime.Parse(dto.DDSYODOTOR);
            }

            // 走行キロ
            update.NuSokoukm = dto.NUSOUKOUKM ?? string.Empty;

            // 活動コード
            update.CdNyushukko = string.Empty;
            if (!string.IsNullOrEmpty(dto.KBNOUSYA))
            {
                // 「入庫：1」＋「納車区分：0～5」を設定（活動名称マスタに準拠）
                update.CdNyushukko = strNyuko + dto.KBNOUSYA;
            }

            // 使用者
            update.MjSiyosya = dto.MJSIYOSYA ?? string.Empty;

            // ステータス (来店予定「01」を設定　insert時は格納するが、update時は格納しない）
            update.CdStatus = strStatusRaitenyotei;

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

            // 顧客予備区分10件のDictionaryを取得する
            var dicYobi = dto.GetDicKbkyayobiVal();

            // 顧客予備区分から○特フラグを設定する
            update.KbExtvip = "0";
            foreach (var item in yobiList)
            {
                var key = item.Column;
                if (!string.IsNullOrEmpty(key) &&
                    dicYobi.ContainsKey(key) &&
                    !string.IsNullOrEmpty(dicYobi[key]))
                {
                    update.KbExtvip = "1";
                    break;
                }
            }

            // その他ご用命
            update.MjSntagyme = dto.MJSNTAGYME ?? string.Empty;

            // 来店目的 サービスカテゴリ名称を来店目的に格納
            update.CdMokuteki = strRaitenOther;

            if (!string.IsNullOrEmpty(dto.MJKATEGRME))
            {
                if (dto.MJKATEGRME.IndexOf(strCarwash) >= 0)
                {
                    update.CdMokuteki = strRaitenCarwash;
                }
                else
                {
                    update.CdMokuteki = strRaitenService;
                }
            }

            // 通知用来店目的名称の編集
            update.MjMokua = string.Empty;
            update.MjMokup = string.Empty;

            if (dto.CDSRCSYS == SMB_CODE)
            {
                // SMB目的名称
                var GetRaitenmokuteki = this.DbContext.GetRaitenMokutekiConversion.GetRaitenMokutekiConversion(dto.CdKaisya, dto.CDTENPO, dto.NOSYOHIN, dto.CDTEITENSB, dto.KBDUO);
                if (GetRaitenmokuteki != null)
                {
                    update.MjMokua = GetRaitenmokuteki.MjMokua ?? string.Empty;
                    update.MjMokup = GetRaitenmokuteki.MjMokup ?? string.Empty;
                }
            }
            else if (dto.CDSRCSYS == ICJ_CODE)
            {
                // 2018/08/30 おもてなし-969対応 ken.takeuchi START

                // ICJ目的名称
                // 目的名称が空の場合、カテゴリ名称を入れる
                if (!string.IsNullOrEmpty(dto.KJKMNM))
                {
                    update.MjMokua = dto.KJKMNM;
                    update.MjMokup = dto.KJKMNM;
                    update.MjMem = dto.KJKMNM;
                }
                else if (!string.IsNullOrEmpty(dto.KJ_STDKMNM))
                {
                    update.MjMokua = dto.KJ_STDKMNM;
                    update.MjMokup = dto.KJ_STDKMNM;
                    update.MjMem = dto.KJ_STDKMNM;
                }
                else
                {
                    update.MjMokua = strMokutekiJkyaku;
                    update.MjMokup = strMokutekiJkyaku;
                    update.MjMem = strMokutekiJkyaku;
                }

                /*
                update.MjMokua = dto.KJKMNM ?? dto.KJ_STDKMNM ?? strMokutekiJkyaku;
                update.MjMokup = dto.KJKMNM ?? dto.KJ_STDKMNM ?? strMokutekiJkyaku;
                 */

                /*
                // ICJ目的名称
                if (dto.CDACTITEM == "0")
                {
                    update.MjMokua = dto.KJKMNM ?? dto.KJ_STDKMNM ?? strMokutekiJkyaku;
                    update.MjMokup = dto.KJKMNM ?? dto.KJ_STDKMNM ?? strMokutekiJkyaku;
                }
                else
                {
                    update.MjMokua = dto.KJKIKKAKE ?? strMokutekiJkyaku;
                    update.MjMokup = dto.KJKIKKAKE ?? strMokutekiJkyaku;
                }
                 */

                // 2018/08/30 おもてなし-969対応 ken.takeuchi END
            }
            else if (dto.CDSRCSYS == NEXT_ICJ_CODE)
            {
                update.MjMokua = dto.KJKMNM;
                update.MjMokup = dto.KJKMNM;
            }

            // 目的名称が空の場合、カテゴリ名称を入れる
            if (string.IsNullOrEmpty(update.MjMokua))
            {
                update.MjMokua = dto.MJKATEGRME ?? strMokutekiNone;
            }
            if (string.IsNullOrEmpty(update.MjMokup))
            {
                update.MjMokup = dto.MJKATEGRME ?? strMokutekiNone;
            }

            update.DD_SGYOED = string.Empty;
            update.TM_SGYOED = string.Empty;
            if (dto.DT_SIYOED.HasValue)
            {
                update.DD_SGYOED = dto.DT_SIYOED.Value.ToString("yyyyMMdd");
                update.TM_SGYOED = dto.DT_SIYOED.Value.ToString("HHmm");
            }

            //使用者登録
            L0ServiceContext l0Context = new L0ServiceContext(this.ProgramId);
            OmotenashiKokyakuModel siyosya = new OmotenashiKokyakuModel();
            if (dto.CDSRCSYS == SMB_CODE && !string.IsNullOrEmpty(update.CdOkyaku))
            {
                // お客様名漢字
                string kjOkyakum1 = dto.KJOKYAKUM1 ?? string.Empty;
                string kjOkyakum2 = dto.KJOKYAKUM2 ?? string.Empty;

                siyosya = l0Context.OmotenashiKokyakuService.CreateUpdateSiyosya(update.CdKaisya, decimal.Parse(update.CdVcl), decimal.Parse(update.CdCstmr), update.CdOkyaku, update.CdNorikusi, update.KbNosyasyu, update.CdNogyotai, update.NoNoseiri, kjOkyakum1, kjOkyakum2, update.MjSiyosya);
            }
            if (siyosya != null)
            {
                update.MjSiyosya = siyosya.KjOkyakum;
            }
            // 洗車区分
            update.KbSensha = dto.KBSENSHA;

            // 登録元区分
            if (dto.CDSRCSYS == SMB_CODE)
            {
                update.KbTorokmot = L1Constant.TVWL101TConst.KB_TOROKMOT.SMB;
            }
            else if (dto.CDSRCSYS == ICJ_CODE)
            {
                update.KbTorokmot = L1Constant.TVWL101TConst.KB_TOROKMOT.CurrentICJ;
            }
            else if (dto.CDSRCSYS == NEXT_ICJ_CODE)
            {
                update.KbTorokmot = L1Constant.TVWL101TConst.KB_TOROKMOT.NextICJ;
            }

            // おもてなし「来店予定リストＤＢ」更新呼び出し
            UpdReservation(update);

            //お客様属性登録
            l0Context.OmotenashiKokyakuService.SetKyakuzokusei(update.CdKaisya, update.CdTenpo, dto.KB_DCSTMR, dto.KBSYRYSKBT, dto.CDHANKAISY, dto.CDHANTENPO, dto.CDSTAFFTEN, update.MjSyamei, decimal.Parse(update.CdCstmr));

            //おもてなしに取り込み済みのSMB予約を取得
            ReservationDTO omotenashiYoyaku = this.DbContext.GetReservationBatch.GetYoyaku(update.CdKaisya, update.CdTenpo, update.CdSmbyoyaku);

            //その他ご用命登録
            update.CdYoyaku = omotenashiYoyaku == null ? null : omotenashiYoyaku.CdYoyaku;
            if (!string.IsNullOrEmpty(update.CdYoyaku))
            {
                l0Context.GoyomeiService.MergeGoyomei(decimal.Parse(update.CdYoyaku), update.DtYoyaku, update.TmYotei, update.CdKaisya, update.CdTenpo, decimal.Parse(update.CdCstmr), decimal.Parse(update.CdVcl), string.Empty, update.MjSntagyme, OTHER_GOYOMEI);
                l0Context.GoyomeiService.MergeGoyomei(decimal.Parse(update.CdYoyaku), update.DtYoyaku, update.TmYotei, update.CdKaisya, update.CdTenpo, decimal.Parse(update.CdCstmr), decimal.Parse(update.CdVcl), string.Empty, dto.MJ_YOYKMEMO, SMB_MEMO);
                l0Context.GoyomeiService.UpdateGoyomeiAggregation(update.CdKaisya, update.CdTenpo, Convert.ToDecimal(update.CdYoyaku));
            }

            // サービス飛び込みとの紐付け
            // (既に紐づけ済みの場合は更新しない)
            if (omotenashiYoyaku != null &&
                string.IsNullOrWhiteSpace(omotenashiYoyaku.CdRtt) &&
                update.DtYoyaku == DateTime.Now.ToString("yyyyMMdd"))
            {
                update.CdRtt = this.DbContext.GetReservationBatch.GetWalkInServiceId(update.CdKaisya, update.CdTenpo, update.CdCstmr, update.CdVcl);
                if (!string.IsNullOrEmpty(update.CdRtt))
                {
                    update.CdStatus = "02";
                    //this.DbContext.Updreservation.SetWalkInService(update);

                    // 来店目的のサービス飛込みを削除
                    this.DbContext.Updreservation.DeleteReservationByVisitPurpose(
                                  update.CdRtt
                                , L2Constant.TVWL221MConst.CD_MOKUTEKI.WalkInService);

                    // SMBから作成した予約に、来店通知IDを紐づける
                    this.DbContext.Updreservation.UpdateReservationStatus(update);

                    // 紐づけた来店通知に対して、SMBから作成した予約のIDを紐づける
                    this.DbContext.Updreservation.UpdateVisitReservation(update.CdRtt, update.CdYoyaku);

                    // 予約に紐づくご用命の来店通知IDを更新する
                    l0Context.GoyomeiService.UpdateCdRtuke(decimal.Parse(update.CdYoyaku), decimal.Parse(update.CdRtt));
                    l0Context.GoyomeiService.UpdateGoyomeiAggregation(new GoyomeiAggregationModel { CdKaisya = update.CdKaisya, CdTenpo = update.CdTenpo, CdCstmr = decimal.Parse(update.CdCstmr), CdVcl = decimal.Parse(update.CdVcl), CdRtuke = decimal.Parse(update.CdRtt) });
                }
            }

            // 納車区分が「納引、納車、引取、預り」の場合は、
            // 引渡または納車用の予約を新たに作成
            // 予約IDは新規に振り直し作成
            // 活動コードは「引渡：2」＋「納車区分：1～4」を設定（活動名称マスタに準拠）
            bool newYoyaku = false;
            if (!string.IsNullOrEmpty(dto.KBNOUSYA))
            {
                switch (dto.KBNOUSYA)
                {
                    // 引取納車 
                    case strNobiki:
                        // 納車日時を設定
                        update.DtYoyaku = dto.NEDATE ?? dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmYotei = dto.NETIME ?? dto.DTSYUKOYT.ToString("HHmm");
                        update.DdHkyotei = dto.NEDATE ?? dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmHkyotei = dto.NETIME ?? dto.DTSYUKOYT.ToString("HHmm");
                        update.CdNyushukko = strHikiwatasi + dto.KBNOUSYA;
                        update.CdSmbyoyaku = strNewRaitenId + dto.CDRAITENID.PadLeft(newraitenIdItemLength, '0');
                        UpdReservation(update);
                        newYoyaku = true;
                        break;

                    // 納車
                    case strNousya:
                        // 納車日時を設定、活動は「納車」を設定
                        update.DtYoyaku = dto.NEDATE ?? dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmYotei = dto.NETIME ?? dto.DTSYUKOYT.ToString("HHmm");
                        update.DdHkyotei = dto.NEDATE ?? dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmHkyotei = dto.NETIME ?? dto.DTSYUKOYT.ToString("HHmm");
                        update.CdNyushukko = strHikiwatasi + dto.KBNOUSYA;
                        update.CdSmbyoyaku = strNewRaitenId + dto.CDRAITENID.PadLeft(newraitenIdItemLength, '0');
                        UpdReservation(update);
                        newYoyaku = true;
                        break;

                    // 引取
                    case strHikitori:
                        // 出庫日時を設定、活動は「引渡」を設定
                        update.DtYoyaku = dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmYotei = dto.DTSYUKOYT.ToString("HHmm");
                        update.DdHkyotei = dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmHkyotei = dto.DTSYUKOYT.ToString("HHmm");
                        update.CdNyushukko = strHikiwatasi + dto.KBNOUSYA;
                        update.CdSmbyoyaku = strNewRaitenId + dto.CDRAITENID.PadLeft(newraitenIdItemLength, '0');
                        UpdReservation(update);
                        newYoyaku = true;
                        break;

                    // 預り
                    case strAzukari:
                        // 出庫日時を設定、活動は「引渡」を設定
                        update.DtYoyaku = dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmYotei = dto.DTSYUKOYT.ToString("HHmm");
                        update.DdHkyotei = dto.DTSYUKOYT.ToString("yyyyMMdd");
                        update.TmHkyotei = dto.DTSYUKOYT.ToString("HHmm");
                        update.CdNyushukko = strHikiwatasi + dto.KBNOUSYA;
                        update.CdSmbyoyaku = strNewRaitenId + dto.CDRAITENID.PadLeft(newraitenIdItemLength, '0');
                        UpdReservation(update);
                        newYoyaku = true;
                        break;
                    default:
                        break;
                }
            }
            if (newYoyaku)
            {
                //その他ご用命登録
                update.CdYoyaku = this.DbContext.GetReservationBatch.GetYoyakuId(update.CdKaisya, update.CdTenpo, update.CdSmbyoyaku);
                if (!string.IsNullOrEmpty(update.CdYoyaku))
                {
                    l0Context.GoyomeiService.MergeGoyomei(decimal.Parse(update.CdYoyaku), update.DtYoyaku, update.TmYotei, update.CdKaisya, update.CdTenpo, decimal.Parse(update.CdCstmr), decimal.Parse(update.CdVcl), string.Empty, update.MjSntagyme, OTHER_GOYOMEI);
                    l0Context.GoyomeiService.MergeGoyomei(decimal.Parse(update.CdYoyaku), update.DtYoyaku, update.TmYotei, update.CdKaisya, update.CdTenpo, decimal.Parse(update.CdCstmr), decimal.Parse(update.CdVcl), string.Empty, dto.MJ_YOYKMEMO, SMB_MEMO);
                    l0Context.GoyomeiService.UpdateGoyomeiAggregation(update.CdKaisya, update.CdTenpo, Convert.ToDecimal(update.CdYoyaku));
                }
            }
        }

        /// <summary>
        /// 使用者または家族の誕生日が来店予定日の直近であるかどうか
        /// </summary>
        /// <param name="dto">GetReservationBatchDTO</param>
        /// <returns></returns>
        private bool IsBirthdayRecent(GetReservationBatchDTO dto)
        {
            // 来店予定日が未設定の場合は判定不可のためfalse
            if (string.IsNullOrEmpty(dto.DDYOTEI) || dto.DDYOTEI.Length < 8)
            {
                return false;
            }
            // 本人の誕生日を判定
            if (dto.DDSEINEN != null && InRegion(dto.DDSEINEN, dto.DDYOTEI))
            {
                return true;
            }
            // 2019/05/16 おもてなし-664対応 NSK y.kim START
            // ご本人の誕生日のみフラグに設定させるため、
            // 家族の誕生日の判定処理をコメントアウト

            //// 家族の誕生日を判定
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

            // 2019/05/16 おもてなし-664対応 NSK y.kim END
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
            // 誕生日が未設定の場合は判定不可のためfalse
            if (string.IsNullOrEmpty(dts) || dts.Length < 8)
            {
                return false;
            }
            int beforeDays = -7;
            int afterDays = 7;
            // 現在日時をDatetime変換
            string formattedToday = string.Format("{0}/{1}/{2}", yoteibi.Substring(0, 4), yoteibi.Substring(4, 2), yoteibi.Substring(6, 2));
            DateTime dtToday;
            if (!DateTime.TryParse(formattedToday, out dtToday))
            {
                return false;
            }

            // 2018/09/10 おもてなし-1007対応 ken.takeuchi START

            // 対象の生年月日を現在年で生成
            // DBに年月のみが設定されている場合があるので、先頭4桁(年)が0000の場合は2000として処理する
            // 2000年であればうるう年も対応可
            string birthdayYear = dts.Substring(0, 4);
            if (birthdayYear == "0000")
            {
                birthdayYear = "2000";
            }

            string formatted = string.Format("{0}/{1}/{2}", birthdayYear, dts.Substring(4, 2), dts.Substring(6, 2));
            DateTime dtBirthday;
            if (!DateTime.TryParse(formatted, out dtBirthday))
            {
                return false;
            }
            DateTime work = new DateTime(dtToday.Year, dtBirthday.Month, 1);
            DateTime check = work.AddDays(dtBirthday.Day - 1);

            // 年またぎ調整
            if (dtToday.Month == 1 && check.Month == 12)
            {
                check = check.AddYears(-1);
            }
            else if (dtToday.Month == 12 && check.Month == 1)
            {
                check = check.AddYears(1);
            }
            DateTime begind = dtToday.AddDays(beforeDays);
            DateTime endd = dtToday.AddDays(afterDays);
            if (check >= begind && check <= endd)
            // 2018/09/10 おもてなし-1007対応 ken.takeuchi END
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
                L0ServiceContext l0Context = new L0ServiceContext(this.ProgramId);
                var list = l0Context.ECareService.GetECareList(dto.CdKaisya, dto.CDTENPO, dto.CDVCL.Value, dto.CDCSTMR.Value);
                if (list.Count > 0)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 登録ＮＯ業態コードを表示用に変換する。
        /// </summary>
        /// <param name="gyoutaiCd"></param>
        /// <returns></returns>
        private string ConvertGyotaiCd(string gyoutaiCd)
        {
            return Strings.StrConv(gyoutaiCd, VbStrConv.Wide | VbStrConv.Hiragana, 0x411);
        }

        /// <summary>
        /// フレームＮＯを先頭2文字空白+前方0埋め7桁に変換する。
        /// </summary>
        /// <param name="frameNo"></param>
        /// <returns></returns>
        private string ConvertFrameNo(string frameNo)
        {
            if (frameNo == null)
            {
                return string.Empty;
            }
            var frameNoRef = frameNo.Trim().PadLeft(7, '0');
            return frameNoRef.PadLeft(9, ' ');
        }

        /// <summary>
        /// OmotenashiSyaryoServiceでおもてなし_車両基本を作成してもらい、設定された車両IDをdto.CDVCLへ格納する
        /// </summary>
        /// <param name="dto"></param>
        private void CreateSyaryo(GetReservationBatchDTO dto)
        {
            //if (!dto.CDCSTMR.HasValue)
            //{
            //    return;
            //}

            L0ServiceContext l0Context = new L0ServiceContext(this.ProgramId);
            OmotenashiSyaryoModel syaryoModel = new OmotenashiSyaryoModel()
            {
                CdVcl = 0,
                CdCstmr = dto.CDCSTMR.Value,
                CdKaisya = dto.CdKaisya ?? string.Empty,
                CdNorikusi = dto.CDNORIKUSI ?? string.Empty,
                KjRikusim = dto.KJRIKUSIM ?? string.Empty,
                KbNosyasyu = dto.KBNOSYASYU ?? string.Empty,
                CdNogyotai = dto.CDNOGYOTAI ?? string.Empty,
                CdNogyotaid = ConvertGyotaiCd(dto.CDNOGYOTAI ?? string.Empty),
                NoNoseiri = dto.NONOSEIRI ?? string.Empty,
                MjSyamei = dto.MJSYAMEI ?? string.Empty,
                MjColor = dto.CDCOLOR != null ? ChangeUtility.ChangeColorName(dto.CdKaisya, dto.CDCOLOR) : string.Empty,
                DdSyotoro = !string.IsNullOrEmpty(dto.DDSYODOTOR) ? (DateTime?)DateTime.Parse(dto.DDSYODOTOR) : null,
                CdHankaisy = dto.CDHANKAISY ?? string.Empty,
                CdHantenpo = dto.CDHANTENPO ?? string.Empty,
                MjFramekat = dto.MJFRAMEKAT ?? string.Empty,
                NoFrame = ConvertFrameNo(dto.NOFRAME),
                KbSyutoku = strKbSyutokuKikan,
                KbSyryskbt = dto.KBSYRYSKBT,
            };
            l0Context.OmotenashiSyaryoService.CreateUpdate(syaryoModel);
            dto.CDVCL = syaryoModel.CdVcl;
        }

        /// <summary>
        /// OmotenashiSyaryoServiceでおもてなし_顧客基本を作成してもらい、設定された顧客IDをdto.CDCSTMRへ格納する
        /// </summary>
        /// <param name="dto">バッチ処理dto</param>
        /// <param name="yobiList">顧客予備区分リスト</param>
        /// <param name="codeKubunList">コード区分リスト</param>
        private void CreateKokyaku(GetReservationBatchDTO dto, List<YobiKubun> yobiList, List<CodeKubunDTO> codeKubunList)
        {
            String kbItigen = null;
            if (string.IsNullOrEmpty(dto.CDOKYAKU))
            {
                kbItigen = "1"; // お客様コードがない場合一見客
            }
            string knOkyakuse = ChangeUtility.ChangecompanyName(dto.KNOKYAKUSE);
            string knOkyakume = ChangeUtility.ChangecompanyName(dto.KNOKYAKUME);
            string kjOkyakum = ChangeUtility.ChangecompanyName(dto.KJOKYAKUM1) + ChangeUtility.ChangecompanyName(dto.KJOKYAKUM2);

            //基本顧客ID無しの場合、ストール予約DBの一見顧客名を使用する ST No.2対応
            if (string.IsNullOrEmpty(dto.CDOKYAKU))
            {
                if (!string.IsNullOrEmpty(dto.MJICHKKKN))
                {
                    string mjIchkkkn = ChangeUtility.ChangecompanyName(dto.MJICHKKKN);
                    Encoding e = Encoding.GetEncoding("Shift_JIS");

                    if (e.GetByteCount(mjIchkkkn) > KN_SEI_BYTE_LEN)
                    {
                        knOkyakuse = new String(mjIchkkkn.TakeWhile((c, i) => e.GetByteCount(mjIchkkkn.Substring(0, i + 1)) <= KN_SEI_BYTE_LEN).ToArray());
                        knOkyakume = mjIchkkkn.Replace(knOkyakuse, ""); // 30バイト分取得した残り
                    }
                    else
                    {
                        knOkyakuse = mjIchkkkn;
                        knOkyakume = string.Empty;
                    }
                }
                if (!string.IsNullOrEmpty(dto.MJICHKKKJ))
                {
                    kjOkyakum = ChangeUtility.ChangecompanyName(dto.MJICHKKKJ);
                }
            }

            OmotenashiKokyakuModel kokyakuModel = new OmotenashiKokyakuModel()
            {
                CdCstmr = dto.CDCSTMR ?? 0,
                CdDcstmr = dto.CDOKYAKU,
                CdKaisya = dto.CdKaisya,

                // 顧客名短縮
                KnOkyakuse = knOkyakuse,
                KnOkyakume = knOkyakume,
                KjOkyakum = kjOkyakum,

                CdStafften = dto.CDSTAFFTEN,
                CdStaff = dto.CDSTAFF,
                NoTel = dto.NOTEL,
                NoKeitai = dto.NOKEITAI,
                KbSex = dto.KBSEIBETU,
                CdKaotoroku = 0,
                MjSkaoimg = string.Empty,
                MjLkaoimg = string.Empty,
                MjRtmemo = string.Empty,
                KbItigen = kbItigen
            };

            // 顧客予備区分10件のDictionaryを取得する
            var dicYobi = dto.GetDicKbkyayobiVal();
            if (yobiList.Count > 0)
            {
                var yobi = yobiList[0];
                if (dicYobi.ContainsKey(yobi.Column))
                {
                    var value = codeKubunList.Where(a => a.MjKubunid == yobi.KubunId && a.CdKubun == dicYobi[yobi.Column]).FirstOrDefault();
                    if (value != null && !string.IsNullOrEmpty(value.MjKubunnai))
                    {
                        kokyakuModel.KjKyayobi1 = value.MjKubunnai;
                        var title = codeKubunList.Where(a => a.MjKubunid == yobi.KubunId && a.CdKubun == "**").FirstOrDefault();
                        if (title != null && !string.IsNullOrEmpty(title.MjKubunmei))
                        {
                            kokyakuModel.KjKyyobit1 = title.MjKubunmei;
                        }
                    }
                }
            }
            if (yobiList.Count > 1)
            {
                var yobi = yobiList[1];
                if (dicYobi.ContainsKey(yobi.Column))
                {
                    var value = codeKubunList.Where(a => a.MjKubunid == yobi.KubunId && a.CdKubun == dicYobi[yobi.Column]).FirstOrDefault();
                    if (value != null && !string.IsNullOrEmpty(value.MjKubunnai))
                    {
                        kokyakuModel.KjKyayobi2 = value.MjKubunnai;
                        var title = codeKubunList.Where(a => a.MjKubunid == yobi.KubunId && a.CdKubun == "**").FirstOrDefault();
                        if (title != null && !string.IsNullOrEmpty(title.MjKubunmei))
                        {
                            kokyakuModel.KjKyyobit2 = title.MjKubunmei;
                        }
                    }
                }
            }
            L0ServiceContext l0Context = new L0ServiceContext(this.ProgramId);
            l0Context.OmotenashiKokyakuService.CreateUpdate(kokyakuModel, null);
            dto.CDCSTMR = kokyakuModel.CdCstmr;
        }

        /// <summary>
        /// OmotenashiSyaryoServiceで顧客IDと車両IDの関連付けを作成してもらう
        /// </summary>
        /// <param name="dto">バッチ処理dto</param>
        private void CreateKokyakuSyaryoRelation(GetReservationBatchDTO dto)
        {
            if (dto.CDVCL.HasValue && dto.CDCSTMR.HasValue)
            {
                // おもてなし-1035 2019/11/20 sh.ka START
                //L0ServiceContext l0Context = new L0ServiceContext(strProgramId);
                //l0Context.OmotenashiKokyakuService.CreateUpdateRelation(dto.CDVCL.Value, dto.CDCSTMR.Value, null);

                // 顧客関連性の続柄区分が「0:本人」以外のデータを取得する
                var TVWL013TInfo = this.DbContext.GetReservationBatch.IsHasTVWL013T(dto.CDVCL.Value, dto.CDCSTMR.Value);

                // 顧客関連性の続柄区分が「0:本人」以外のデータあれば更新しない
                if (TVWL013TInfo.Rows.Count == 0)
                {
                    // 顧客関連性の続柄区分が「0:本人」のデータを新規・更新する
                    this.DbContext.GetReservationBatch.MergeTVWL013T(dto.CDVCL.Value, dto.CDCSTMR.Value, dto.CDCSTMR.Value);
                }
                // おもてなし-1035 2019/11/20 sh.ka END
            }
        }

        /// <summary>
        /// 顧客予備区分設定情報
        /// </summary>
        private class YobiKubun
        {
            /// <summary>
            /// カラム名
            /// </summary>
            public string Column { get; set; }

            /// <summary>
            /// 区分ID
            /// </summary>
            public string KubunId { get; set; }
        }

        /// <summary>
        /// 設定値マスタから顧客予備区分2件取得
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <returns>顧客予備区分設定情報リスト</returns>
        private List<YobiKubun> GetYobiKubunList(string strKaisya, string strTenpo)
        {
            var l0Context = new L0ServiceContext(this.ProgramId);
            var settingManager = new L0Biz.Service.GetSettingMasterService(l0Context);
            var list = new List<YobiKubun>();

            var column1 = settingManager.GetSettingMaster(strKaisya, strTenpo, "L00", "0001");
            var kbnId1 = settingManager.GetSettingMaster(strKaisya, strTenpo, "L00", "0002");
            if (column1 != null && kbnId1 != null)
            {
                list.Add(new YobiKubun()
                {
                    Column = column1.SettingValue,
                    KubunId = kbnId1.SettingValue
                });
            }

            var column2 = settingManager.GetSettingMaster(strKaisya, strTenpo, "L00", "0003");
            var kbnId2 = settingManager.GetSettingMaster(strKaisya, strTenpo, "L00", "0004");
            if (column2 != null && kbnId2 != null)
            {
                list.Add(new YobiKubun()
                {
                    Column = column2.SettingValue,
                    KubunId = kbnId2.SettingValue
                });
            }

            return list;
        }

        /// <summary>
        /// 設定値マスタから取込対象外ストールNo取得
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <returns>取込対象外ストールNoリスト</returns>
        private List<int> GetOutStallNoList(string strKaisya, string strTenpo)
        {
            var l0Context = new L0ServiceContext(this.ProgramId);
            var settingManager = new L0Biz.Service.GetSettingMasterService(l0Context);

            var stallNoModel = settingManager.GetSettingMaster(strKaisya, strTenpo, "L01", "0004");

            List<int> list = new List<int>();

            if (!(stallNoModel == null || string.IsNullOrWhiteSpace(stallNoModel.SettingValue)))
            {
                var stallNoArray = stallNoModel.SettingValue.Split(',');
                foreach (string stallNo in stallNoArray)
                {
                    list.Add(Int16.Parse(stallNo));
                }
            }

            return list;
        }

        /// <summary>
        /// 設定値マスタからサービス担当を表示するかどうかの設定を取得
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        /// <param name="strTenpo">店舗コード</param>
        /// <returns>bool</returns>
        private bool IsDisplayServiceShain(string strKaisya, string strTenpo)
        {
            var l0Context = new L0ServiceContext(this.ProgramId);
            var settingManager = new L0Biz.Service.GetSettingMasterService(l0Context);

            var column1 = settingManager.GetSettingMaster(strKaisya, strTenpo, "L01", "0001");
            if (column1.SettingValue.Trim() == "1")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// コード区分DB（TBV0231M)から取得
        /// </summary>
        /// <param name="strKaisya">会社コード</param>
        private List<CodeKubunDTO> GetCodeKubunList(string strKaisya, List<YobiKubun> yobiList)
        {
            string idList = string.Join(",", yobiList
                .Where(a => !string.IsNullOrEmpty(a.KubunId))
                .Select(a => string.Format("'{0}'", a.KubunId)));

            if (string.IsNullOrEmpty(idList))
            {
                return new List<CodeKubunDTO>();
            }

            return this.DbContext.GetReservationBatch.GetCodeKubunListDB(strKaisya, idList);
        }

        /// <summary>
        /// おもてなし顧客マスタの担当者を最新化
        /// </summary>
        /// <param name="dto"></param>
        private void RefreshTVWL010T(ReservationCheckTantoDTO dto)
        {
            L0DbAccess.L0DbAccessContext l0db = new L0DbAccess.L0DbAccessContext(this.ProgramId);
            var custDto = l0db.CustomerDetails.GetCustomer(decimal.Parse(dto.CdCstmr));
            if (custDto == null)
            {
                // おもてなし顧客マスタに既存でなかったら更新しない
                return;
            }
            var custModel = new CustomerDetailsPersonInfoModel(custDto);
            var kokyakuModel = custModel.GetOmotenashiKokyakuModel();
            kokyakuModel.CdStafften = dto.CD_STAFFTEN_NEW;
            kokyakuModel.CdStaff = dto.CD_STAFF_NEW;

            L0ServiceContext l0Context = new L0ServiceContext(this.ProgramId);
            l0Context.OmotenashiKokyakuService.CreateUpdate(kokyakuModel, null);
        }

        /// <summary>
        /// 引数dtを日時として解釈し変換する
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>変換成功:DateTime,変換不可:null</returns>
        private DateTime? ParseAsDateTime(string dt)
        {
            DateTime result;
            if (DateTime.TryParse(dt, out result) == false)
            {
                return null;
            }
            return result;
        }

        /// <summary>
        /// 作業開始日時の取得
        /// </summary>
        /// <param name="dateValue">作業開始の日付または時刻</param>
        /// <param name="status">ストール予約明細の実績ステータス</param>
        /// <returns>作業中より前の場合は、指定された日付・時刻、そうでない場合は空文字</returns>
        private string GetWorkStart(string dateValue, string status)
        {
            int parsedStatus;

            if (string.IsNullOrWhiteSpace(status) ||
                int.TryParse(status, out parsedStatus) == false ||
                STATUS_WORKING <= parsedStatus)
            {
                return string.Empty;
            }

            return dateValue;
        }

        /// <summary>
        /// ステータスコードが04の場合取り込まない
        /// </summary>
        /// <param name="dto"></param>
        private void UpdReservation(ReservationDTO dto)
        {
            //取得したステータスコードを格納する
            string cdStatus = this.DbContext.Updreservation.GetStatus(dto);

            if (cdStatus != L1Constant.TVWL101TConst.CD_STATUS.Delete)
            {
                this.DbContext.Updreservation.UpdReservation(dto);
            }
        }

        /// <summary>
        /// 取得した次期i-CROP-J予約情報を次期i-CROP-J来店予定情報DTOへ設定する
        /// </summary>
        /// <param name="xml">取得した次期i-CROP-J予約情報XML</param>
        /// <returns></returns>
        private GetJikiICJReservationBatchDTO SetJikiICJDto(System.Xml.XmlElement[] xml)
        {

            GetJikiICJReservationBatchDTO dto = new GetJikiICJReservationBatchDTO();

            IEnumerable<PropertyInfo> properties = dto.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance
                                                   | BindingFlags.Public).Where(o => o.GetCustomAttributes(typeof(ColumnAttribute), true).Length > 0);

            foreach (PropertyInfo p in properties)
            {
                // DTO項目のColumnAttributeを取得する
                CustomAttributeData columnAttribute = p.CustomAttributes.First(o => o.AttributeType.Name == "ColumnAttribute");

                // DTO項目がColumnAttributeを設定された場合
                if (columnAttribute != null)
                {
                    // 列名
                    string columnNm = columnAttribute.ConstructorArguments[0].Value.ToString();
                    IEnumerable<XmlElement> xmlItem;
                    if (columnNm.IndexOf('.') < 0)
                    {
                        xmlItem = xml.Where(a => a.LocalName == columnNm);
                        if (xmlItem.Count() > 0)
                        {
                            SetValue(dto, p, xmlItem.First().InnerText);
                        }
                    }
                    else
                    {
                        // 他のオブジェクトの列を設定
                        string[] columnList = columnNm.Split('.');
                        xmlItem = xml.Where(a => a.LocalName == columnList[0]);
                        if (xmlItem != null && xmlItem.Count() > 0)
                        {
                            XmlNodeList nodeList = xmlItem.First().ChildNodes;
                            foreach (XmlNode node in nodeList)
                            {
                                if (node.LocalName == columnList[1])
                                {
                                    if (columnList.Length == 2)
                                    {
                                        SetValue(dto, p, node.InnerText);
                                    }
                                    else
                                    {
                                        foreach (XmlNode node2 in node.ChildNodes)
                                        {
                                            if (node2.LocalName == columnList[2])
                                            {
                                                SetValue(dto, p, node2.InnerText);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }

            dto.CdSrcsys = NEXT_ICJ_CODE;
            dto.KbNousya = "0";
            dto.MjNousya = "待ち";

            return dto;
        }

        /// <summary>
        /// DTOのプロパティのタイプに合わせて値を設定する
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="p"></param>
        /// <param name="val"></param>
        private void SetValue(GetJikiICJReservationBatchDTO dto, PropertyInfo p, string val)
        {
            switch (p.PropertyType.FullName)
            {
                case "System.String":
                    p.SetValue(dto, val.Trim().Trim('　'));
                    break;
                case "System.Boolean":
                    p.SetValue(dto, Convert.ToBoolean(val));
                    break;
                default:
                    p.SetValue(dto, val);
                    break;
            }
        }
    }
}