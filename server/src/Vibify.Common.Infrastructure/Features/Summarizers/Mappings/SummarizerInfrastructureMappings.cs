using Microsoft.Extensions.AI;

using Vibify.Common.Domain.Features.ValueObjects.Models;

namespace Vibify.Common.Infrastructure.Features.Summarizers.Mappings;

public class SummarizerInfrastructureMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<ChatResponse, Summary>()
			.ConstructUsing(src => new(src.Text));
	}
}
