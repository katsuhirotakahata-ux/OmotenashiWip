using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L2Biz.Service.Interface;
using Lexus.Omotenashi.L2DbAccess;
using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Lexus.Omotenashi.L0Biz.Util.Interface;
using Lexus.Omotenashi.L0Biz.Models;
using System.Net;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json.Linq;

namespace Lexus.Omotenashi.L2Biz.Service
{
    /// <summary>
    /// C9L20101_ナンバー通知API
    /// </summary>
    class IC9L20101Service : BaseService<L2ServiceContext, L2DbAccessContext>, IIC9L20101Service
    {
        #region 定数
        /// <summary>
        /// 終了コード(正常終了)
        /// </summary>
        private const int NO_ERROR_CODE = 0;
        /// <summary>
        /// 終了コード(XML不正)
        /// </summary>
        private const int XML_ERROR = -1;
        /// <summary>
        /// 終了コード(項目必須エラー)
        /// </summary>
        private const int FIELDREQUIRED_ERROR = 1000;
        /// <summary>
        /// 終了コード(項目型エラー)
        /// </summary>
        private const int RESULT_CODE_TYPE_ERROR = 2000;
        /// <summary>
        /// 終了コード(項目サイズエラー)
        /// </summary>
        private const int ITEMSIZE_ERROR = 3000;
        /// <summary>
        /// 終了コード(値チェックエラー)
        /// </summary>
        private const int VALUE_EROR = 4000;
        /// <summary>
        /// 項目
        /// </summary>
        private enum Item : int
        {
            /// <summary>
            /// 送信日時
            /// </summary>
            TransmissionDate = 1,
            /// <summary>
            /// 検知日時
            /// </summary>
            DdKenchi,
            /// <summary>
            /// 会社コード
            /// </summary>
            CdKaisya,
            /// <summary>
            /// 店舗コード
            /// </summary>
            CdTenpo,
            /// <summary>
            /// 販売店コード
            /// </summary>
            CdHanbaitn,
            /// <summary>
            /// カメラコード
            /// </summary>
            CdKamera,
            /// <summary>
            /// 車番エンジン認識陸支名称
            /// </summary>
            NoRikush,
            /// <summary>
            /// 車番エンジン認識車種区分
            /// </summary>
            NoSyasyu,
            /// <summary>
            /// 車番エンジン認識業態コード
            /// </summary>
            NoGyotai,
            /// <summary>
            /// 車番エンジン認識整理番号
            /// </summary>
            NoSeiri,
            /// <summary>
            /// 車種区分
            /// </summary>
            KbSyasyu,
            /// <summary>
            /// 入出区分
            /// </summary>
            KbInOut
        }
        #endregion

