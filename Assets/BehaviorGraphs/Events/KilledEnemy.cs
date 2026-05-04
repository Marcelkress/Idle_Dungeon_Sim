using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/KilledEnemy")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "KilledEnemy", message: "Agent has killed Enemy", category: "Events", id: "bb08520010b9a4237a7a2da60f06d5d1")]
public sealed partial class KilledEnemy : EventChannel { }

