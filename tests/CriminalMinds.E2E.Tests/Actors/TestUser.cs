using CriminalMinds.E2E.Tests.Abilities;

namespace CriminalMinds.E2E.Tests.Actors;

internal sealed class TestUser : IActor
{
  private readonly Dictionary<Type, IAbility> _abilities = [];

  private TestUser(params IEnumerable<IAbility> abilities)
  {
    foreach (var ability in abilities)
    {
      var concreteType = ability.GetType();
      var interfaces = concreteType.GetInterfaces();
      var targetInterface = interfaces.FirstOrDefault(
        static i => typeof(IAbility).IsAssignableFrom(i) && i != typeof(IAbility)
      );
      var registrationType = targetInterface ?? concreteType;

      _abilities[registrationType] = ability;
    }
  }

  public static TestUser WhoCan(params IAbility[] abilities)
  {
    return new(abilities);
  }

  public TAbility UsesAbility<TAbility>() where TAbility : IAbility
  {
    if (_abilities.TryGetValue(typeof(TAbility), out var ability))
    {
      return (TAbility)ability;
    }

    throw new InvalidOperationException($"Actor does not have the ability of type {typeof(TAbility).Name}");
  }
}
