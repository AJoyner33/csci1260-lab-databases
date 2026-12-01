# CSCI 1260 Lab: Databases

**Name:** Andrew Joyner
**Language:** C# with Avalonia
**Build and run:** `dotnet run` opens the window. `dotnet run -- check` prints the lab check.

## What I built

This program is a lost and found desk. A person types in a found item’s description and location, and the program saves it to a SQLite database file, so the item is still there after the window closes or the computer restarts. The window lists every waiting item, lets you search by description or location, and lets you claim an item, which deletes it from the file. Because the database is the only source of truth, a second desk using the same file sees the same items and is told when an item has already been claimed.

## One thing that surprised me

The window never keeps a list of its own. After every add, claim, or search it asks the database again, which is why two desks sharing one file stay in sync, and why a second desk finds out an item was already claimed.
