#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Optional executable checks against the actual quiz generator, without touching player saves.
public static class MathRunnerV34Checks
{
    [MenuItem("MathRunner/V40/Validate Answer Choices")]
    public static void ValidateChoices()
    {
        MethodInfo method = typeof(QuizManager).GetMethod("MakeChoices", BindingFlags.NonPublic | BindingFlags.Static);
        if (method == null) throw new Exception("Missing MakeChoices");
        UnityEngine.Random.State saved = UnityEngine.Random.state;
        int cases = 0;
        try
        {
            UnityEngine.Random.InitState(34001);
            for (int correct = 0; correct <= 500; correct++)
                for (int step = 2; step <= 12; step++)
                {
                    object[] parameters = { correct, step, 0 };
                    string[] answers = (string[])method.Invoke(null, parameters);
                    int index = (int)parameters[2];
                    if (answers.Length != 4 || index < 0 || index >= 4 || answers[index] != correct.ToString())
                        throw new Exception("Invalid correct index at " + correct);
                    HashSet<int> unique = new HashSet<int>();
                    foreach (string answer in answers)
                        if (!int.TryParse(answer, out int value) || value < 0 || !unique.Add(value))
                            throw new Exception("Duplicate/invalid answer at " + correct);
                    // V38: distractors are ±10/±20/+30 carry mistakes, so every
                    // choice shares the units digit and cannot be guessed from it.
                    foreach (int value in unique)
                        if (value % 10 != correct % 10) throw new Exception("Units digit reveals the answer at " + correct);
                    cases++;
                }
        }
        finally { UnityEngine.Random.state = saved; }
        Debug.Log("[V40 Quiz] Passed " + cases + " actual generator cases: four unique nonnegative choices, exactly one correct answer. Gameplay/physics not covered.");
    }
}
#endif
