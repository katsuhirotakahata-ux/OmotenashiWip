using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Reflection;
using System.Diagnostics;
using System.Web;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Visitor;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data.Entity;
using System.Text.RegularExpressions;
using System.Text;
using Lexus.Omotenashi.L2Biz.Service;
using Microsoft.VisualBasic;



namespace Lexus.Omotenashi.L2Web.Controllers
{
    /// <summary>
    /// SC9L20115 来店表示(管理モニター)画面
    /// </summary>
    public class SC9L20115Controller : BaseController<SC9L20115Model>
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L20115Controller()
            : base(new SC9L20115Model())
        {

        }

        #endregion

        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FuncId = "SC9L20115";

        /// <summary>
        /// 各処理毎のPush通知IDを保持
        /// </summary>
        private static class TutiId
        {
            /// <summary>
            /// 来店通知チップの削除処理
            /// </summary>
            public static readonly Dictionary<string, string> RitenChipDelete = new Dictionary<string, string>()
            {
                {"VisitChipDelete", "2120"},
                {"StoreManagement","4200"}
            };

            /// <summary>
            /// 来店通知チップの削除取消処理
            /// </summary>
            public static readonly Dictionary<string, string> RitenChipDeleteCancel = new Dictionary<string, string>()
            {
                {"SC9L20115", "2130"},
                {"StoreManagement","4200"}
            };

            /// <summary>
            /// 来店通知チップの受付完了処理
            /// </summary>
            public static readonly Dictionary<string, string> RitenChipUketukeComplete = new Dictionary<string, string>()
            {
                {"SC9L20115","2140"},
                {"StoreManagement","2030"},
                {"SC9L30805","3300"},
                {"AppleWatch","2080"}
            };

            /// <summary>
            /// 予約候補の反映処理
            /// </summary>
            public static readonly Dictionary<string, string> ReflectionOptionReservation = new Dictionary<string, string>()
            {
                {"SC9L20115","2140"},
                {"StoreManagement","2030"},
                {"SC9L30805","3300"},
                {"AppleWatch","2080"}
            };

            /// <summary>
            /// 顔画像削除処理
            /// </summary>
            public static readonly Dictionary<string, string> FacePictureDelete = new Dictionary<string, string>()
            {
                {"SC9L20115","2160"}
            };

            /// <summary>
            /// 顔画像非通知登録処理
            /// </summary>
            public static readonly Dictionary<string, string> FacePictureNonNotify = new Dictionary<string, string>()
            {
                {"SC9L20115","2270"}
            };

            /// <summary>
            /// 顔画像紐付け処理
            /// </summary>
            public static readonly Dictionary<string, string> DropFacePicture = new Dictionary<string, string>()
            {
                {"SC9L20115","2150"},
                {"StoreManagement","4140"}
            };

            /// <summary>
            /// 来店目的登録処理
            /// </summary>
            public static readonly Dictionary<string, string> DropVisitPurpose = new Dictionary<string, string>()
            {
                {"SC9L20115","2150"},
                {"StoreManagement","4140"}
            };

            /// <summary>
            /// 来店目的登録及び顔画像紐付け処理
            /// </summary>
            public static readonly Dictionary<string, string> DropVisitPurposeAndFacePicture = new Dictionary<string, string>()
            {
                {"SC9L20115","2150"},
                {"StoreManagement","4140"}
            };
        }

        /// <summary>
        /// HurryUp表示時間初期値
        /// </summary>
        private const string HurryUpDisplayTimeDefault = "10";
        #endregion

        #region 公開定数

        /// <summary>
        /// 終了コード
        /// </summary>
        public static class ResultCode
        {
            /// <summary>
            /// 排他エラー
            /// </summary>
            /// <remarks>既に別端末にて、受付完了の為画面を最新化します。</remarks>
            public static readonly int ExclusiveError = 7000;

        }

        #endregion

        #region 公開関数

