namespace CriminalMinds.E2E.Tests.Affordances;

internal readonly record struct ElementPosition(float X, float Y, float Width, float Height)
{
  public float Right => X + Width;

  public float Bottom => Y + Height;
}
