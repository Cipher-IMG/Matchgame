using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class PlayerAccountSaveSystem
{
    private const string SaveKey = "PLAYER_ACCOUNTS";

    // Save entire list
    private static void SaveAll(PlayerAccountsContainer container)
    {
        string json = JsonUtility.ToJson(container, true);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    // Load entire list
    private static PlayerAccountsContainer LoadAll()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return new PlayerAccountsContainer();

        string json = PlayerPrefs.GetString(SaveKey);
        return JsonUtility.FromJson<PlayerAccountsContainer>(json);
    }

    // Add new account
    public static bool CreateAccount(PlayerAccountData newAccount)
    {
        var container = LoadAll();

        if (container.accounts.Any(a => a.username == newAccount.username))
            return false;

        container.accounts.Add(newAccount);
        SaveAll(container);
        return true;
    }

    // Get account by login
    public static PlayerAccountData GetAccount(string username, string password)
    {
        var container = LoadAll();

        return container.accounts
            .FirstOrDefault(a => a.username == username && a.password == password);
    }

    // Check if username exists
    public static bool UsernameExists(string username)
    {
        var container = LoadAll();
        return container.accounts.Any(a => a.username == username);
    }

    // Get all accounts
    public static List<PlayerAccountData> GetAllAccounts()
    {
        return LoadAll().accounts;
    }

    // NEW: update an existing account
    public static bool UpdateAccount(PlayerAccountData updatedAccount)
    {
        if (updatedAccount == null || string.IsNullOrEmpty(updatedAccount.username))
            return false;

        var container = LoadAll();
        int index = container.accounts.FindIndex(a => a.username == updatedAccount.username);

        if (index < 0)
            return false;

        container.accounts[index] = updatedAccount;
        SaveAll(container);
        return true;
    }
}