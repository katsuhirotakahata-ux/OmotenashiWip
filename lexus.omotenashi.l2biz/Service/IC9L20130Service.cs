using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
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
        /// 顔通知履歴の
        /// </summary>
        public static class ItemDto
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
            /// 状態区分：新規
            /// </summary>
            public static readonly int sinkiZyotaiKb = 0;

            /// <summary>
            /// 状態区分：登録済み
            /// </summary>
            public static readonly int tourokuZyotaiKb = 4;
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
        public IC9L20130ResponseXmlData CreateResponseXml(List<string[]> ret, string msg, DateTime rcvDate)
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

                    //顔通知IDを取得する
                    int kaotutiCd = this.DbContext.IC9L20130Repository.GetSequence();
                    //顔登録IDを数字に変換
                    int kaoTourokuId = int.Parse(list.IdKaoTouroku);
                    //DTOに顔情報を登録
                    TVWL213TDTO  dto = CreateTVWL213TDTO(kaotutiCd, list.CdKaisya, list.CdTenpo, DateTime.Parse(xmlData.Head.TransmissionDate), kaoTourokuId, list.MjKaoImageSPath, list.MjKaoImageLPath);

                    // 項目チェックでエラーが無ければ登録処理実施
                    this.DbContext.IC9L20130Repository.SaveKaoNinsho(dto);

                    //登録済みの顔情報の場合
                    if (kaoTourokuId == ItemDto.tourokuZyotaiKb)
                    {
                        //おもてなし_顧客基本の取得
                        if (this.DbContext.IC9L20130Repository.GetKokyakuKihon(kaoTourokuId).Rows.Count > 0)
                        {
                            //該当データを更新する
                            this.DbContext.IC9L20130Repository.UpdateKokyakuKihon(kaoTourokuId, list.MjKaoImageSPath, list.MjKaoImageLPath, ItemDto.unkownUser, ItemDto.programId);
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
            return resultList;
        }

        /// <summary>
        /// 顔認証情報を作成する
        /// </summary>
        /// <param name="kaotutiCd">顔通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="transTime">顔通知日時</param>
        /// <param name="kaoTourokuId">顔登録ID</param>
        /// <param name="kaoImageSPath">顔画像(S)パス</param>
        /// <param name="kaoImageLPath">顔画像(L)パス</param>
        /// <returns>顔認証情報</returns>
        public TVWL213TDTO CreateTVWL213TDTO(int kaotutiCd, string kaisyaCd, string tenpoCd, DateTime transTime, int kaoTourokuId, string kaoImageSPath, string kaoImageLPath)
        {
            TVWL213TDTO dto = new TVWL213TDTO();

            //データを設定
            dto.CD_KAOTUTI = kaotutiCd;
            dto.CD_KAISYA = kaisyaCd;
            dto.CD_TENPO = tenpoCd;
            dto.DT_KAOTUTI = transTime;
            dto.CD_KAOTOROKU = kaoTourokuId;
            dto.MJ_SKAOIMG = kaoImageSPath;
            dto.MJ_LKAOIMG = kaoImageLPath;

            if (kaoTourokuId == ItemDto.sinkiZyotaiKb)
            {
                dto.KB_ZYOUTAI = ItemDto.sinkiZyotaiKb.ToString();
            }
            else
            {
                dto.KB_ZYOUTAI = ItemDto.tourokuZyotaiKb.ToString();
            }
            
            dto.DT_SAKUSEI = DateTime.Now;
            dto.DT_KOSIN = DateTime.Now;
            dto.CD_SKSISYA = ItemDto.unkownUser;
            dto.CD_KSNSYA = ItemDto.unkownUser;
            dto.CD_SKSIKINO = ItemDto.programId;
            dto.CD_KSNKINO = ItemDto.programId;

            return dto;
        }

        #endregion
    }
}
