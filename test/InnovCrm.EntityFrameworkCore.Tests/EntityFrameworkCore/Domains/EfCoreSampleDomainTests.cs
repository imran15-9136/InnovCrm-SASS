using InnovCrm.Samples;
using Xunit;

namespace InnovCrm.EntityFrameworkCore.Domains;

[Collection(InnovCrmTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<InnovCrmEntityFrameworkCoreTestModule>
{

}
