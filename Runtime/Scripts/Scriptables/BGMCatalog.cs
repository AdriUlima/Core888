using FMODUnity;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Adri888.Audio
{
    //[CreateAssetMenu(fileName = "BGMCatalog", menuName = "Scriptable Objects/BGMCatalog")]
    public abstract class BGMCatalog<BGMEnum> : ScriptableObject
        where BGMEnum : struct, Enum
    {
        public const string BGMCatalogPrefix = "BGMCatalog_";
        [SerializeField] public Dictionary<BGMEnum,EventReference> bgmDict;
    }
}