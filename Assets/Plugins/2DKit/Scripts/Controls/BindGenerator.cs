using System.Collections.Generic;

namespace Kit.Controls
{
    public static class BindGenerator
    {
        public static BaseBind Random(List<BaseBind> baseBinds)
        {
            return baseBinds[UnityEngine.Random.Range(0, baseBinds.Count)];
        }
        
        public static Bind Random(List<KeyboardAndMouseBindKey> keyboardAndMouseBindKeys, List<GamepadBindKey> gamepadBindKeys)
        {
            return new Bind(keyboardAndMouseBindKeys[UnityEngine.Random.Range(0, keyboardAndMouseBindKeys.Count)], 
                gamepadBindKeys[UnityEngine.Random.Range(0, gamepadBindKeys.Count)]);
        }
    }
}