using Lexus.Omotenashi.L2DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Xml;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L2Biz.Service.Interface
{
    /// <summary>
    /// IC9L20101_ナンバー通知APIのインターフェイス
    /// </summary>
    public interface IIC9L20101Service
    {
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
        bool CheckNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

        /// <summary>
        /// 受信ナンバーから「車両位置情報取得」APIを用いて情報取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>車両位置情報の有無</returns>
        /// <remarks>true:該当有, false:該当無</remarks>
        bool CheckVisitVehicleInfo(string kaisyaCd, string tenpoCd, string rttCd);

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
        bool IsGoOut(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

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
        //List<TVWL201TDTO> GetReservationInfo(string kaisyaCd, string tenpoCd, DateTime findDate, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);
        ////TODO 本当は戻り値はList<ReservationDTO>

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
        DataTable GetCarAndCostomerInfoForAi21j(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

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
        DataTable GetCarAndCostomerInfoForICJ(string kaisyaCd, string tenpoCd, string rikusimKj,
            string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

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
        DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd,
            string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo);

        /// <summary>
        /// 未登録顧客テーブルの顧客情報を取得する
        /// </summary>
        /// <param name="costomerID">顧客ID</param>
        /// <returns>顧客情報</returns>
        TVWL203TDTO GetUnRegisteredCostomerInfo(string costomerID);

        /// <summary>
        /// 来店状況として「来店中」または「再来店」の判断をするための情報を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdVcl"></param>
        /// <param name="CdCstmr"></param>
        /// <returns></returns>
        DataTable GetRaitenStatusInfo(string kaisyaCd, string tenpoCd, decimal CdVcl, decimal CdCstmr);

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
        int CreateNonNotificationVehicleInfo(string kaisyaCd, string tenpoCd, string kentiDt, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo, string gKameraCd, string syasyuKb, string kbInOut, string vclpicnmMj, string rttKb, string tohoFg, string ukestCd);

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
        TVWL203TDTO CreateCostomerInfo(decimal rttCd, string kaisyaCd, string tenpoCd, string cstmrId, string tnstCd, string tnstnmKj, string shasinMj, string meigimeKn, string meigimeKj, string tntscKyotenMj, string tntscKj, string seibetuCd, decimal nendaiNu, decimal dhdanseiNu, decimal dhjoseiNu, decimal dhkodomoNu, DateTime sakuseiDt, DateTime kosinDt, string sksisyaCd, string ksnsyaCd, string sksikinoCd, string ksnkinoCd);

        /// <summary>
        /// ai21、またはi-CROP-Jの検索結果.お客様コードからおもてなし顧客基本を検索
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="CdDcstmr">顧客ＩＤ</param>
        /// <returns></returns>
        DataTable GetCarAndCostomerInfoListForOmtns(string kaisyaCd, string CdDcstmr);

        /// <summary>
        /// オプション項目の値の取得
        /// </summary>
        /// <param name="xml">受信データ</param>
        /// <param name="item">項目</param>
        /// <returns>項目の値</returns>
        /// <remarks>項目のタグがない場合は""を返す</remarks>
        string GetOptionalItem(XmlDocument xml, string item);

        /// <summary>
        /// ResponseXMLの生成
        /// </summary>
        /// <param name="retCode">終了コード</param>
        /// <param name="msg">メッセージ</param>
        /// <param name="rcvDate">受信日時</param>
        /// <returns>ResponseXMLオブジェクト</returns>
        IC9L20101ResponseXmlData CreateResponseXml(string retCode, string msg, DateTime rcvDate);

        /// <summary>
        /// 陸支名称DB存在チェック
        /// </summary>
        /// <param name="rikush">陸支名称</param>
        /// <returns>陸支名称DB存在有無</returns>
        /// <remarks></remarks>
        int CheckRikush(string rikush);

        /// <summary>
        /// 顧客予備区分を設定する
        /// </summary>
        /// <param name="kokyakuId">顧客ID</param>
        /// <param name="customerEntity">顧客Entity</param>
        void SetKokyakuYobi(decimal kokyakuId, ref L0DbAccess.DTO.TVWL010TDTO customerEntity);

        /// <summary>
        /// ゲートコードを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd"></param>
        /// <param name="cdGcamera"></param>
        string GetGetoCd(string kaisyaCd, string tenpoCd, string cdGcamera);

        /// <summary>
        /// 顧客情報を取得
        /// </summary>
        /// <param name="CdCstmr">顧客ID</param>
        L0DbAccess.DTO.TVWL010TDTO GetCustomerInfo(decimal CdCstmr);

        /// <summary>
        /// 車両情報を取得
        /// </summary>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        L0DbAccess.DTO.TVWL011TDTO GetCarInfo(decimal CdVcl, decimal CdCstmr);

        /// <summary>
        /// 鍵タグラベルの印刷
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        void PrintKeyTagLabel(string kaisyaCd, string tenpoCd, decimal rttCd);

        /// <summary>
        /// 業態コードに"？"または"?"が含まれているかチェック
        /// </summary>
        /// <param name="NoGyotai">業態コード</param>
        bool CheckContainQuestionMark(string NoGyotai);

        /// <summary>
        /// 予約に紐づく洗車Noを取得します。
        /// </summary>
        /// <param name="yoyakuCd">予約ID</param>
        decimal? GetNoWash(string yoyakuCd, string kaisyaCode, string tenpoCode);

        /// <summary>
        /// 受信ナンバーから ai21／i-CROP-J 両側の顧客コード一覧を取得する（ふりわけくんAPI 経由）
        /// 戻り値には客区分（"I"=ai客、"J"=J客）も含む
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="cdNorikusi">登録NO陸支コード</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>顧客コード／客区分のリスト（重複除去済）。0件のときは空リスト</returns>
        List<OkyakuCdInfo> GetOkyakuCdListByVehicleKey(
            string kaisyaCd,
            string cdNorikusi,
            string noSyasyuKb,
            string noGyotaiCd,
            string noSeiriNo);

        /// <summary>	
        /// 受信ナンバーの陸支名称から陸支コードを取得する（ふりわけくんAPI 経由）	
        /// </summary>	
        /// <param name="kaisyaCd">会社コード</param>	
        /// <param name="kjRikusim">登録NO陸支名称</param>	
        /// <returns>陸支コード（CD_RIKUSI）。該当なしの場合は空文字</returns>	
        string GetCdNorikusiByRikusimKj(string kaisyaCd, string kjRikusim);

    }
}
