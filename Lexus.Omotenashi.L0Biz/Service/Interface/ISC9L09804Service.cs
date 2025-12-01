using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.Service.Interface
{
    /// <summary>
    /// SC9L09804_スタッフ登録画面サービス
    /// </summary>
    public interface ISC9L09804Service
    {
        /// <summary>
        /// 役職情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>役職情報リスト</returns>
        List<SC9L09804PostInformation> GetPostInformationList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 社員情報リスト取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>社員情報リスト</returns>
        List<SC9L09804StaffInformation> GetStaffInformationList(string cdKaisya, string cdTenpo);

        /// <summary>
        /// 社員情報取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>社員情報</returns>
        SC9L09804StaffInformation GetStaffInformation(string cdKaisya, string cdTenpo, string cdSyain);

        /// <summary>
        /// 別店舗での登録有無チェック
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>true:別店舗での登録有、false:別店舗での登録無</returns>
        bool CheckStaffOfTenpo(string cdKaisya, string cdTenpo, string cdSyain);

        /// <summary>
        /// スタッフ情報を各種マスタより削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="staffInfoList">削除対象のスタッフ情報リスト</param>
        void DeleteStaffInfo(string cdKaisya, string cdTenpo, string cdHanbaiten, List<SC9L09804StaffInformation> staffInfoList);

        /// <summary>
        /// スタッフ情報を各種マスタへ作成/更新する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdHanbaiten">販売店コード</param>
        /// <param name="staffInfoList">作成/更新対象のスタッフ情報リスト</param>
        void CreateAndUpdateStaffInfo(string cdKaisya, string cdTenpo, string cdHanbaiten, List<SC9L09804StaffInformation> staffInfoList);

        /// <summary>
        /// スタッフ名表示変更
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="settingValue">スタッフ役職表示区分</param>
        //void UpdateStaffInformation(string cdKaisya, string cdTenpo,string settingValue);
    }
}
