namespace CriminalMinds.E2E.Tests.Affordances;

internal sealed class UiElement : ITypeable, IClickable, ISelectable
{
  public string Selector { get; }

  private UiElement(string selector)
  {
    Selector = selector;
  }

  public static UiElement From(string selector)
  {
    return new(selector);
  }
}
