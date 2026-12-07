using CriminalMinds.E2E.Tests.Abilities;

namespace CriminalMinds.E2E.Tests.Actors;

public interface IActor
{
  TAbility UsesAbility<TAbility>() where TAbility : IAbility;
}