        /// <summary>
        /// 来店表示(管理モニター)画面 初期表示処理
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            try
            {
                var watch = Stopwatch.StartNew();
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // モデル作成
                if (this.Model != null)
                {
                    // プッシュID
                    this.Model.PushUserId = FuncId + "@" + UserInfo.CdKaisya + UserInfo.CdSyozoTen.PadRight(3, ' ');

                    // カメラ設定画面表示フラグを取得する
                    this.Model.isDispGKSetting = GetSetteingMasterValue(L0Constant.TVWL003MConst.L2.CdGmBlock,
                        L0Constant.TVWL003MConst.L2.EnableGateCameraSettingFlg.CdSetting,
                        L0Constant.TVWL003MConst.L2.EnableGateCameraSettingFlg.Off);

                    // 顔カメラ設定画面表示フラグを取得する
                    this.Model.isDispKCSetting = GetSetteingMasterValue(L0Constant.TVWL003MConst.L2.CdGmBlock,
                        L0Constant.TVWL003MConst.L2.EnableFaceCameraSettingFlg.CdSetting,
                        L0Constant.TVWL003MConst.L2.EnableFaceCameraSettingFlg.Off);

                    // 設定値マスタ取得APIを使用して「ラウンジ残席管理実施有無区分」を取得する
                    this.Model.IsDispLoungeAndon = GetSetteingMasterValue(L0Constant.TVWL003MConst.L2.CdGmBlock,
                        L0Constant.TVWL003MConst.L2.EnableLoungeResidualManagement.CdSetting,
                        L0Constant.TVWL003MConst.L2.EnableLoungeResidualManagement.Off,
                        L0Constant.TVWL003MConst.L2.EnableLoungeResidualManagement.Range);

                    // HurryUp!表示までの時間
                    string timeVal = GetSetteingMasterValue(L0Constant.TVWL003MConst.L2.CdGmBlock,
                        L0Constant.TVWL003MConst.L2.HurryUpDisplayTime.CdSetting,
                        HurryUpDisplayTimeDefault);
                    int dispTime;

                    if (!int.TryParse(timeVal, out dispTime))
                    {
                        timeVal = HurryUpDisplayTimeDefault;
                    }
                    this.Model.HurryUpDisplayTime = int.Parse(timeVal);

                    // 設定値マスタから洗車管理区分取得
                    this.Model.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                        L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                        L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);

                    // メッセージ情報取得
                    this.Model.MSG20115011 = Message[Msg.MSG20115011];
                    this.Model.MSG20115013 = Message[Msg.MSG20115013];

                    var l0SvcCon = new L0ServiceContext(FuncId);

                    // アバターアイコン情報取得
                    this.Model.AvatarIconList =
                        l0SvcCon.FaceAuthenticationService.GetAvatarIconList(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                    // アンドン
                    this.Model.AndonData =
                        this.Context.SC9L20115Service.GetAndonData(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                    // 店内アンドン
                    if (L0Constant.TVWL003MConst.L2.EnableLoungeResidualManagement.On.Equals(this.Model.IsDispLoungeAndon))
                    {
                        this.Model.AreaAndonData =
                            l0SvcCon.TenpoAreaService.GetAreaEmpty(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
                    }

                    // 来店目的
                    this.Model.VisitPurposeList =
                        l0SvcCon.PurposeService.GetMokutekiMasterList(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                    // 顔認証情報
                    // 顔カメラ非通知情報を取得
                    string[] cameraList = GetExcludedCameraCodeList("EXCLUDED_FACE_CAMERA_LIST");
                    this.Model.FaceAreaData =
                        new SC9L20115FaceAreaData
                        {
                            FaceChipList =
                                l0SvcCon.FaceAuthenticationService.GetUnLinkedFaceInfoList(UserInfo.CdKaisya,
                                    UserInfo.CdSyozoTen, cameraList)
                        };

                    // 来店通知情報
                    // ゲートカメラ非通知情報を取得
                    string[] gkList = GetExcludedCameraCodeList("EXCLUDED_GATE_CAMERA_LIST");
                    this.Model.VisitAreaData = this.Context.SC9L20115Service.GetAreaData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, "00", gkList);
                    this.Model.VisitAreaData.IsEnableVisitPurposeNotSet =
                        GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                                               L0Constant.TVWL003MConst.L0.EnableVisitPurposeNotSetFlg.CdSetting,
                                               L0Constant.TVWL003MConst.L0.EnableVisitPurposeNotSetFlg.Off,
                                               L0Constant.TVWL003MConst.L0.EnableVisitPurposeNotSetFlg.Range);
                }

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

                return View(this.Model);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 来店通知情報エリアのリロード処理
        /// </summary>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <returns></returns>
        public ActionResult ReloadNotifyVisitArea(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            ActionResult ret;
            try
            {
                ret =  GetAreaData("00", cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return ret;
        }

        /// <summary>
        /// 予約候補リストの取得処理
        /// </summary>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <returns></returns>
        public ActionResult GetOptionReservationList(string kaisyaCode, string tenpoCode, string noSeiriNo, DateTime dtKenti,string kjOkyakum, string kjRikusim, string KbNosyasyu, string cdNogyotai, string mjVclpicnm, string mjSkaoimg, decimal cdRtt)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            var param =
                string.Format("(param:kaisyaCode=[{0}], tenpoCode=[{1}], noSeiri=[{2}], dtKenti=[{3}], kjOkyakum=[{4}], kjRikusim=[{5}], KbNosyasyu=[{6}],cdNogyotai=[{7}],mjVclpicnm=[{8}],mjSkaoimg=[{9}],cdRtt=[{10}])"
                    , kaisyaCode == null ? "" : string.Join(",", kaisyaCode)
                    , tenpoCode == null ? "" : string.Join(",", tenpoCode)
                    , noSeiriNo == null ? "" : string.Join(",", noSeiriNo)
                    , dtKenti == null ? "" : string.Join(",", dtKenti)
                    , kjOkyakum == null ? "" : string.Join(",", kjOkyakum)
                    , kjRikusim == null ? "" : string.Join(",", kjRikusim)
                    , KbNosyasyu == null ? "" : string.Join(",", KbNosyasyu)
                    , cdNogyotai == null ? "" : string.Join(",", cdNogyotai)
                    , mjVclpicnm == null ? "" : string.Join(",", mjVclpicnm)
                    , mjSkaoimg == null ? "" : string.Join(",", mjSkaoimg)
                    , cdRtt);

            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            try
            {
                var l0SvcCon = new L0ServiceContext(FuncId);
                this.Model.ReservationList = l0SvcCon.ReservationService.GetOptionReservationList(kaisyaCode,tenpoCode,noSeiriNo);

                //押下された来店通知チップのお客様情報 
                this.Model.OptionCustomerInfo = new SC9L20115VisitChipData();
                this.Model.OptionCustomerInfo.DtKenti = dtKenti;
                this.Model.OptionCustomerInfo.KjOkyakum =kjOkyakum;
                this.Model.OptionCustomerInfo.NoNoseiri = noSeiriNo;
                this.Model.OptionCustomerInfo.KjRikusim = kjRikusim;
                this.Model.OptionCustomerInfo.KbNosyasyu = KbNosyasyu;
                this.Model.OptionCustomerInfo.CdNogyotai = cdNogyotai;
                this.Model.OptionCustomerInfo.MjVclpicnm = mjVclpicnm;
                this.Model.OptionCustomerInfo.MjSkaoimg = mjSkaoimg;
                this.Model.OptionCustomerInfo.CdRtt = cdRtt;
                
                var optionResModelList  = this.Model.ReservationList.Where(model => (model.CdStatus == "01" || model.CdStatus == null));

                var groupingResList = optionResModelList.GroupBy(model => new { model.CdVcl})
                    .Select(mokuteki => new OptionReservationModel()
                    {
                        CdVcl = mokuteki.Key.CdVcl,
                        MjRtmokuteki = string.Join("/", mokuteki.Select(model => model.MjMokup))
                    }).ToList();

                List<OptionReservationModel> reservationlist = new List<OptionReservationModel>();
                
                for (int i = 0; groupingResList.Count>i;i++) {
                    var fgyoyaku = "";
                    if (groupingResList[i].MjRtmokuteki.Contains("/"))
                    {
                        fgyoyaku = L2Constant.TVWL225TConst.FG_YOYAKU.MultipleItems;
                    }
                    else
                    {
                        fgyoyaku = L2Constant.TVWL225TConst.FG_YOYAKU.OneItem;
                    }
                    var optionResCstmrList = optionResModelList.Where(model => model.CdVcl == groupingResList[i].CdVcl).ToList();
                    optionResCstmrList.Sort();
                    var option = optionResCstmrList.First();
                    optionResCstmrList.Clear();

                    reservationlist.Add(new OptionReservationModel()
                    {
                        CdYoyaku = option.CdYoyaku,
                        CdKaisya = option.CdKaisya,
                        CdTenpo = option.CdTenpo,
                        DtYoyaku = option.DtYoyaku,
                        TmYotei = option.TmYotei,
                        KnOkyakuse = Strings.StrConv(option.KnOkyakuse, VbStrConv.Wide),
                        KnOkyakume = Strings.StrConv(option.KnOkyakume, VbStrConv.Wide),
                        KjOkyakum = option.KjOkyakum,
                        CdMokuteki = option.CdMokuteki,
                        KjMokuteki = option.MjMokup,
                        MjMem = option.MjMem,
                        CdCstmr = option.CdCstmr,
                        CdTodoid = option.CdTodoid,
                        DdHkyotei = option.DdHkyotei,
                        TmHkyotei = option.TmHkyotei,
                        DdSgyoed = option.DdSgyoed,
                        TmSgyoed = option.TmSgyoed,
                        MjSntagyme = option.MjSntagyme,
                        KjKyyobit1 = option.KjKyyobit1,
                        KjKyayobi1 = option.KjKyayobi1,
                        KjKyyobit2 = option.KjKyyobit2,
                        KjKyayobi2 = option.KjKyayobi2,
                        CdStaff = option.CdStaff,
                        CdSksisya = option.CdSksisya,
                        CdKsnsya = option.CdKsnsya,
                        CdSksikino = option.CdSksikino,
                        CdKsnkino = option.CdKsnkino,
                        CdDcstmr = option.CdDcstmr,
                        DdSyotoro = option.DdSyotoro,
                        MjSyamei = option.MjSyamei,
                        MjColor = option.MjColor,
                        MjRtmokuteki = groupingResList[i].MjRtmokuteki,
                        FgYoyaku = fgyoyaku,
                        CdVcl = option.CdVcl

                    });

                }
                this.Model.ReservationList = reservationlist;
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return PartialView("_ReservationList", this.Model);
        }

        /// <summary>
        /// 選択した予約候補の反映処理
        /// </summary>
        /// <returns></returns>
        public ActionResult ReflectionOptionReservation(string cdYoyaku, string cdKaisya, string cdTenpo, string knOkyakuse, string knOkyakume, string kjOkyakum, string cdUmokuteki, string mjUmokuteki, string mjMem, string cdCstmr, 
                                                        string cdTodoid, string ddUmodori, string tmUmodori, string ddSgyoed, string tmSgyoed, string mjSntagyme, string kjKyyobit1, string kjKyayobi1, string kjKyyobit2, string kjKyayobi2, 
                                                        string cdStaff, string cdSksisya, string cdKsnsya, string cdSksikino, string cdKsnkino, string cdDcstmr, string dtShodo, string mjSyasyu, string mjColor, string mjRtmokuteki, 
                                                        string fgYoyaku, string cdVcl, string cdRtt)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }
            var watch = Stopwatch.StartNew();
            var param =
                string.Format("(param:cdYoyaku=[{0}], cdKaisya=[{1}], cdTenpo=[{2}], knOkyakuse=[{3}], knOkyakume=[{4}], kjOkyakum=[{5}], cdUmokuteki=[{6}], mjUmokuteki=[{7}], mjMem=[{8}], cdCstmr=[{9}]," +
                                "cdTodoid=[{10}], ddUmodori=[{11}], tmUmodori=[{12}], ddSgyoed=[{13}], tmSgyoed=[{14}], mjSntagyme=[{15}], kjKyyobit1=[{16}], kjKyayobi1=[{17}], kjKyyobit2=[{18}], kjKyayobi2=[{19}]," +
                                "cdStaff=[{20}], cdSksisya=[{21}], cdKsnsya=[{22}], cdSksikino=[{23}], cdKsnkino=[{24}], cdDcstmr=[{25}], dtShodo=[{26}], mjSyasyu=[{27}], mjColor=[{28}], mjRtmokuteki=[{29}]," +
                                ",fgYoyaku=[{30}],cdVcl=[{31}],cdRtt=[{32}])"
                    , cdYoyaku == null ? "" : string.Join(",", cdYoyaku)
                    , cdKaisya == null ? "" : string.Join(",", cdKaisya)
                    , cdTenpo == null ? "" : string.Join(",", cdTenpo)
                    , knOkyakuse == null ? "" : string.Join(",", knOkyakuse)
                    , knOkyakume == null ? "" : string.Join(",", knOkyakume)
                    , kjOkyakum == null ? "" : string.Join(",", kjOkyakum)
                    , cdUmokuteki == null ? "" : string.Join(",", cdUmokuteki)
                    , mjUmokuteki == null ? "" : string.Join(",", mjUmokuteki)
                    , mjMem == null ? "" : string.Join(",", mjMem)
                    , cdCstmr == null ? "" : string.Join(",", cdCstmr)
                    , cdTodoid == null ? "" : string.Join(",", cdTodoid)
                    , ddUmodori == null ? "" : string.Join(",", ddUmodori)
                    , tmUmodori == null ? "" : string.Join(",", tmUmodori)
                    , ddSgyoed == null ? "" : string.Join(",", ddSgyoed)
                    , tmSgyoed == null ? "" : string.Join(",", tmSgyoed)
                    , mjSntagyme == null ? "" : string.Join(",", mjSntagyme)
                    , kjKyyobit1 == null ? "" : string.Join(",", kjKyyobit1)
                    , kjKyayobi1 == null ? "" : string.Join(",", kjKyayobi1)
                    , kjKyyobit2 == null ? "" : string.Join(",", kjKyyobit2)
                    , kjKyayobi2 == null ? "" : string.Join(",", kjKyayobi2)
                    , cdStaff == null ? "" : string.Join(",", cdStaff)
                    , cdSksisya == null ? "" : string.Join(",", cdSksisya)
                    , cdKsnsya == null ? "" : string.Join(",", cdKsnsya)
                    , cdSksikino == null ? "" : string.Join(",", cdSksikino)
                    , cdKsnkino == null ? "" : string.Join(",", cdKsnkino)
                    , cdDcstmr == null ? "" : string.Join(",", cdDcstmr)
                    , dtShodo == null ? "" : string.Join(",", dtShodo)
                    , mjSyasyu == null ? "" : string.Join(",", mjSyasyu)
                    , mjColor == null ? "" : string.Join(",", mjColor)
                    , mjRtmokuteki == null ? "" : string.Join(",", mjRtmokuteki)
                    , fgYoyaku == null ? "" : string.Join(",", fgYoyaku)
                    , cdVcl == null ? "" : string.Join(",", cdVcl)
                    , cdRtt == null ? "" : string.Join(",", cdRtt));

            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            string resultCode = "0";
            string message = string.Empty;
            var dbcontext = new L0DbAccess.L0DbAccessContext(FuncId);
            var servicecontext = new L0ServiceContext(FuncId);

            var updateres = new L0DbAccess.DTO.TVWL225TDTO();

            try
            {
                updateres.CdYoyaku = Convert.ToDecimal(cdYoyaku); ;
                updateres.CdKaisya = cdKaisya;
                updateres.CdTenpo = cdTenpo;
                updateres.KnOkyakuse = Strings.StrConv(knOkyakuse, VbStrConv.Narrow);
                updateres.KnOkyakume = Strings.StrConv(knOkyakume, VbStrConv.Narrow);
                updateres.KjOkyakum = kjOkyakum;
                updateres.CdUmokuteki = cdUmokuteki;
                updateres.MjUmokuteki = mjUmokuteki;
                updateres.MjMem = mjMem;
                updateres.CdCstmr = Convert.ToDecimal(cdCstmr);
                if (string.IsNullOrWhiteSpace(cdTodoid))
                {
                    updateres.CdTodoid = 0;
                }
                else
                {
                    updateres.CdTodoid = Convert.ToDecimal(cdTodoid);
                }
                updateres.DdUmodori = ddUmodori;
                updateres.TmUmodori = tmUmodori;
                updateres.DdSgyoed = ddSgyoed;
                updateres.TmSgyoed = tmSgyoed;
                updateres.MjSntagyme = mjSntagyme;
                updateres.KjKyyobit1 = kjKyyobit1;
                updateres.KjKyayobi1 = kjKyayobi1;
                updateres.KjKyyobit2 = kjKyyobit2;
                updateres.KjKyayobi2 = kjKyayobi2;
                updateres.CdSksisya = cdSksisya;
                updateres.CdKsnsya = cdKsnsya;
                updateres.CdSksikino = cdSksikino;
                updateres.CdKsnkino = cdKsnkino;
                if (string.IsNullOrWhiteSpace(dtShodo))
                {
                    updateres.DtShodo = null;
                }
                else
                {
                    updateres.DtShodo = DateTime.Parse(dtShodo);
                }
                updateres.MjSyasyu = mjSyasyu;
                updateres.MjColor = mjColor;
                updateres.MjRtmokuteki = mjRtmokuteki;
                updateres.FgYoyaku = fgYoyaku;
                updateres.CdVcl = Convert.ToDecimal(cdVcl);
                updateres.CdRtt = Convert.ToDecimal(cdRtt);

                //お客様同一フラグ
                var kanrencstmr = dbcontext.NotifyVisitRepository.GetCdkanrencstmr(updateres.CdVcl, updateres.CdCstmr);
                if (kanrencstmr == updateres.CdCstmr)
                {
                    updateres.KbOnaji = L2Constant.TVWL225TConst.KB_ONAJI.Same;
                }
                else
                {
                    updateres.KbOnaji = L2Constant.TVWL225TConst.KB_ONAJI.NotSame;
                }

                //使用者名カナ姓、使用者名カナ名、使用者名漢字
                var siyosyaMe = dbcontext.NotifyVisitRepository.GetSiyosyaMe(kanrencstmr);
                if (siyosyaMe != null && siyosyaMe.Rows.Count > 0)
                {
                    updateres.KnSiyosei = siyosyaMe.Rows[0]["KN_OKYAKUSE"].ToString();
                    updateres.KnSiyomei = siyosyaMe.Rows[0]["KN_OKYAKUME"].ToString();
                    updateres.KjSiyom = siyosyaMe.Rows[0]["KJ_OKYAKUM"].ToString();
                }

                //担当SC名、担当SCペア名
                updateres.KjTanscmei = dbcontext.NotifyVisitRepository.GetStaffMe(updateres.CdKaisya, updateres.CdTenpo, cdStaff);
                updateres.KjTanscpmei = dbcontext.NotifyVisitRepository.GetPStaffMe(updateres.CdKaisya, updateres.CdTenpo, cdStaff);

                //購入店舗名
                updateres.MjKonyutenpo = dbcontext.NotifyVisitRepository.GetMjKonyutenpo(updateres.CdVcl, updateres.CdCstmr);

                //新規フラグ 新規ではないので0
                updateres.FgNew = L2Constant.TVWL225TConst.FG_NEW.Existing;

                //来店予定有フラグ 
                updateres.FgYotei = L2Constant.TVWL225TConst.FG_YOTEI.On;

                //留意事項有無フラグ
                updateres.FgRyuui = dbcontext.NotifyVisitRepository.GetFgRyuui(updateres.CdKaisya, updateres.CdTenpo, updateres.CdVcl, updateres.CdCstmr, null);
                if (string.IsNullOrEmpty(updateres.FgRyuui))
                {
                    updateres.FgRyuui = L2Constant.TVWL225TConst.FG_RYUUI.Off;
                }
                else
                {
                    updateres.FgRyuui = L2Constant.TVWL225TConst.FG_RYUUI.On;
                }

                //特別関係有無フラグ
                if (string.IsNullOrWhiteSpace(updateres.KjKyayobi1) && string.IsNullOrWhiteSpace(updateres.KjKyayobi2))
                {
                    updateres.FgTokubetu = L2Constant.TVWL225TConst.FG_TOKUBETU.Off;
                }
                else
                {
                    updateres.FgTokubetu = L2Constant.TVWL225TConst.FG_TOKUBETU.On;
                }

                //誕生日フラグ
                updateres.FgTanjyobi = dbcontext.NotifyVisitRepository.GetFgTanjyobi(updateres.CdKaisya, cdDcstmr);

                //eケア有無フラグ
                List<CustomerDetailsECareModel> eCareList = servicecontext.ECareService.GetECareList(updateres.CdKaisya, updateres.CdTenpo, updateres.CdVcl, updateres.CdCstmr);
                if (eCareList == null || !eCareList.Any())
                {
                    updateres.FgEkea = L2Constant.TVWL225TConst.FG_EKEA.Off;
                }
                else
                {
                    updateres.FgEkea = L2Constant.TVWL225TConst.FG_EKEA.On;
                }

                //受付ステータス　
                updateres.CdUkest = L2Constant.TVWL225TConst.CD_UKEST.Untreated;

                //受付時待ち外出区分
                updateres.KbUmatigaisyutu = "";

                //休憩外出フラグ
                updateres.FgKyukeigaisyutu = L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.Rest;

                //受付時その他ご用命
                updateres.MjSntagyme = "";

                //データ更新日時
                updateres.DtKosin = DateTime.Now;

                // 未来予定取得月数を取得
                SettingMasterModel setMst = servicecontext.SettingMaster.GetSettingMaster(
                    updateres.CdKaisya, updateres.CdTenpo, L0Constant.TVWL003MConst.L0.CdGmBlock, "0016");
                int addMonthCnt = 1;
                if (setMst == null || string.IsNullOrWhiteSpace(setMst.SettingValue))
                {
                    Log.Error(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK=L00, CD_SETTING=0016]", MethodBase.GetCurrentMethod().Name));
                }
                else
                {
                    addMonthCnt = int.Parse(setMst.SettingValue);
                }

                //未来来店予定日、未来来店予定時、未来来店予定目的
                var miraiYotei = dbcontext.NotifyVisitRepository.GetMiraiYotei(
                    updateres.CdKaisya, updateres.CdTenpo, updateres.CdCstmr, updateres.CdVcl, addMonthCnt);
                if (miraiYotei.Rows.Count > 0)
                {
                    updateres.DdMiraiyotei = miraiYotei.Rows[0]["DT_YOYAKU"].ToString();
                    updateres.TmMiraiyotei = miraiYotei.Rows[0]["TM_YOTEI"].ToString();
                    updateres.MjMiraiyotei = miraiYotei.Rows[0]["MJ_MOKUTEKI_YDAY"].ToString();
                }

                //再来店フラグ 、前回来店日時
                var l2ServiceContext = new L2ServiceContext(FuncId);
                var zenkaiRaiten = l2ServiceContext.IC9L20101Service.GetRaitenStatusInfo(updateres.CdKaisya, updateres.CdTenpo, (decimal)updateres.CdVcl, (decimal)updateres.CdCstmr);
                int cnt = 0;
                if (zenkaiRaiten != null && zenkaiRaiten.Rows.Count != 0)
                {
                    cnt = int.Parse(zenkaiRaiten.Rows[0][0].ToString());
                }
                else
                {
                    cnt = -1;
                }
                if (cnt != -1)
                {
                    updateres.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.VisitAgain;
                    DateTime ZRaiten;
                    if (DateTime.TryParse(zenkaiRaiten.Rows[0]["DT_ZRITEN"].ToString(), out ZRaiten))
                    {
                        updateres.DtZraiten = ZRaiten;
                    }
                }
                else
                {
                    updateres.FgSraiten = L2Constant.TVWL225TConst.FG_SRAITEN.FirstVisit;
                }

                //来店通知と既に紐づいている候補を選択した場合
                if (servicecontext.ReservationService.IsVisit(updateres.CdYoyaku, "1"))
                {
                    message = "すでに紐づき済みの通知/予約です。画面をリロードします。";
                    throw new Exception();
                }
                else
                {
                    // 申し送りリストの更新
                    servicecontext.TransferOfService.UpdateCdRtt(updateres.CdYoyaku, updateres.CdRtt);
                    //来店通知チップと予約情報の紐づけ処理
                    resultCode = servicecontext.ReservationService.UpdateOptionReservation(updateres);
                    // Push処理
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, updateres.CdRtt, string.Empty, TutiId.ReflectionOptionReservation);
                }

                //複製先の存在確認
                //複製先予約
                List<VisitPurposeModel> copyReservation = new List<VisitPurposeModel>();
                NotifyVisitModel origNotifyVisitModel = new NotifyVisitModel();
                origNotifyVisitModel.CdYoyaku = updateres.CdYoyaku;
                origNotifyVisitModel.CdRtt = updateres.CdRtt;
                copyReservation = servicecontext.VisitPurposeInfo.GetCopyReservation(origNotifyVisitModel);
                if (copyReservation != null)
                {
                    //複製先予約有の場合
                    foreach (var item in copyReservation)
                    {
                        origNotifyVisitModel = servicecontext.ReceptionService.GetRaitenTuti(origNotifyVisitModel.CdRtt);
                        NotifyVisitModel copyNotifyVisitModel = new NotifyVisitModel();

                        //複製先店舗に同一顧客車両の来店通知があるか検索
                        copyNotifyVisitModel = servicecontext.NotifyVisitService.GetCopyRaitenTuti(origNotifyVisitModel, item);

                        if (copyNotifyVisitModel != null)
                        {
                            //複製先予約の店舗に同一顧客車両の来店通知がある場合
                            string result = servicecontext.NotifyVisitService.ConnectRaitenTutiToReservation(copyNotifyVisitModel, item);
                            if (result != "0")
                            {
                                Log.Warn("ResultCode" + result + " Failed to link reservation at destination store. " + "CdKaisya:" + copyNotifyVisitModel.CdKaisya + " CdTenpo:" + copyNotifyVisitModel.CdTenpo);
                            }
                            // Push処理
                            this.Context.SC9L20115Service.ExecutPush(copyNotifyVisitModel.CdKaisya, copyNotifyVisitModel.CdTenpo, copyNotifyVisitModel.CdRtt, string.Empty, TutiId.ReflectionOptionReservation);
                        }
                        else
                        {
                            Log.Info("No store visit notification was found at the destination store.");
                        }
                    }
                }
                else
                {
                    Log.Info("複製先予約が見つかりませんでした。");
                }
            }
            catch (Exception e)
            {
                resultCode = "9999";
                //message = Message[Msg.MSG20115014];
                Log.Error(e);
                Log.Error(e.StackTrace);
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return Json(new { ResultCode = resultCode, Message = message });
        }


        /// <summary>
        /// 削除リストの取得処理
        /// </summary>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <returns></returns>
        public ActionResult GetDeleteChipList(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            ActionResult ret;
            try
            {
                ret = GetAreaData("10", cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return ret;
        }

        /// <summary>
        /// 来店～退店リストの取得処理
        /// </summary>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <returns></returns>
        public ActionResult GetVisitHistoryChipList(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            ActionResult ret;
            try
            {
                ret = GetAreaData("20", cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));

            return ret;
        }

        /// <summary>
        /// アンドンエリアのリロード処理
        /// </summary>
        /// <returns></returns>
        public ActionResult ReloadAndonArea()
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            try
            {
                // 設定値マスタから洗車管理区分取得
                this.Model.KbWashManage = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock,
                    L0Constant.TVWL003MConst.L0.WashManageKbn.CdSetting,
                    L0Constant.TVWL003MConst.L0.WashManageKbn.OFF);

                this.Model.AndonData = this.Context.SC9L20115Service.GetAndonData(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return PartialView("_AndonArea", this.Model);
        }

        /// <summary>
        /// 店内アンドンエリアのリロード処理
        /// </summary>
        /// <returns></returns>
        public ActionResult ReloadInStoreAndonArea()
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            try
            {
                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId);
                this.Model.AreaAndonData = l0SvcCon.TenpoAreaService.GetAreaEmpty(UserInfo.CdKaisya, UserInfo.CdSyozoTen);
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return PartialView("_InStoreInfoAndonArea", this.Model);
        }

        /// <summary>
        /// 顔認識エリアのリロード処理
        /// </summary>
        /// <param name="cameraList">取得除外顔カメラコード</param>
        /// <returns></returns>
        public ActionResult ReloadFaceArea(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            try
            {
                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId);

                SC9L20115FaceAreaData data = new SC9L20115FaceAreaData
                {
                    FaceChipList =
                        l0SvcCon.FaceAuthenticationService.GetUnLinkedFaceInfoList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraList)
                };

                this.Model.FaceAreaData = data;
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
            Log.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_FaceList", this.Model);
        }

        /// <summary>
        /// 顔写真削除処理
        /// </summary>
        /// <param name="KaoTutiId">顔
        /// 
        /// ID</param>
        /// <returns></returns>
        public ActionResult FaceChipDelete(decimal KaoTutiId)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:KaoTutiId=[{0}])", KaoTutiId);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 更新処理
                resultCode = l0Context.FaceAuthenticationService.FacePicDelete(KaoTutiId);

                if (FaceAuthenticationService.ResultCode.Success.Equals(resultCode))
                {
                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, 0, string.Empty, TutiId.FacePictureDelete);
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                // おもてなし-1204 sh.ka 2019/08/28 START
                //Log.Error(e.Message);
                //Log.Error(e.StackTrace);
                Log.Error(e.ToString());
                // おもてなし-1204 sh.ka 2019/08/28 END

                resultCode = "9999";
                message = Message[Msg.MSG20115003];
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 顔写真非通知設定処理
        /// </summary>
        /// <param name="KaoTutiIdList">非通知対象の顔通知IDリスト</param>
        /// <returns></returns>
        public ActionResult FaceChipNonNotifySetting(string[] KaoTutiIdList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:KaoTutiId=[{0}])", KaoTutiIdList == null ? "" : string.Join(",", KaoTutiIdList));
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 更新処理
                bool isSuccess = true;
                decimal cdKaoTuti = 0;
                foreach (var id in KaoTutiIdList)
                {
                    if (!decimal.TryParse(id, out cdKaoTuti)) continue;

                    resultCode = l0Context.FaceAuthenticationService.FacePicNonNotification(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdKaoTuti);
                    if (!FaceAuthenticationService.ResultCode.Success.Equals(resultCode))
                    {
                        isSuccess = false;
                        break;
                    }
                }

                if (isSuccess)
                {
                    // 全て成功した場合
                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, 0, string.Empty, TutiId.FacePictureNonNotify);
                    resultCode = FaceAuthenticationService.ResultCode.Success;
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                    resultCode = FaceAuthenticationService.ResultCode.ExclusiveError;
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115008];
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 来店通知チップへのドロップ処理
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdKaoTutiList">顔通知IDリスト</param>
        /// <param name="cdMokutekiList">来店目的コードリスト</param>
        /// <returns></returns>
        public ActionResult DropVisitChip(decimal cdRtt, string[] cdKaoTutiList, string[] cdMokutekiList, string cdCamera)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                var param =
                    string.Format("(param:cdRtt=[{0}], cdKaoTutiList=[{1}], cdMokutekiList=[{2}], cdCamera=[{3}])"
                        , cdRtt
                        , cdKaoTutiList == null ? "" : string.Join(",", cdKaoTutiList)
                        , cdMokutekiList == null ? "" : string.Join(",", cdMokutekiList)
                        , cdCamera);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 来店通知の更新前ロック
                l0Context.ReceptionService.LockNotifyVisitInfo(cdRtt);

