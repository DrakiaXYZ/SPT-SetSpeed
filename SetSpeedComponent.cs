using System;
using Comfort.Common;
using EFT;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;
using KeyboardShortcut = BepInEx.Unity.IL2CPP.Configuration.KeyboardShortcut;

namespace DrakiaXYZ.SetSpeed
{
    public class SetSpeedComponent : MonoBehaviour
    {
        public SetSpeedComponent(IntPtr pointer) : base(pointer)
        {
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
        [HideFromIl2Cpp]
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
