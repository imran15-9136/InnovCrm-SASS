using InnovCrm.Samples;
using Xunit;

namespace InnovCrm.EntityFrameworkCore.Applications;

[Collection(InnovCrmTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<InnovCrmEntityFrameworkCoreTestModule>
{

}
