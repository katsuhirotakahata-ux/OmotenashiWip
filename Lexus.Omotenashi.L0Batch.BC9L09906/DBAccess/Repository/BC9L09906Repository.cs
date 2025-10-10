using Lexus.Omotenashi.BC9L09906Common.DbUtil;
using Lexus.Omotenashi.BC9L09906Common.Util;
using Lexus.Omotenashi.BC9L09906DBAccess.DTO;
using Lexus.Omotenashi.BC9L09906DBAccess.Interface;
using Lexus.Omotenashi.BC9L09906DBAccess.Repository;
using System.Data;
using System.Data.Common;
using TVWL041TConst = Lexus.Omotenashi.BC9L09906Common.Constant.L0Constant.TVWL041TConst;

namespace Lexus.Omotenashi.BC9L09906DBAccess
{
    public partial class BC9L09906DbAccessContext : BaseDbAccessContext
    {
        private IBC9L09906Repository _BC9L09906Repository = null;
        public IBC9L09906Repository BC9L09906Repository
        {
            get { return _BC9L09906Repository ?? (_BC9L09906Repository = new BC9L09906Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.BC9L09906DBAccess.Repository
{
    public class BC9L09906Repository : BC9L09906BaseRepository, IBC9L09906Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public BC9L09906Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 会社コードDB取得
        /// </summary>
        public void SelectKaisyaCodeDB()
        {
            LogUtil.InfoOutProcessStart("会社コードDB取得");

            string sql =
                @"-- ai21会社コードDB取得
                SELECT 1
                FROM TBV0200M
                WHERE CD_HANBAITEN = :CD_HANBAITEN
                  AND ROWNUM = 1
            ";
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                DataTable dt = new DataTable();
                cmd.CommandText = sql;
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                this.ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// ai21運用情報データ取得
        /// </summary>
        /// <returns></returns>
        public BC9L09906TVWL041TDTO GetAi21Unyo()
        {
            LogUtil.InfoOutProcessStart("ai21運用情報データ取得");

            string sql =
                @"-- ai21運用情報データ取得
                SELECT
                      FL_ONLN_FAIL
                    , DT_KEKKA_KOSIN
                FROM TVWL041T
                WHERE CD_HANBAITEN = :CD_HANBAITEN
                AND KB_SYSTEM = :KB_SYSTEM
            ";

            DataTable dt = new DataTable();
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sql;

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":KB_SYSTEM", TVWL041TConst.KB_SYSTEM_AI21);

                this.Fill(dt, cmd);
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }
            BC9L09906TVWL041TDTO dto = new BC9L09906TVWL041TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// ai21運用情報データ更新
        /// </summary>
        /// <param name="flOnlnFail"></param>
        public void UpdateAi21Unyo(string flOnlnFail)
        {
            LogUtil.InfoOutProcessStart("ai21運用情報データ更新");

            string sql =
                @"-- おもてなしai21運用情報データ更新
                UPDATE TVWL041T
                SET   FL_ONLN_FAIL    = :FL_ONLN_FAIL
                    , DT_KEKKA_KOSIN  = SYSTIMESTAMP
                    , DT_KOSIN        = SYSTIMESTAMP
                    , CD_KSNSYA       = :CD_KSNKINO
                    , CD_KSNKINO      = :CD_KSNKINO
                WHERE CD_HANBAITEN = :CD_HANBAITEN
                AND   KB_SYSTEM = :KB_SYSTEM
            ";

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.Add(":FL_ONLN_FAIL", flOnlnFail);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":KB_SYSTEM", TVWL041TConst.KB_SYSTEM_AI21);

                this.ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// ai21運用情報データ追加
        /// </summary>
        /// <param name="flOnlnFail"></param>
        public void InsertAi21Unyo(string flOnlnFail)
        {
            LogUtil.InfoOutProcessStart("ai21運用情報データ追加");

            string sql =
                @"-- おもてなしai21運用情報データ追加
                INSERT INTO TVWL041T (
                      CD_HANBAITEN
                    , KB_SYSTEM
                    , FL_ONLN_FAIL
                    , DT_KEKKA_KOSIN
                    , DT_SAKUSEI
                    , DT_KOSIN
                    , CD_SKSISYA
                    , CD_KSNSYA
                    , CD_SKSIKINO
                    , CD_KSNKINO
                ) VALUES (
                      :CD_HANBAITEN
                    , :KB_SYSTEM
                    , :FL_ONLN_FAIL
                    , SYSTIMESTAMP
                    , SYSTIMESTAMP
                    , SYSTIMESTAMP
                    , :CD_KSNKINO
                    , :CD_KSNKINO
                    , :CD_KSNKINO
                    , :CD_KSNKINO
                )
            ";

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText = sql;

                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":FL_ONLN_FAIL", flOnlnFail);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":KB_SYSTEM", TVWL041TConst.KB_SYSTEM_AI21);

                ExecuteNonQuery(cmd);
            }
        }
    }
}
