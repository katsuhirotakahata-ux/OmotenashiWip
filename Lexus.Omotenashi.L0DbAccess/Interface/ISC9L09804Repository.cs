using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0DbAccess.Interface
{
    /// <summary>
    /// SC9L09804_スタッフ登録データアクセスのインターフェース
    /// </summary>
    public interface ISC9L09804Repository
    {
        /// <summary>
        /// 役職マスタより役職情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>役職情報</returns>
        DataTable GetPostInfo(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 社員情報リストを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>社員情報リスト</returns>
        DataTable GetStaffList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 社員情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>社員情報</returns>
        DataTable GetStaffInfo(string cdKaisya, string cdTenpo, string cdSyain);

        /// <summary>
        /// ダミーログインマスタより社員情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <returns>社員情報</returns>
        DataTable GetDummyLoginMaster(string cdKaisya, string cdSyain);

        /// <summary>
        /// ダミーログインマスタの削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteDummyLoginMaster(string cdKaisya, string cdTenpo, string cdSyain);

        /// <summary>
        /// スタッフマスタの削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteStaffMaster(string cdKaisya, string cdTenpo, string cdSyain);

        /// <summary>
        /// スタッフ付加の削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteStaffAdditionalMaster(string cdKaisya, string cdTenpo, string cdSyain);

        /// <summary>
        /// スタッフスケジュールの削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
       int DeleteStaffScheduleMaster(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain);

        /// <summary>
        /// ダミーログインマスタの作成/更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <param name="kjSyainmei">社員名</param>
        /// <param name="mjPassWord">パスワード</param>
        /// <returns>処理結果件数</returns>
        int CreateAndUpdateDummyLoginMaster(string cdKaisya, string cdTenpo, string cdHanbaiten, string mjPassWord, string cdSyain, string kjSyainmei);

        /// <summary>
        /// スタッフ付加の作成/更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <param name="kjSyainmei">社員名</param>
        /// <param name="cdYakusyoku">役職コード</param>
        /// <param name="mjMail">メールアドレス</param>
        /// <param name="noGroup">グループID</param>
        /// <param name="noDispodr">表示順</param>
        /// <returns>処理結果件数</returns>
        int CreateAndUpdateStaffAdditionalMaster(string cdKaisya, string cdTenpo, string cdSyain, string kjSyainmei, string cdYakusyoku, string mjMail, string noGroup, string noDispodr);

        /// <summary>
        /// スタッフマスタの作成/更新
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <param name="kjSyainmei">社員名</param>
        /// <returns>処理結果件数</returns>
        int CreateAndUpdateStaffMaster(string cdKaisya, string cdTenpo, string cdSyain, string kjSyainmei);

        /// <summary>
        /// スタッフマスタViewより社員情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員番号</param>
        /// <returns>社員情報</returns>
        DataTable GetSyainDb(string cdKaisya, string cdTenpo, string cdSyain);

        /// <summary>
        /// スタッフ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>スタッフ情報リスト</returns>
        List<StaffViewDTO> GetStaffViewList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// スタッフ名表示を変更
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <param name="syainseiYaku">担当営業</param>
        //int UpdateStaffInfo();

        /// <summary>
        /// AppleWatch顧客詳細並び順マスタの削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteCustomerDetailAppleWatchMaster(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain);

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択の削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteGateCameraWatchDisplaySelection(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain);

        /// <summary>
        /// 店内エリア別ウォッチ表示選択の削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteInStoreAreaWatchDisplaySelection(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain);

        /// <summary>
        /// 作業通知別ウォッチ表示選択の削除
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>処理結果件数</returns>
        int DeleteWorkNotificationWatchDisplaySelection(string cdKaisya, string cdTenpo, string cdHanbaiten, string cdSyain);
    }
}