                var isSuccess = false;

                // 顔通知IDリストが存在する場合は顔の紐付け処理を実施する
                if (cdKaoTutiList != null && cdKaoTutiList.Length > 0)
                {
                    // 来店_客リストを取得する
                    List<FaceChipData> kaoList = l0Context.FaceAuthenticationService.GetLinkedFaceInfoList(cdRtt);
                    bool isPrincipal = (kaoList.Count > 0);
                    foreach (var id in cdKaoTutiList)
                    {
                        var faceData = new FaceChipData();
                        decimal cdKaotuti = 0;

                        if (string.IsNullOrEmpty(id) || !decimal.TryParse(id, out cdKaotuti))
                        {
                            continue;
                        }

                        if (isPrincipal)
                        {
                            faceData.CdCstmr = 0;
                            faceData.CdKaotoroku = 0;
                            faceData.CdKaotuti = cdKaotuti;
                            faceData.KbZokugara = L2Constant.TVWL227TConst.KB_ZOKUGARA.Other;
                        }
                        else
                        {
                            faceData.CdCstmr = 0;
                            faceData.CdKaotoroku = 0;
                            faceData.CdKaotuti = cdKaotuti;
                            faceData.KbZokugara = L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal;
                            isPrincipal = true;
                        }
                        kaoList.Add(faceData);
                    }
                    var data = new VisitNoticeLinkedFaceData
                    {
                        CdRtt = cdRtt,
                        FaceChipList = kaoList
                    };

                    // 顔紐付け処理
                    // おもてなし-1094 sh.ka 2019/08/22 START
                    string ret = l0Context.FaceAuthenticationService.UpdateLinkedFaceInfo(data);
                    if (ret.Equals(ResultCode.ExclusiveError.ToString())) 
                    {
                        // トランザクション終了[ロールバック]
                        this.Context.Abort();
                        resultCode = ResultCode.ExclusiveError.ToString();

                        // 排他エラー
                        message = Message[Msg.MSG20115001];

                        Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                        return Json(new { ResultCode = resultCode, Message = message });

                    }
                    // おもてなし-1094 sh.ka 2019/08/22 END
                    isSuccess = true;
                }
                
