using Faktor.ApiLoader;
using Faktor.ApiLoader.Model;
using hw.DebugFormatter;
using hw.Helper;

namespace Faktor;

[PublicAPI]
static class Program
{
    static void Main(string[] args)
    {
        "prototype-api.json".ToSmbFile().String = "https://lua-api.factorio.com/latest/prototype-api.json".UrlString;
        "runtime-api.json".ToSmbFile().String = "https://lua-api.factorio.com/latest/runtime-api.json".UrlString;
        //true.ConditionalBreak();
        var prototypes = "prototype-api.json".ToSmbFile().String !.Dejsonize<PrototypeApiRoot>();
        var runtime = "runtime-api.json".ToSmbFile().String!.Dejsonize<RuntimeApiRoot>();
        true.ConditionalBreak();
    }
}