using System;
using System.Threading.Tasks;
using Soenneker.Figma.Runners.OpenApiClient.Utils;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Figma.Runners.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FigmaOpenApiClientRunnerTests : HostedUnitTest
{
    public FigmaOpenApiClientRunnerTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task Normalization_preserves_indentation_and_final_newline()
    {
        const string yaml = "description: |\r\n   \n  a line  \r\t\u2028  another line\n";
        string expected = string.Join(Environment.NewLine, "description: |", "", "  a line  ", "", "  another line", "");
        await Assert.That(FileOperationsUtil.NormalizeYaml(yaml)).IsEqualTo(expected);
    }

    [Test]
    public async Task Normalized_text_is_reused()
    {
        string yaml = "paths:" + Environment.NewLine + "  /example: {}";
        await Assert.That(ReferenceEquals(yaml, FileOperationsUtil.NormalizeYaml(yaml))).IsTrue();
    }
}
