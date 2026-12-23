using System;
using System.Collections.Generic;
using UnityEngine;

namespace Configs
{
    [Serializable]
    public class Surface
    {
        public string surfaceType;
        public float frictioness;
    }

    public class EnviornmentSettings : MonoBehaviour
    {
        [SerializeField] private List<Surface> systemSurfaces;
    }
}