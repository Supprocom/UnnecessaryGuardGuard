using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    public sealed class NarrowingMatrixDump
    {
        [Fact]
        public async Task DumpAsync()
        {
            var text = new StringBuilder();
            foreach (var route in NarrowingMatrix.RouteNames)
            {
                foreach (var id in new[] { "UGG3101", "UGG3103" })
                {
                    foreach (var locked in new[] { false, true })
                    {
                        text.AppendLine(route + "\t" + id + "\t" + (locked ? "locked" : "unlocked") + "\t" + await NarrowingMatrix.OutcomeAsync(route, id, locked).ConfigureAwait(true));
                    }
                }
            }

            await System.IO.File.WriteAllTextAsync("/var/lib/pam-tmp/1003/claude-1003/-home-claude-UnnecessaryGuardGuard/c45efd07-39e8-4b0c-ac74-cc2f3c329b77/scratchpad/matrix.tsv", text.ToString());
        }
    }
}
