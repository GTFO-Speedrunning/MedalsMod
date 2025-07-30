using System.Collections.Generic;
using MedalsMod.Data;
using UnityEngine;

namespace MedalsMod.GameObj.Prefabs;

partial class HintPopupPrefab
{
    // Layout ideas:
    // 4 Square (0 images)
    // 3 Square (1 image) image in one of the corners
    // 3 Pillars (0,2,3 images) images top/bottom of text
    // 2 Pillars (0,2 images) images top/bottom of text
    // 2 Rows (1 image) image right side big
    // 1 Square (0,1,2,3 images)
    // 1 Centered ?
    
    private enum LayoutType
    {
        SquareFour,
        List
    }
    
    // Content-Height is 560
    private static readonly Dictionary<LayoutType, Layout> Layouts = new()
    {
        { LayoutType.SquareFour, new Layout()
        {
            A = new Layout.Entry()
            {
                Position = new Vector3(-620f, 280f, 0f),
                LocalTextPosition = new Vector3(-100, -55f, 0f),
                SizeDelta = new Vector2(115f, 37.5f)
            },
            B = new Layout.Entry()
            {
                Position = new Vector3(-620f, -60f, 0f),
                LocalTextPosition = new Vector3(-100, -55f, 0f),
                SizeDelta = new Vector2(115f, 37.5f)
            },
            C = new Layout.Entry()
            {
                Position = new Vector3(120f, 280f, 0f),
                LocalTextPosition = new Vector3(-100, -55f, 0f),
                SizeDelta = new Vector2(115f, 37.5f)
            },
            D = new Layout.Entry()
            {
                Position = new Vector3(120f, -60f, 0f),
                LocalTextPosition = new Vector3(-100, -55f, 0f),
                SizeDelta = new Vector2(115f, 37.5f)
            },
        }},
        { LayoutType.List, new Layout()
        {
            A = new Layout.Entry()
            {
                Position = new Vector3(-620f, 280f, 0f),
                LocalTextPosition = new Vector3(200f, 30f, 0f),
                SizeDelta = new Vector2(172.5f, 18.75f)
            },
            B = new Layout.Entry()
            {
                Position = new Vector3(-620f, 90f, 0f),
                LocalTextPosition = new Vector3(200f, 30f, 0f),
                SizeDelta = new Vector2(172.5f, 18.75f)
            },
            C = new Layout.Entry()
            {
                Position = new Vector3(-620f, -100f, 0f),
                LocalTextPosition = new Vector3(200f, 30f, 0f),
                SizeDelta = new Vector2(172.5f, 18.75f)
            },
            D = new Layout.Entry()
            {
                Position = new Vector3(-620f, -290f, 0f),
                LocalTextPosition = new Vector3(200f, 30f, 0f),
                SizeDelta = new Vector2(172.5f, 18.75f)
            },
        }}
    };

    private class Layout
    {
        internal Entry A { get; init; }
        internal Entry B { get; init; }
        internal Entry C { get; init; }
        internal Entry D { get; init; }
        
        internal class Entry
        {
            public Vector3 Position { get; init; }
            public Vector3 LocalTextPosition { get; init; }
            public Vector2 SizeDelta { get; init; }
        }

        public Entry Get(Medal medal)
        {
            return medal switch
            {
                Medal.Bronze => D,
                Medal.Silver => C,
                Medal.Gold => B,
                _ => A,
            };
        }
    }
}