                // 来店目的コードリストが存在する場合は顔の紐付け処理を実施する
                if (cdMokutekiList != null && cdMokutekiList.Length > 0)
                {
                    // 来店目的の登録
                    var compCdMokutekiList = new List<string>();
                    resultCode = l0Context.VisitPurposeInfo.CreateVisitPurpose(cdRtt, cdMokutekiList, ref compCdMokutekiList);

                    // 処理が正常終了
                    if (resultCode == VisitPurposeInfoService.ResultCode.Success)
                    {
                        // 新規で登録した目的に「洗車を実施する目的」が含まれている場合
                        if (compCdMokutekiList.Any(p =>L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashRange.Contains(p)))
                        {
                            // 無料洗車枠を新規で取得する
                            l0Context.ReceptionService.GetCarWashReservation(UserInfo.CdKaisya, UserInfo.CdSyozoTen,
                                cdRtt, L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);

                            // 来店通知情報の取得
                            var raitenTuti = l0Context.ReceptionService.GetRaitenTuti(cdRtt);

                            // 待ち・外出区分が未設定の場合
                            if (string.IsNullOrWhiteSpace(raitenTuti.KbUmatigaisyutu))
                            {
                                // 対象の来店通知の待ち・外出区分と休憩外出フラグを更新する
                                l0Context.NotifyVisitInfomationService.UpdateMatiGaisyutu(cdRtt, L2Constant.TVWL225TConst.KB_UMATIGAISYUTU.Wait, null, null, L2Constant.TVWL225TConst.FG_KYUKEIGAISYUTU.Rest);
                            }
                        }
                        isSuccess = true;
                    }
                    else
                    {
                        isSuccess = false;
                    }
                }

                if (isSuccess)
                {
                    // 更新処理成功時
                    l0Context.VisitorService.SetMainChipCustomer(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdRtt);

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // AC9L30331_顧客情報更新通知：SendNotifyDeleteCustomerInfoメソッドを実施する
                    l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyRestoreCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdRtt);

