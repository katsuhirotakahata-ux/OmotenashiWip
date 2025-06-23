using Lexus.Omotenashi.BC9L09906Api;
using Lexus.Omotenashi.BC9L09906Biz.Interface;
using Lexus.Omotenashi.BC9L09906Biz.Models;
using Lexus.Omotenashi.BC9L09906Biz.Service;
using Lexus.Omotenashi.BC9L09906Common.MVCUtil;
using Lexus.Omotenashi.BC9L09906Common.Util;
using Lexus.Omotenashi.BC9L09906DBAccess;
using System;
using FL_ONLN_FAIL = Lexus.Omotenashi.BC9L09906Common.Constant.L0Constant.TVWL041TConst.FL_ONLN_FAIL;

namespace Lexus.Omotenashi.BC9L09906Biz
{
    #region サービスコンテキスト
    public partial class BC9L09906ServiceContext : BaseServiceContext
    {
        private IBC9L09906Service _BC9L09906Service = null;
        public IBC9L09906Service BC9L09906Service
        {
            get { return _BC9L09906Service ?? (_BC9L09906Service = new BC9L09906Service(this)); }
        }
    }
    #endregion
}

namespace Lexus.Omotenashi.BC9L09906Biz.Service
{
    public class BC9L09906Service : BaseService<BC9L09906ServiceContext, BC9L09906DbAccessContext>, IBC9L09906Service
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public BC9L09906Service(BC9L09906ServiceContext context)
            : base(context)
        {
        }

        /// <summary>
        /// ai21疎通確認
        /// </summary>
        /// <param name="model"></param>
        public void TryConnectToAi21(BC9L09906Model model)
        {
            LogUtil.InfoOutProcessStart("ai21疎通確認");

            try
            {
                model.ConnectionResult = true;
                //this.DbContext.BC9L09906Repository.SelectKaisyaCodeDB();
            }
            catch (Exception ex)
            {
                // ログ出力しないエラーメッセージか確認
                bool isThrow = true;
                foreach (string msg in model.NoLogErrMsgList)
                {
                    if (ex.Message.Contains(msg))
                    {
                        isThrow = false;
                        model.ConnectionResult = false;

                        // エラーを出力しておく
                        LogUtil.InfoOutException(ex);
                        break;
                    }
                }
                if (isThrow)
                {
                    // ログ出力しないエラーメッセージではない場合
                    throw ex;
                }
            }
        }

        /// <summary>
        /// ai21疎通結果登録
        /// </summary>
        /// <param name="model"></param>
        public void SaveConnectionResult(BC9L09906Model model)
        {
            LogUtil.InfoOutProcessStart("ai21疎通結果登録");

            // オンライン稼働異常フラグの登録前後の値取得
            var before = this.DbContext.BC9L09906Repository.GetAi21Unyo();
            var afterFlOnlnFail = model.ConnectionResult ? FL_ONLN_FAIL.OK : FL_ONLN_FAIL.NG;

            // 登録
            if (before == null)
            {
                // レコードなしなら追加
                this.DbContext.BC9L09906Repository.InsertAi21Unyo(afterFlOnlnFail);
                // ai21疎通結果登録のログを出す
                LogUtil.InfoOutAddConnectionStatus(afterFlOnlnFail);
            }
            else
            {
                // レコードありなら更新
                this.DbContext.BC9L09906Repository.UpdateAi21Unyo(afterFlOnlnFail);
            }

            // ai21疎通結果が変わったらログを出す
            if (before != null && before.FlOnlnFail != afterFlOnlnFail)
            {
                LogUtil.InfoOutChangeConnectionStatus(before.FlOnlnFail, afterFlOnlnFail);
            }
        }

        /// <summary>
        /// WebAPI「ai21運用情報連携登録IF」呼び出しデータを取得
        /// </summary>
        /// <param name="model"></param>
        public void SetAi21UnyoRenkeiData(BC9L09906Model model)
        {
            LogUtil.InfoOutProcessStart("WebAPI「ai21運用情報連携登録IF」呼び出しデータを取得");

            // 連携データを取得
            var req = this.DbContext.BC9L09906Repository.GetAi21Unyo();

            // 連携データをモデル設定
            model.ai21UnyoRenkei = new Ai21UnyoRenkeiModel()
            {
                ConnectionStatus = req.FlOnlnFail,
                UpdateDate = req.DtKekkaKosin,
            };
        }

        /// <summary>
        /// WebAPI「ai21運用情報連携登録IF」を呼び出す
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public IC9L09911ResponseXml CallWebApiAi21UnyoRenkei(BC9L09906Model model)
        {
            LogUtil.InfoOutProcessStart("WebAPI「ai21運用情報連携登録IF」呼び出し");

            // WebAPIの実行
            var caller = new WebServiceCaller<IC9L09911RequestXml, IC9L09911ResponseXml>();
            var request = new IC9L09911RequestXml();

            // Headerクラスに値をセット
            request.Head = new IC9L09911RequestXml.RootHead()
            {
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            request.Detail = new IC9L09911RequestXml.RootDetail()
            {
                ConnectionStatus = model.ai21UnyoRenkei.ConnectionStatus,
                UpdateDate = model.ai21UnyoRenkei.UpdateDate.ToString("yyyy/MM/dd HH:mm:ss"),
                CdHanbaiten = this.DbContext.HanbaitenCd
            };

            var response = caller.Send("IC9L09911", model.WebApiUrlAi21UnyoRenkei, request);
            return response;
        }
    }
}