        #region プロパティ
        /// <summary>
        /// 日付のフォーマット
        /// </summary>
        private string FMT_DT
        {
            get { return "yyyy/MM/dd HH:mm:ss"; }
        }
        /// <summary>
        /// 項目種類
        /// </summary>
        enum DataMandatory
        {
            /// <summary>
            /// 必須項目
            /// </summary>
            MANDATORY,
            /// <summary>
            /// オプション項目
            /// </summary>
            OPTIONAL
        }
        /// <summary>
        /// データサイズ型
        /// </summary>
        enum DataSizeType
        {
            /// <summary>
            /// char
            /// </summary>
            CHAR,
            /// <summary>
            /// varchar2
            /// </summary>
            VARCHAR2
        }
        /// <summary>
        /// 値チェックタイプ
        /// </summary>
        enum ValueType
        {
            /// <summary>
            /// 日付
            /// </summary>
            DATE,
            /// <summary>
            /// 全角
            /// </summary>
            FULLWIDTH,
            /// <summary>
            /// 半角英数字(ゼロ埋めなし)
            /// </summary>
            HALFWIDTHALPHANUMERIC,
            /// <summary>
            /// 半角数字(ゼロ埋め無)
            /// </summary>
            HALFWIDTHNUMBERS,
            /// <summary>
            /// 車種区分
            /// </summary>
            KBSYASYU,
            /// <summary>
            /// 入出区分
            /// </summary>
            KBINOUT,
            /// <summary>
            /// その他
            /// </summary>
            OTHER
        }
        /// <summary>
        /// 車種区分
        /// </summary>
        private List<string> LIST_KB_SYASYU = new List<string> { "0", "1", "2" };
        /// <summary>
        /// 入出区分
        /// </summary>
        private List<string> LIST_KB_INOUT = new List<string> { "1", "2", "3" };
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public IC9L20101Service(L2ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region ふりわけくんAPI 用フィールド

        /// <summary>HttpClient はソケット枯渇回避のため static で共用</summary>
        private static readonly HttpClient _furiwakeHttpClient = new HttpClient();

        /// <summary>AppSettingsProvider（IC9L09914Service 用）</summary>
        private readonly IAppSettingsProvider _furiwakeSettings = new AppSettingsProvider();

        #endregion

        #region 公開関数

        /// <summary>
        /// 受信ナンバーを来店通知_非通知車両と照合する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>来店通知_非通知車両情報の有無</returns>
        /// <remarks>true:該当有, false:該当無</remarks>
        public bool CheckNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string rikusimKj,
            string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {

            // 来店通知_非通知車両情報を取得
            int dt = this.DbContext.IC9L20101Repository.GetNonNotificationVehicle(kaisyaCd, tenpoCd, rikusimKj,
                                                                                   noSyasyuKb, noGyotaiCd, noSeiriNo);

            if (dt < 1)
            {
                // 該当無
                return false;
            }

            // 該当有
            return true;
        }

        /// <summary>
        /// 受信ナンバーから「車両位置情報取得」APIを用いて情報取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>車両位置情報の有無</returns>
        /// <remarks>true:該当有, false:該当無</remarks>
        public bool CheckVisitVehicleInfo(string kaisyaCd, string tenpoCd, string rttCd)
        {
            //車両位置情報取得APIを実行
            //退店が管理できていなので、再来店が検知できなくなるため
            //STEP3以降での実装となる
            ////TODO

            return false;
        }

        /// <summary>
        /// 外出中か判定
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>True:外出中 False:外出中ではない</returns>
        public bool IsGoOut(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            // 外出中車両情報を取得す
            DataTable dt = this.DbContext.IC9L20101Repository.SearchGoOutVehicle(
                kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo);

            return (dt != null && dt.Rows.Count != 0);
        }

        ///// <summary>
        ///// 来店予定情報を取得する
        ///// </summary>
        ///// <param name="kaisyaCd">会社コード</param>
        ///// <param name="tenpoCd">店舗コード</param>
        ///// <param name="findDate">抽出したい年月日(YYYYMMDD)</param>
        ///// <param name="rikusimKj">陸支番号</param>
        ///// <param name="noSyasyuKb">登録NO車種番号</param>
        ///// <param name="noGyotaiCd">登録NO業態コード</param>
        ///// <param name="noSeiriNo">登録NO整理番号</param>
        ///// <returns>来店予定リスト</returns>
        //public List<TVWL201TDTO> GetReservationInfo(string kaisyaCd, string tenpoCd, DateTime findDate,
        //    string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        //{
        //    // 「来店予定取得」APIを実行
        //    //TODO L0に来店予定取得APIが実装されたら呼び出す
        //    //TODO 本当は戻り値はList<ReservationDTO>
        //    // 現在はとりあえず引き数をデータモデルに入れてる
        //    List<TVWL201TDTO> result = new List<TVWL201TDTO>();
        //    result.Add(new TVWL201TDTO() {
        //        CdKaisya = kaisyaCd,
        //        CdTenpo = tenpoCd,
        //        KjRikusim = rikusimKj,
        //        KbSyasyu = noSyasyuKb,
        //        CdNogyotai = noGyotaiCd,
        //        NoNoseiri = noSeiriNo
        //    });

        //    return result;
        //}

        /// <summary>
        /// 受信ナンバーからAi21の車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種番号</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報顧客情報</returns>
        public DataTable GetCarAndCostomerInfoForAi21j(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DataTable dataTable = this.DbContext.IC9L20101Repository.GetCarAndCostomerInfoForAi21j(
                kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo);

            // 該当無の場合
            if (dataTable.Rows.Count <= 0)
            {
                return null;
            }

            return dataTable;
        }

        /// <summary>
        /// 受信ナンバーからi-CROP-Jの車両情報と顧客情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForICJ(string kaisyaCd, string tenpoCd, string rikusimKj,
            string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DataTable dataTable = this.DbContext.IC9L20101Repository.GetCarAndCostomerInfoForICJ(
                kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo);

            // 該当無の場合
            if (dataTable.Rows.Count <= 0)
            {
                return null;
            }

            return dataTable;
        }

        /// <summary>
        /// 受信ナンバーからおもてなし_顧客基本とおもてなし_車両基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種番号</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報顧客情報</returns>
        public DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DataTable dataTable = this.DbContext.IC9L20101Repository.GetCarAndCostomerInfoForOmotenashi(
                kaisyaCd, tenpoCd, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo);

            // 該当無の場合
            if (dataTable.Rows.Count <= 0)
            {
                return null;
            }

            return dataTable;
        }

