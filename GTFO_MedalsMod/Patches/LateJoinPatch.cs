using HarmonyLib;
using MedalsMod.Data;
using SNetwork;

namespace MedalsMod.Patches;

[HarmonyPatch]
internal class LateJoinPatch
{

    [HarmonyPatch(typeof(SNet_Capture), nameof(SNet_Capture.OnReceiveBufferCompletion))]
    [HarmonyPrefix]
    private static void OnReceiveBufferCompletionPatch(pBufferCompletion completion)
    {
        if (completion.type != eBufferType.DropIn)
        {
            return;
        }

        ulong millisecondsPassed = (ulong)(completion.data.progressionTime * 1000);
        TimeCollector.UpdateLateJoin(new(millisecondsPassed));
    }

}
