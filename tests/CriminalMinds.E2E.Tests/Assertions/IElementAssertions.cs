namespace CriminalMinds.E2E.Tests.Assertions;

internal interface IElementAssertions
{
  Task IsVisibleAsync();
  Task IsHiddenAsync();
  Task HasTextAsync(string expectedText);
  Task HasAttributeAsync(string name, string expectedValue);
  Task IsLoadedImageAsync();
}
