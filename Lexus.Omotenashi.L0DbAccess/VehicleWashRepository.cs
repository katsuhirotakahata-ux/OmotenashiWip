using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class VehicleWashRepository : BaseRepository, IVehicleWashRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public VehicleWashRepository(L0DbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド

        #endregion

    }
}