        /// <summary>
        /// 未登録顧客テーブルの顧客情報を取得する
        /// </summary>
        /// <param name="costomerID">顧客ID</param>
        /// <returns>顧客情報</returns>
        public TVWL203TDTO GetUnRegisteredCostomerInfo(string costomerID)
        {
            DataTable dt = this.DbContext.IC9L20101Repository.GetUnRegisteredCostomerInfo(costomerID);

            // 顧客情報該当無の場合
            if (dt.Rows.Count <= 0)
            {
                return null;
            }

            TVWL203TDTO dto = new TVWL203TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// 来店通知情報の登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kentiDt">検知日時</param>
        /// <param name="rikusimKj">登録ＮＯ陸支名称</param>
        /// <param name="noSyasyuKb">登録ＮＯ車種区分</param>
        /// <param name="noGyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="noSeiriNo">登録ＮＯ整理番号</param>
        /// <param name="gKameraCd">ゲートカメラコード</param>
        /// <param name="syasyuKb">車種区分</param>
        /// <param name="kbInOut">入出区分</param>
        /// <param name="vclpicnmMj">車両画像ファイル名</param>
        /// <param name="rttKb">通知区分</param>
        /// <param name="tohoFg">徒歩来店フラグ</param>
        /// <param name="ukestCd">受付ステータス</param>
        /// <returns>処理結果</returns>
        public int CreateNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string kentiDt, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string gKameraCd, string syasyuKb, string kbInOut, string vclpicnmMj, string rttKb, string tohoFg, string ukestCd)
        {

            // 非通知車両IDを取得
            decimal CdRtt = this.DbContext.IC9L20101Repository.GetRttCd();

            // 非通知車両情報の登録
            int result = this.DbContext.IC9L20101Repository.SetNonNotificationVehicle(CdRtt, kaisyaCd, tenpoCd, kentiDt, rikusimKj, noSyasyuKb, noGyotaiCd, noSeiriNo, gKameraCd, syasyuKb, kbInOut, vclpicnmMj, rttKb, tohoFg, ukestCd);

            if (result < 1)
            {
                throw new WebServiceException(WebServiceUtil.ErrorType.Update + "01", WebServiceUtil.ErrorTypeMessage.Update);
            }

            return result;
        }

        /// <summary>
        /// 来店状況として「来店中」または「再来店」の判断をするための情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdVcl"></param>
        /// <param name="CdCstmr"></param>
        /// <returns></returns>
        public DataTable GetRaitenStatusInfo(string kaisyaCd, string tenpoCd, decimal CdVcl, decimal CdCstmr)
        {
            return this.DbContext.IC9L20101Repository.GetRaitenStatusInfo(kaisyaCd, tenpoCd, CdVcl, CdCstmr);
        }

        /// <summary>
        /// ai21、またはi-CROP-Jの検索結果.お客様コードからおもてなし顧客基本を検索
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="CdDcstmr"></param>
        /// <returns></returns>
        public DataTable GetCarAndCostomerInfoListForOmtns(string kaisyaCd, string CdDcstmr)
        {
            L0DbAccessContext l0DbCon = new L0DbAccessContext(this.ProgramId);
            l0DbCon.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);

            DataTable dtOmtns = l0DbCon.SC9L00402.GetCarAndCostomerInfoListForOmtns(
                        kaisyaCd, null, null, null, null, null, null, null, null, null, CdDcstmr, null);

