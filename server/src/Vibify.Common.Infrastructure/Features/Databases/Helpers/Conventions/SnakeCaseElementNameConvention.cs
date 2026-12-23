using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;

namespace Vibify.Common.Infrastructure.Features.Databases.Helpers.Conventions;

public class SnakeCaseElementNameConvention : ConventionBase, IMemberMapConvention
{
	public void Apply(BsonMemberMap memberMap)
	{
		memberMap.SetElementName(memberMap.MemberName.ToSnakeCase());
	}
}

