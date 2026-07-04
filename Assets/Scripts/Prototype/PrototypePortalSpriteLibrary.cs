using UnityEngine;

namespace RatGame.Prototype
{
    public static class PrototypePortalSpriteLibrary
    {
        private static Sprite entrance;
        private static Sprite exit;

        public static Sprite Entrance => entrance != null ? entrance : entrance = Resources.Load<Sprite>("Portals/PortalEntrance");
        public static Sprite Exit => exit != null ? exit : exit = Resources.Load<Sprite>("Portals/PortalExit");
    }
}
