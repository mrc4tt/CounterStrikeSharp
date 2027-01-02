using System.Linq;
using System.Threading.Tasks;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using Xunit;

namespace NativeTestsPlugin;

public class EntityTests
{
    [Fact]
    public void FindEntityAndAccessSchemaMembers()
    {
        var world = Utilities.FindAllEntitiesByDesignerName<CWorld>("worldent").FirstOrDefault();

        Assert.NotNull(world);
        Assert.Equal("worldent", world.DesignerName);
        Assert.Equal((uint)0, world.Index);

        Assert.Multiple(() =>
        {
            Assert.Equal(0, world.AbsOrigin!.X);
            Assert.Equal(0, world.AbsOrigin.Y);
            Assert.Equal(0, world.AbsOrigin.Z);
        });
    }

    [Fact]
    public void GetGameRulesMatchesEntityWalk()
    {
        // A substring of the name, so this is a real walk of the entity list: the exact name
        // "cs_gamerules" is answered from the cache under test.
        var proxy = Utilities.FindAllEntitiesByDesignerName<CCSGameRulesProxy>("cs_gamerule").FirstOrDefault();
        Assert.NotNull(proxy);

        var cachedProxy = Utilities.GetGameRulesProxy();
        Assert.NotNull(cachedProxy);
        Assert.Equal(proxy.Handle, cachedProxy.Handle);
        Assert.Same(cachedProxy, Utilities.GetGameRulesProxy());

        var rules = Utilities.GetGameRules();
        Assert.NotNull(rules);
        Assert.Equal(proxy.GameRules!.Handle, rules.Handle);
        Assert.Same(rules, Utilities.GetGameRules());
    }

    [Fact]
    public void FindGameRulesByExactNameMatchesEntityWalk()
    {
        var walked = Utilities.FindAllEntitiesByDesignerName<CCSGameRulesProxy>("cs_gamerule").ToList();
        var byName = Utilities.FindAllEntitiesByDesignerName<CCSGameRulesProxy>("cs_gamerules").ToList();

        // The same entities as the walk, each time it is asked, and as fresh wrappers like the walk's.
        Assert.Single(walked);
        Assert.Single(byName);
        Assert.Equal(walked[0].Handle, byName[0].Handle);
        Assert.Equal(walked[0].GameRules!.Handle, byName[0].GameRules!.Handle);

        var again = Utilities.FindAllEntitiesByDesignerName<CCSGameRulesProxy>("cs_gamerules").First();
        Assert.Equal(byName[0].Handle, again.Handle);
        Assert.NotSame(byName[0], again);

        // Another wrapper type over the same entity, as the walk allows.
        var asEntity = Utilities.FindAllEntitiesByDesignerName<CBaseEntity>("cs_gamerules").First();
        Assert.Equal(byName[0].Handle, asEntity.Handle);
    }

    [Fact]
    public async Task HashCode_StaysTheSameAfterTheEntityIsRemoved()
    {
        var entity = Utilities.CreateEntityByName<CBaseModelEntity>("prop_dynamic")!;
        var set = new System.Collections.Generic.HashSet<CEntityInstance> { entity };
        var hash = entity.GetHashCode();

        entity.Remove();
        await Server.NextFrameAsync(() => { });
        await Server.NextFrameAsync(() => { });

        Assert.Equal(IntPtr.Zero, entity.Handle);
        Assert.Equal(hash, entity.GetHashCode());
        Assert.True(set.Remove(entity));
    }
}
