using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace DrakiaXYZ.SetSpeed
{
    [BepInPlugin("xyz.drakia.setspeed", "DrakiaXYZ-SetSpeed", "1.6.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class SetSpeedPlugin : BasePlugin
    {
        public override void Load()
        {
            Settings.Init(Config);

            // BasePlugin isn't a Unity component, so the key handling lives in its own
            AddComponent<SetSpeedComponent>();
        }
    }
}