            if (dtOmtns == null && dtOmtns.Rows.Count == 0)
            {
                return null;
            }
            return dtOmtns;
        }

        #region TODO
        /// <summary>
        /// 来店通知_顧客の作成 
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="cstmrId">顧客ＩＤ</param>
        /// <param name="tnstCd">担当スタッフコード</param>
        /// <param name="tnstnmKj">担当スタッフ名称</param>
        /// <param name="shasinMj">顔写真</param>
        /// <param name="meigimeKn">お客様名カナ</param>
        /// <param name="meigimeKj">お客様名漢字</param>
        /// <param name="tntscKyotenMj">担当SC_拠点</param>
        /// <param name="tntscKj">担当SC名</param>
        /// <param name="seibetuCd">性別</param>
        /// <param name="nendaiNu">年代</param>
        /// <param name="dhdanseiNu">同伴者数_男性</param>
        /// <param name="dhjoseiNu">同伴者数_女性</param>
        /// <param name="dhkodomoNu">同伴者数_子供</param>
        /// <param name="sakuseiDt">データ作成日時</param>
        /// <param name="kosinDt">テータ更新日時</param>
        /// <param name="sksisyaCd">データ作成ユーザーID</param>
        /// <param name="ksnsyaCd">データ更新ユーザーID</param>
        /// <param name="sksikinoCd">データ作成アプリID</param>
        /// <param name="ksnkinoCd">データ更新アプリID</param>
        /// <returns>作成した来店通知_顧客情報</returns>
        public TVWL203TDTO CreateCostomerInfo(decimal rttCd, string kaisyaCd, string tenpoCd, string cstmrId,
            string tnstCd, string tnstnmKj, string shasinMj, string meigimeKn, string meigimeKj,
            string tntscKyotenMj, string tntscKj, string seibetuCd, decimal nendaiNu,
            decimal dhdanseiNu, decimal dhjoseiNu, decimal dhkodomoNu, DateTime sakuseiDt,
            DateTime kosinDt, string sksisyaCd, string ksnsyaCd, string sksikinoCd, string ksnkinoCd)
        {
            // データモデル作成
            TVWL203TDTO dto = new TVWL203TDTO();
            dto.CdRtt = rttCd;
            dto.CdKaisya = kaisyaCd;
            dto.CdTenpo = tenpoCd;
            dto.IdCstmr = cstmrId;
            //dto.CdTnst = tnstCd;
            //dto.KjTnstnm = tnstnmKj;
            dto.MjShasin = shasinMj;
            dto.KnMeigime = meigimeKn;
            dto.KjMeigime = meigimeKj;
            //dto.MjTntscKyoten = tntscKyotenMj;
            dto.KjTntsc = tntscKj;
            dto.CdSeibetu = seibetuCd;
            dto.NuNendai = nendaiNu;
            dto.NuDhdansei = dhdanseiNu;
            dto.NuDhjosei = dhjoseiNu;
            dto.NuDhkodomo = dhkodomoNu;
            dto.DtSakusei = sakuseiDt;
            dto.DtKosin = kosinDt;
            dto.CdSksisya = sksisyaCd;
            dto.CdKsnsya = ksnsyaCd;
            dto.CdKsnkino = sksikinoCd;
            dto.CdKsnkino = ksnkinoCd;

            return dto;
        }
        #endregion

        /// <summary>
        /// オプション項目の値の取得
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="item">項目</param>
        /// <returns>項目の値</returns>
        /// <remarks>項目のタグがない場合は""を返す</remarks>
        public string GetOptionalItem(XmlDocument xml, string item)
        {
            if (xml.GetElementsByTagName(item.ToString()).Count == 0)
            {
                // 項目タグがない場合
                return "";
            }

            // 項目タグがある場合
            return xml.GetElementsByTagName(item.ToString())[0].InnerText;
        }

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        public IC9L20101ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate)
        {
            // Responseクラス生成
            IC9L20101ResponseXmlData createResponse = new IC9L20101ResponseXmlData();

            // Headerクラスに値をセット
            IC9L20101ResponseXmlData.RootHead createRespHead = new IC9L20101ResponseXmlData.RootHead()
            {
                ReceivedDate = rcvDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L20101ResponseXmlData.RootDetail createRespDetail = new IC9L20101ResponseXmlData.RootDetail()
            {
                ResultCode = retCode,
                Message = msg
            };

            //Header,Detailにセットした値をResponseに反映
            createResponse.Head = createRespHead;
            createResponse.Detail = createRespDetail;

            //生成したResponseオブジェクトを返却
            return createResponse;
        }

        /// <summary>
        /// 顧客予備区分を設定する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="customerEntity">顧客Entity</param>
        public void SetKokyakuYobi(decimal kokyakuId, ref L0DbAccess.DTO.TVWL010TDTO customerEntity)
        {
            DataTable dt = this.DbContext.IC9L20101Repository.GetKokyakuYobi(kokyakuId);

            if (dt.Rows.Count == 0)
            {
                return;
            }

            customerEntity.KjKyayobi1 = dt.Rows[0]["KJ_KYYOBIT1"].ToString();
            customerEntity.KjKyyobit1 = dt.Rows[0]["KJ_KYAYOBI1"].ToString();
            customerEntity.KjKyayobi2 = dt.Rows[0]["KJ_KYYOBIT2"].ToString();
            customerEntity.KjKyyobit2 = dt.Rows[0]["KJ_KYAYOBI2"].ToString();
        }

        /// <summary>
        /// ゲートコードを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdGcamera"></param>
        public string GetGetoCd(string kaisyaCd, string tenpoCd, string cdGcamera)
        {
            var ret = string.Empty;
            DataTable dt = this.DbContext.IC9L20101Repository.GetGetoCameraMaster(kaisyaCd, tenpoCd, cdGcamera);

            if (dt != null && dt.Rows.Count != 0)
            {
                ret = dt.Rows[0]["CD_GETO"].ToString();
            }
            return ret;
        }

        /// <summary>
        /// 顧客情報を取得
        /// </summary>
        /// <param name="CdCstmr">顧客ID</param>
        public L0DbAccess.DTO.TVWL010TDTO GetCustomerInfo(decimal CdCstmr)
        {
            L0DbAccess.DTO.TVWL010TDTO CustomerInfoDto = new L0DbAccess.DTO.TVWL010TDTO();
            DataTable dt = this.DbContext.IC9L20101Repository.GetCustomerInfo(CdCstmr);

            if (dt != null && dt.Rows.Count != 0)
            {
                CommonUtil.SetDTOValueFromDataTable(CustomerInfoDto, dt);
                return CustomerInfoDto;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 車両情報を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        public L0DbAccess.DTO.TVWL011TDTO GetCarInfo(decimal CdVcl, decimal CdCstmr)
        {
            L0DbAccess.DTO.TVWL011TDTO CarInfoDto = new L0DbAccess.DTO.TVWL011TDTO();
            DataTable dt = this.DbContext.IC9L20101Repository.GetCarInfo(CdVcl, CdCstmr);

            if (dt != null && dt.Rows.Count != 0)
            {
                CommonUtil.SetDTOValueFromDataTable(CarInfoDto, dt);
                return CarInfoDto;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 受信ナンバーの陸支名称から陸支コードを取得する（ふりわけくんAPI 経由）
        /// </summary>
        public string GetCdNorikusiByRikusimKj(string kaisyaCd, string kjRikusim)
        {
            // ── 1. パラメータ整形（既存パターンに合わせ全角SPで4桁右埋め）─────
            string keyRikusimKj = (kjRikusim ?? string.Empty).PadRight(4, '　').Substring(0, 4);

            // ── 2. SQL 構築（プレースホルダ → リテラル直埋め）────────────────
            string esK = EscapeSqlLiteral(kaisyaCd);
            string esR = EscapeSqlLiteral(keyRikusimKj);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT CD_RIKUSI                  ");
            sql.AppendLine("   FROM TBV0213M                   ");
            sql.AppendLine($"  WHERE CD_KAISYA  = '{esK}'      ");
            sql.AppendLine($"    AND KJ_RIKUSIM = '{esR}'      ");
            string selectSql = sql.ToString();

            Log.Trace("GetCdNorikusiByRikusimKj SQL: " + selectSql);

            // ── 3. ふりわけくんAPI 呼び出し（同期実行）────────────────────────
            string responseData;
            try
            {
                responseData = GetFuriwakeData(selectSql);
            }
            catch (Exception ex)
            {
                Log.Error("GetCdNorikusiByRikusimKj: ふりわけくんAPI 失敗");
                Log.Error(ex);
                throw;
            }

            if (string.IsNullOrWhiteSpace(responseData)) return string.Empty;

            JArray arr;
            try
            {
                arr = JArray.Parse(responseData);
            }
            catch (Exception ex)
            {
                Log.Error("GetCdNorikusiByRikusimKj: レスポンスJSONパース失敗 data=" + responseData);
                Log.Error(ex);
                throw;
            }
            if (arr.Count == 0) return string.Empty;

            // ── 4. 先頭の CD_RIKUSI を返却 ────────────────────────────────
            string cdRikusi = (arr[0]["cd_rikusi"] ?? arr[0]["MJ_DTTARGET"])?.ToString();

            return string.IsNullOrWhiteSpace(cdRikusi) ? string.Empty : cdRikusi.Trim();
        }

        /// <summary>
        /// 鍵タグラベルの印刷
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        public void PrintKeyTagLabel(string kaisyaCd, string tenpoCd, decimal rttCd)
        {
            L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ProgramId, this.ServiceContext.HanbaitenCd);

            // おもてなし-1155 y.abe 2019/06/28 START
            L0DbAccessContext l0DbAccessContext = new L0DbAccessContext(this.ProgramId);
            l0DbAccessContext.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);
            var dto = l0DbAccessContext.KeyTagLabel.GetKagiTag(rttCd);
            if (dto == null)
            {
                Log.Error(string.Format("来店リストViewが取得できませんでした。 <rttCd:{0}>", rttCd));
            }

            DataTable dt = l0DbAccessContext.NotifyVisitInfomation.GetNotifyVisitInfoOrg(rttCd);
            if (dt.Rows.Count == 0)
            {
                Log.Error(string.Format("来店通知テーブルが取得できませんでした。 <rttCd:{0}>", rttCd));
            }
            // おもてなし-1155 y.abe 2019/06/28 END

            Log.Trace(" 鍵タグラベルの印刷 開始");
            l0ServiceContext.KeyTagLabelService.Print(
                                                    kaisyaCd,
                                                    tenpoCd,
                                                    rttCd);
            Log.Trace(" 鍵タグラベルの印刷 終了");
        }

        /// <summary>
        /// 予約に紐づく洗車Noを取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns></returns>
        public decimal? GetNoWash(string yoyakuCd, string kaisyaCode, string tenpoCode)
        {
            L0DbAccessContext l0DbAccessContext = new L0DbAccessContext(this.ProgramId);
            l0DbAccessContext.SetCdHanbaitenFunc(() => this.ServiceContext.HanbaitenCd);
            decimal? noWash = l0DbAccessContext.ReservationRepository.GetNoWash(decimal.Parse(yoyakuCd), kaisyaCode, tenpoCode);
            return noWash;
        }

        #endregion

        #region 非公開関数
        /// <summary>
        /// 項目ごとの入力チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="itemType">項目</param>
        /// <param name="mandatory">必須項目種類</param>
        /// <param name="sizeType">項目サイズタイプ</param>
        /// <param name="size">項目サイズ</param>
        /// <param name="valueType">値タイプ</param>
        /// <returns>チェック結果</returns>
        private int CheckData(XmlDocument xml, Item itemType, DataMandatory mandatory, DataSizeType sizeType,
            int size, ValueType valueType)
        {
            try
            {
                // 項目必須チェック
                if (!CheckFieldRequired(xml, itemType, mandatory))
                {
                    // 車種区分及び入出区分は値が存在しない場合はここでチェックを終了する
                    if (itemType == Item.KbSyasyu || itemType == Item.KbInOut)
                    {
                        return NO_ERROR_CODE;
                    }

                    return FIELDREQUIRED_ERROR + (int)itemType;
                }
                // 項目型チェック
                if (!CheckType(xml, itemType, valueType))
                {
                    return RESULT_CODE_TYPE_ERROR + (int)itemType;
                }
                // 項目サイズチェック
                if (!CheckItemSize(xml, itemType, sizeType, size))
                {
                    return ITEMSIZE_ERROR + (int)itemType;
                }
                // 値チェック
                if (!CheckValue(xml, itemType, valueType))
                {
                    return VALUE_EROR + (int)itemType;
                }
            }
            catch
            {
                // XML不正
                return XML_ERROR;
            }

            // 正常終了
            return NO_ERROR_CODE;
        }

        /// <summary>
        /// 項目必須チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="data">チェック項目</param>
        /// <param name="dataType">項目種類</param>
        /// <returns>チェック結果(true:項目あり, false:項目なし)</returns>
        private bool CheckFieldRequired(XmlDocument xml, Item data, DataMandatory dataType)
        {
            switch (dataType)
            {
                case DataMandatory.MANDATORY:
                    // 必須項目の場合
                    if (xml.GetElementsByTagName(data.ToString()).Count == 0 ||
                        (xml.GetElementsByTagName(data.ToString()).Count > 0 &&
                        string.IsNullOrEmpty(xml.GetElementsByTagName(data.ToString())[0].InnerText)))
                    {
                        // 項目なしの場合
                        return false;
                    }
                    break;
                case DataMandatory.OPTIONAL:
                    // オプション項目の場合
                    if (xml.GetElementsByTagName(data.ToString()).Count == 0 ||
                        string.IsNullOrEmpty(xml.GetElementsByTagName(data.ToString())[0].InnerText))
                    {
                        // 項目タグなしもしくは値なしの場合
                        return false;
                    }
                    break;
                default:
                    // その他の場合
                    return false;
            }
            // 項目ありの場合
            return true;
        }

        /// <summary>
        /// 項目型チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="dataItem">チェック項目</param>
        /// <param name="dataType">値チェックタイプ</param>
        /// <returns>チェック結果(true:値に異常なし, false:値に異常あり)</returns>
        private bool CheckType(XmlDocument xml, Item dataItem, ValueType dataType)
        {
            bool result;
            switch (dataType)
            {
                case ValueType.DATE:
                    // 日付のフォーマット
                    DateTime date;
                    result = DateTime.TryParseExact(
                        xml.GetElementsByTagName(dataItem.ToString())[0].InnerText, FMT_DT,
                        DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None, out date);
                    return result;
                default:
                    // TODO 日付以外はここでは通過。実際には数値、文字の指定などを考慮
                    return true;
            }
        }

        /// <summary>
        /// 項目サイズチェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="dataItem">チェック項目</param>
        /// <param name="dataType">チェック対象型</param>
        /// <param name="size">チェック対象サイズ</param>
        /// <returns>チェック結果(true:サイズ異常なし, false:サイズ異常あり)</returns>
        private bool CheckItemSize(XmlDocument xml, Item dataItem, DataSizeType dataType, int size)
        {
            switch (dataType)
            {
                case DataSizeType.CHAR:
                    // charの場合
                    if (xml.GetElementsByTagName(dataItem.ToString())[0].InnerText.Length > size)
                    {
                        return false;
                    }
                    break;
                case DataSizeType.VARCHAR2:
                    // varchar2の場合
                    if (xml.GetElementsByTagName(dataItem.ToString())[0].InnerText.Length > size)
                    {
                        return false;
                    }
                    break;
                default:
                    // その他の場合
                    return false;
            }

            // サイズ異常なし
            return true;
        }

        /// <summary>
        /// 値チェック
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="dataItem">チェック項目</param>
        /// <param name="dataType">値チェックタイプ</param>
        /// <returns>チェック結果(true:値に異常なし, false:値に異常あり)</returns>
        private bool CheckValue(XmlDocument xml, Item dataItem, ValueType dataType)
        {
            bool result;
            switch (dataType)
            {
                case ValueType.DATE:
                    // 日付のフォーマット
                    DateTime date;
                    result = DateTime.TryParseExact(
                        xml.GetElementsByTagName(dataItem.ToString())[0].InnerText, FMT_DT,
                        DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None, out date);
                    return result;
                case ValueType.FULLWIDTH:
                    // 全角
                    result = (xml.GetElementsByTagName(dataItem.ToString())[0].InnerText.Length * 2)
                                == (Encoding.GetEncoding("Shift-JIS")
                                .GetByteCount(xml.GetElementsByTagName(dataItem.ToString())[0].InnerText));
                    return result;
                case ValueType.HALFWIDTHALPHANUMERIC:
                    // 半角英数字
                    result = System.Text.RegularExpressions.Regex.IsMatch(
                        xml.GetElementsByTagName(dataItem.ToString())[0].InnerText, @"^[0-9a-zA-Z]+$");
                    return result;
                case ValueType.HALFWIDTHNUMBERS:
                    // 半角数字(ゼロ埋め無)
                    result = System.Text.RegularExpressions.Regex.IsMatch(
                        xml.GetElementsByTagName(dataItem.ToString())[0].InnerText, @"^[0-9]+$");
                    return result;
                case ValueType.KBSYASYU:
                    // 車種区分
                    return LIST_KB_SYASYU.Contains(xml.GetElementsByTagName(dataItem.ToString())[0].InnerText);
                case ValueType.KBINOUT:
                    // 入出区分
                    return LIST_KB_INOUT.Contains(xml.GetElementsByTagName(dataItem.ToString())[0].InnerText);
                case ValueType.OTHER:
                    // その他(チェック無)
                    return true;
                default:
                    // その他の場合
                    return false;
            }
        }

        /// <summary>
        /// 陸支名称DB存在チェック
        /// </summary>
        /// <param name="rikush">陸支名称</param>
        /// <returns>陸支名称DB存在有無</returns>
        /// <remarks>true:該当有, false:該当無</remarks>
        public int CheckRikush(string rikush)
        {

            // 陸支名称DB情報を取得
            int ct = this.DbContext.IC9L20101Repository.GetRikush(rikush);
            return ct;
        }

        /// <summary>
        /// 業態コードに"？"または"?"が含まれているかチェック
        /// </summary>
        /// <param name="nogyotai">業態コード</param>
        /// <returns>業態コードに？の有無</returns>
        /// <remarks>true:有り, false:無し</remarks>
        public bool CheckContainQuestionMark(string nogyotai)
        {
            if (nogyotai.Contains("？") || nogyotai.Contains("?"))
            {
                return true;
            }

            return false;
        }
        #endregion

        #region ナンバー通知拡張：腹持ちDB更新用 公開メソッド
        /// <summary>
        /// 受信ナンバーから ai21／i-CROP-J 両側の顧客コード一覧を取得する（ふりわけくんAPI 経由）
        /// 戻り値には客区分（"I"=ai客、"J"=J客）も含む
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cdNorikusi">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分（生値）</param>
        /// <param name="noGyotaiCd">登録NO業態コード（生値）</param>
        /// <param name="noSeiriNo">登録NO整理番号（生値）</param>
        /// <returns>顧客コード／客区分のリスト（重複除去済）。0件のときは空リスト</returns>
        public List<OkyakuCdInfo> GetOkyakuCdListByVehicleKey(
            string kaisyaCd,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo)
        {
            var result = new List<OkyakuCdInfo>();

            // ── 1. パラメータ整形 ──────────────────────────────────────────
            string keyNoSyasyuKb = noSyasyuKb.PadRight(3);
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(
                noGyotaiCd,
                Microsoft.VisualBasic.VbStrConv.Katakana |
                Microsoft.VisualBasic.VbStrConv.Narrow,
                0x411);
            string keyNoSeiriNo = noSeiriNo.PadLeft(4, '0');
            string keyCdNorikusi = cdNorikusi ?? string.Empty;

            // ── 2. SQL 構築（プレースホルダ → リテラル直埋め）────────────────
            string selectSql = BuildOkyakuLookupSql(
                kaisyaCd, keyCdNorikusi, keyNoSyasyuKb, keyNoGyotaiCd, keyNoSeiriNo);

            Log.Trace("GetOkyakuCdListByVehicleKey SQL: " + selectSql);

            // ── 3. ふりわけくんAPI 呼び出し（同期実行）────────────────────────
            string responseData;
            try
            {
                responseData = GetFuriwakeData(selectSql);
            }
            catch (Exception ex)
            {
                Log.Error("GetOkyakuCdListByVehicleKey: ふりわけくんAPI 失敗");
                Log.Error(ex);
                throw;
            }

            if (string.IsNullOrWhiteSpace(responseData)) return result;

            JArray arr;
            try
            {
                arr = JArray.Parse(responseData);
            }
            catch (Exception ex)
            {
                Log.Error("GetOkyakuCdListByVehicleKey: レスポンスJSONパース失敗 data=" + responseData);
                Log.Error(ex);
                throw;
            }
            if (arr.Count == 0) return result;

            // ── 4. JSON → List<OkyakuCdInfo>（(CD_OKYAKU, KBN_KYAKU) で重複除去）───
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (JToken item in arr)
            {
                string cdOkyaku = (item["cd_okyaku"] ?? item[0]["CD_OKYAKU"])?.ToString();
                string kbnKyaku = (item["kbn_kyaku"] ?? item[0]["KBN_KYAKU"])?.ToString();

                if (string.IsNullOrWhiteSpace(cdOkyaku)) continue;
                if (string.IsNullOrWhiteSpace(kbnKyaku)) continue;

                cdOkyaku = cdOkyaku.Trim();
                kbnKyaku = kbnKyaku.Trim();

                string dedupKey = cdOkyaku + "|" + kbnKyaku;
                if (seen.Add(dedupKey))
                {
                    result.Add(new OkyakuCdInfo
                    {
                        CdOkyaku = cdOkyaku,
                        KbnKyaku = kbnKyaku
                    });
                }
            }

            return result;
        }
        #endregion

        #region ナンバー通知拡張：腹持ちDB更新用 内部処理

        /// <summary>
        /// ai21／i-CROP-J 両側を UNION で検索する SQL を構築する
        /// 客区分定数（'I' / 'J'）を SELECT 句に追加して取得
        /// </summary>
        /// <remarks>
        /// ふりわけくんAPI に渡すため、バインド変数は使えず、リテラル直埋めで構築する。
        /// ふりわけくんAPI が ai21 側で実行されるため、両テーブルとも DBリンク（@ai21j）は不要。
        /// </remarks>
        private string BuildOkyakuLookupSql(
            string kaisyaCd, string cdNorikusi,
            string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            string esK = EscapeSqlLiteral(kaisyaCd);
            string esR = EscapeSqlLiteral(cdNorikusi);
            string esS = EscapeSqlLiteral(noSyasyuKb);
            string esG = EscapeSqlLiteral(noGyotaiCd);
            string esN = EscapeSqlLiteral(noSeiriNo);

            StringBuilder sql = new StringBuilder();
            // ── ai21側 ───────────────────────────────────────
            sql.AppendLine($" SELECT CD_OKYAKU, '{OkyakuCdInfo.KBN_AI}' AS KBN_KYAKU ");
            sql.AppendLine("    FROM TBAZ017M                       ");
            sql.AppendLine($"   WHERE CD_KAISYA   = '{esK}'         ");
            sql.AppendLine($"     AND CD_NORIKUSI = '{esR}'         ");
            sql.AppendLine($"     AND KB_NOSYASYU = '{esS}'         ");
            sql.AppendLine($"     AND CD_NOGYOTAI = '{esG}'         ");
            sql.AppendLine($"     AND NO_NOSEIRI  = '{esN}'         ");
            sql.AppendLine(" UNION                                  ");
            // ── i-CROP-J 側 ─────────────────────────────────
            sql.AppendLine($" SELECT CD_OKYAKU, '{OkyakuCdInfo.KBN_J}' AS KBN_KYAKU ");
            sql.AppendLine("    FROM TBTEC05G                       ");
            sql.AppendLine($"   WHERE CD_KAISYA   = '{esK}'         ");
            sql.AppendLine($"     AND CD_NORIKUSI = '{esR}'         ");
            sql.AppendLine($"     AND KB_NOSYASYU = '{esS}'         ");
            sql.AppendLine($"     AND CD_NOGYOTAI = '{esG}'         ");
            sql.AppendLine($"     AND NO_NOSEIRI  = '{esN}'         ");

            return sql.ToString();
        }

        /// <summary>
        /// ふりわけくんAPI 呼出（同期ラッパ。既存 PurposeService.GetFuriwakeData と同じ流儀）
        /// </summary>
        /// <param name="sqlText">実行する SQL（リテラル展開済）</param>
        /// <returns>レスポンスデータ（JSON 文字列）</returns>
        private string GetFuriwakeData(string sqlText)
        {
            var furiwakeService = new IC9L09914Service(_furiwakeSettings, _furiwakeHttpClient);
            var req = new IC9L09914RequestModel
            {
                Sql = sqlText,
                CdHanbaiten = this.ServiceContext.HanbaitenCd  // BaseService 経由で取得
            };

            // 非同期メソッドを同期実行
            var res = Task.Run(() => furiwakeService.ExecuteAsync(req)).Result;

            if (res.StatusCode != (int)HttpStatusCode.OK)
            {
                throw new Exception(
                    "ふりわけくんAPI 失敗 status=" + res.StatusCode + " data=" + res.Data);
            }

            return res.Data;
        }

        /// <summary>SQL リテラル用エスケープ（シングルクォート）</summary>
        private static string EscapeSqlLiteral(string value)
        {
            return value == null ? string.Empty : value.Replace("'", "''");
        }

        #endregion

    }
}
