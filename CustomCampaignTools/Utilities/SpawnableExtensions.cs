using Il2CppSLZ.Marrow.Data;
using Il2CppSLZ.Marrow.Warehouse;

namespace CustomCampaignTools.Utilities;

public static class SpawnableExtensions
{
    public static Spawnable ToSpawnable(this SpawnableCrateReference crateRef, SpawnPolicyData policyData = null)
    {
        return new Spawnable()
        {
            crateRef = crateRef,
            policyData = policyData
        };
    }
}