using System;

// Exceeds requirements:
// - Added a simple leveling/title system based on total score, displayed in the player info.
// - Recording an already-completed goal awards no points and informs the user.
// - The program structure follows the provided polymorphism design with Goal base class and derived goal types.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
