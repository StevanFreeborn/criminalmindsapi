using CriminalMinds.E2E.Tests.Affordances;
using CriminalMinds.E2E.Tests.Assertions;

namespace CriminalMinds.E2E.Tests.Abilities;

internal interface IBrowseTheWeb : IAbility
{
  Task<int> NavigateToAsync(INavigable destination);
  Task ClickAsync(IClickable target);
  Task TypeAsync(ITypeable target, string text);
  Task SelectAsync(ISelectable target, string value);
  Task DelayResponsesAsync(string urlContains, TimeSpan delay);
  Task<ElementPosition> PositionOfAsync(IPerceptible target);
  IElementAssertions Check(IPerceptible target);
  IPageAssertions CheckPage();
}
