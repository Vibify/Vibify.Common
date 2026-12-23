using Confluent.Kafka;

namespace Vibify.Common.Infrastructure.Features.Events.Models;

public record KafkaOptions(
	string ConnectionString,
	string Username,
	string Password,
	SecurityProtocol SecurityProtocol,
	SaslMechanism SaslMechanism) : IApplicationOptions
{
	public const string SectionName = "KafkaConfiguration";
}
