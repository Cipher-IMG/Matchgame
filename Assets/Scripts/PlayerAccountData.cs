using System;
using System.Collections.Generic;

[Serializable]
public class DeckProgressData
{
    public string deckName;
    public int xp = 0;
    public int level = 1;
}

[Serializable]
public class PlayerAccountData
{
    public string username;
    public string password;

    public int matchCoins = 0;

    public int playerXP = 0;
    public int playerLevel = 1;

    public List<string> friends = new List<string>();
    public List<string> ownedDecks = new List<string>();

    public List<DeckProgressData> deckProgress = new List<DeckProgressData>();
}