                    // Push処理
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdRtt, cdCamera.TrimEnd(), TutiId.DropVisitPurposeAndFacePicture);
                }
                else
                {
                    // 更新処理失敗時
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();
                    message = Message[Msg.MSG20115013];
                }
            }
            catch (ApplicationException aex)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                resultCode = "9999";

                // おもてなし-1094 sh.ka 2019/08/22 START
                //if (aex.Message == "7000")
                //{
                //    // 排他エラー
                //    message = Message[Msg.MSG20115001];
                //}
                //else
                //{
                message = Message[Msg.MSG20115014];
                //}
                // おもてなし-1094 sh.ka 2019/08/22 END
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115014];
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 受付完了処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <param name="SyaryoId">車両ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <returns></returns>
        public ActionResult ReceptionCompletion(decimal RaitenTutiId, decimal KokyakuId, decimal SyaryoId, string CameraCode)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}],KokyakuId=[{1}],SyaryoId=[{2}],CameraCode=[{3}])", RaitenTutiId, KokyakuId, SyaryoId, CameraCode);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 来店通知情報の取得(目的確定用 兼 洗車来店対応用)
                var raitenTutiPurpose = l0SvcCon.ReceptionService.GetRaitenTuti(RaitenTutiId);

                // 当日以外の来店通知IDが指定されていた場合(来店通知情報取得の戻り値.来店通知IDが0)
                if(raitenTutiPurpose.CdRtt == 0)
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // インフォログを出力し、画面にエラーメッセージを表示する
                    Log.Info(string.Format("当日の来店ではない来店通知IDです。来店通知ID：{0}", RaitenTutiId));
                    resultCode = "9999"; 
                    message = Message[Msg.MSG20115016];

                    return Json(new { ResultCode = resultCode, Message = message });
                }

                // 来店目的取得
                List<VisitPurposeModel> visitPurposes = l0SvcCon.VisitPurposeInfo.GetVisitPurposeDataFromView(
                                                                                    raitenTutiPurpose.CdKaisya,
                                                                                    raitenTutiPurpose.CdTenpo,
                                                                                    raitenTutiPurpose.CdVcl,
                                                                                    raitenTutiPurpose.CdCstmr,
                                                                                    raitenTutiPurpose.DtKenti.ToString("yyyyMMdd"));

                // 洗車来店
                VisitPurposeModel carWashVisitPurpose = visitPurposes.FirstOrDefault(IsCarWashVisit);

                // 洗車来店が含まれる場合
                if (carWashVisitPurpose != null)
                {
                    // 洗車に置き換える
                    l0SvcCon.VisitPurposeInfo.ChangePurposeCarWashVisit(carWashVisitPurpose.CdYoyaku, RaitenTutiId);

                    // 無料洗車枠を新規で取得する
                    l0SvcCon.ReceptionService.GetCarWashReservation(raitenTutiPurpose.CdKaisya, raitenTutiPurpose.CdTenpo,
                            RaitenTutiId, L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);
                }

                // おもてなし-953 sh.ka 2019/08/01 START
                // 来店目的の確定処理
                int ret = l0SvcCon.VisitPurposeInfo.ReflectVistPurposeInReservation(UserInfo.CdKaisya, UserInfo.CdSyozoTen, raitenTutiPurpose.CdVcl, raitenTutiPurpose.CdCstmr, raitenTutiPurpose.DtKenti.ToString("yyyyMMdd"), RaitenTutiId, raitenTutiPurpose.CdYoyaku);
                if (ret != 0) 
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();
                    resultCode = ret.ToString();
                    if (ret == ResultCode.ExclusiveError)
                    {
                        // 排他エラーメッセージ
                        message = Message[Msg.MSG20115001];
                    }
                    else 
                    {
                        // システムエラーメッセージ
                        message = Message[Msg.MSG20115004];
                    }
                    Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                    return Json(new { ResultCode = resultCode, Message = message });
                }
                // おもてなし-953 sh.ka 2019/08/01 END

                // 受付完了処理
                resultCode = 
                    l0SvcCon.ReceptionService.ReceptionCompletion(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, SyaryoId, KokyakuId, UserInfo.CdSyain);

                if (ReceptionService.ResultCode.Success.Equals(resultCode))
                {

                    // ご用命、メモ更新
                    l0SvcCon.NotifyVisitInfomationService.UpdateGoyomeiMemo(RaitenTutiId);

                    // 洗車予約の確定処理
                    l0SvcCon.ReceptionService.CarWashReservComplete(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);

                    // 来店通知情報の取得
                    var raitenTuti = l0SvcCon.ReceptionService.GetRaitenTuti(RaitenTutiId);

                    // 来店客リストよりメインとなる顧客の顧客IDを取得する
                    var mainCstId = l0SvcCon.ReceptionService.GetRaitenKyakuMeinKyakuId(RaitenTutiId);
                    if (mainCstId == 0)
                    {
                        // 取得できない場合は、名義人の顧客IDを指定
                        mainCstId = KokyakuId;
                    }

                    // 入庫来店予約情報取得
                    List<SC9L20115NyukoRaitenYoyaku> nyuukoRaitenYoyakuList = this.Context.SC9L20115Service.GetNyuukoRaitenYoyaku(UserInfo.CdKaisya, UserInfo.CdSyozoTen, raitenTutiPurpose.CdVcl, raitenTutiPurpose.CdCstmr, raitenTutiPurpose.DtKenti.ToString("yyyyMMdd"), RaitenTutiId);
                    // 入庫来店予約があり、来店通知IDが無い場合
                    foreach (SC9L20115NyukoRaitenYoyaku nyuukoRaitenYoyaku in nyuukoRaitenYoyakuList)
                    {
                        if ( nyuukoRaitenYoyaku.CdRtt == 0)
                        {
                            // 来店通知IDを取得
                            decimal newRaitenTuutiId = this.Context.SC9L20115Service.GetRaitentuutiId();

                            // 来店通知を作成
                            this.Context.SC9L20115Service.InsertRaitenTuuti(newRaitenTuutiId, nyuukoRaitenYoyaku, RaitenTutiId);

                            // 予約情報の来店通知IDを更新
                            this.Context.SC9L20115Service.UpdateRaitenTutiId(nyuukoRaitenYoyaku.CdYoyaku, newRaitenTuutiId);

                            // 申し送りリストの来店通知IDを更新
                            l0SvcCon.TransferOfService.UpdateCdRtt(nyuukoRaitenYoyaku.CdYoyaku, newRaitenTuutiId);
                        }
                    }

                    var tAreaCd = GetTAreaCd(raitenTuti.CdTFloor, raitenTuti.CdTArea);
                    SetinitStatusAcceptCompResult result = new SetinitStatusAcceptCompResult();
                    if (raitenTuti.NoWash == null || raitenTuti.NoWash == 0)
                    {
                        // 無料洗車予約 無
                        result = l0SvcCon.VisitorService.SetInitStatusAcceptComp(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, mainCstId, SyaryoId, string.Empty, tAreaCd, null, null, null);
                    }
                    else
                    {
                        // 無料洗車予約 有
                        result = l0SvcCon.VisitorService.SetInitStatusAcceptComp(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, mainCstId, SyaryoId, string.Empty, tAreaCd, null, raitenTuti.DdSgyoed, (int)raitenTuti.NoWash);
                    }

                    // 来店客リストダミー情報生成処理
                    l0SvcCon.FaceAuthenticationService.CreateLinkedDummyFaceInfo(RaitenTutiId);

                    // 同一顧客車両の来店通知情報を取得
                    var raitenTutiList = l0SvcCon.ReceptionService.GetRaitenTutiInfoToSameCustVcl(KokyakuId, SyaryoId, UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                    // 受付完了したチップ以外で、同一顧客車両の来店チップが存在した場合は、削除する
                    List<decimal> delRttId = new List<decimal>();
                    foreach (var item in raitenTutiList.Where(model => model.CdRtt != RaitenTutiId))
                    {
                        // 受付ステータスを更新
                        l0SvcCon.ReceptionService.UpdateUketukeStatus(item.CdRtt, L2Constant.TVWL225TConst.CD_UKEST.ReceptionCompleteOtherChip);

                        // 統合管理・フロア管理のチップを削除
                        l0SvcCon.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, VisitorChipService.OPERATION.DELETE, item.CdRtt, item.CdCstmr);

                        delRttId.Add(item.CdRtt);
                    }

                    if (result.Result == 0)
                    {
                        //AC9L30331_顧客情報更新通知：SendNotifyUpdateCustomerInfoメソッドを実施する
                        l0SvcCon.SendNotifyUpdateCustomerInfoService.SendNotifyUpdateCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, false);
                    }

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // Push通知(受付完了)
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TutiId.RitenChipUketukeComplete, result.resultDetailData.FloorCd);

                    // Push通知(受付チップ削除)
                    foreach (var id in delRttId)
                    {
                        this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, id, CameraCode.TrimEnd(), TutiId.RitenChipDelete, string.Empty, "1");
                    }

                    // ReservationBoardへのPush
                    L0ServiceContext l0ServiceContext = new L0ServiceContext(FuncId);
                    l0ServiceContext.SendNotifyUpdateReservationInfo.Visit(this.UserInfo.CdKaisya, this.UserInfo.CdSyozoTen);
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (ApplicationException appEx)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                //SMBから連携された予約客の来店後に車両の所有者を変更した場合
                if (appEx.Message.StartsWith("Get In YoyakuId & CdRtt Error Code:4"))
                {
                    Log.Info(appEx.Message + "," + RaitenTutiId.ToString());
                    resultCode = "9999";
                    message = Message[Msg.MSG20115017];
                }
                else
                {
                    Log.Error(appEx.Message);
                    Log.Error(appEx.StackTrace);

                    resultCode = "9999";
                    message = Message[Msg.MSG20115004];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115004];
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 来店通知チップ削除処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <returns></returns>
        public ActionResult DeleteVisitChip(decimal RaitenTutiId, string CameraCode, decimal KokyakuId)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(" 来店通知チップ削除処理 Not Ajax");
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}], CameraCode=[{1}], KokyakuId=[{2}])", RaitenTutiId, CameraCode, KokyakuId);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                // 受付ステータスが更新可能なステータスかどうかチェック
                string[] uketukeStaus = { L2Constant.TVWL225TConst.CD_UKEST.Untreated
                                        , L2Constant.TVWL225TConst.CD_UKEST.Welcome
                                        , L2Constant.TVWL225TConst.CD_UKEST.WatchReceptioComplete };

                // 更新処理
                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                if (l0Context.ReceptionService.ReceptionStatusCheck(RaitenTutiId, uketukeStaus))
                {
                    // 更新可能な場合
                    // 削除対象の来店チップに紐づく顔写真の解除処理
                    // この処理は不要になった為戻す。ただし、今後必要になる可能性もあるためコメントアウトにしておく。
                    //l0Context.FaceAuthenticationService.AllUnLinkFacePicFromVisitChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);

                    // 受付情報のクリア処理
                    l0Context.ReceptionService.VisitChipDelOrHttClearReceptionInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);

                    // 無料洗車予約の解除処理
                    l0Context.ReceptionService.CarWashReservationCancel(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, L2Constant.TVWL225TConst.KB_WASHMOTO.ReceptionBoard);

                    // 来店通知チップ削除処理
                    this.Context.SC9L20115Service.DeleteVisitChip(RaitenTutiId);

                    // 統合管理・フロア管理のチップを削除
                    l0Context.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, VisitorChipService.OPERATION.DELETE, RaitenTutiId, KokyakuId);

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // AC9L30331_顧客情報更新通知：SendNotifyDeleteCustomerInfoメソッドを実施する
                    l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyDeleteCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TutiId.RitenChipDelete, string.Empty, "1");
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                    resultCode = "7000";
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115005];
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 来店通知チップ削除取消処理
        /// </summary>
        /// <param name="RaitenTutiId">来店通知ID</param>
        /// <param name="CameraCode">カメラコード</param>
        /// <param name="KokyakuId">顧客ID</param>
        /// <returns></returns>
        public ActionResult DeleteCancelVisitChip(decimal RaitenTutiId, string CameraCode, decimal KokyakuId)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:RaitenTutiId=[{0}], CameraCode=[{1}], KokyakuId=[{2}])", RaitenTutiId, CameraCode, KokyakuId);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 受付ステータスが更新可能なステータスかどうかチェック
                if (l0Context.ReceptionService.ReceptionStatusCheck(RaitenTutiId, new string[] { L2Constant.TVWL225TConst.CD_UKEST.Delete }))
                {
                    // 来店通知チップ削除取消処理
                    this.Context.SC9L20115Service.DeleteCancelVisitChip(RaitenTutiId);

                    // 洗車予約情報の復元処理
                    l0Context.ReceptionService.CarWashReservReviveRttChip(RaitenTutiId);

                    // 統合管理・フロア管理のチップを復元
                    l0Context.VisitorChipService.SetVisitorChip(UserInfo.CdKaisya, UserInfo.CdSyozoTen, VisitorChipService.OPERATION.RESTORE, RaitenTutiId, KokyakuId);

                    // トランザクション終了[コミット]
                    this.Context.Success();

                    // AC9L30331_顧客情報更新通知：SendNotifyRestoreCustomerInfoメソッドを実施する
                    l0Context.SendNotifyUpdateCustomerInfoService.SendNotifyRestoreCustomerInfo(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId);

                    // Push通知
                    this.Context.SC9L20115Service.ExecutPush(UserInfo.CdKaisya, UserInfo.CdSyozoTen, RaitenTutiId, CameraCode.TrimEnd(), TutiId.RitenChipDeleteCancel, string.Empty, "0");
                }
                else
                {
                    // トランザクション終了[ロールバック]
                    this.Context.Abort();

                    // 排他エラー
                    Log.Info(string.Format("{0} End. Exclusion Error elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                    resultCode = "7000";
                    message = Message[Msg.MSG20115001];
                }
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115006];
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// ゲートカメラ情報取得
        /// </summary>
        /// <param name="cameraList">カメラコードリスト</param>
        /// <returns></returns>
        public ActionResult GetGateCameraInfo(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "": string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
            
            try
            {
                this.Model.GateCameraList = this.Context.SC9L20115Service.GetGateCameraList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return PartialView("_GateCameraSetting", this.Model);
        }

        /// <summary>
        /// 顔カメラ情報取得
        /// </summary>
        /// <param name="cameraList">カメラコードリスト</param>
        /// <returns></returns>
        public ActionResult GetFaceCameraInfo(string[] cameraList)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            string param = string.Format("(param:cameraList=[{0}])", cameraList == null ? "" : string.Join(",", cameraList));
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

            try
            {
                this.Model.FaceCameraList = this.Context.SC9L20115Service.GetFaceCameraList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cameraList);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return PartialView("_FaceCameraSetting", this.Model);
        }

        /// <summary>
        /// 洗車待ち時間取得
        /// </summary>
        /// <returns></returns>
        public ActionResult GetCarWashWaitTime()
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string waitTime = "";
            string waitTimeMin = "";
            var watch = Stopwatch.StartNew();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

                // 洗車待ち時間取得API
                L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId, this.Context);
                int carWaitTime = l0SvcCon.VehicleWash.GetWashWaitTime(UserInfo.CdKaisya, UserInfo.CdSyozoTen);

                // 差分を分へ
                waitTimeMin = carWaitTime.ToString();
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(new { WaitTime = waitTime, WaitTimeMin = waitTimeMin });
        }

        /// <summary>
        /// 洗車予約をキャンセルするか判断
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns></returns>
        public ActionResult IsDeleteCarWashReserv(decimal cdRtt)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string result = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                Log.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
                var l0SvcCon = new L0ServiceContext(FuncId, this.Context);
                var targetRtt = l0SvcCon.ReceptionService.GetRaitenTuti(cdRtt);

                if (targetRtt.NoWash == null || targetRtt.NoWash == 0)
                {
                    result = "FALSE";
                }
                else
                {
                    var otherRttList = l0SvcCon.ReceptionService.GetRaitenTutiInfoToSameCustVcl(targetRtt.CdCstmr, targetRtt.CdVcl, targetRtt.CdKaisya, targetRtt.CdTenpo);
                    // 削除対象の来店通知チップ以外に存在しない場合
                    result = otherRttList.Count(p => p.CdRtt != cdRtt) == 0 ? "TURE" : "FALSE";
                }
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(new { Result = result});
        }

        /// <summary>
        /// 顔グループ情報を取得
        /// </summary>
        /// <param name="cdGroup">顔グループID</param>
        /// <returns></returns>
        public ActionResult GetFaceGroupList(string cdGroup)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            var watch = Stopwatch.StartNew();
            var param = string.Format("(param:cdGroup=[{0}])", cdGroup);
            Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));
            List<FaceChipData> faceGroupList;
            try
            {
                var l0Context = new L0ServiceContext(FuncId, this.Context);
                faceGroupList = 
                    l0Context.FaceAuthenticationService.GetGroupFaceInfoList(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdGroup);
            }
            catch (Exception e)
            {
                Log.Error(e.Message);
                Log.Error(e.StackTrace);
                throw;
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return PartialView("_FacePopup", faceGroupList);
        }

        /// <summary>
        /// 顔グループ内の優先表示設定を更新
        /// </summary>
        /// <param name="cdGroup">顔グループID</param>
        /// <param name="cdKaotuti">顔通知ID</param>
        /// <returns></returns>
        public ActionResult SetFaceGroupDispPriority(decimal cdGroup, decimal cdKaotuti)
        {
            if (!Request.IsAjaxRequest())
            {
                Log.Info(string.Format("{0} Not Ajax.", MethodBase.GetCurrentMethod().Name));
                return new EmptyResult();
            }

            string resultCode = "0";
            string message = string.Empty;
            var watch = Stopwatch.StartNew();
            try
            {
                string param = string.Format("(param:cdGroup=[{0}], cdKaotuti=[{1}]", cdGroup, cdKaotuti);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0Context = new L0ServiceContext(FuncId, this.Context);

                // トランザクション開始
                this.Context.Start();

                // 顔表示優先設定更新
                l0Context.FaceAuthenticationService.UpdateFacePicPriorityConfirm(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdGroup, cdKaotuti);

                // トランザクション終了[コミット]
                this.Context.Success();
            }
            catch (Exception e)
            {
                // トランザクション終了[ロールバック]
                this.Context.Abort();

                Log.Error(e.Message);
                Log.Error(e.StackTrace);

                resultCode = "9999";
                message = Message[Msg.MSG20115006];
            }

            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        /// <summary>
        /// 新規ボタン押下時の処理
        /// </summary>
        /// <param name="rikusimKj">陸支名称</param>
        /// <param name="noSyasyuKb">車種区分</param>
        /// <param name="noGyotaiCd">業態コード</param>
        /// <param name="noSeiriNo">登録No整理番号</param>
        /// <param name="KnOkyakuse">お客様カナ姓</param>
        /// <param name="KnOkyakume">お客様カナ名</param>
        /// <param name="KjOkyakum">お客さま名漢字</param>
        /// <param name="NoTel">電話番号</param>
        /// <param name="flgToho">徒歩フラグ</param>
        /// <param name="mode">モード</param>
        /// <param name="NoSaysyu">車種名</param>
        /// <param name="CdTantoSc">担当SCコード</param>
        /// <returns>処理結果</returns>
        public string CreateNew(string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string KnOkyakuse, string KnOkyakume,
            string KjOkyakum, string NoTel, string flgToho, string mode, string NoSaysyu, string CdTantoSc)
        {
            try
            {

                var watch = Stopwatch.StartNew();

                string param =
                    string.Format("(param:rikusimKj=[{0}],noSyasyuKb=[{1}],noGyotaiCd=[{2}],noSeiriNo=[{3}],KnOkyakuse=[{4}],KnOkyakume=[{5}],KjOkyakum=[{6}],NoTel=[{7}]," +
                                  "flgToho=[{8}],mode=[{9}],NoSaysyu=[{10}],CdTantoSc=[{11}])"
                    , rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakuse, KjOkyakum, NoTel, flgToho, mode, NoSaysyu, CdTantoSc);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0SvcContext = new L0ServiceContext("SC9L00225", this.Context);

                // 新規の場合のみ入力値のチェック処理を実施する
                // 来店通知作成時かつ徒歩でない場合のみチェックする
                if (mode == "1" && flgToho == "0")
                {
                    // 車番エンジン認識陸支名称
                    //陸支コードDB存在チェック
                    if (!string.IsNullOrEmpty(rikusimKj))
                    {
                        int rikushCount = l0SvcContext.NotifyVisitService.CheckRikush(rikusimKj);

                        if (rikushCount < 1)
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123001] + "\"" + "})";
                        }
                    }

                    // 車番エンジン認識車種区分
                    if (!string.IsNullOrEmpty(noSyasyuKb))
                    {
                        Regex regex = new Regex(@"^[0-9０-９a-zA-ZＡ-Ｚ]+$");
                        if (!regex.IsMatch(noSyasyuKb))
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123002] + "\"" + "})";
                        }
                        noSyasyuKb = Microsoft.VisualBasic.Strings.StrConv(noSyasyuKb,
                            Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                    }

                    // 車番エンジン認識業態コード
                    if (!string.IsNullOrEmpty(noGyotaiCd))
                    {
                        Regex regex = new Regex(@"^[a-zA-Zあ-をＡ-Ｚ]+$");
                        if (!regex.IsMatch(noGyotaiCd))
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123003] + "\"" + "})";
                        }
                        noGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
                        Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Wide,
                            0x411);
                    }

                    // 車番エンジン認識整理番号
                    if (!string.IsNullOrEmpty(noSeiriNo))
                    {
                        Regex regex = new Regex(@"^[0-9０-９]+$");
                        if (!regex.IsMatch(noSeiriNo))
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123004] + "\"" + "})";
                        }
                        noSeiriNo = Microsoft.VisualBasic.Strings.StrConv(noSeiriNo,
                            Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                    }
                    else
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123005] + "\"" + "})";
                    }
                }
                else if (mode == "1" && flgToho == "1")
                {
                    rikusimKj = string.Empty;
                    noSyasyuKb = string.Empty;
                    noGyotaiCd = string.Empty;
                    noSeiriNo = string.Empty;
                }
                else
                {
                    // 車番エンジン認識整理番号
                    if (!string.IsNullOrEmpty(noSeiriNo))
                    {
                        Regex regex = new Regex(@"^[0-9０-９]+$");
                        if (!regex.IsMatch(noSeiriNo))
                        {
                            return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123004] + "\"" + "})";
                        }
                        noSeiriNo = Microsoft.VisualBasic.Strings.StrConv(noSeiriNo,
                            Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                            0x411);
                    }
                }


                // カナ氏名（姓）　※必須
                if (!string.IsNullOrEmpty(KnOkyakuse))
                {
                    Regex regex = new Regex(@"^[\p{IsKatakana}\u31F0-\u31FF\u3099-\u309C\uFF65-\uFF9F]+$");
                    if (!regex.IsMatch(KnOkyakuse))
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123006] + "\"" + "})";
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KnOkyakuse) > 30)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123007] + "\"" + "})";
                    }
                }
                else
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123015] + "\"" + "})";
                }

                // カナ氏名（名）
                if (!string.IsNullOrEmpty(KnOkyakume))
                {
                    Regex regex = new Regex(@"^[\p{IsKatakana}\u31F0-\u31FF\u3099-\u309C\uFF65-\uFF9F]+$");
                    if (!regex.IsMatch(KnOkyakume))
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123008] + "\"" + "})";
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KnOkyakume) > 30)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123009] + "\"" + "})";
                    }
                }

                //漢字氏名
                if (!string.IsNullOrEmpty(KjOkyakum))
                {
                    string[] notShitJis;
                    if (!Validator.IsShiftJIS(KjOkyakum, out notShitJis))
                    {
                        var str = string.Empty;
                        foreach (var item in notShitJis)
                        {
                            str = str + "," + item;
                        }
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + string.Format(Message[Msg.MSG20123010], str.Substring(1)) + "\"" + "})";
                    }
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(KjOkyakum) > 120)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123011] + "\"" + "})";
                    }
                }

                // 電話番号
                if (!string.IsNullOrEmpty(NoTel))
                {
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(NoTel) > 20)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123012] + "\"" + "})";
                    }
                }

                // 車種
                if (!string.IsNullOrEmpty(NoSaysyu))
                {
                    if (Encoding.GetEncoding("Shift_JIS").GetByteCount(NoSaysyu) > 20)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123016] + "\"" + "})";
                    }
                }

                //登録したの車両番号と顧客番号
                decimal? OutCdVcl = null;
                decimal? OutCdCstmr = null;

                var ResultCode =
                    l0SvcContext.SC9L00225Service.CreateVclAndCustFromNew(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' ')
                        , UserInfo.CdSyain + "@" + UserInfo.CdDealer, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, KnOkyakuse, KnOkyakume, KjOkyakum
                        , NoTel, flgToho, mode, NoSaysyu, CdTantoSc, ref OutCdVcl, ref OutCdCstmr);

                if (ResultCode != "0")
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"通知登録に失敗しました。\"" + "})";
                }
                decimal? OutCdRtt = this.Context.SC9L20115Service.GetCdRttFromCdVclCdCstmr(UserInfo.CdKaisya, UserInfo.CdSyozoTen.PadRight(3, ' '), OutCdVcl, OutCdCstmr);

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return "({" + "\"ResultCode\":\"" + "0" + "\",\"CdRtt\":\"" + OutCdRtt + "\",\"CdVcl\":\"" + OutCdVcl + "\",\"CdCstmr\":\"" + OutCdCstmr + "\"})";
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// 来店通知予約紐づけ解除
        /// </summary>
        /// <param name="CdRtt">来店通知ID</param>
        /// <returns>処理結果</returns>
        public string InitRaitenTuti(decimal CdRtt)
        {
            try
            {
                var watch = Stopwatch.StartNew();

                string param =
                    string.Format("(param:CdRtt=[{0}])"
                    , CdRtt);
                Log.Info(string.Format("{0} Begin. {1}", MethodBase.GetCurrentMethod().Name, param));

                L0ServiceContext l0ServiceContext = new L0ServiceContext(FuncId);

                NotifyVisitModel notifyVisitModel = new NotifyVisitModel();
                notifyVisitModel = l0ServiceContext.ReceptionService.GetRaitenTutiOrg(CdRtt);

                // 車番エンジン認識陸支名称
                //陸支コードDB存在チェック
                if (!string.IsNullOrEmpty(notifyVisitModel.KjRikusim))
                {
                    int rikushCount = l0ServiceContext.NotifyVisitService.CheckRikush(notifyVisitModel.KjRikusim);

                    if (rikushCount < 1)
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123001] + "\"" + "})";
                    }
                }

                // 車番エンジン認識車種区分
                if (!string.IsNullOrEmpty(notifyVisitModel.KbNosyasyu))
                {
                    Regex regex = new Regex(@"^[0-9０-９a-zA-ZＡ-Ｚ]+$");
                    if (!regex.IsMatch(notifyVisitModel.KbNosyasyu))
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123002] + "\"" + "})";
                    }
                    notifyVisitModel.KbNosyasyu = Microsoft.VisualBasic.Strings.StrConv(notifyVisitModel.KbNosyasyu,
                        Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                        0x411);
                }

                // 車番エンジン認識業態コード
                if (!string.IsNullOrEmpty(notifyVisitModel.CdNogyotai))
                {
                    Regex regex = new Regex(@"^[a-zA-Zあ-をＡ-Ｚ]+$");
                    if (!regex.IsMatch(notifyVisitModel.CdNogyotai))
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123003] + "\"" + "})";
                    }
                    notifyVisitModel.CdNogyotai = Microsoft.VisualBasic.Strings.StrConv(notifyVisitModel.CdNogyotai,
                    Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Wide,
                        0x411);
                }

                // 車番エンジン認識整理番号
                if (!string.IsNullOrEmpty(notifyVisitModel.NoNoseiri))
                {
                    Regex regex = new Regex(@"^[0-9０-９]+$");
                    if (!regex.IsMatch(notifyVisitModel.NoNoseiri))
                    {
                        return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123004] + "\"" + "})";
                    }
                    notifyVisitModel.NoNoseiri = Microsoft.VisualBasic.Strings.StrConv(notifyVisitModel.NoNoseiri,
                        Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                        0x411);
                }
                else
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"" + Message[Msg.MSG20123005] + "\"" + "})";
                }

                //登録した車両番号と顧客番号
                decimal? OutCdVcl = null;
                decimal? OutCdCstmr = null;

                var ResultCode =
                    l0ServiceContext.SC9L00225Service.InitRaitenTuti(notifyVisitModel.CdKaisya, notifyVisitModel.CdTenpo.PadRight(3, ' ')
                        , UserInfo.CdSyain + "@" + UserInfo.CdDealer, notifyVisitModel, ref OutCdVcl, ref OutCdCstmr);

                //複製先予約
                List<VisitPurposeModel> copyReservation = new List<VisitPurposeModel>();
                copyReservation = l0ServiceContext.VisitPurposeInfo.GetCopyReservation(notifyVisitModel);

                if (copyReservation != null)
                {
                    //複製先予約が存在する場合
                    foreach(var item in copyReservation)
                    {
                        NotifyVisitModel copyNotifyVisitModel = new NotifyVisitModel();
                        copyNotifyVisitModel = l0ServiceContext.NotifyVisitService.GetCopyRaitenTuti(notifyVisitModel, item);

                        if (copyNotifyVisitModel != null)
                        {
                            //複製先来店通知が存在する場合

                            // 車番エンジン認識陸支名称
                            //陸支コードDB存在チェック
                            if (!string.IsNullOrEmpty(copyNotifyVisitModel.KjRikusim))
                            {
                                int rikushCount = l0ServiceContext.NotifyVisitService.CheckRikush(copyNotifyVisitModel.KjRikusim);

                                if (rikushCount < 1)
                                {
                                    Log.Warn(ResultCode + ":9999(Failed to retrieve copied reservation.) " + " CdKaisya:" + copyNotifyVisitModel.CdKaisya + " CdTenpo:" + copyNotifyVisitModel.CdTenpo);
                                }
                            }

                            // 車番エンジン認識車種区分
                            if (!string.IsNullOrEmpty(copyNotifyVisitModel.KbNosyasyu))
                            {
                                Regex regex = new Regex(@"^[0-9０-９a-zA-ZＡ-Ｚ]+$");
                                if (!regex.IsMatch(copyNotifyVisitModel.KbNosyasyu))
                                {
                                    Log.Warn(ResultCode + ":9999(Failed to retrieve copied reservation.) " + " CdKaisya:" + copyNotifyVisitModel.CdKaisya + " CdTenpo:" + copyNotifyVisitModel.CdTenpo);
                                }
                                copyNotifyVisitModel.KbNosyasyu = Microsoft.VisualBasic.Strings.StrConv(copyNotifyVisitModel.KbNosyasyu,
                                    Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                                    0x411);
                            }

                            // 車番エンジン認識業態コード
                            if (!string.IsNullOrEmpty(copyNotifyVisitModel.CdNogyotai))
                            {
                                Regex regex = new Regex(@"^[a-zA-Zあ-をＡ-Ｚ]+$");
                                if (!regex.IsMatch(copyNotifyVisitModel.CdNogyotai))
                                {
                                    Log.Warn(ResultCode + ":9999(Failed to retrieve copied reservation.) " + " CdKaisya:" + copyNotifyVisitModel.CdKaisya + " CdTenpo:" + copyNotifyVisitModel.CdTenpo);
                                }
                                copyNotifyVisitModel.CdNogyotai = Microsoft.VisualBasic.Strings.StrConv(copyNotifyVisitModel.CdNogyotai,
                                Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Wide,
                                    0x411);
                            }

                            // 車番エンジン認識整理番号
                            if (!string.IsNullOrEmpty(copyNotifyVisitModel.NoNoseiri))
                            {
                                Regex regex = new Regex(@"^[0-9０-９]+$");
                                if (!regex.IsMatch(copyNotifyVisitModel.NoNoseiri))
                                {
                                    Log.Warn(ResultCode + ":9999(Failed to retrieve copied reservation.) " + " CdKaisya:" + copyNotifyVisitModel.CdKaisya + " CdTenpo:" + copyNotifyVisitModel.CdTenpo);
                                }
                                copyNotifyVisitModel.NoNoseiri = Microsoft.VisualBasic.Strings.StrConv(copyNotifyVisitModel.NoNoseiri,
                                    Microsoft.VisualBasic.VbStrConv.Uppercase | Microsoft.VisualBasic.VbStrConv.Narrow,
                                    0x411);
                            }
                            else
                            {
                                Log.Warn(ResultCode + ":9999(Failed to retrieve copied reservation. )" + " CdKaisya:" + copyNotifyVisitModel.CdKaisya + " CdTenpo:" + copyNotifyVisitModel.CdTenpo);
                            }

                            //登録した車両番号と顧客番号
                            decimal? CopyOutCdVcl = null;
                            decimal? CopyOutCdCstmr = null;

                            var CopyResultCode =
                                l0ServiceContext.SC9L00225Service.InitRaitenTuti(copyNotifyVisitModel.CdKaisya, copyNotifyVisitModel.CdTenpo.PadRight(3, ' ')
                                    , UserInfo.CdSyain + "@" + UserInfo.CdDealer, copyNotifyVisitModel, ref CopyOutCdVcl, ref CopyOutCdCstmr);
                            if (CopyResultCode != "0")
                            {
                                Log.Warn(ResultCode + ":InitRaitenTuti Error" + " CdKaisya:" + copyNotifyVisitModel.CdKaisya + " CdTenpo:" + copyNotifyVisitModel.CdTenpo);
                            }

                            Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                        }
                        else
                        {
                            Log.Info("No CopyVisitNotification was found. ");
                        }

                    }
                }
                else
                {
                    Log.Info("The copied reservation was not found.");
                }


                if (ResultCode != "0")
                {
                    return "({" + "\"ResultCode\":" + "\"9999\"" + ",\"Message\":\"通知登録に失敗しました。\"" + "})";
                }

                Log.Info(string.Format("{0} End. elapsed:{1:s\'.\'ffff}", MethodBase.GetCurrentMethod().Name, watch.Elapsed));
                return "({" + "\"ResultCode\":\"" + "0" + "\",\"CdVcl\":\"" + OutCdVcl + "\",\"CdCstmr\":\"" + OutCdCstmr + "\"})";
            }
            catch (Exception e)
            {
                Log.Error(e);
                Log.Error(e.StackTrace);
                throw;
            }
        }


        #endregion

        #region 非公開メソッド

        /// <summary>
        /// エリア情報を取得
        /// </summary>
        /// <param name="areaCode">エリアコード</param>
        /// <param name="cameraList">取得除外ゲートカメラコード</param>
        /// <returns></returns>
        private ActionResult GetAreaData(string areaCode, string[] cameraList)
        {
            // 対象エリアのチップデータを取得する
            SC9L20115AreaData areaData = this.Context.SC9L20115Service.GetAreaData(UserInfo.CdKaisya, UserInfo.CdSyozoTen, areaCode, cameraList);

            L0ServiceContext l0SvcCon = new L0ServiceContext(FuncId, this.Context);

            // 設定値マスタ取得APIを使用して「目的未設定機能有効フラグ」を取得する
            string isEnableVisitPurposeNotSet = GetSetteingMasterValue(L0Constant.TVWL003MConst.L0.CdGmBlock, 
                L0Constant.TVWL003MConst.L0.EnableVisitPurposeNotSetFlg.CdSetting, 
                L0Constant.TVWL003MConst.L0.EnableVisitPurposeNotSetFlg.Off,
                L0Constant.TVWL003MConst.L0.EnableVisitPurposeNotSetFlg.Range);

            switch (areaCode)
            {
                case "00":
                    this.Model.VisitAreaData = areaData;
                    this.Model.VisitAreaData.IsEnableVisitPurposeNotSet = isEnableVisitPurposeNotSet;
                    return PartialView("_NotifyVisitList", this.Model);

                case "10":
                    this.Model.DeleteAreaData = areaData;
                    this.Model.DeleteAreaData.IsEnableVisitPurposeNotSet = isEnableVisitPurposeNotSet;
                    return PartialView("_DeleteList", this.Model);

                case "20":
                    this.Model.VisitHistoryAreaData = areaData;
                    this.Model.VisitHistoryAreaData.IsEnableVisitPurposeNotSet = isEnableVisitPurposeNotSet;
                    return PartialView("_VisitHistoryList", this.Model);

                default:
                    return new EmptyResult();
            }
        }

        /// <summary>
        /// 来店目的に基づき行先店内エリアコードを取得します。
        /// </summary>
        /// <param name="cdTFloor">来店通知の店内フロアコード</param>
        /// <param name="cdTArea">来店通知の店内エリアコード</param>
        /// <returns></returns>
        private string GetTAreaCd(string cdTFloor, string cdTArea)
        {
            // 来店通知に設定されている店内フロアコードが未設定の場合は空文字を返却
            return string.IsNullOrWhiteSpace(cdTFloor) ? string.Empty : cdTArea;
        }

        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string cdGmBlock, string cdSetting, string defaultValue)
        {
            var l0SvcCon = new L0ServiceContext(FuncId);
            var settingData = l0SvcCon.SettingMaster.GetSettingMaster(UserInfo.CdKaisya, UserInfo.CdSyozoTen, cdGmBlock, cdSetting);

            if (settingData == null || string.IsNullOrWhiteSpace(settingData.SettingValue))
            {
                Log.Info(string.Format("{0} TVWL003M does not exist Parameters is [CD_GMBLOCK={1}, CD_SETTING={2}]", 
                    MethodBase.GetCurrentMethod().Name, cdGmBlock, cdSetting));

                return defaultValue;
            }

            return settingData.SettingValue.Trim();
        }

        /// <summary>
        /// 設定値マスタより値を取得
        /// </summary>
        /// <param name="cdGmBlock">業務ブロックコード</param>
        /// <param name="cdSetting">設定値コード</param>
        /// <param name="defaultValue">デフォルト値(値未設定時等に指定する)</param>
        /// <param name="range">指定設定値の取りうる値</param>
        /// <returns></returns>
        private string GetSetteingMasterValue(string cdGmBlock, string cdSetting, string defaultValue, string[] range)
        {
            string settingVal = GetSetteingMasterValue(cdGmBlock, cdSetting, defaultValue);

            if (string.IsNullOrEmpty(settingVal))
            {
                return settingVal;
            }

            // 指定設定値の取りうる値に一致するか
            if (!range.Contains(settingVal))
            {
                Log.Info(string.Format("{0} TVWL003M Invalid value is set for [CD_GMBLOCK={1}, CD_SETTING={2}]", MethodBase.GetCurrentMethod().Name, cdGmBlock, cdSetting));
                return defaultValue;
            }

            return settingVal;
        }

        /// <summary>
        /// 除外カメラコードリストを取得
        /// </summary>
        /// <param name="key">取得対象のCookieキー</param>
        /// <returns></returns>
        private string[] GetExcludedCameraCodeList(string key)
        {
            string cookieVal = GetCookieValue(key);
            return !string.IsNullOrWhiteSpace(cookieVal) ? cookieVal.Split(',') : new string[]{};
        }

        /// <summary>
        /// Cookieより値を取得
        /// </summary>
        /// <param name="key">取得対象のCookieキー</param>
        /// <returns></returns>
        private string GetCookieValue(string key)
        {
            var cookie = Request.Cookies[key];
            return cookie != null ? Uri.UnescapeDataString(cookie.Value) : string.Empty;
        }

        /// <summary>
        /// 来店目的が洗車来店か判定します
        /// </summary>
        /// <param name="visitPurpose">来店目的情報</param>
        /// <returns>洗車来店の場合true、そうでない場合false</returns>
        private bool IsCarWashVisit(VisitPurposeModel visitPurpose)
        {
            return visitPurpose.CdMokuteki == L2Constant.TVWL221MConst.CD_MOKUTEKI.CarWashVisit;
        }

        #endregion
    }
}


