using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// スタッフデータ削除サービス
    /// </summary>
    class BC9L09908Service : BaseService<L0ServiceContext, L0DbAccessContext>, IBC9L09908Service
    {

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext">サービスコンテキスト</param>
        public BC9L09908Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// ai21の社員DBとおもてなしのスタッフマスタDBに同一のスタッフが存在する場合、スタッフマスタDBから該当のスタッフを削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public void DeleteDuplicatedStaff(string cdKaisya, string cdTenpo)
        {
            
            // 重複スタッフの取得
            List<DeleteStaffDTO> deleteStaff = this.DbContext.BC9L09908.GetDuplicatedStaff(cdKaisya, cdTenpo);

            // 削除対象が0件の場合
            if(deleteStaff.Count == 0)
            {
                return;
            }
            else
            {
                // スタッフの削除
                foreach(DeleteStaffDTO staff in deleteStaff){

                    this.DbContext.BC9L09908.DeleteStaff(staff.CdKaisya, staff.CdSyain);
                
                }
            
            }

        }

        /// <summary>
        /// ai21の社員DBとおもてなしのスタッフマスタDBの両方に存在せず、ダミーログインマスタDBかスタッフ付加DBに存在するスタッフを削除する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public void DeleteNotExistStaff(string cdKaisya, string cdTenpo)
        {
            // ai21の社員DBとおもてなしのスタッフマスタDBの両方に存在せず、ダミーログインマスタDBに存在するスタッフを取得
            List<BC9L09908DTO> deleteDateDummy = this.DbContext.BC9L09908.GetDeleteDummyLogin(cdKaisya, cdTenpo);

            // 削除対象が0件以外の場合
            if (deleteDateDummy.Count != 0)
            {
                // 該当データの削除
                foreach (BC9L09908DTO date in deleteDateDummy)
                {
                    // ダミーログインマスタ削除
                    this.DbContext.BC9L09908.DeleteDummyLogin(date.CdKaisya, date.CdSyain, date.CdTenpo);
                   
                }

            }

            // ai21の社員DBとおもてなしのスタッフマスタDBの両方に存在せず、スタッフ付加DBに存在するスタッフを取得
            List<BC9L09908DTO> deleteDateStaff = this.DbContext.BC9L09908.GetDeleteStaffAdd(cdKaisya, cdTenpo);

            // 削除対象が0件以外の場合
            if (deleteDateStaff.Count != 0)
            {
                // 該当データの削除
                foreach (BC9L09908DTO date in deleteDateStaff)
                {
                    // スタッフ付加削除
                    this.DbContext.BC9L09908.DeleteStaffAdd(date.CdKaisya, date.CdSyain, date.CdTenpo);
                }

            }

        }
    }
}
