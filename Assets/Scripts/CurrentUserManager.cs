using UnityEngine;

public static class CurrentUserManager
{
    public static PlayerAccountData CurrentUser;

    public static void SetUser(PlayerAccountData user)
    {
        CurrentUser = user;
        Debug.Log("Logged in as: " + user.username);
    }

    public static void Logout()
    {
        CurrentUser = null;
    }

    public static bool IsLoggedIn()
    {
        return CurrentUser != null;
    }

    public static int GetMatchCoins()
    {
        return CurrentUser != null ? CurrentUser.matchCoins : 0;
    }

    public static void AddMatchCoins(int amount)
    {
        if (CurrentUser == null)
            return;

        CurrentUser.matchCoins += amount;

        if (CurrentUser.matchCoins < 0)
            CurrentUser.matchCoins = 0;

        PlayerAccountSaveSystem.UpdateAccount(CurrentUser);
    }

    public static void SetMatchCoins(int amount)
    {
        if (CurrentUser == null)
            return;

        CurrentUser.matchCoins = Mathf.Max(0, amount);
        PlayerAccountSaveSystem.UpdateAccount(CurrentUser);
    }

    public static int GetPlayerLevel()
    {
        if (!IsLoggedIn()) return 1;
        return Mathf.Max(1, CurrentUser.playerLevel);
    }

    public static int GetPlayerXP()
    {
        if (!IsLoggedIn()) return 0;
        return Mathf.Max(0, CurrentUser.playerXP);
    }

    public static int GetXPNeededForLevel(int level)
    {
        return 100 + ((Mathf.Max(1, level) - 1) * 50);
    }

    public static void AddPlayerXP(int amount)
    {
        if (!IsLoggedIn()) return;

        CurrentUser.playerXP += Mathf.Max(0, amount);

        while (CurrentUser.playerXP >= GetXPNeededForLevel(CurrentUser.playerLevel))
        {
            CurrentUser.playerXP -= GetXPNeededForLevel(CurrentUser.playerLevel);
            CurrentUser.playerLevel++;
        }

        PlayerAccountSaveSystem.UpdateAccount(CurrentUser);
    }

    public static DeckProgressData GetDeckProgress(string deckName)
    {
        if (!IsLoggedIn()) return null;
        if (string.IsNullOrEmpty(deckName)) deckName = "Default Deck";

        if (CurrentUser.deckProgress == null)
            CurrentUser.deckProgress = new System.Collections.Generic.List<DeckProgressData>();

        DeckProgressData progress = CurrentUser.deckProgress.Find(d => d.deckName == deckName);

        if (progress == null)
        {
            progress = new DeckProgressData
            {
                deckName = deckName,
                xp = 0,
                level = 1
            };

            CurrentUser.deckProgress.Add(progress);
            PlayerAccountSaveSystem.UpdateAccount(CurrentUser);
        }

        return progress;
    }

    public static void AddDeckXP(string deckName, int amount)
    {
        if (!IsLoggedIn()) return;

        DeckProgressData progress = GetDeckProgress(deckName);
        if (progress == null) return;

        progress.xp += Mathf.Max(0, amount);

        while (progress.xp >= GetXPNeededForLevel(progress.level))
        {
            progress.xp -= GetXPNeededForLevel(progress.level);
            progress.level++;
        }

        PlayerAccountSaveSystem.UpdateAccount(CurrentUser);
    }
}
