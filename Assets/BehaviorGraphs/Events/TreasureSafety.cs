using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/TreasureSafety")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "TreasureSafety", message: "[Treasure] is being [attacked]", category: "Events", id: "9e6151644314e3cd45ff4ef3eb7b7b7f")]
public sealed partial class TreasureSafety : EventChannel<TreasureHealth, bool> { }

