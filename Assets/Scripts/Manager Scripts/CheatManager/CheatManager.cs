using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

// ============================================================
// CheatManager.cs — Cheat code input listener
//
// HOW TO SET UP:
//  1. Create an empty GameObject in your scene, name it "CheatManager".
//  2. Attach this script to it.
//  3. That's it — DontDestroyOnLoad keeps it alive across scene loads.
//
// CHEATS:
//  • Konami Code: ↑ ↑ ↓ ↓ ← → ← → B A
//      Keyboard: arrow keys + B/A letter keys
//      Gamepad:  D-pad + face buttons (B = East / Circle, A = South / Cross)
//      Effect: toggles god mode ON/OFF
//
//  • IDDQD: type  i d d q d  on the keyboard
//      Effect: toggles god mode ON/OFF
//
// HOW GOD MODE WORKS:
//  GameManager.TakeDamage() checks CheatManager.Instance.godModeActive
//  and returns early (no damage, no knockback) while it is true.
//  You do NOT need to touch any other script to make it work.
//
// TO ADD A NEW CHEAT:
//  1. Declare a new sequence / code string at the top of the class.
//  2. Write a PollXxx() method that pushes into a buffer and calls ActivateXxx().
//  3. Call PollXxx() from Update().
//  4. Write ActivateXxx() with the desired effect.
// ============================================================
public class CheatManager : MonoBehaviour
{
    // ── Singleton ─────────────────────────────────────────────
    // Access from anywhere via CheatManager.Instance.
    public static CheatManager Instance { get; private set; }

    // ── God Mode ──────────────────────────────────────────────
    // Read by GameManager.TakeDamage() to block all incoming damage.
    // Do NOT set this directly — it is toggled by the cheat methods below.
    public bool godModeActive { get; private set; }

    // ─────────────────────────────────────────────────────────
    // Unity Lifecycle
    // ─────────────────────────────────────────────────────────

    private void Awake()
    {
        // Singleton — destroy duplicates, persist across scene loads
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        PollKonami();   // checks ↑↑↓↓←→←→BA each frame
        PollDoomCode(); // checks typed "iddqd" each frame
    }

    // ─────────────────────────────────────────────────────────
    // Konami Code
    // ─────────────────────────────────────────────────────────

    // The expected sequence — tokens must match what PollKonami() pushes into the buffer.
    // Change these strings only if you also change the polling code below.
    private static readonly string[] KonamiSequence =
        { "up", "up", "down", "down", "left", "right", "left", "right", "b", "a" };

    // Sliding window buffer — holds the last N inputs, drops the oldest when full.
    private readonly List<string> konamiBuffer = new();

    private void PollKonami()
    {
        string pressed = null;
        var kb = Keyboard.current;
        var gp = Gamepad.current;

        // Keyboard: arrow keys for directions, B and A letter keys for the last two inputs
        if (kb != null)
        {
            if      (kb.upArrowKey.wasPressedThisFrame)    pressed = "up";
            else if (kb.downArrowKey.wasPressedThisFrame)  pressed = "down";
            else if (kb.leftArrowKey.wasPressedThisFrame)  pressed = "left";
            else if (kb.rightArrowKey.wasPressedThisFrame) pressed = "right";
            else if (kb.bKey.wasPressedThisFrame)          pressed = "b";
            else if (kb.aKey.wasPressedThisFrame)          pressed = "a";
        }

        // Gamepad: only checked when keyboard produced nothing this frame.
        // D-pad for directions; buttonSouth = A (Xbox) / Cross (PS), buttonEast = B / Circle.
        if (pressed == null && gp != null)
        {
            if      (gp.dpad.up.wasPressedThisFrame)     pressed = "up";
            else if (gp.dpad.down.wasPressedThisFrame)   pressed = "down";
            else if (gp.dpad.left.wasPressedThisFrame)   pressed = "left";
            else if (gp.dpad.right.wasPressedThisFrame)  pressed = "right";
            else if (gp.buttonSouth.wasPressedThisFrame) pressed = "b";
            else if (gp.buttonEast.wasPressedThisFrame)  pressed = "a";
        }

        if (pressed == null) return; // nothing relevant pressed this frame

        // Push new input, drop oldest if buffer exceeds sequence length
        konamiBuffer.Add(pressed);
        if (konamiBuffer.Count > KonamiSequence.Length)
            konamiBuffer.RemoveAt(0);

        // Fire when the buffer exactly matches the full sequence
        if (konamiBuffer.Count == KonamiSequence.Length && IsKonamiMatch())
        {
            konamiBuffer.Clear();
            ActivateKonami();
        }
    }

    // Compares the buffer against KonamiSequence element by element.
    private bool IsKonamiMatch()
    {
        for (int i = 0; i < KonamiSequence.Length; i++)
            if (konamiBuffer[i] != KonamiSequence[i]) return false;
        return true;
    }

    // ─────────────────────────────────────────────────────────
    // IDDQD (Doom god mode cheat)
    // ─────────────────────────────────────────────────────────

    // Only the three characters that appear in "iddqd" are tracked (i, d, q).
    // The buffer is a sliding string — it keeps only the last 5 typed characters.
    private string typedBuffer = "";
    private const string DoomCode = "iddqd";

    private void PollDoomCode()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // Map each relevant key to its character — only i, d, q matter for "iddqd"
        string ch = null;
        if      (kb.iKey.wasPressedThisFrame) ch = "i";
        else if (kb.dKey.wasPressedThisFrame) ch = "d";
        else if (kb.qKey.wasPressedThisFrame) ch = "q";

        if (ch == null) return;

        // Append and trim to the code length so the buffer never grows unbounded
        typedBuffer += ch;
        if (typedBuffer.Length > DoomCode.Length)
            typedBuffer = typedBuffer[^DoomCode.Length..]; // keep only the tail

        if (typedBuffer == DoomCode)
        {
            typedBuffer = "";
            ActivateDoomCode();
        }
    }

    // ─────────────────────────────────────────────────────────
    // Cheat Effects
    // ─────────────────────────────────────────────────────────

    // Konami Code effect: toggle god mode
    private void ActivateKonami()
    {
        godModeActive = !godModeActive;
        Debug.Log("[Cheat] Konami Code — God Mode " + (godModeActive ? "ON" : "OFF"));
    }

    // IDDQD effect: toggle god mode
    private void ActivateDoomCode()
    {
        godModeActive = !godModeActive;
        StaticLogger.log(LogCategory.GodMode, $"God Mode is Now: {godModeActive}");
        //Debug.Log("[Cheat] IDDQD — God Mode " + (godModeActive ? "ON" : "OFF"));
    }

    public void ToggleGodMode()
    {
        godModeActive = !godModeActive;
        //Debug.Log("[Cheat] ToggleGodMode() called — God Mode " + (godModeActive ? "ON" : "OFF"));
    }

    void ActiateGodMode()
    {
        godModeActive = !godModeActive;
        StaticLogger.log(LogCategory.GodMode, $"God Mode is Now: {godModeActive}");
    }
}





