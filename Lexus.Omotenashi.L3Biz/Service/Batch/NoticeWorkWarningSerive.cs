using System;
using System.Collections.Generic;
using System.Configuration;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Api;
using Lexus.Omotenashi.L3Biz.Service.Interface;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    #region サービスコンテキスト
    public partial class L3ServiceContext : BaseServiceContext
    {
        private INoticeWorkWarningSerive _NoticeWorkWarning = null;
        public INoticeWorkWarningSerive NoticeWorkWarning
        {
            get { return _NoticeWorkWarning ?? (_NoticeWorkWarning = BizProxy<IVehicleWorkStatusSerive>.Create(new NoticeWorkWarningSerive(this))); }
        }
    }
    #endregion

    #region 引数クラス
    #endregion
}

namespace Lexus.Omotenashi.L3Biz.Service.Api
{
    public class NoticeWorkWarningSerive : BaseService<L3ServiceContext, L3DbAccessContext>, INoticeWorkWarningSerive
    {
        #region 変数
        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "MC9L30340";
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public NoticeWorkWarningSerive(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開メソッド

        #region 在店お客様情報取得
        /// <summary>
        /// 在店お客様情報取得
        /// </summary>
        /// <param name="ck">共通キークラス</param>
        /// <returns>終了コード</returns>
        public List<MC9L30340Model> GetInstoreCustomer(CommonParameter commonParam)
        {
            List<MC9L30340Model> instoreCustomerModel = null;

            List<MC9L30340DTO> instoreCustomerDTO = DbContext.NoticeWorkWarning.SelectWarning(commonParam.cdKaisya, commonParam.cdTenpo);
            if (instoreCustomerDTO != null)
            {
                // DTO ⇒ Model変換
                instoreCustomerModel = new List<MC9L30340Model>();
                DbUtil.SetDTOListValueFromDTOList<MC9L30340Model, MC9L30340DTO>(instoreCustomerModel, instoreCustomerDTO);
            }

            return instoreCustomerModel;
        }

        #endregion 

        #region 警告通知
        /// <summary>
        /// 再呈茶警告通知
        /// </summary>
        public void NoticeTeitya(CommonParameter commonParam, MC9L30340Model warningInfoModel)
        {
            // Model ⇒ DTO変換
            MC9L30340DTO warningInfoDTO = new MC9L30340DTO();
            DbUtil.SetDTOValueFromDTO<MC9L30340DTO, MC9L30340Model>(warningInfoDTO, warningInfoModel);

            DbContext.NoticeWorkWarning.UpdateNoticedTeicyaFlg(warningInfoDTO, DateTime.Now);
            this.OutputLog("*** 再呈茶フラグ更新 ***  UPDATE ", warningInfoDTO);

            // 再呈茶警告通知
            this.SendWorkWaningWatch(commonParam, "3", warningInfoModel);

        }

        /// <summary>
        /// 初回呈茶フラグ更新
        /// </summary>
        public void NoticeFirstTeitya(CommonParameter commonParam, MC9L30340Model warningInfoModel)
        {
            // Model ⇒ DTO変換
            MC9L30340DTO warningInfoDTO = new MC9L30340DTO();
            DbUtil.SetDTOValueFromDTO<MC9L30340DTO, MC9L30340Model>(warningInfoDTO, warningInfoModel);

            DbContext.NoticeWorkWarning.UpdateNoticedFirstTeicyaFlg(warningInfoDTO, DateTime.Now);
            this.OutputLog("*** 初回呈茶フラグ更新 ***  UPDATE ", warningInfoDTO);
        }

        /// <summary>
        /// 作業完了通知
        /// </summary>
        public void NoticeWorkComp(CommonParameter commonParam, MC9L30340Model warningInfoModel)
        {
            // Model ⇒ DTO変換
            MC9L30340DTO warningInfoDTO = new MC9L30340DTO();
            DbUtil.SetDTOValueFromDTO<MC9L30340DTO, MC9L30340Model>(warningInfoDTO, warningInfoModel);

            // 作業報告実績のデータ存在チェック
            if (DbContext.NoticeWorkWarning.ExistsWorkHoukokuOtai(warningInfoModel.CdKaisya, warningInfoModel.CdTenpo, warningInfoModel.CdRtt.ToString()))
            {
                // 作業報告実績を更新する
                DbContext.NoticeWorkWarning.UpdateNoticedWorkFlg(warningInfoDTO, DateTime.Now, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMP);

                this.OutputLog("*** 作業完了フラグ更新 ***  UPDATE ", warningInfoDTO);
            }
            else
            {
                // 作業報告実績を作成する
                DbContext.NoticeWorkWarning.InsertWorkHoukoku(warningInfoDTO, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMP);

                this.OutputLog("*** 作業完了フラグ更新 ***  INSERT ", warningInfoDTO);
            }

            // 作業完了警告通知
            this.SendWorkWaningWatch(commonParam, "1", warningInfoModel);

        }

        /// <summary>
        /// 作業遅延通知
        /// </summary>
        public void NoticeWorkTien(CommonParameter commonParam, MC9L30340Model warningInfoModel)
        {
            // Model ⇒ DTO変換
            MC9L30340DTO warningInfoDTO = new MC9L30340DTO();
            DbUtil.SetDTOValueFromDTO<MC9L30340DTO, MC9L30340Model>(warningInfoDTO, warningInfoModel);

            // 作業報告実績のデータ存在チェック
            if (DbContext.NoticeWorkWarning.ExistsWorkHoukokuOtai(warningInfoDTO.CdKaisya, warningInfoDTO.CdTenpo, warningInfoDTO.CdRtt.ToString()))
            {
                // 作業報告実績を更新する
                DbContext.NoticeWorkWarning.UpdateNoticedWorkFlg(warningInfoDTO, DateTime.Now, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_DELAY);

                this.OutputLog("*** 作業遅延フラグ更新 ***  UPDATE ", warningInfoDTO);
            }
            else
            {
                // 作業報告実績を作成する
                DbContext.NoticeWorkWarning.InsertWorkHoukoku(warningInfoDTO, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_DELAY);

                this.OutputLog("*** 作業遅延フラグ更新 ***  INSERT ", warningInfoDTO);
            }

            // 作業遅延警告通知
            this.SendWorkWaningWatch(commonParam, "2", warningInfoModel);

        }
        #endregion

        #region 作業完了前通知
        public void NoticeWorkCompbfr(CommonParameter commonParam, MC9L30340Model compbfrInfoModel)
        {
            // Model ⇒ DTO変換
            MC9L30340DTO compbfrInfoDTO = new MC9L30340DTO();
            DbUtil.SetDTOValueFromDTO<MC9L30340DTO, MC9L30340Model>(compbfrInfoDTO, compbfrInfoModel);

            // 作業報告実績のデータ存在チェック
            if (DbContext.NoticeWorkWarning.ExistsWorkHoukokuOtai(compbfrInfoModel.CdKaisya, compbfrInfoModel.CdTenpo, compbfrInfoModel.CdRtt.ToString()))
            {
                // 作業報告実績を更新する
                DbContext.NoticeWorkWarning.UpdateNoticedWorkFlg(compbfrInfoDTO, DateTime.Now, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMPBFR);

                this.OutputLog("*** 作業完了前フラグ更新 ***  UPDATE ", compbfrInfoDTO);
            }
            else
            {
                // 作業報告実績を作成する
                DbContext.NoticeWorkWarning.InsertWorkHoukoku(compbfrInfoDTO, L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMPBFR);

                this.OutputLog("*** 作業完了前フラグ更新 ***  INSERT ", compbfrInfoDTO);
            }

            // 作業完了前通知
            this.SendWorkCompbfrWatch(commonParam, compbfrInfoModel);
        }
        #endregion

        #endregion

        #region 非公開メソッド
        /// <summary>
        /// プッシュ送信
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知コード</param>
        /// <param name="parameters">パラメータ</param>
        private void SendPush(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null)
        {
            L0ServiceContext L0cont = new L0ServiceContext(FUNC_ID, this.ServiceContext.HanbaitenCd);

            L0cont.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd.PadRight(3, ' '), tutiCd, parameters);
            
        }

