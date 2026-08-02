using BepInEx;
using BepInEx.Configuration;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace DrakiaXYZ.SetSpeed
{
    [BepInPlugin("xyz.drakia.setspeed", "DrakiaXYZ-SetSpeed", "1.5.0")]
    [BepInDependency("com.SPT.core", "4.1.0")]
    public class SetSpeedPlugin : BaseUnityPlugin
    {
        public void Awake()
        {
            Settings.Init(Config);
        }

        public void Update()
        {
            if (!IsGameActive)
            {
                return;
            }

            if (IsKeyPressed(Settings.SetSpeed1Key.Value))
            {
                SetPlayerSpeed(Settings.Speed1.Value);   
            }
            if (IsKeyPressed(Settings.SetSpeed2Key.Value))
            {
                SetPlayerSpeed(Settings.Speed2.Value);
            }
            if (IsKeyPressed(Settings.SetSpeed3Key.Value))
            {
                SetPlayerSpeed(Settings.Speed3.Value);
            }
            if (IsKeyPressed(Settings.SetSpeed4Key.Value))
            {
                SetPlayerSpeed(Settings.Speed4.Value);
            }
            if (IsKeyPressed(Settings.SetSpeed5Key.Value))
            {
                SetPlayerSpeed(Settings.Speed5.Value);
            }
        }

        private bool IsGameActive => Singleton<IBotGame>.Instantiated;

        private void SetPlayerSpeed(int speed)
        {
            Player mainPlayer = Singleton<GameWorld>.Instance.MainPlayer;
            var currentManagedState = mainPlayer.CurrentManagedState;
            var movementContext = currentManagedState.MovementContext;

            // Make a range of 0 - MaxSpeed
            float maxSpeed = movementContext.MaxSpeed;
            float finalSpeed = (speed / 100f) * maxSpeed;

            movementContext.SetCharacterMovementSpeed(finalSpeed, false);
            movementContext.RaiseChangeSpeedEvent();
        }

        // Custom KeyPressed check that handles modifiers, but also lets you hit more than one key at a time
        private bool IsKeyPressed(KeyboardShortcut key)
        {
            if (!Input.GetKeyDown(key.MainKey))
            {
                return false;
            }

            foreach (var modifier in key.Modifiers)
            {
                if (!Input.GetKey(modifier))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
