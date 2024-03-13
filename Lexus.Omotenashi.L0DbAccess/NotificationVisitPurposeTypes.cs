using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// 来店目的タイプ
    /// </summary>
    public enum NotificationVisitPurposeTypes
    {

        /// <summary>
        /// 来店目的にサービス(SMB)を含んでいる
        /// </summary>
        IncludeSmbService = 1,

        /// <summary>
        /// 来店目的にサービス(SMB)を含んでおらず、洗車を含んでいる
        /// </summary>
        ExclusionSmbServiceIncludeWash = 2,

        /// <summary>
        /// 来店目的に来店目的にサービス(SMB)と洗車を含んでいない
        /// </summary>
        ExclusionSmbServiceWash = 3,

    }
}
