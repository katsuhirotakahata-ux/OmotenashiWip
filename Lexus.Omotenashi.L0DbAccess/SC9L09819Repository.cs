using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// インカム通知設定リポジトリ
    /// </summary>
    class SC9L09819Repository : BaseRepository, ISC9L09819Repository
    {
        public SC9L09819Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// インカム通知設定を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <returns></returns>
        public List<SC9L09819DTO> GetIncomeMaster(string cdKaisya, string cdTenpo, string ltcFlg)
        {
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine(" SELECT                                      ");
                sb.AppendLine("     CD_INCOME,                              ");
                sb.AppendLine("     MJ_TEXT,                                ");
                sb.AppendLine("     MJ_SIYO,                                ");
                sb.AppendLine("     CHIME,                                  ");
                if (!(String.IsNullOrEmpty(ltcFlg))) {
                    sb.AppendLine("     CHIME_LTC,                          ");
                }
                sb.AppendLine("     NOTICE_TEXT                            ");
                sb.AppendLine(" FROM                                        ");
                sb.AppendLine("     TVWL041M L041M                          ");
                sb.AppendLine(" WHERE                                       ");
                sb.AppendLine("     L041M.CD_HANBAITEN = :CD_HANBAITEN            ");
                sb.AppendLine("     AND L041M.CD_KAISYA = :CD_KAISYA            ");
                sb.AppendLine("     AND L041M.CD_TENPO = :CD_TENPO          ");
                sb.AppendLine(" ORDER BY                                    ");
                sb.AppendLine("     L041M.CD_INCOME                         ");

                DbCommand cmd = this.Connection.CreateCommand();
                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                // 実行
                this.Fill(dt, cmd);

                List<SC9L09819DTO> list = new List<SC9L09819DTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);

                return list;
            }
        }

        /// <summary>
        /// インカム通知設定更新
        /// <summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdIncome">インカム通知コード</param>
        /// <param name="mjSiyo">使用フラグ</param>
        /// <param name="chime">チャイム</param>
        /// <param name="chimeLtc">LTCチャイム</param>
        /// <param name="noticeText">読上げテキスト</param>
        /// <param name="cdKsnkino">データ更新アプリID</param>
        /// <param name="ltcFlg">LTCフラグ</param>
        /// <returns></returns>
        public void UpdateIncomeMaster(string cdKaisya, string cdTenpo, string cdIncome,
                                         string mjSiyo, string chime, string chimeLtc,
                                         string noticeText, string cdKsnkino, string ltcFlg)
        {
            using (var dt = new DataTable())
            {
                // SQL構築
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("	UPDATE										");
                sb.AppendLine("     TVWL041M L041M							");
                sb.AppendLine("	SET											");
                sb.AppendLine("     L041M.MJ_SIYO = :MJ_SIYO,				");
                sb.AppendLine("     L041M.CHIME = :CHIME,		            ");
                sb.AppendLine("     L041M.CHIME_LTC = :CHIME_LTC,			");
                sb.AppendLine("     L041M.NOTICE_TEXT = :NOTICE_TEXT,		");
                sb.AppendLine("     L041M.CD_KSNSYA = :CD_KSNSYA,			");
                sb.AppendLine("     L041M.CD_KSNKINO = :CD_KSNKINO,			");
                sb.AppendLine("     L041M.DT_KOSIN = SYSDATE                ");
                sb.AppendLine(" WHERE										");
                sb.AppendLine("     L041M.CD_HANBAITEN = :CD_HANBAITEN			");
                sb.AppendLine("     AND L041M.CD_KAISYA = :CD_KAISYA			");
                sb.AppendLine("     AND L041M.CD_TENPO = :CD_TENPO			");
                sb.AppendLine("     AND L041M.CD_INCOME = :CD_INCOME		");

                DbCommand cmd = this.Connection.CreateCommand();
                cmd.CommandText = sb.ToString();
                cmd.Add(":MJ_SIYO", mjSiyo);
                cmd.Add(":CHIME", chime);
                if (!(String.IsNullOrEmpty(ltcFlg))) {
                    cmd.Add(":CHIME_LTC", chimeLtc);
                } else {
                    cmd.Add(":CHIME_LTC", "");
                }
                cmd.Add(":NOTICE_TEXT", noticeText);
                cmd.Add(":CD_KSNSYA", this.UserId);
                cmd.Add(":CD_KSNKINO", cdKsnkino);
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);
                cmd.Add(":CD_INCOME", cdIncome);

                // 実行
                this.Fill(dt, cmd);
            }
        }
    }
}