        /// <summary>
        /// 通知送信
        /// </summary>
        /// <param name="commonParam">共通クラス</param>
        /// <param name="kbnOtai">応対区分</param>
        /// <param name="data">送信データ</param>
        private void SendWorkWaningWatch(CommonParameter commonParam, string kbnOtai, MC9L30340Model data)
        {

            // パラメータ配列
            Dictionary<string, string> Parameter = new Dictionary<string, string>();

            //サービスコンテキスト生成
            L3ServiceContext l3ServiceContext = new L3ServiceContext(FUNC_ID, this.ServiceContext.HanbaitenCd);
            // 来店通知ID
            Parameter["TUTI"] = data.CdRtt.ToString();
            // 応対区分
            Parameter["OTAIKBN"] = kbnOtai;
            // 顧客ID
            Parameter["CUSTOMERID"] = data.CdCstmr.ToString();
            // チップNo
            Parameter["CHIPNO"] = data.NoRChip.ToString();
            // 警告日時
            Parameter["KEIKOKUJIKOKU"] = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fff");
            // 顧客表示名称(ｶﾅ)
            Parameter["KANAMEI"] = data.KnSiyoSei + data.KnSiyoMei;
            // 顧客表示名称(漢字)
            Parameter["KANJIMEI"] = data.KjSiyoM;
            // 様不要フラグ
            Parameter["FGSAMA"] = data.FlgNew;
            // 車種
            Parameter["SYASYU"] = data.MjSyasyu;
            // 車色
            Parameter["IRO"] = data.MjColor;
            // 登録番号
            Parameter["SYABAN"] = data.NoNoSeiri;
            if (!string.IsNullOrEmpty(Parameter["SYABAN"]))
            {
                Parameter["SYABAN"] = Parameter["SYABAN"].PadLeft(4, '0');
            }
            //担当SCまたは店舗
            Parameter["TANTO"] = data.MjWTanto;
            //担当SCコード
            Parameter["TANTOCODE"] = data.CdStaff;
            //サービス表示区分が非表示でない場合、担当TS名を格納
            Parameter["TANTOTS"] = data.KbServiceDisp != "0" ? data.KjTStanto : "";
            //自店舗客フラグ
            Parameter["FGOWN"] = (data.CdStaffTen == data.CdTenpo ? "1" : "0");
            //来店目的
            Parameter["MOKUTEKI"] = data.MjUMokuteki;
            //来店目的コード
            if (!string.IsNullOrEmpty(data.CdMokutekiAll))
            {
                Parameter["MOKUTEKICODE"] = data.CdMokutekiAll.Replace(',', '/');
            }
            //作業完了時間
            Parameter["KANRYO"] = data.DdSagyoEnd + data.TmSagyoEnd;
            //店内エリアコード
            Parameter["AREA"] = data.CdTArea;
            //テーブルNO
            Parameter["TABLE"] = data.CdTableNo;
            //テーブルNO
            Parameter["TABLENAME"] = data.MjTableNo;
            // 画像URL
            if (!string.IsNullOrEmpty(data.MjSKaoImg))
                Parameter["IMAGEURL"] = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE_AW] + data.MjSKaoImg;
            // 前回呈茶内容
            Parameter["TEANAME"] = string.IsNullOrEmpty(data.MjDName2) ? data.MjDName : data.MjDName + "/" + data.MjDName2;
            // 前回呈茶時間
            DateTime dtTJisseki = new DateTime();
            if (data.DtTJisseki.HasValue)
            {
                dtTJisseki = (DateTime)data.DtTJisseki;
            }
            Parameter["TEADATE"] = data.DtTJisseki.HasValue ? dtTJisseki.ToString("yyyyMMddHHmm") : "";
            // お好み
            Parameter["TEAFAV"] = data.MjRtMemo;

