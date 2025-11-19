using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz;
using Lexus.Omotenashi.L2Biz.Service;
using System.Text.RegularExpressions;
using System.Text;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Service;
using System.Net.Http;
using System.IO;
using System.Net.Http.Headers;
using System.Configuration;
using System.Threading;

namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// 洗車待ち時間表示画面コントロール
    /// </summary>
    public class SC9L20117Controller : BaseController<SC9L20117Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20117Controller()
            : base(new SC9L20117Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "SC9L20117";

        /// <summary>
        /// 検索タイプ:0：削除
        /// </summary>
        private const string SEARCH_TYPE_DEL = "0";

        /// <summary>
        /// 検索タイプ:1：非通知
        /// </summary>
        private const string SEARCH_TYPE_NON = "1";

        #endregion

        #region 公開関数

        /// <summary>
        /// 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                Log.Info("洗車待ち時間表示画面： 初期表示処理 開始");

                // プッシュID登録
                if (this.Model != null)
                {
                    this.Model.CdKaisya = UserInfo.CdKaisya;
                    this.Model.CdTenpo = UserInfo.CdSyozoTen.PadRight(3, ' ');
                    this.Model.PushUserId = FUNC_ID + "@" + UserInfo.CdHanbaiten + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');

                    //洗車待ち時間情報を取得する
                    this.Model.detail = this.Context.SC9L20117Service.GetWashCarInfo();
                }
                
                Log.Info("洗車待ち時間表示画面： 初期表示処理 終了");
                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                throw;
            }
        }

        /// <summary>
        /// 更新ボタン押下処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Reload()
        {
            //洗車待ち時間情報を取得する
            this.Model.detail = this.Context.SC9L20117Service.GetWashCarInfo();
            return PartialView("Detail", Model);
        }

        /// <summary>
        /// CSVファイル出力（ダウンロード）
        /// </summary>
        /// <returns></returns>
        public FileResult print()
        {
                // 出力フォルダ
                var folderPath = ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.Path"];
                if (folderPath == null || folderPath.Equals(""))
                {
                    return null;
                }

                //出力対象アプリID
                string targetAppIdStr = ConfigurationManager.AppSettings["Lexus.Omotenashi.Common.EvidenceLog.appIds"];

                if (string.IsNullOrEmpty(targetAppIdStr))
                {
                    return null;
                }

                string[] targetAppIds = targetAppIdStr.Split(',');

                // web.configに定義されたIDでないと出力しない
                if (-1 == Array.IndexOf(targetAppIds, FUNC_ID))
                    return null;

                folderPath = Path.Combine(folderPath, DateTime.Now.ToString("yyyyMMdd"), FUNC_ID);



                // フォルダがない場合は作成する
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(@folderPath);
                }

                // ファイル名
                var fileName = string.Format("{0:yyyyMMddHHmmssffff}.csv", DateTime.Now);

                var @filePath = Path.Combine(folderPath, fileName);
                using (var evidence = new StreamWriter(filePath, false, System.Text.Encoding.GetEncoding("shift_jis")))
                {
                    evidence.WriteLine("No,ゲートカメラ検知時間,受付日時,受付時来店目的名称,車両ID,陸支,車種,業態,登録NO,洗車NO,洗車計画日,予約ID,予約区分,連携区分,作業完了予定時間,作業ステータスコード,作業実績ＮＯ,整備開始実績日時,整備終了実績日時,整備ステータス,洗車開始実績日時,洗車終了実績日時,洗車ステータス,洗車作業社員コード,拭き上げ開始実績日時,拭き上げ終了実績日時,拭き上げステータス,拭き上げ作業社員コード,来店通知ID_洗車リスト,来店通知ID_車両ステータス");

                    var detail = this.Context.SC9L20117Service.GetWashCarInfo();
                    var i = 0;
                    foreach (var item in detail)
                    {
                        i++;
                        evidence.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29}",
                                      i
                                    , item.DtKenti
                                    , item.DtUketsike
                                    , item.MjUmokuteki
                                    , item.CdVcl
                                    , item.KjRikusim
                                    , item.KbNosyasyu
                                    , item.CdNogyotai
                                    , item.NoNoseiri
                                    , item.NoWash
                                    , item.DdWashplan
                                    , item.CdYoyaku
                                    , item.KbYoyaku
                                    , item.KbLink
                                    , item.DtWorkcomp
                                    , item.CdSttswork
                                    , item.NoWorkact
                                    , item.DtMaintst
                                    , item.DtMainted
                                    , item.CdMaintstat
                                    , item.DtWashst
                                    , item.DtWashed
                                    , item.CdWashstat
                                    , item.KjWashsyain
                                    , item.DtWipest
                                    , item.DtWipeed
                                    , item.CdWipestat
                                    , item.KjWipesyain
                                    , item.CdRttWashL
                                    , item.CdRttCarS);
                    }
                }

                byte[] fileBytes = System.IO.File.ReadAllBytes(@filePath);
                Directory.Delete(folderPath, true);
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }

        #endregion
    }
}
