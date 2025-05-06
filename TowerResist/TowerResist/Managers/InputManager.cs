using TowerResist.Classes.Game;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Diagnostics;

namespace TowerResist.Managers
{
    /// <summary>
    /// File name: InputManager.cs <br/>
    /// Author: Théo Neusser <br/>
    /// Date: 2025-03-06 <br/>
    /// Description: <br/><br/>
    /// Used by the Game Scene <br></br>
    /// Manages the inputs of the user
    /// </summary>
    public static class InputManager
    {
        private static KeyboardState _lastKeyboardState;

        /// <summary>
        /// Called at every game update. <br/>
        /// Moves the platform when certain keys are pressed
        /// </summary>
        /// <param name="platform">Platform to move</param>
        public static void Update()
        {
            var keyboardState = Keyboard.GetState();
            
            _lastKeyboardState = keyboardState;
        }
    }
}

