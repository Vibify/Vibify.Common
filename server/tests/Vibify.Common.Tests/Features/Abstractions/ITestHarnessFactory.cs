using MassTransit.Testing;

namespace Vibify.Common.Tests.Features.Abstractions;

public interface ITestHarnessFactory
{
	public ITestHarness Create();
}
