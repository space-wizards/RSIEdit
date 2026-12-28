using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Editor.Models.RSI;
using Editor.ViewModels;
using NUnit.Framework;
using SpaceWizards.RsiLib.RSI;

namespace Test.Tests;

[TestFixture]
public sealed class DuplicateNamesTest : AvaloniaTest
{
    [Test]
    [TestCase(new[] { "a", "b", "ab" }, new string[0])]
    [TestCase(new[] { "a", "b", "a", "a", "B" }, new[] { "a", "b" })]
    public async Task GetDuplicateNames(string[] names, string[] expected)
    {
        await Post(() =>
        {
            var states = new List<RsiState>(names.Select(n => new RsiState { Name = n }));
            var vm = new RsiItemViewModel("test", new RsiItem(new Rsi(states: states)));
            Assert.That(vm.GetDuplicateNames(), Is.EqualTo(expected));
        });
    }
}
