using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pitch_vn_be_dotnet.Models.MasterData;
using pitch_vn_be_dotnet.Services.MasterDataService;

namespace pitch_vn_be_dotnet.Controllers.MasterData
{
    [Route("api/v1/[controller]")]
    public class PositionGroupsController : BaseMasterDataController<PositionGroup>
    {
        public PositionGroupsController(IMasterDataService<PositionGroup> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class PositionsController : BaseMasterDataController<Position>
    {
        public PositionsController(IMasterDataService<Position> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class FootsController : BaseMasterDataController<Foot>
    {
        public FootsController(IMasterDataService<Foot> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class RanksController : BaseMasterDataController<Rank>
    {
        public RanksController(IMasterDataService<Rank> service) : base(service) { }

        /// <summary>Khách chưa đăng nhập vẫn xem được hạng của tác giả bài viết.</summary>
        [AllowAnonymous]
        public override Task<ActionResult<IEnumerable<Rank>>> GetAll([FromQuery] bool includeInactive = false) =>
            base.GetAll(includeInactive);
    }

    [Route("api/v1/[controller]")]
    public class PitchTypesController : BaseMasterDataController<PitchType>
    {
        public PitchTypesController(IMasterDataService<PitchType> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class FacilitiesController : BaseMasterDataController<Facility>
    {
        public FacilitiesController(IMasterDataService<Facility> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class PaymentMethodsController : BaseMasterDataController<PaymentMethod>
    {
        public PaymentMethodsController(IMasterDataService<PaymentMethod> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class ChallengeTypesController : BaseMasterDataController<ChallengeType>
    {
        public ChallengeTypesController(IMasterDataService<ChallengeType> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class ChallengeIndividualSubtypesController : BaseMasterDataController<ChallengeIndividualSubtype>
    {
        public ChallengeIndividualSubtypesController(IMasterDataService<ChallengeIndividualSubtype> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class ChallengeFormatsController : BaseMasterDataController<ChallengeFormat>
    {
        public ChallengeFormatsController(IMasterDataService<ChallengeFormat> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class ChallengeFeeSplitsController : BaseMasterDataController<ChallengeFeeSplit>
    {
        public ChallengeFeeSplitsController(IMasterDataService<ChallengeFeeSplit> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class PostTypesController : BaseMasterDataController<PostType>
    {
        public PostTypesController(IMasterDataService<PostType> service) : base(service) { }
    }

    [Route("api/v1/[controller]")]
    public class TournamentFormatsController : BaseMasterDataController<TournamentFormat>
    {
        public TournamentFormatsController(IMasterDataService<TournamentFormat> service) : base(service) { }
    }
}
