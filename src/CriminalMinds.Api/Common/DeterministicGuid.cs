using System.Security.Cryptography;
using System.Text;

namespace CriminalMinds.Api.Common;

internal static class DeterministicGuid
{
  private const string Namespace = "criminalmindsapi";

  public static Guid From(string name)
  {
    var input = Encoding.UTF8.GetBytes($"{Namespace}:{name}");
    var hash = SHA1.HashData(input);
    var bytes = hash[..16];

    bytes[7] = (byte)((bytes[7] & 0x0F) | 0x50);
    bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80);

    return new Guid(bytes);
  }
}
