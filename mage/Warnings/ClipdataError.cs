using System.Drawing;

namespace mage.Warnings;

public class ClipdataError : RuleError
{
    public ClipdataError(int x, int y, IClipdataRule rule, string message)
        : base(new Rectangle(x, y, 1, 1), rule, message) { }
}
