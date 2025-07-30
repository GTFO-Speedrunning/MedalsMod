using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MedalsMod.Data;
using Player;
using SNetwork;
using System;
using System.IO;
using Il2CppColGen = Il2CppSystem.Collections.Generic;

namespace MedalsMod.Patches;

internal enum NetworkMessageType
{
    MatchEndData,

}

[HarmonyPatch]
internal class Network
{

    private static readonly ushort repKey = 0xFFFA;

    private static uint GetMessageId(NetworkMessageType messageType)
    {
        return messageType switch
        {
            NetworkMessageType.MatchEndData => 1,
            _ => 0
        };
    }

    public static void SendMatchEndData(Time time)
    {
        if (!SNet.IsMaster)
            return;

        using var memoryStream = new MemoryStream();
        using var writer = new BinaryWriter(memoryStream);

        writer.Write(repKey);
        writer.Write(GetMessageId(NetworkMessageType.MatchEndData));
        writer.Write(time.stamp);

        var packet = memoryStream.ToArray();

        var channelType = SNet_ChannelType.SessionOrderCritical;
        SNet.GetSendSettings(ref channelType, out _, out var quality, out var channel);

        var playerList = new Il2CppColGen.List<SNet_Player>();
        foreach (var player in PlayerManager.PlayerAgentsInLevel)
        {
            if (player.Owner.IsBot) continue;
            if (player.Owner.Lookup == SNet.LocalPlayer.Lookup) continue;
            playerList.Add(player.Owner);
        }

        SNet.Core.SendBytes(packet, quality, channel, playerList);
    }

    [HarmonyPatch(typeof(SNet_Replication), nameof(SNet_Replication.RecieveBytes))]
    [HarmonyWrapSafe]
    [HarmonyPrefix]
    private static bool RecieveBytes_Prefix(Il2CppStructArray<byte> bytes, uint size, ulong messagerID)
    {
        if (size < 14)
            return true;

        if (SNet.Master == null)
            return true;
        
        if (messagerID != SNet.Master.Lookup)
            return true;
        
        byte[] bytesManaged = bytes;

        var repKeyMessage = BitConverter.ToUInt16(bytesManaged, 0);
        if (repKey != repKeyMessage)
            return true;
        
        var messageType = BitConverter.ToUInt32(bytesManaged, sizeof(ushort));
        if (messageType != GetMessageId(NetworkMessageType.MatchEndData))
            return true;

        var stamp = BitConverter.ToUInt64(bytesManaged, sizeof(ushort) + sizeof(uint));
        var time = new Time(stamp);

        TimeCollector.ReceivedTimeFromMaster(time);

        return false;
    }

}
