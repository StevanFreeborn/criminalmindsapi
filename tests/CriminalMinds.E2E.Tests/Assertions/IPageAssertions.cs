using CriminalMinds.E2E.Tests.Affordances;

namespace CriminalMinds.E2E.Tests.Assertions;

internal interface IPageAssertions
{
  Task HasTitleAsync(string expectedTitle);
  Task HasUrlAsync(INavigable expectedDestination);
  void HasNoErrors();
}
