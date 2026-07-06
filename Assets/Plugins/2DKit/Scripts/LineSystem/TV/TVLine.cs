using System.Collections.Generic;
using UnityEngine;

namespace Kit.Lines
{
    [CreateAssetMenu(fileName = "TVLine", menuName = "GL/Lines/TVLine")]
    public class TVLine : Line
    {
        [SerializeField] private List<Sprite> _tvScreenSprites = new();
        public List<Sprite> TVScreenSprites => _tvScreenSprites;

        [SerializeField] private bool _isLooped;
        public bool IsLooped => _isLooped;
    }
}