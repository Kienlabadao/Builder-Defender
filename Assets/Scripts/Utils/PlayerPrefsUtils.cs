using System;
using UnityEngine;

public static class PlayerPrefsUtils {
    public static void SetBool(string key, bool value) {
        PlayerPrefs.SetInt(key, ConvertBoolToInt(value));
        PlayerPrefs.Save();
    }

    public static bool GetBool(string key, bool defaultValue) {
        return ConvertIntToBool(PlayerPrefs.GetInt(key, ConvertBoolToInt(defaultValue)));
    }

    private static int ConvertBoolToInt(bool value) {
        return value ? 1 : 0;
    }

    private static bool ConvertIntToBool(int value) {
        return value switch {
            1 => true,
            0 => false,
            _ => throw new ArgumentOutOfRangeException(
                nameof(value),
                value,
                "Boolean value must be either 0 or 1."
            ),
        };
    }
}
