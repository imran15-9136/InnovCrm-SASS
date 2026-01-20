using Xunit;

namespace InnovCrm.EntityFrameworkCore;

[CollectionDefinition(InnovCrmTestConsts.CollectionDefinitionName)]
public class InnovCrmEntityFrameworkCoreCollection : ICollectionFixture<InnovCrmEntityFrameworkCoreFixture>
{

}
