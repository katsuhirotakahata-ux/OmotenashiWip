using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2Biz.Util;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Lexus.Omotenashi.Common.Util;
using System.Data;
using System.Data.Common;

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
            /// 顔画像(S)パス
            /// </summary>
            public static readonly string MjKaoImageSPath = "005";

            /// <summary>
            /// 顔画像(L)パス
            /// </summary>
            public static readonly string MjKaoImageLPath = "006";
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
            /// 顔画像(S)パス
            /// </summary>
            public static readonly int MjKaoImageSPath = 256;

            /// <summary>
            /// 顔画像(L)パス
            /// </summary>
            public static readonly int MjKaoImageLPath = 256;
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
            /// ユーザID:なし
            /// </summary>
            public static readonly string unkownUser = "unkown";

            /// <summary>
            /// プログラムID
            /// </summary>
            public static readonly string programId = "IC9L20130";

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
        public IC9L20130ResponseXmlData CreateResponseXml(List<string[]> ret, DateTime rcvDate)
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
            createRespDetail.ResultInfomationList = new List<IC9L20130ResponseXmlData.ResultInformation>();

            // リクエストの件数だけ結果をセットする
            foreach (string[] list in ret)
            {
                createRespDetail.ResultInfomationList.Add(new IC9L20130ResponseXmlData.ResultInformation()
                {
                    ResultCode = list[ResultId.ResultCode],
                    Message = list[ResultId.Message]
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
        public List<string[]> CheckAndSaveData(IC9L20130RequestXmlData xmlData)
        {
            // チェックの結果を保持
            List<string[]> resultList = new List<string[]>();
            
            // 送信日付
            WebServiceUtil.CheckItemValue(xmlData.Head.TransmissionDate, ItemID.TransmissionDate, WebServiceUtil.ItemType.MANDATORY, ItemSize.TransmissionDate, WebServiceUtil.ValueType.DATE);
            // 送信日付をDateTime型に変換して変数に格納
            DateTime tutiDt = DateTime.Parse(xmlData.Head.TransmissionDate);

            // 顔認証情報のリストを取得
            List<IC9L20130RequestXmlData.RootKaoNinshoInformation> listInfo = new List<IC9L20130RequestXmlData.RootKaoNinshoInformation>();
            listInfo = xmlData.Detail.KaoNinshoList.KaoNinshoInformation;

            // Requestの顔認証情報の件数だけチェックする
            foreach (IC9L20130RequestXmlData.RootKaoNinshoInformation list in listInfo)
            {
                try
                {
                    // 会社コード
                    WebServiceUtil.CheckItemValue(list.CdKaisya, ItemID.KaisyaCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.KaisyaCode, WebServiceUtil.ValueType.OTHER);

                    // 店舗コード
                    WebServiceUtil.CheckItemValue(list.CdTenpo, ItemID.TenpoCode, WebServiceUtil.ItemType.MANDATORY, ItemSize.TenpoCode, WebServiceUtil.ValueType.OTHER);

                    // 顔登録ID
                    WebServiceUtil.CheckItemValue(list.IdKaoTouroku, ItemID.IdKaoTouroku, WebServiceUtil.ItemType.MANDATORY, ItemSize.IdKaoTouroku, WebServiceUtil.ValueType.NUMERIC);

                    // 顔画像(S)パス
                    WebServiceUtil.CheckItemValue(list.MjKaoImageSPath, ItemID.MjKaoImageSPath, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageSPath, WebServiceUtil.ValueType.OTHER);

                    // 顔画像(L)パス
                    WebServiceUtil.CheckItemValue(list.MjKaoImageLPath, ItemID.MjKaoImageLPath, WebServiceUtil.ItemType.MANDATORY, ItemSize.MjKaoImageLPath, WebServiceUtil.ValueType.OTHER);

                    //顔通知ID(シーケンス)を取得する
                    int kaotutiCd = this.DbContext.IC9L20130Repository.GetSequence();
                    //顔登録IDを数字に変換
                    int kaoTourokuId = int.Parse(list.IdKaoTouroku);
                    //状態区分を0:新規に設定
                    string zyotaiKb = ItemUpdate.mjSinkiZyotaiKb;
                    //顔登録IDが0(新規)以外だった場合、4(登録済み)を設定する
                    if (kaoTourokuId != ItemUpdate.numSinkiZyotaiKb)
                    {
                        zyotaiKb = ItemUpdate.mjSinkiZyotaiKb;
                    }

                    // 項目チェックでエラーが無ければ登録処理実施
                    this.DbContext.IC9L20130Repository.SaveKaoNinsho(kaotutiCd, list.CdKaisya, list.CdTenpo, tutiDt, kaoTourokuId, list.MjKaoImageSPath, list.MjKaoImageLPath, zyotaiKb, ItemUpdate.unkownUser, ItemUpdate.programId);

                    //登録済みの顔情報の場合
                    if (kaoTourokuId == ItemUpdate.numTourokuZyotaiKb)
                    {
                        //おもてなし_顧客基本の取得
                        DataTable dtKokyakukihon = this.DbContext.IC9L20130Repository.GetKokyakuKihon(kaoTourokuId);
                        if (dtKokyakukihon.Rows.Count > 0)
                        {
                            //該当データを更新する
                            this.DbContext.IC9L20130Repository.UpdateKokyakuKihon(kaoTourokuId, list.MjKaoImageSPath, list.MjKaoImageLPath, ItemUpdate.unkownUser, ItemUpdate.programId);
                            //該当データの顧客IDを保持
                            int kokyakuId = int.Parse(dtKokyakukihon.Columns["CD_CSTMR"].ToString());
                            //顧客関連性の取得
                            DataTable dtKokyakuKnarensei = this.DbContext.IC9L20130Repository.GetKokyakuKanrensei(kokyakuId);
                            if (dtKokyakuKnarensei.Rows.Count > 0)
                            {
                                //該当データの車両IDを保持
                                int syaryoId = int.Parse(dtKokyakuKnarensei.Columns["CD_VCL"].ToString());
                                //該当データの顧客ID(使用者)を保持する
                                int ownKokyakuId = int.Parse(dtKokyakuKnarensei.Columns["CD_OWCSTMR"].ToString());
                                //来店_車両の取得
                                //TODO: 来店_車両のテーブル確認
                                //this.DbContext.IC9L20130Repository
                                if (true)
                                {
                                    //来店_客リストの登録
                                    //this.DbContext.IC9L20130Repository.SaveRaitenKyakuList();
                                }
                            }
                            //顧客関連性の取得に失敗した場合は「顧客関連性_存在エラー」とする
                            //TODO: メッセージ内容を修正する
                            else
                            {
                                throw new L2WebServiceException("1102", WebServiceUtil.ErrorTypeMessage.Existence);
                            }
                        }
                        //おもてなし_顧客基本の取得に失敗した場合は「おもてなし_顧客基本_存在エラー」とする
                        //TODO: メッセージ内容を修正する
                        else
                        {
                            throw new L2WebServiceException("1101", WebServiceUtil.ErrorTypeMessage.Existence);
                        }
                    }

                    // 登録完了後、正常終了の結果を登録
                    resultList.Add(new string[]{
                        WebServiceUtil.Succeed,
                        string.Empty
                    });
                }
                catch (L2WebServiceException wex)
                {
                    resultList.Add(new string[]{
                        wex.ResultCode,
                        wex.Message
                    });
                    continue;
                }
                catch (XmlException xmlEx)
                {
                    resultList.Add(new string[]{
                        WebServiceUtil.XmlError,
                        xmlEx.Message
                    });
                    Log.Error(xmlEx.Message);
                    continue;
                }
                catch (Exception ex)
                {
                    resultList.Add(new string[]{
                        WebServiceUtil.SystemError,
                        ex.Message
                    });
                    Log.Error(ex.Message);
                    continue;
                }
            }

            //解析結果を確認
            foreach(string[] result in resultList)
            {
                if (result[ResultId.ResultCode] == "0")
                {

                }
            }
            //管理モニターにPudh送信
            //SendPush();
            return resultList;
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
