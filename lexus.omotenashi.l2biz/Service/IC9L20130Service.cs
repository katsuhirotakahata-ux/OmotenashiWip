using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Lexus.Omotenashi.Common.Util;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// IC9L20130_顔認識受信IF
    /// </summary>
    class IC9L20130Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20130Service
    {
        #region コンストラクタ

        public IC9L20130Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
            l0ServiceContent = new L0ServiceContext("IC9L20130");
        }

        #endregion

        #region プロパティ

        /// <summary>
        /// L0サービスコンテキスト
        /// </summary>
        private L0ServiceContext l0ServiceContent = null;

        #endregion

        #region 公開定数

        /// <summary>
        /// 入力XML共通の属性項目ごとのエラーコード
        /// </summary>
        public static class ItemID
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            public static readonly string TransmissionDate = "001";

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly string KaisyaCode = "002";

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly string TenpoCode = "003";

            /// <summary>
            /// 顔登録ID
            /// </summary>
            public static readonly string IdKaoTouroku = "004";

            /// <summary>
            /// 顔画像ファイルベース名
            /// </summary>
            public static readonly string MjKaoImageBaseName = "005";

            /// <summary>
            /// 顔画像ファイル拡張子
            /// </summary>
            public static readonly string MjKaoImageExt = "006";

            /// <summary>
            /// カメラコード
            /// </summary>
            public static readonly string CameraCode = "007";

            /// <summary>
            /// グループID
            /// </summary>
            public static readonly string GroupId = "008";

            /// <summary>
            /// 照合スコア  2024/04/25 顔認証対応 ADD
            /// </summary>
            public static readonly string VerifyScore = "009";
        }

        /// <summary>
        /// 入力XML共通の属性項目ごとのサイズ
        /// </summary>
        public static class ItemSize
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            public static readonly int TransmissionDate = 19;

            /// <summary>
            /// 会社コード
            /// </summary>
            public static readonly int KaisyaCode = 2;

            /// <summary>
            /// 店舗コード
            /// </summary>
            public static readonly int TenpoCode = 3;

            /// <summary>
            /// 顔登録ID
            /// </summary>
            public static readonly int IdKaoTouroku = 10;

            /// <summary>
            /// 顔画像ファイルベース名
            /// </summary>
            public static readonly int MjKaoImageBaseName = 128;

            /// <summary>
            /// 顔画像ファイル拡張子
            /// </summary>
            public static readonly int MjKaoImageExt = 5;

            /// <summary>
            /// カメラコード
            /// </summary>
            public static readonly int CameraCode = 10;

            /// <summary>
            /// グループID
            /// </summary>
            public static readonly int GroupId = 12;

            /// <summary>
            /// 照合スコア  2024/04/25 顔認証対応 ADD
            /// </summary>
            public static readonly int VerifyScore = 10;
        }

        /// <summary>
        /// 処理結果の項目を識別するID
        /// </summary>
        public static class ResultId
        {
            /// <summary>
            /// 終了コード
            /// </summary>
            public static readonly int ResultCode = 0;

            /// <summary>
            /// メッセージ
            /// </summary>
            public static readonly int Message = 1;
        }

        /// <summary>
        /// DB更新内容
        /// </summary>
        public static class ItemUpdate
        {
            /// <summary>
            /// 状態区分：新規(比較用)
            /// </summary>
            public static readonly int numSinkiZyotaiKb = 0;

            /// <summary>
            /// 状態区分：登録済み(比較用)
            /// </summary>
            public static readonly int numTourokuZyotaiKb = 4;

            /// <summary>
            /// 状態区分：新規(更新用)
            /// </summary>
            public static readonly string mjSinkiZyotaiKb = "0";

            /// <summary>
            /// 状態区分：登録済み(更新用)
            /// </summary>
            public static readonly string mjTourokuZyotaiKb = "4";

            /// <summary>
            /// 状態区分：5:紐付け済(同一グループID)
            /// </summary>
            public static readonly string mjHimotsukezumiZyotaiKb = "5";

            /// <summary>
            /// 状態区分：8:非通知(更新用)
            /// </summary>
            public static readonly string mjHttZyotaiKb = "8";
        }

        /// <summary>
        /// DBの検索結果の取得箇所指定
        /// </summary>
        public static class ItemSelect
        {
            /// <summary>
            /// 検索結果の最初の行を指定
            /// </summary>
            public static readonly int numLineIndex = 0;
        }

        /// <summary>
        /// Push通知の内容
        /// </summary>
        public static class ItemPush
        {
            //新規/既存紐付無
            public static readonly string sinkiOrNolinkTutiId = "2220";

            //既存紐付有
            public static readonly string linkingTutiId = "2230";
        }

        /// <summary>
        /// エラー発生時の処理終了コード
        /// </summary>
        public static class ItemError
        {
            /// <summary>
            /// おもてなし_顧客基本のデータ存在エラー
            /// </summary>
            public static readonly string kokyakukihonError = "1101";

            /// <summary>
            /// 顧客関連性のデータ存在エラー
            /// </summary>
            public static readonly string kokyakukanrenError = "1102";

            /// <summary>
            /// 顔通知履歴のデータ登録エラー
            /// </summary>
            public static readonly string saveKaotutiError = "9001";

            /// <summary>
            /// おもてなし_顧客基本のデータ更新エラー
            /// </summary>
            public static readonly string updateKokyakukihonError = "9002";

            /// <summary>
            /// 来店_客リストのデータ登録エラー
            /// </summary>
            public static readonly string saveRaitenKyakulistError = "9003";
        }

        /// <summary>
        /// エラー発生時の処理終了メッセージ
        /// </summary>
        public static class ItemErrorMessage
        {
            /// <summary>
            /// おもてなし_顧客基本のデータ存在エラー
            /// </summary>
            public static readonly string msgKokyakukihonError = "おもてなし_顧客基本_" + WebServiceUtil.ErrorTypeMessage.Existence;

            /// <summary>
            /// 顧客関連性のデータ存在エラー
            /// </summary>
            public static readonly string msgKokyakukanrenError = "顧客関連性_" + WebServiceUtil.ErrorTypeMessage.Existence;

            /// <summary>
            /// 顔通知履歴のデータ登録エラー
            /// </summary>
            public static readonly string msgSaveKaotutiError = "顔通知履歴_登録エラー";

            /// <summary>
            /// おもてなし_顧客基本のデータ更新エラー
            /// </summary>
            public static readonly string msgUpdateKokyakukihonError = "おもてなし_顧客基本_" + WebServiceUtil.ErrorTypeMessage.Update;

            /// <summary>
            /// 来店_客リストのデータ登録エラー
            /// </summary>
            public static readonly string msgSaveRaitenKyakulistError = "来店_客リスト_登録エラー";
        }

        /// <summary>
        /// 顔認証使用有無
        /// </summary>
        public static class FaceAuthenticatonKbn
        {
            /// <summary>
            /// 業務ブロックコード
            /// </summary>
            public static readonly string CdGmBlock = "L02";

            /// <summary>
            /// 設定値コード
            /// </summary>
            public static readonly string CdSetting = "0016";

            /// <summary>
            /// 顔認証有
            /// </summary>
            public static readonly string ON = "1";

            /// <summary>
            /// 顔認証無
            /// </summary>
            public static readonly string OFF = "0";
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="ret">処理結果のリスト</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20130ResponseXmlData CreateResponseXml(List<IC9L20130ResultData> ret, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20130ResponseXmlData createResponse = new IC9L20130ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20130ResponseXmlData.RootHead createRespHead = new IC9L20130ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラスに値をセット
            IC9L20130ResponseXmlData.RootDetail createRespDetail = new IC9L20130ResponseXmlData.RootDetail();
            createRespDetail.ResultInformationList = new List<IC9L20130ResponseXmlData.ResultInformation>();

            // リクエストの件数だけ結果をセットする
            foreach (IC9L20130ResultData info in ret)
            {
                createRespDetail.ResultInformationList.Add(new IC9L20130ResponseXmlData.ResultInformation()
                {
                    ResultCode = info.resultCode,
                    Message = info.resultMessage
                });
            }

            // Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            return createResponse;
        }
 
        /// <summary>
        /// プロパティに読み込んだ要求XML設定値をチェックし、
        /// データをDBに登録する
        /// </summary>
        /// <param name="xmlData">Xmlデータ</param>
        /// <returns>実行結果</returns>
        /// <exception cref="AppException">XML項目がチェックに違反した場合に送出する。</exception>
        public List<IC9L20130ResultData> CheckAndSaveData(IC9L20130RequestXmlData xmlData)
        {
            if (xmlData.Head == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.TransmissionDate, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATETIME);

            if (xmlData.Detail == null
                || xmlData.Detail.KaoNinshoList == null)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Necessary + ItemID.KaisyaCode, WebServiceUtil.ErrorTypeMessage.Necessary);
            }

            // チェックの結果を保持
            List<IC9L20130ResultData> resultList = new List<IC9L20130ResultData>();
            
            // 送信日付をDateTime型に変換して変数に格納
            DateTime tutiDt = DateTime.Parse(xmlData.Head.TransmissionDate);
            //リクエストXMLの会社コード
            string kaisyaCd = string.Empty;
            //リクエストXMLの店舗コード
            string tenpoCd = string.Empty;
            // 顔認証情報のリストを取得
            List<IC9L20130RequestXmlData.RootKaoNinshoInformation> listInfo = new List<IC9L20130RequestXmlData.RootKaoNinshoInformation>();
            listInfo = xmlData.Detail.KaoNinshoList.KaoNinshoInformation.OrderBy(x => x.IdKaoTouroku).ThenByDescending(x => x.VerifyScore).ToList();  // 2024/04/25 顔認証対応 EDIT

            //通知ID:2200(新規/既存紐付無)のPush通知送信有無
            bool sinkiOrNolinkingPushFlg = false;
            //通知ID:2210(既存紐付有)のPush通知送信有無
            bool linkingPushFlg = false;

            // Requestの顔認証情報の件数だけチェックする
            foreach (IC9L20130RequestXmlData.RootKaoNinshoInformation info in listInfo)
            {
                // チェック結果
                IC9L20130ResultData result = new IC9L20130ResultData()
                {
                    resultCode = WebServiceUtil.Succeed,
                    resultMessage = string.Empty
                };

                try
                {
                    // 会社コード
                    WebServiceUtil.CheckItemValue(info.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

                    // 店舗コード
                    WebServiceUtil.CheckItemValue(info.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

                    // 顔登録ID
                    WebServiceUtil.CheckItemValue(info.IdKaoTouroku, ItemID.IdKaoTouroku, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdKaoTouroku, WebServiceUtil.ValueType.NUMERIC);

                    // 顔画像ファイルベース名
                    WebServiceUtil.CheckItemValue(info.MjKaoImageBaseName, ItemID.MjKaoImageBaseName, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageBaseName, WebServiceUtil.ValueType.OTHER);

                    // 顔画像ファイル拡張子
                    WebServiceUtil.CheckItemValue(info.MjKaoImageExt, ItemID.MjKaoImageExt, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageExt, WebServiceUtil.ValueType.OTHER);

                    // カメラコード
                    WebServiceUtil.CheckItemValue(info.CameraCode, ItemID.CameraCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.CameraCode, WebServiceUtil.ValueType.OTHER);

                    // グループID
                    WebServiceUtil.CheckItemValue(info.GroupId, ItemID.GroupId, WebServiceUtil.ItemType.MANDATORY, ItemSize.GroupId, WebServiceUtil.ValueType.NUMERIC);

                    // 照合スコア  2024/04/25 顔認証対応 ADD
                    WebServiceUtil.CheckItemValue(info.VerifyScore, ItemID.VerifyScore, WebServiceUtil.ItemType.MANDATORY, ItemSize.VerifyScore, WebServiceUtil.ValueType.NUMERIC);

                    //Push通知用の会社コード
                    kaisyaCd = info.CdKaisya;
                    //Push通知用の店舗コード
                    tenpoCd = info.CdTenpo;
                    //顔通知ID(シーケンス)を取得する
                    decimal kaotutiCd =this.DbContext.IC9L20130Repository.GetSequence();
                    //顔登録IDを数字に変換
                    decimal kaoTourokuId = decimal.Parse(info.IdKaoTouroku);
                    //グループIDを数字に変換
                    decimal GroupId = decimal.Parse(info.GroupId);
                    //照合スコアを数字に変換
                    decimal VerifyScore = decimal.Parse(info.VerifyScore);
                    //状態区分を0:新規に設定
                    string zyotaiKb = ItemUpdate.mjSinkiZyotaiKb;
                    //顔登録IDが0(新規)以外だった場合、4(登録済み)を設定する
                    if (kaoTourokuId != ItemUpdate.numSinkiZyotaiKb)
                    {
                        zyotaiKb = ItemUpdate.mjTourokuZyotaiKb;
                    }

                    // 設定値マスタ取得APIを使用して「顔認証使用有無フラグ」を取得する 2024/05/15 顔認証設定追加対応 ADD
                    L0ServiceContext l0ServiceContext = new L0ServiceContext(ProgramId);
                    var setting = l0ServiceContext.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, FaceAuthenticatonKbn.CdGmBlock, FaceAuthenticatonKbn.CdSetting);
                    bool dtKaoRec = false;
                    if (setting != null && setting.SettingValue == FaceAuthenticatonKbn.ON)
                    {
                        dtKaoRec = true;
                    }

                    if (kaoTourokuId == decimal.Zero)
                    {
                        //リクエストXML．顔登録IDの設定値が0の場合
                        try
                        {
                            // 既に同一グループIDの顔情報が来店通知に紐づいている場合
                            // 状態区分=5:処理済(同一グループID)として顔通知履歴を作成する
                            if (this.DbContext.IC9L20130Repository.IsFaceChipAssignToVisitChip(GroupId))
                            {
                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.SameGroupProcessed, GroupId, VerifyScore);
                            }
                            else
                            {
                                //2017/03/02 仕様変更　削除済みチェック不要
                                //// 既に同一グループIDの顔情報が削除済みか
                                //if (this.DbContext.IC9L20130Repository.IsDeleted(kaisyaCd, tenpoCd, GroupId))
                                //{
                                //    // 削除済みの場合
                                //    // 状態区分=5:処理済(同一グループID)として顔通知履歴を作成する
                                //    CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.SameGroupProcessed, GroupId);
                                //}
                                //else
                                //{
                                    // 未削除の場合
                                    // 状態区分=5:処理済(同一グループID)として顔通知履歴を作成する
                                    CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);

                                    //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                    sinkiOrNolinkingPushFlg = true;
                                //}
                            }
                        }
                        catch (Exception ex)
                        {
                            result.resultCode = ItemError.saveKaotutiError;
                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                            resultList.Add(result);
                            Log.Error(ex.Message);
                            continue;
                        }
                        resultList.Add(result);
                        continue;
                    }
                    else
                    {
                        //新規以外の顔情報の場合
                        //顔認証非通知設定を取得する
                        DataTable dtKaoHtt = this.DbContext.IC9L20130Repository.GetNonNotifFaceInfo(kaisyaCd, tenpoCd, kaoTourokuId);

                        //該当データが存在する場合
                        if (dtKaoHtt != null && dtKaoHtt.Rows.Count != 0)
                        {
                            try
                            {
                                TVWL229TDTO dto = new TVWL229TDTO();
                                CommonUtil.SetDTOValueFromDataTable(dto, dtKaoHtt);
                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.NonNotify, GroupId, VerifyScore);  // 2024/04/25 顔認証対応 EDIT
                                this.DbContext.IC9L20130Repository.UpdateNonNotifFaceInfo(kaotutiCd, dto.CdKaohtt);
                            }
                            catch (Exception ex)
                            {
                                result.resultCode = ItemError.saveKaotutiError;
                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                resultList.Add(result);
                                Log.Error(ex.Message);
                                continue;
                            }
                            resultList.Add(result);
                            // 通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                            // linkingPushFlg = true;
                            continue;
                        }
                        else
                        {
                            //該当データが存在しない場合
                            //おもてなし_顧客基本の取得
                            DataTable dtKokyakukihon = this.DbContext.IC9L20130Repository.GetKokyakuKihon(kaisyaCd, tenpoCd, kaoTourokuId);
                            //おもてなし_顧客基本に紐付くデータが存在する場合
                            if (dtKokyakukihon.Rows.Count > 0)
                            {
                                //おもてなし_顧客基本の該当データの行を取得
                                DataRow dtKokyakukihonRow = dtKokyakukihon.Rows[ItemSelect.numLineIndex];
                                //該当データの顧客IDを保持
                                decimal kokyakuId = Convert.ToDecimal(dtKokyakukihonRow["CD_CSTMR"]);

                                //顧客関連性の取得
                                DataTable dtKokyakuKnarensei = this.DbContext.IC9L20130Repository.GetKokyakuKanrensei(kokyakuId);
                                //顧客関連性に紐付くデータが存在する場合
                                if (dtKokyakuKnarensei.Rows.Count > 0)
                                {
                                    //顧客関連の該当データの行を取得
                                    DataRow dtKokyakuKnarenseiRow = dtKokyakuKnarensei.Rows[ItemSelect.numLineIndex];
                                    //該当データの車両IDを保持
                                    decimal syaryoId = Convert.ToDecimal(dtKokyakuKnarenseiRow["CD_VCL"]);
                                    //該当データの顧客IDを保持する
                                    decimal KokyakuId = Convert.ToDecimal(dtKokyakuKnarenseiRow["CD_CSTMR"]);
                                    //来店通知の取得
                                    DataTable dtRaitenTuti = this.DbContext.IC9L20130Repository.GetRaitenTuti(kaisyaCd, tenpoCd, syaryoId, KokyakuId);

                                    //来店通知に紐付くデータが存在する場合
                                    if (dtRaitenTuti.Rows.Count > 0)
                                    {
                                        decimal raitenTutiId = Convert.ToDecimal(dtRaitenTuti.Rows[ItemSelect.numLineIndex]["CD_RTT"]);
                                        //来店客リストを取得する	
                                        DataTable RaitenKyakuList = this.DbContext.IC9L20130Repository.GetRaitenKyakuList(raitenTutiId, GroupId);
                                        try
                                        {
                                            if (dtKaoRec)
                                            {
                                                //顔通知履歴を作成する
                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                            }
                                            else
                                            {
                                                //顔通知履歴を作成する
                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered, GroupId, VerifyScore);
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            result.resultCode = ItemError.saveKaotutiError;
                                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                            resultList.Add(result);
                                            Log.Error(ex.Message);
                                            continue;
                                        }
                                        //※ 該当データが取得できる場合、終了コードへ「正常終了」を設定し次の繰り返しへ
                                        if (RaitenKyakuList.Rows.Count != 0)
                                        {
                                            result.resultCode = WebServiceUtil.Succeed;
                                            result.resultMessage = string.Empty;
                                            resultList.Add(result);

                                            //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                            linkingPushFlg = true;
                                            continue;
                                        }

                                        //おもてなし_顧客基本の更新と来店_客リストの登録を実施
                                        try
                                        {
                                            //おもてなし_顧客基本の更新
                                            if (UpdateKokyakuKihon(info, kaisyaCd, tenpoCd, kaoTourokuId) < 1)
                                            {
                                                //更新件数が0件の場合、9002：おもてなし_顧客基本_更新エラーとする
                                                result.resultCode = ItemError.updateKokyakukihonError;
                                                result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                                resultList.Add(result);
                                                continue;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            result.resultCode = ItemError.updateKokyakukihonError;
                                            result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                            resultList.Add(result);
                                            Log.Error(ex.Message);
                                            continue;
                                        }

                                        //顔認証を使用する場合のみ、来店_客リストの登録を実施
                                        if (dtKaoRec)
                                        {
                                            //既にご本人様が来店済みか確認する	
                                            DataTable RaitenKyakuListPrincipal = this.DbContext.IC9L20130Repository.GetRaitenKyakuListPrincipal(raitenTutiId);
                                            if (RaitenKyakuListPrincipal.Rows.Count == 0)
                                            {
                                                try
                                                {
                                                    this.DbContext.Connection.Open();
                                                    using (DbTransaction tx = this.DbContext.Connection.BeginTransaction())
                                                    {
                                                        try
                                                        {
                                                            //来店通知の該当データの行を取得
                                                            DataRow dtRaitenTutiRow = dtRaitenTuti.Rows[ItemSelect.numLineIndex];
                                                            //来店_客リストの登録
                                                            this.DbContext.IC9L20130Repository.SaveRaitenKyakuList(
                                                                tx,
                                                                Convert.ToDecimal(dtRaitenTutiRow["CD_RTT"]),
                                                                kaotutiCd,
                                                                kokyakuId,
                                                                dtKokyakukihonRow.Field<string>("KN_OKYAKUSE"),
                                                                dtKokyakukihonRow.Field<string>("KN_OKYAKUME"),
                                                                dtKokyakukihonRow.Field<string>("KJ_OKYAKUM"),
                                                                dtKokyakuKnarenseiRow.Field<string>("KB_ZOKUGARA"));
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            tx.Rollback();
                                                            result.resultCode = ItemError.saveRaitenKyakulistError;
                                                            result.resultMessage = ItemErrorMessage.msgSaveRaitenKyakulistError;
                                                            resultList.Add(result);
                                                            Log.Error(ex.Message);
                                                            continue;
                                                        }
                                                        //更新と登録が正常終了した場合はコミットする
                                                        tx.Commit();

                                                        //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                        linkingPushFlg = true;
                                                    }
                                                }
                                                finally
                                                {
                                                    this.DbContext.Connection.Close();
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        try
                                        {
                                            //顔通知履歴を作成する
                                            CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered, GroupId, VerifyScore);  // 2024/04/25 顔認証対応 EDIT
                                        }
                                        catch (Exception ex)
                                        {
                                            result.resultCode = ItemError.saveKaotutiError;
                                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                            resultList.Add(result);
                                            Log.Error(ex.Message);
                                            continue;
                                        }

                                        try
                                        {
                                            //おもてなし_顧客基本の更新
                                            if (UpdateKokyakuKihon(info, kaisyaCd, tenpoCd, kaoTourokuId) < 1)
                                            {
                                                //更新件数が0件の場合、9002：おもてなし_顧客基本_更新エラーとする
                                                result.resultCode = ItemError.updateKokyakukihonError;
                                                result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                                resultList.Add(result);
                                                continue;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            result.resultCode = ItemError.updateKokyakukihonError;
                                            result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                            resultList.Add(result);
                                            Log.Error(ex.Message);
                                            continue;
                                        }
                                        //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                        sinkiOrNolinkingPushFlg = true;
                                    }
                                }
                                //顧客関連性の取得に失敗した場合は「顧客関連性_存在エラー」とする
                                else
                                {
                                    try
                                    {
                                        //顔通知履歴を作成する
                                        CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.Registered, GroupId, VerifyScore);  // 2024/04/25 顔認証対応 EDIT
                                    }
                                    catch (Exception ex)
                                    {
                                        result.resultCode = ItemError.saveKaotutiError;
                                        result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                        resultList.Add(result);
                                        Log.Error(ex.Message);
                                        continue;
                                    }
                                    try
                                    {
                                        //おもてなし_顧客基本の更新
                                        if (UpdateKokyakuKihon(info, kaisyaCd, tenpoCd, kaoTourokuId) < 1)
                                        {
                                            //更新件数が0件の場合、9002：おもてなし_顧客基本_更新エラーとする
                                            result.resultCode = ItemError.updateKokyakukihonError;
                                            result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                            resultList.Add(result);
                                            continue;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        result.resultCode = ItemError.updateKokyakukihonError;
                                        result.resultMessage = ItemErrorMessage.msgUpdateKokyakukihonError;
                                        resultList.Add(result);
                                        Log.Error(ex.Message);
                                        continue;
                                    }

                                    result.resultCode = ItemError.kokyakukanrenError;
                                    result.resultMessage = ItemErrorMessage.msgKokyakukanrenError;
                                }
                            }
                            //おもてなし_顧客基本の取得に失敗した場合
                            else
                            {
                                // 2024/04/25 顔認証対応 EDIT START
                                if (dtKaoRec)
                                {
                                    //顧客関連顔情報を取得する
                                    DataTable dtKokyakuKanrenKao = this.DbContext.IC9L20130Repository.GetKokyakuKanrenKaoInfo(kaoTourokuId);
                                    //顧客関連顔情報に紐付くデータが存在する場合
                                    if (dtKokyakuKanrenKao.Rows.Count > 0)
                                    {
                                        //顧客関連顔情報の該当データの行を取得
                                        DataRow dtKokyakuKanrenKaoRow = dtKokyakuKanrenKao.Rows[ItemSelect.numLineIndex];
                                        //該当データの顧客ID、続柄区分を保持
                                        decimal kokyakuId = Convert.ToDecimal(dtKokyakuKanrenKaoRow["CD_CSTMR"]);
                                        string zokugaraKb = Convert.ToString(dtKokyakuKanrenKaoRow["KB_ZOKUGARA"]);

                                        //顧客関連性の取得
                                        DataTable dtKokyakuKnarensei = this.DbContext.IC9L20130Repository.GetKokyakuKanrensei(kokyakuId);

                                        //顧客関連性に紐付くデータが存在する場合
                                        if (dtKokyakuKnarensei.Rows.Count > 0)
                                        {
                                            //顧客関連の該当データの行を取得
                                            DataRow dtKokyakuKnarenseiRow = dtKokyakuKnarensei.Rows[ItemSelect.numLineIndex];
                                            //該当データの車両IDを保持
                                            decimal syaryoId = Convert.ToDecimal(dtKokyakuKnarenseiRow["CD_VCL"]);
                                            //該当データの顧客IDを保持する
                                            decimal KokyakuId = Convert.ToDecimal(dtKokyakuKnarenseiRow["CD_CSTMR"]);
                                            //来店通知の取得
                                            DataTable dtRaitenTuti = this.DbContext.IC9L20130Repository.GetRaitenTuti(kaisyaCd, tenpoCd, syaryoId, KokyakuId);
                                            //来店通知に紐付くデータが存在する場合
                                            if (dtRaitenTuti.Rows.Count > 0)
                                            {
                                                decimal raitenTutiId = Convert.ToDecimal(dtRaitenTuti.Rows[ItemSelect.numLineIndex]["CD_RTT"]);
                                                //来店客リストを取得する	
                                                DataTable RaitenKyakuList = this.DbContext.IC9L20130Repository.GetRaitenKyakuList(raitenTutiId, GroupId);
                                                //※ 該当データが取得できる場合、終了コードへ「正常終了」を設定し次の繰り返しへ
                                                if (RaitenKyakuList.Rows.Count != 0)
                                                {
                                                    try
                                                    {
                                                        //顔通知履歴を作成する
                                                        CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        result.resultCode = ItemError.saveKaotutiError;
                                                        result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                        resultList.Add(result);
                                                        Log.Error(ex.Message);
                                                        continue;
                                                    }

                                                    result.resultCode = WebServiceUtil.Succeed;
                                                    result.resultMessage = string.Empty;
                                                    resultList.Add(result);

                                                    //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                    linkingPushFlg = true;
                                                    continue;
                                                }
                                                else
                                                {
                                                    //既にご本人様が来店済みか確認する	
                                                    DataTable RaitenKyakuListPrincipal = this.DbContext.IC9L20130Repository.GetRaitenKyakuListPrincipal(raitenTutiId);
                                                    if (RaitenKyakuListPrincipal.Rows.Count > 0)
                                                    {
                                                        //顔通知履歴を作成する
                                                        try
                                                        {
                                                            CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            result.resultCode = ItemError.saveKaotutiError;
                                                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                            resultList.Add(result);
                                                            Log.Error(ex.Message);
                                                            continue;
                                                        }

                                                        if (zokugaraKb != L2Constant.TVWL246TConst.KB_ZOKUGARA.Principal)
                                                        {
                                                            //来店_客リストの登録を実施
                                                            try
                                                            {
                                                                this.DbContext.Connection.Open();
                                                                using (DbTransaction tx = this.DbContext.Connection.BeginTransaction())
                                                                {
                                                                    try
                                                                    {
                                                                        //来店通知の該当データの行を取得
                                                                        DataRow dtRaitenTutiRow = dtRaitenTuti.Rows[ItemSelect.numLineIndex];
                                                                        //来店_客リストの登録
                                                                        this.DbContext.IC9L20130Repository.SaveRaitenKyakuList(
                                                                            tx,
                                                                            Convert.ToDecimal(dtRaitenTutiRow["CD_RTT"]),
                                                                            kaotutiCd,
                                                                            kokyakuId,
                                                                            null,
                                                                            null,
                                                                            null,
                                                                            zokugaraKb);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        tx.Rollback();
                                                                        result.resultCode = ItemError.saveRaitenKyakulistError;
                                                                        result.resultMessage = ItemErrorMessage.msgSaveRaitenKyakulistError;
                                                                        resultList.Add(result);
                                                                        Log.Error(ex.Message);
                                                                        continue;
                                                                    }
                                                                    //更新と登録が正常終了した場合はコミットする
                                                                    tx.Commit();

                                                                    //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                                    linkingPushFlg = true;
                                                                }
                                                            }
                                                            finally
                                                            {
                                                                this.DbContext.Connection.Close();
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (zokugaraKb == L2Constant.TVWL246TConst.KB_ZOKUGARA.Principal)
                                                        {
                                                            //顔通知履歴を作成する
                                                            try
                                                            {
                                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.RegistComplete, GroupId, VerifyScore);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                result.resultCode = ItemError.saveKaotutiError;
                                                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                                resultList.Add(result);
                                                                Log.Error(ex.Message);
                                                                continue;
                                                            }
                                                            //来店_客リストの登録を実施
                                                            try
                                                            {
                                                                this.DbContext.Connection.Open();
                                                                using (DbTransaction tx = this.DbContext.Connection.BeginTransaction())
                                                                {
                                                                    try
                                                                    {
                                                                        //来店通知の該当データの行を取得
                                                                        DataRow dtRaitenTutiRow = dtRaitenTuti.Rows[ItemSelect.numLineIndex];
                                                                        //来店_客リストの登録
                                                                        this.DbContext.IC9L20130Repository.SaveRaitenKyakuList(
                                                                            tx,
                                                                            Convert.ToDecimal(dtRaitenTutiRow["CD_RTT"]),
                                                                            kaotutiCd,
                                                                            kokyakuId,
                                                                            null,
                                                                            null,
                                                                            null,
                                                                            zokugaraKb);
                                                                    }
                                                                    catch (Exception ex)
                                                                    {
                                                                        tx.Rollback();
                                                                        result.resultCode = ItemError.saveRaitenKyakulistError;
                                                                        result.resultMessage = ItemErrorMessage.msgSaveRaitenKyakulistError;
                                                                        resultList.Add(result);
                                                                        Log.Error(ex.Message);
                                                                        continue;
                                                                    }
                                                                    //更新と登録が正常終了した場合はコミットする
                                                                    tx.Commit();

                                                                    //通知ID:2210(既存紐付有)のPush通知を送信する設定に変更
                                                                    linkingPushFlg = true;
                                                                }
                                                            }
                                                            finally
                                                            {
                                                                this.DbContext.Connection.Close();
                                                            }

                                                        }
                                                        else
                                                        {
                                                            //顔通知履歴を作成する
                                                            try
                                                            {
                                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                                            }
                                                            catch (Exception ex)
                                                            {
                                                                result.resultCode = ItemError.saveKaotutiError;
                                                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                                resultList.Add(result);
                                                                Log.Error(ex.Message);
                                                                continue;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                //リクエストXML．顔登録IDの設定値が0以外で来店通知が存在しない場合は、状態区分新規で作成するの場合
                                                try
                                                {
                                                    CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                                }
                                                catch (Exception ex)
                                                {
                                                    result.resultCode = ItemError.saveKaotutiError;
                                                    result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                    resultList.Add(result);
                                                    Log.Error(ex.Message);
                                                    continue;
                                                }

                                                resultList.Add(result);
                                                //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                                sinkiOrNolinkingPushFlg = true;
                                                continue;
                                            }
                                        }
                                        else
                                        {
                                            //リクエストXML．顔登録IDの設定値が0以外で顧客関連性が存在しない場合は、状態区分新規で作成するの場合
                                            try
                                            {
                                                CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                            }
                                            catch (Exception ex)
                                            {
                                                result.resultCode = ItemError.saveKaotutiError;
                                                result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                                resultList.Add(result);
                                                Log.Error(ex.Message);
                                                continue;
                                            }

                                            resultList.Add(result);
                                            //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                            sinkiOrNolinkingPushFlg = true;
                                            continue;
                                        }
                                    }
                                    else
                                    {
                                        //リクエストXML．顔登録IDの設定値が0以外で顧客関連顔情報が存在しない場合は、状態区分新規で作成するの場合
                                        try
                                        {
                                            CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                        }
                                        catch (Exception ex)
                                        {
                                            result.resultCode = ItemError.saveKaotutiError;
                                            result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                            resultList.Add(result);
                                            Log.Error(ex.Message);
                                            continue;
                                        }

                                        resultList.Add(result);
                                        //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                        sinkiOrNolinkingPushFlg = true;
                                        continue;
                                    }
                                }
                                else
                                {
                                    //リクエストXML．顔登録IDの設定値が0以外でおもてなし顧客が存在しない場合は、状態区分新規で作成するの場合
                                    try
                                    {
                                        CreateFaceHistoryInfo(tutiDt, info, kaotutiCd, kaoTourokuId, L2Constant.TVWL226TConst.KB_ZYOUTAI.New, GroupId, VerifyScore);
                                    }
                                    catch (Exception ex)
                                    {
                                        result.resultCode = ItemError.saveKaotutiError;
                                        result.resultMessage = ItemErrorMessage.msgSaveKaotutiError;
                                        resultList.Add(result);
                                        Log.Error(ex.Message);
                                        continue;
                                    }

                                    resultList.Add(result);
                                    //通知ID:2200(新規/既存紐付無)のPush通知を送信する設定に変更
                                    sinkiOrNolinkingPushFlg = true;
                                    continue;
                                }
                                // 2024/04/25 顔認証対応 EDIT END
                            }
                        }
                    }

                    // 登録完了後、処理結果を登録
                    resultList.Add(result);
                    
                }
                catch (WebServiceException wex)
                {
                    //項目チェックエラー
                    result.resultCode = wex.ResultCode;
                    result.resultMessage = wex.Message;
                    resultList.Add(result);                    
                    // おもてなし-1183 sh.ka 2019/07/29 START
                    //Log.Error(wex.Message);
                    Log.Error(wex.ToString());
                    // おもてなし-1183 sh.ka 2019/07/29 END
                    continue;
                }
                catch (Exception ex)
                {
                    //システムエラー
                    result.resultCode = WebServiceUtil.SystemError;
                    result.resultMessage = ex.Message;
                    resultList.Add(result);
                    Log.Error(ex.Message);
                    continue;
                }
            }

            //リクエストの顔情報で新規または既存の紐付くデータが存在しない場合
            if (sinkiOrNolinkingPushFlg)
            {
                //管理モニターにPush送信
                SendPush(kaisyaCd, tenpoCd, ItemPush.sinkiOrNolinkTutiId);
            }
            //リクエストの顔情報で既存の紐付くデータが存在する場合
            if (linkingPushFlg)
            {
                //管理モニターにPush送信
                SendPush(kaisyaCd, tenpoCd, ItemPush.linkingTutiId);
            }

            return resultList;
        }

        /// <summary>
        /// 顔通知履歴を作成する
        /// </summary>
        /// <param name="tutiDt"></param>
        /// <param name="info"></param>
        /// <param name="kaotutiCd"></param>
        /// <param name="kaoTourokuId"></param>
        /// <param name="zyotaiKb"></param>
        /// <param name="GroupId"></param>
        /// <param name="VerifyScore>
        private void CreateFaceHistoryInfo(DateTime tutiDt, IC9L20130RequestXmlData.RootKaoNinshoInformation info, decimal kaotutiCd, decimal kaoTourokuId, string zyotaiKb, decimal GroupId, decimal VerifyScore)
        {
            // 顔通知履歴を作成する
            var MjKaoImageSPath = info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_1." + info.MjKaoImageExt;
            var MjKaoImageLPath = info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_2." + info.MjKaoImageExt;
            var MjKaoImageSSPath = info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_3." + info.MjKaoImageExt;
            this.DbContext.IC9L20130Repository.SaveKaoTuti(kaotutiCd, info.CdKaisya, info.CdTenpo, tutiDt, kaoTourokuId, MjKaoImageSPath, MjKaoImageLPath, MjKaoImageSSPath, zyotaiKb, info.CameraCode, GroupId, VerifyScore);
        }

        /// <summary>
        /// 顧客基本を更新する
        /// </summary>
        /// <param name="info"></param>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="kaoTourokuId"></param>
        private int UpdateKokyakuKihon(IC9L20130RequestXmlData.RootKaoNinshoInformation info, string kaisyaCd, string tenpoCd, decimal kaoTourokuId)
        {
            //おもてなし_顧客基本の更新
            var MjKaoImageSPath = info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_1." + info.MjKaoImageExt;
            var MjKaoImageLPath = info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_2." + info.MjKaoImageExt;
            var MjKaoImageSSPath = info.CdKaisya + "\\" + info.CdTenpo.Trim() + "\\" + info.CameraCode + "\\" + info.MjKaoImageBaseName + "_3." + info.MjKaoImageExt;

            return this.DbContext.IC9L20130Repository.UpdateKokyakuKihon(null, kaisyaCd, tenpoCd, kaoTourokuId, MjKaoImageSPath, MjKaoImageLPath, MjKaoImageSSPath);
        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// プッシュ送信
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tutiCd">通知コード</param>
        /// <param name="parameters">パラメータ</param>
        private void SendPush(string kaisyaCd, string tenpoCd, string tutiCd, Dictionary<string, string> parameters = null)
        {
            l0ServiceContent.GeneralPurposeNotification.Notify(kaisyaCd, tenpoCd.PadRight(3, ' '), tutiCd, parameters);
        }
        #endregion
    }
}
