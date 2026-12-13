using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// الزراير اللي اللعبة بتستخدمها
public enum GameKey { A, D, Left, Right, Escape, P, Enter, Space, M }

/// <summary>
/// بيقرا الكيبورد سواء المشروع شغال بالـ Input System الجديد أو القديم،
/// عشان اللعبة تشتغل على أي نسخة Unity من غير إيرورز.
/// </summary>
public static class InputHelper
{
    public static bool Down(GameKey key)
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb == null) return false;
        switch (key)
        {
            case GameKey.A: return kb.aKey.wasPressedThisFrame;
            case GameKey.D: return kb.dKey.wasPressedThisFrame;
            case GameKey.Left: return kb.leftArrowKey.wasPressedThisFrame;
            case GameKey.Right: return kb.rightArrowKey.wasPressedThisFrame;
            case GameKey.Escape: return kb.escapeKey.wasPressedThisFrame;
            case GameKey.P: return kb.pKey.wasPressedThisFrame;
            case GameKey.Enter: return kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame;
            case GameKey.Space: return kb.spaceKey.wasPressedThisFrame;
            case GameKey.M: return kb.mKey.wasPressedThisFrame;
        }
        return false;
#else
        switch (key)
        {
            case GameKey.A: return Input.GetKeyDown(KeyCode.A);
            case GameKey.D: return Input.GetKeyDown(KeyCode.D);
            case GameKey.Left: return Input.GetKeyDown(KeyCode.LeftArrow);
            case GameKey.Right: return Input.GetKeyDown(KeyCode.RightArrow);
            case GameKey.Escape: return Input.GetKeyDown(KeyCode.Escape);
            case GameKey.P: return Input.GetKeyDown(KeyCode.P);
            case GameKey.Enter: return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
            case GameKey.Space: return Input.GetKeyDown(KeyCode.Space);
            case GameKey.M: return Input.GetKeyDown(KeyCode.M);
        }
        return false;
#endif
    }
}
