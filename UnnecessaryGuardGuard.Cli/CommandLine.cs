using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Parses the arguments of <c>ugg</c> and runs the command (spec section 10).</summary>
    internal static class CommandLine
    {
        /// <summary>Exit code: the command ran and found nothing wrong.</summary>
        public const int Success = 0;

        /// <summary>Exit code: findings, or a check failed.</summary>
        public const int Findings = 1;

        /// <summary>Exit code: the arguments are wrong.</summary>
        public const int UsageError = 2;

        public const string Usage = "usage: ugg report <solution|project> [--inject] | ugg report <solution|project> --sites [--diff <earlier listing>]";

        /// <summary>Reads the arguments. Null when they are not exactly a known command and one path.</summary>
        public static ParsedCommand? Parse(string[] args)
        {
            if (args.Length >= 3 && string.Equals(args[0], "report", StringComparison.Ordinal) && string.Equals(args[2], "--sites", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(args[1]))
            {
                if (args.Length == 3)
                {
                    return new ParsedCommand(CommandKind.Report, args[1], Sites: true);
                }

                return args.Length == 5 && string.Equals(args[3], "--diff", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(args[4])
                    ? new ParsedCommand(CommandKind.Report, args[1], Sites: true, DiffPath: args[4])
                    : null;
            }

            if (args.Length == 3 && string.Equals(args[0], "report", StringComparison.Ordinal) && string.Equals(args[2], "--inject", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(args[1]))
            {
                return new ParsedCommand(CommandKind.Report, args[1], Inject: true);
            }

            if (args.Length != 2 || string.IsNullOrWhiteSpace(args[1]))
            {
                return null;
            }

            return string.Equals(args[0], "report", StringComparison.Ordinal) ? new ParsedCommand(CommandKind.Report, args[1]) : null;
        }

        /// <summary>Runs the command named by the arguments and returns the exit code.</summary>
        public static async Task<int> RunAsync(string[] args, TextWriter output, TextWriter error, IToolServices services, CancellationToken cancellationToken)
        {
            var command = Parse(args);
            if (command is null)
            {
                await error.WriteLineAsync(Usage).ConfigureAwait(false);
                return UsageError;
            }

            return command.Sites
                ? await services.SitesAsync(command.Path, command.DiffPath, output, error, cancellationToken).ConfigureAwait(false)
                : await services.ReportAsync(command.Path, command.Inject, output, error, cancellationToken).ConfigureAwait(false);
        }
    }
}
