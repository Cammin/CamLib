#if MOREMOUNTAINS_CORGIENGINE

using MoreMountains.CorgiEngine;

namespace CamLib
{
    
    public static class ExtensionsCharacter 
    {
        public static bool IsPlayer(this Character character) => character.CharacterType == Character.CharacterTypes.Player;
        public static bool IsDead(this Character character) => character.ConditionState.CurrentState == CharacterStates.CharacterConditions.Dead;
        
    }
}

#endif