            L0DbAccessContext l0db = new L0DbAccessContext(ProgramId);
            l0db.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);
            Parameter["LTCFLG"] = l0db.CustomerDetails.GetLtcFlag(data.CdCstmr, commonParam.cdKaisya);

            //3-1.	iPhone（AS用)へ来店通知する
            Log.Info(" iPhone（AppleWatch用)へ警告通知 開始");
            SendPush(commonParam.cdKaisya, commonParam.cdTenpo, "4310", Parameter);
            Log.Info(" iPhone（AppleWatch用)へ警告通知 終了");

            return;
        }

        /// <summary>
        /// 作業完了前通知送信
        /// </summary>
        /// <param name="commonParam">共通クラス</param>
        /// <param name="data">送信データ</param>
        private void SendWorkCompbfrWatch(CommonParameter commonParam, MC9L30340Model data)
        {
            // パラメータ配列
            Dictionary<string, string> Parameter = new Dictionary<string, string>();

            //サービスコンテキスト生成
            L3ServiceContext l3ServiceContext = new L3ServiceContext(FUNC_ID, this.ServiceContext.HanbaitenCd);

            // 来店通知ID
            Parameter["TUTI"] = data.CdRtt.ToString();
            // 顧客ID
            Parameter["CUSTOMERID"] = data.CdCstmr.ToString();
            // チップNo
            Parameter["CHIPNO"] = data.NoRChip.ToString();
            // 顧客表示名称(ｶﾅ)
            Parameter["KANAMEI"] = data.KnSiyoSei + data.KnSiyoMei;
            // 顧客表示名称(漢字)
            Parameter["KANJIMEI"] = data.KjSiyoM;
            // 様不要フラグ
            Parameter["FGSAMA"] = data.FlgNew;
            // 車種
            Parameter["SYASYU"] = data.MjSyasyu;
            // 車色
            Parameter["IRO"] = data.MjColor;
            // 登録番号
            Parameter["SYABAN"] = data.NoNoSeiri;
            if (!string.IsNullOrEmpty(Parameter["SYABAN"]))
            {
                Parameter["SYABAN"] = Parameter["SYABAN"].PadLeft(4, '0');
            }
            //担当SCまたは店舗
            Parameter["TANTO"] = data.MjWTanto;
            //担当SCコード
            Parameter["TANTOCODE"] = data.CdStaff;
            //サービス表示区分が非表示でない場合、担当TS名を格納
            Parameter["TANTOTS"] = data.KbServiceDisp != "0" ? data.KjTStanto : "";
            //自店舗客フラグ
            Parameter["FGOWN"] = (data.CdStaffTen == data.CdTenpo ? "1" : "0");
            //来店目的
            Parameter["MOKUTEKI"] = data.MjUMokuteki;
            //来店目的コード
            if (!string.IsNullOrEmpty(data.CdMokutekiAll))
            {
                Parameter["MOKUTEKICODE"] = data.CdMokutekiAll.Replace(',', '/');
            }
            // 引渡時間
            Parameter["HIKIWATASHI"] = data.DdHYotei + data.TmHYotei;
            //店内エリアコード
            Parameter["AREA"] = data.CdTArea;
            //テーブルNO
            Parameter["TABLE"] = data.CdTableNo;
            //テーブル名称
            Parameter["TABLENAME"] = data.MjTableNo;
            // 画像URL
            if (!string.IsNullOrEmpty(data.MjSKaoImg))
                Parameter["IMAGEURL"] = ConfigurationManager.AppSettings[PgConst.AppSettings.FACE_CAMERA_IMAGE_PATH_BASE_AW] + data.MjSKaoImg;

            L0DbAccessContext l0db = new L0DbAccessContext(ProgramId);
            l0db.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);
            Parameter["LTCFLG"] = l0db.CustomerDetails.GetLtcFlag(data.CdCstmr, commonParam.cdKaisya);

            //3-1.	iPhone（AS用)へ通知する
            Log.Info(" iPhone（AppleWatch用)へ作業完了前通知 開始");
            SendPush(commonParam.cdKaisya, commonParam.cdTenpo, "4410", Parameter);
            Log.Info(" iPhone（AppleWatch用)へ作業完了前通知 終了");

            return;
        }

        private void OutputLog(string message, MC9L30340DTO data) 
        {
            Log.Info(string.Format(message + " " + "[cdRtt={0}][NoRChip={1}][DdSagyoEnd={2}][TmSagyoEnd={3}][KjSiyoM={4}]"
                                                 + "[MjUMokuteki={5}][CdMntStts={6}][CdWashStts={7}][CdWipeStts={8}]"
                                                    , data.CdRtt, data.NoRChip, data.DdSagyoEnd, data.TmSagyoEnd, data.KjSiyoM
                                                    , data.MjUMokuteki, data.CdMntStts, data.CdWashStts, data.CdWipeStts));
        }
        #endregion
    }
}
